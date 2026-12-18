using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.Requests;
using Scopos.BabelFish.Requests.Athena;
using Scopos.BabelFish.Responses.Athena;
using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Tests.DataModel.AthenaTests {
    // No BaseTestClass: these checks must not initialize authentication or call AWS/devices.
    [TestClass]
    public class PairAthenaESTUnitsContractTests {
        private const string Monitor = "000007-offline-monitor";
        private const string Target = "000015-offline-target";

        private static UserAuthentication Credentials() =>
            (UserAuthentication)RuntimeHelpers.GetUninitializedObject( typeof( UserAuthentication ) );

        [TestMethod]
        [DataRow( Monitor, Target )]
        [DataRow( Target, Monitor )]
        [DataRow( "a+&/\"é", "b% ?" )]
        public async Task RequestUsesAuthenticatedPostWithRootJsonArray( string first, string second ) {
            SerializerOptions.InitSerializers();
            var credentials = Credentials();
            var request = new PairAthenaESTUnitsAuthenticatedRequest( first, second, credentials );

            Assert.AreEqual( "PairAthenaESTUnits", request.OperationId );
            Assert.AreEqual( HttpMethod.Post, request.HttpMethod );
            Assert.AreEqual( "/target/pair", request.RelativePath );
            Assert.AreEqual( APISubDomain.AUTHAPI, request.SubDomain );
            Assert.IsTrue( request.RequiresCredentials );
            Assert.AreSame( credentials, request.Credentials );
            Assert.AreEqual( 0, request.QueryParameters.Count );
            Assert.AreEqual( string.Empty, request.QueryString );
            Assert.AreEqual( 0, request.HeaderKeyValuePairs.Count );
            Assert.IsTrue( request.IgnoreInMemoryCache );
            Assert.IsTrue( request.IgnoreFileSystemCache );

            await request.PreRequestMethodAsync();
            using var content = request.PostContent;
            Assert.AreEqual( "application/json", content.Headers.ContentType!.MediaType );
            Assert.AreEqual( "utf-8", content.Headers.ContentType.CharSet );
            using var body = G_STJ.JsonDocument.Parse( await content.ReadAsStringAsync() );
            // Verify exact root shape and untouched names, including characters that need JSON escaping.
            Assert.AreEqual( 1, body.RootElement.EnumerateObject().Count() );
            var names = body.RootElement.GetProperty( "thing-names" );
            Assert.AreEqual( 2, names.GetArrayLength() );
            Assert.AreEqual( first, names[0].GetString() );
            Assert.AreEqual( second, names[1].GetString() );
        }

        [TestMethod]
        public void RequestRejectsOnlyMissingNamesAndWrongCount() {
            var request = new PairAthenaESTUnitsAuthenticatedRequest( Credentials() );
            var invalidNames = new List<string>[] {
                null!, new(), new() { Monitor }, new() { Monitor, Target, "third" },
                new() { null!, Target }, new() { Monitor, null! },
                new() { "", Target }, new() { Monitor, "" }
            };
            foreach (var names in invalidNames) {
                request.ThingNames = names;
                Assert.Throws<APIRequestParameterException>( () => _ = request.PostParameters );
                Assert.Throws<APIRequestParameterException>( () => request.PreRequestMethodAsync() );
            }

            // Duplicate names and whitespace pass syntactic validation; the server resolves actual units.
            request.ThingNames = new List<string> { Monitor, Monitor };
            using var duplicateBody = request.PostParameters;
            request.ThingNames = new List<string> { " ", Target };
            using var whitespaceBody = request.PostParameters;
            Assert.Throws<ArgumentNullException>( () => new PairAthenaESTUnitsAuthenticatedRequest( null! ) );
        }

        [TestMethod]
        public void SuccessfulResponseConvertsTopLevelPayloadWithBothSerializers() {
            SerializerOptions.InitSerializers();
            var request = new PairAthenaESTUnitsAuthenticatedRequest( Monitor, Target, Credentials() );
            var response = new PairAthenaESTUnitsAuthenticatedResponse( request );
            Assert.AreSame( request, response.Request );
            Assert.IsFalse( response.Success );
            Assert.AreEqual( 0, response.ThingNames.Count );
            Assert.IsNull( response.Region );

            using var body = G_STJ.JsonDocument.Parse(
                "{\"Message\":[],\"Permissions\":{},\"MetaData\":{},\"ThingNames\":[\"" + Monitor +
                "\",\"" + Target + "\"],\"Region\":\"eu-west-1\",\"Success\":true,\"FutureField\":42}" );
            SetBody( response, HttpStatusCode.OK, body );
            Assert.IsTrue( response.Success );
            Assert.AreEqual( "eu-west-1", response.Region );
            CollectionAssert.AreEqual( new[] { Monitor, Target }, response.ThingNames );
            Assert.AreSame( response.Value.ThingNames, response.ThingNames );

            var newtonsoft = G_NS.JsonConvert.DeserializeObject<PairAthenaESTUnitsWrapper>(
                body.RootElement.GetRawText(), SerializerOptions.NewtonsoftJsonSerializer );
            Assert.IsNotNull( newtonsoft );
            CollectionAssert.AreEqual( response.ThingNames, newtonsoft.ThingNames );
            Assert.AreEqual( response.Region, newtonsoft.Region );
            Assert.AreEqual( response.Success, newtonsoft.Success );
        }

        [TestMethod]
        [DataRow( 400 )]
        [DataRow( 401 )]
        [DataRow( 403 )]
        [DataRow( 404 )]
        [DataRow( 500 )]
        public void ErrorResponseDoesNotReportSuccessfulPairing( int statusCode ) {
            var response = new PairAthenaESTUnitsAuthenticatedResponse(
                new PairAthenaESTUnitsAuthenticatedRequest( Credentials() ) );
            using var body = G_STJ.JsonDocument.Parse( "{\"Message\":[\"Request failed\"]}" );
            SetBody( response, (HttpStatusCode)statusCode, body );
            Assert.IsNotNull( response.Value );
            Assert.IsFalse( response.Success );
            Assert.AreEqual( 0, response.ThingNames.Count );
            Assert.IsNull( response.Region );
        }

        [TestMethod]
        [DataRow( "{}" )]
        [DataRow( "{\"Region\":null,\"Success\":false,\"ThingNames\":[]}" )]
        public void IncompletePayloadDoesNotImplySuccessfulPairing( string json ) {
            SerializerOptions.InitSerializers();
            var response = new PairAthenaESTUnitsAuthenticatedResponse(
                new PairAthenaESTUnitsAuthenticatedRequest( Credentials() ) );
            using var body = G_STJ.JsonDocument.Parse( json );
            SetBody( response, HttpStatusCode.OK, body );
            Assert.IsFalse( response.Success );
            Assert.AreEqual( 0, response.ThingNames.Count );
            Assert.IsNull( response.Region );
        }

        private static void SetBody( PairAthenaESTUnitsAuthenticatedResponse response, HttpStatusCode statusCode, G_STJ.JsonDocument body ) {
            // Exercise shared Response.Body conversion without changing the internal transport setters.
            var type = typeof( PairAthenaESTUnitsAuthenticatedResponse );
            type.GetProperty( "RestApiStatusCode" )!.SetValue( response, statusCode );
            type.GetProperty( "Body" )!.SetValue( response, body );
        }
    }
}
