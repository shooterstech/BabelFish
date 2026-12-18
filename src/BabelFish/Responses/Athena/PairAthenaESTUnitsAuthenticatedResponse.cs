using Scopos.BabelFish.Requests.Athena;

namespace Scopos.BabelFish.Responses.Athena {
    /// <summary>
    /// Response to an authenticated Athena target/monitor pairing request.
    /// </summary>
    public class PairAthenaESTUnitsAuthenticatedResponse : Response<PairAthenaESTUnitsWrapper> {
        /// <summary>
        /// Constructs a response for the originating pairing request.
        /// </summary>
        /// <param name="request">The originating request.</param>
        public PairAthenaESTUnitsAuthenticatedResponse( PairAthenaESTUnitsAuthenticatedRequest request ) : base() {
            Request = request;
        }

        /// <summary>
        /// The paired thing names in request order, or an empty list when no payload is available.
        /// </summary>
        public List<string> ThingNames => Value?.ThingNames ?? new List<string>();

        /// <summary>
        /// The AWS region used for pairing, when returned by the server.
        /// </summary>
        public string? Region => Value?.Region;

        /// <summary>
        /// Whether the server reported completed pairing operations.
        /// </summary>
        public bool Success => Value?.Success ?? false;
    }
}
