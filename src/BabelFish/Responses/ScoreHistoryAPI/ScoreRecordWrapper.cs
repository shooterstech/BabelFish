using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.ScoreHistory;

namespace Scopos.BabelFish.Responses.ScoreHistoryAPI {
    public class ScoreRecordWrapper : BaseClass {
        public ScoreRecordList ScoreRecordList { get; set; }
    }
}
