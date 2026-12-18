using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Requests.ScoreHistoryAPI {
    public class GetScoreRecordsAuthenticatedRequest : GetScoreRecordsAbstractRequest {
        public GetScoreRecordsAuthenticatedRequest( UserAuthentication credentials ) : base( credentials ) { }
    }
}
