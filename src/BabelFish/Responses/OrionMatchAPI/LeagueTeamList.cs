using System.Text.Json.Serialization;
using Scopos.BabelFish.Converters.Microsoft;
using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.OrionMatch;


namespace Scopos.BabelFish.Responses.OrionMatchAPI {
    /*
     * Choosing to keep LeagueTeamList in the Scopos.BabelFish.Responses.OrionMatchAPI namespace, instead of
     * Scopos.BabelFish.DataModel.OrionMatch, as these properties are mostly 'helper' properties that the 
     * API includes. And do not describe unique data model values.
     * 
     * EKA - Dec 2023
     */

    public class LeagueTeamList : LeagueBase, ITokenItems<LeagueTeam> {


        public List<LeagueTeam> Items { get; set; } = new List<LeagueTeam>();

        /// <inheritdoc />
        [JsonConverter( typeof( NextTokenConverter ) )]
        public string NextToken { get; set; } = string.Empty;

        /// <inheritdoc />
        public int Limit { get; set; } = 50;

        /// <inheritdoc />
        public bool HasMoreItems {
            get {
                return !string.IsNullOrEmpty( NextToken ) && NextToken != "0";
            }
        }
    }
}
