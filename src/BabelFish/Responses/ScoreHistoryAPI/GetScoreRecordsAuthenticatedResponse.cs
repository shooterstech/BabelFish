using Scopos.BabelFish.Requests.ScoreHistoryAPI;

namespace Scopos.BabelFish.Responses.ScoreHistoryAPI {
    public class GetScoreRecordsAuthenticatedResponse : GetScoreRecordsAbstractResponse {
        public GetScoreRecordsAuthenticatedResponse( GetScoreRecordsAuthenticatedRequest request ) {
            Request = request;
        }
    }
}
