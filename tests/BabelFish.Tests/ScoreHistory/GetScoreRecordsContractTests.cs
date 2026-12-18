using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.DataModel.Definitions;
using Scopos.BabelFish.DataModel.OrionMatch;
using Scopos.BabelFish.Requests;
using Scopos.BabelFish.Requests.ScoreHistoryAPI;
using Scopos.BabelFish.Responses.ScoreHistoryAPI;
using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Tests.ScoreHistory {

    [TestClass]
    public class GetScoreRecordsContractTests {
        private const string Course = "v1.0:nra:Air Rifle 3x20";

        [TestMethod]
        public void PublicRequestEncodesRepeatedValuesAndOptionalSeason() {
            var request = GetScoreRecordsAbstractRequest.Factory( null );
            request.UserIds.AddRange( new[] { "first", "second" } );
            request.CourseOfFireDefs.Add( SetName.Parse( Course ) );
            request.CourseOfFireDefs.Add( SetName.Parse( "v1.0:test:Air Pistol" ) );
            request.ScoreConfigName = "A+B & C";
            request.Season = 2025;
            request.EventStyleDef = SetName.Parse( "v1.0:ntparc:Sporter Air Rifle Standing" );
            Assert.AreEqual( request.QueryString, request.Copy().QueryString );
            Assert.IsInstanceOfType<GetScoreRecordsPublicRequest>( request );
            Assert.AreEqual( "GetScoreRecords", request.OperationId );
            Assert.AreEqual( "/athlete/score/records", request.RelativePath );
            Assert.AreEqual( APISubDomain.API, request.SubDomain );
            Assert.IsFalse( request.RequiresCredentials );
            Assert.AreEqual( HttpMethod.Get, request.HttpMethod );
            var pairs = request.QueryString.Split( '&' ).Select( p => WebUtility.UrlDecode( p ) ).ToArray();
            CollectionAssert.AreEquivalent( new[] {
                "course-of-fire-def=" + Course, "course-of-fire-def=v1.0:test:Air Pistol",
                "user-id=first", "user-id=second", "season=2025", "score-config-name=A+B & C",
                "event-style-def=v1.0:ntparc:Sporter Air Rifle Standing"
            }, pairs );
        }

        [TestMethod]
        public void AuthenticatedCopyKeepsCallerAndDefaultSeasonWithIndependentCollections() {
            var auth = (UserAuthentication)RuntimeHelpers.GetUninitializedObject( typeof( UserAuthentication ) );
            var request = GetScoreRecordsAbstractRequest.Factory( auth );
            request.CourseOfFireDefs.Add( SetName.Parse( Course ) );
            request.ScoreConfigName = "Decimal";
            request.HeaderKeyValuePairs["test"] = "one";
            request.Timeout = 24;
            request.IgnoreInMemoryCache = true;
            var copy = (GetScoreRecordsAuthenticatedRequest)request.Copy();
            Assert.AreSame( auth, copy.Credentials );
            Assert.IsTrue( copy.RequiresCredentials );
            Assert.AreEqual( APISubDomain.AUTHAPI, copy.SubDomain );
            Assert.AreEqual( 24, copy.Timeout );
            Assert.IsTrue( copy.IgnoreInMemoryCache );
            Assert.AreEqual( 2, copy.QueryParameters.Count );
            Assert.IsFalse( copy.QueryParameters.ContainsKey( "event-style-def" ) );
            Assert.IsFalse( copy.QueryParameters.ContainsKey( "user-id" ) );
            Assert.IsFalse( copy.QueryParameters.ContainsKey( "season" ) );
            copy.CourseOfFireDefs.Clear();
            copy.HeaderKeyValuePairs.Clear();
            copy.UserIds.Add( "athlete" );
            Assert.AreEqual( 1, request.CourseOfFireDefs.Count );
            Assert.AreEqual( "one", request.HeaderKeyValuePairs["test"] );
            Assert.AreEqual( 0, request.UserIds.Count );
        }

        [TestMethod]
        public void RequiredInputsAreCheckedBeforeSending() {
            var request = new GetScoreRecordsPublicRequest();
            Assert.Throws<APIRequestParameterException>( () => _ = request.QueryString );
            request.CourseOfFireDefs.Add( SetName.Parse( Course ) );
            Assert.Throws<APIRequestParameterException>( () => _ = request.QueryString );
            request.ScoreConfigName = "Integer";
            Assert.Throws<APIRequestParameterException>( () => _ = request.QueryString );
            Assert.Throws<ArgumentNullException>( () => new GetScoreRecordsAuthenticatedRequest( null ) );
        }

        [TestMethod]
        public void ResponsePreservesNumericalAndFormattedRecordsAndNullableScopes() {
            SerializerOptions.InitSerializers();
            const string json = """
                {"ScoreRecordList":{"Items":[{
                  "UserId":"athlete","CourseOfFireDef":"v1.0:nra:Air Rifle 3x20",
                  "EventStyleDef":"v1.0:nra:Air Rifle Three-Position Sporter",
                  "ScoreConfigName":"Integer","SeasonStarts":"August","Season":2026,
                  "SeasonStartDate":"2026-08-01","SeasonEndDate":"2027-07-31","AsOfDate":"2026-12-18",
                  "GlobalRecord":{"Score":{"I":599,"D":627.4,"X":48,"S":625,"J":1,"K":2,"L":3},
                    "ScoreFormatted":"599 - 48","LocalDate":"2025-11-15","MatchID":"1.2.3.1",
                    "ResultCOFID":"r1","MatchName":"Open","MatchType":"Local Match","MatchLocation":"Range","NumShots":60},
                  "SeasonRecord":{"Score":{"I":590,"X":35},"ScoreFormatted":"590 - 35",
                    "MatchID":"1.2.4.1","ResultCOFID":"r2","LocalDate":"2026-09-01"}
                },{"GlobalRecord":null,"SeasonRecord":null}]}}
                """;
            using var body = G_STJ.JsonDocument.Parse( json );
            var response = new GetScoreRecordsPublicResponse( new GetScoreRecordsPublicRequest() );
            // Exercise the shared Body conversion without opening transport setters.
            var type = response.GetType();
            type.GetProperty( "RestApiStatusCode" )!.SetValue( response, HttpStatusCode.OK );
            type.GetProperty( "Body" )!.SetValue( response, body );
            var items = response.ScoreRecordList.Items;
            Assert.AreEqual( 2, items.Count );
            var item = items[0];
            Assert.AreEqual( Months.August, item.SeasonStarts );
            Assert.AreEqual( Course, item.CourseOfFireDef.ToString() );
            Assert.AreEqual( new DateTime( 2027, 7, 31 ), item.SeasonEndDate );
            var best = item.GlobalRecord;
            Assert.AreEqual( "599 - 48", best.ScoreFormatted );
            Assert.AreEqual( "1.2.3.1", best.MatchID.ToString() );
            Assert.AreEqual( CompetitionTypeOptions.LOCAL_MATCH, best.MatchType );
            Assert.AreEqual( new DateTime( 2025, 11, 15 ), best.LocalDate );
            Assert.AreEqual( 60, best.NumShots );
            var s = best.Score;
            CollectionAssert.AreEqual( new float[] { 599, 627.4f, 48, 625, 1, 2, 3 },
                new float[] { s.I, s.D, s.X, s.S, s.J, s.K, s.L } );
            Assert.AreEqual( "590 - 35", item.SeasonRecord.ScoreFormatted );
            Assert.AreEqual( "r2", item.SeasonRecord.ResultCOFID );
            Assert.IsNull( items[1].GlobalRecord );
            Assert.IsNull( items[1].SeasonRecord );
        }
    }
}
