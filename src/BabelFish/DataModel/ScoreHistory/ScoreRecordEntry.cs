using Score = Scopos.BabelFish.DataModel.Athena.Score;
using Scopos.BabelFish.DataModel.OrionMatch;

namespace Scopos.BabelFish.DataModel.ScoreHistory {

    /// <summary>The performance that set a competition record.</summary>
    public class ScoreRecordEntry {
        public Score Score { get; set; }
        public string ScoreFormatted { get; set; }
        public DateTime LocalDate { get; set; }
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoreHistoryMatchIdConverter ) )]
        public MatchID MatchID { get; set; } = MatchID.DEFAULT;
        public string ResultCOFID { get; set; }
        public string MatchName { get; set; }
        public CompetitionTypeOptions MatchType { get; set; }
        public string MatchLocation { get; set; }
        public int NumShots { get; set; }
    }
}
