using Scopos.BabelFish.Requests.ScoreHistoryAPI;

namespace Scopos.BabelFish.Responses.ScoreHistoryAPI {
    public class GetScoreRecordsPublicResponse : GetScoreRecordsAbstractResponse {
        public GetScoreRecordsPublicResponse( GetScoreRecordsPublicRequest request ) {
            Request = request;
        }
    }
}
