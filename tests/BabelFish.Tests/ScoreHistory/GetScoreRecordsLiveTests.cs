using System.Net;
using System.Threading.Tasks;
using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.DataModel.Definitions;
using Scopos.BabelFish.Requests.ScoreHistoryAPI;
using Scopos.BabelFish.Responses;
using Scopos.BabelFish.Responses.ScoreHistoryAPI;
using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Tests.ScoreHistory {

    [TestClass]
    [TestCategory( "Live" )]
    public class GetScoreRecordsLiveTests : BaseTestClass {
        private const string Course = "v1.0:nra:Air Rifle 3x20";

        [TestMethod]
        public async Task BetaAuthenticatedDefaultsToCallerAndCurrentSeason() {
            var credentials = new UserAuthentication(
                Constants.TestDev7Credentials.Username, Constants.TestDev7Credentials.Password );
            await credentials.InitializeAsync();
            var request = GetScoreRecordsAbstractRequest.Factory( credentials );
            request.CourseOfFireDefs.Add( SetName.Parse( Course ) );
            request.ScoreConfigName = "Integer";
            request.IgnoreInMemoryCache = true;
            var client = new ScoreHistoryAPIClient( APIStage.BETA );
            var response = await client.GetScoreRecordsAsync( request );
            Assert.IsInstanceOfType<GetScoreRecordsAuthenticatedResponse>( response );
            CheckResponse( response, request );
        }

        [TestMethod]
        public async Task BetaPublicReturnsRequestedAthleteAndHistoricalSeason() {
            var request = new GetScoreRecordsPublicRequest {
                CourseOfFireDefs = { SetName.Parse( Course ) },
                UserIds = { Constants.TestDev7UserId },
                ScoreConfigName = "Decimal",
                Season = 2025,
                IgnoreInMemoryCache = true
            };
            var client = new ScoreHistoryAPIClient( APIStage.BETA );
            CheckResponse( await client.GetScoreRecordsPublicAsync( request ), request );
        }

        private static void CheckResponse( GetScoreRecordsAbstractResponse response, GetScoreRecordsAbstractRequest request ) {
            Assert.AreEqual( HttpStatusCode.OK, response.RestApiStatusCode );
            Assert.AreEqual( RequestStatusCode.OK, response.OverallStatusCode );
            Assert.AreEqual( 1, response.ScoreRecordList.Items.Count );
            var item = response.ScoreRecordList.Items[0];
            Assert.AreEqual( Constants.TestDev7UserId, item.UserId );
            Assert.AreEqual( Course, item.CourseOfFireDef.ToString() );
            Assert.IsNotNull( item.EventStyleDef );
            Assert.AreEqual( request.ScoreConfigName, item.ScoreConfigName );
            Assert.AreEqual( request.Season ?? item.SeasonStartDate.Year, item.Season );
            Assert.AreEqual( item.SeasonStartDate.AddYears( 1 ).AddDays( -1 ), item.SeasonEndDate );
            if (!request.Season.HasValue)
                Assert.IsTrue( item.SeasonStartDate <= item.AsOfDate && item.AsOfDate <= item.SeasonEndDate );

            // Test users may have no visible competition scores for this course.
            foreach (var record in new[] { item.GlobalRecord, item.SeasonRecord }) {
                if (record == null)
                    continue;
                Assert.IsNotNull( record.Score );
                Assert.IsFalse( string.IsNullOrEmpty( record.ScoreFormatted ) );
                Assert.IsTrue( record.LocalDate <= item.AsOfDate );
            }
            if (item.SeasonRecord != null) {
                Assert.IsNotNull( item.GlobalRecord );
                Assert.IsTrue( item.SeasonRecord.LocalDate >= item.SeasonStartDate
                    && item.SeasonRecord.LocalDate <= item.SeasonEndDate );
            }
        }
    }
}
