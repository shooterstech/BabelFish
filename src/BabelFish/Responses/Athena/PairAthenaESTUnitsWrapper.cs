using Scopos.BabelFish.DataModel.Common;

namespace Scopos.BabelFish.Responses.Athena {
    /// <summary>
    /// Top-level payload returned by PairAthenaESTUnits_v2.
    /// </summary>
    public class PairAthenaESTUnitsWrapper : BaseClass {
        /// <summary>
        /// The two thing names in the order submitted by the caller.
        /// </summary>
        public List<string> ThingNames { get; set; } = new List<string>();

        /// <summary>
        /// The owner's AWS region in which pairing was performed.
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// Whether the server completed its pairing operations. This does not confirm device receipt.
        /// </summary>
        public bool Success { get; set; }
    }
}
