using Scopos.BabelFish.DataModel.Definitions;

namespace Scopos.BabelFish.DataModel.ScoreHistory {

    /// <summary>Competition records for one athlete, course of fire and scoring configuration.</summary>
    public class ScoreRecord {
        public string UserId { get; set; }
        public SetName CourseOfFireDef { get; set; }
        public SetName EventStyleDef { get; set; }
        public string ScoreConfigName { get; set; }
        public Months SeasonStarts { get; set; }

        /// <summary>Calendar year in which this season starts.</summary>
        public int Season { get; set; }
        public DateTime SeasonStartDate { get; set; }
        public DateTime SeasonEndDate { get; set; }
        public DateTime AsOfDate { get; set; }

        /// <summary>All-time best through AsOfDate, or null when no eligible result exists.</summary>
        public ScoreRecordEntry GlobalRecord { get; set; }

        /// <summary>Best in the selected season, or null when no eligible result exists.</summary>
        public ScoreRecordEntry SeasonRecord { get; set; }
    }
}
