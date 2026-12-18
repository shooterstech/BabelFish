using Scopos.BabelFish.DataModel.ScoreHistory;

namespace Scopos.BabelFish.Responses.ScoreHistoryAPI {
    public abstract class GetScoreRecordsAbstractResponse : Response<ScoreRecordWrapper> {
        public ScoreRecordList ScoreRecordList => Value?.ScoreRecordList;
    }
}
