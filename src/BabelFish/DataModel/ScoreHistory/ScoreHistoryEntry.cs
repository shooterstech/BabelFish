using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.Definitions;
using Scopos.BabelFish.DataModel.OrionMatch;

namespace Scopos.BabelFish.DataModel.ScoreHistory {


    public abstract class ScoreHistoryEntry : ScoreHistoryBase {

        /// <summary>
        /// Public constructor
        /// </summary>
        public ScoreHistoryEntry() : base() { }

        /// <summary>
        /// The UUID formatted result cof id for this ScoreHistoryEntry.
        /// This field may be an empty string if the object is a member of a ScoreHistoryEventStyleEntry's .StageScores list
        /// </summary>
        public string ResultCOFID { get; set; } = "";

        /// <summary>
        /// String formatted as a SetName, representing the CourseOfFire Definition shot for this ScoreHistoryEntry
        /// This field may be an empty string if the object is a member of a ScoreHistoryEventStyleEntry's .StageScores list
        /// </summary>
        public SetName CourseOfFireDef { get; set; } = new SetName();

        /// <summary>
        /// NOTE: Current this field is TypeOfMatch, but it will soon be renmaed int eh API
        /// </summary>

        public CompetitionTypeOptions MatchType { get; set; } = CompetitionTypeOptions.TRAINING;

        public string MatchName { get; set; } = "";

        /// <summary>
        /// The Match ID that this score was shot in. An empty string means the match ID is 
        /// either not known, or the score was entered manually. 
        /// </summary>
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoreHistoryMatchIdConverter ) )]
        public MatchID MatchID { get; set; } = MatchID.DEFAULT;

        public string MatchLocation { get; set; } = "";

        public string ScoreFormatted { get; set; } = "";

        public Athena.Score Score { get; set; }


        public VisibilityOption Visibility { get; set; } = VisibilityOption.PRIVATE;
    }
}
