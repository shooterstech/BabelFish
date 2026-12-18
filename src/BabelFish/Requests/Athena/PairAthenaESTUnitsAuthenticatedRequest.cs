using Scopos.BabelFish.Runtime.Authentication;

namespace Scopos.BabelFish.Requests.Athena {
    /// <summary>
    /// Pairs an Athena target and monitor through AuthAPI. Ownership, roles, unit
    /// types, and matching owners are checked by the server.
    /// </summary>
    public class PairAthenaESTUnitsAuthenticatedRequest : Request {
        /// <summary>
        /// Constructs a pairing request for the logged-in user.
        /// </summary>
        /// <param name="credentials">The logged-in user's credentials.</param>
        public PairAthenaESTUnitsAuthenticatedRequest( UserAuthentication credentials ) : base( "PairAthenaESTUnits", credentials ) {
            HttpMethod = HttpMethod.Post;
            IgnoreInMemoryCache = true;
            IgnoreFileSystemCache = true;
        }

        /// <summary>
        /// Constructs a pairing request with the two thing names in either order.
        /// </summary>
        /// <param name="thingName">One unit's IoT thing name.</param>
        /// <param name="otherThingName">The other unit's IoT thing name.</param>
        /// <param name="credentials">The logged-in user's credentials.</param>
        public PairAthenaESTUnitsAuthenticatedRequest( string thingName, string otherThingName, UserAuthentication credentials ) : this( credentials ) {
            ThingNames = new List<string> { thingName, otherThingName };
        }

        /// <summary>
        /// Exactly two nonempty IoT thing names, one target and one monitor, in either order.
        /// </summary>
        public List<string> ThingNames { get; set; } = new List<string>();

        /// <inheritdoc />
        public override string RelativePath => "/target/pair";

        /// <inheritdoc />
        public override StringContent PostParameters {
            get {
                ValidateThingNames();
                var body = new Dictionary<string, List<string>> { { "thing-names", ThingNames } };
                var json = G_NS.JsonConvert.SerializeObject( body, SerializerOptions.NewtonsoftJsonSerializer );
                return new StringContent( json, Encoding.UTF8, "application/json" );
            }
        }

        /// <inheritdoc />
        public override Task PreRequestMethodAsync() {
            // Validate before the shared pipeline requests IAM credentials.
            ValidateThingNames();
            return Task.CompletedTask;
        }

        private void ValidateThingNames() {
            if (ThingNames == null || ThingNames.Count != 2 || ThingNames.Exists( string.IsNullOrEmpty ))
                throw new APIRequestParameterException( "ThingNames must contain exactly two nonempty thing names." );
        }
    }
}
