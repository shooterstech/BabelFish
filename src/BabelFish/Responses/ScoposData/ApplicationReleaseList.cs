using System.Text.Json.Serialization;
using Scopos.BabelFish.Converters.Microsoft;
using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.ScoposData;

namespace Scopos.BabelFish.Responses.ScoposData {
    public class ApplicationReleaseList : ITokenItems<ReleaseInfo> {
        public List<ReleaseInfo> Items { get; set; } = new List<ReleaseInfo>();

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

        /// <summary>
        /// Helper method to return only the ReleaseInfo with the passed in applicationName.
        /// </summary>
        /// <param name="applicationName"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">If applicationName can not be found.</exception>
        public ReleaseInfo GetByApplicationName( ApplicationName applicationName ) {
            foreach (var item in Items) {
                if (item.Application == applicationName) {
                    return item;
                }
            }

            throw new ArgumentException( $"Could not find an application with name {applicationName}." );

        }
    }
}
