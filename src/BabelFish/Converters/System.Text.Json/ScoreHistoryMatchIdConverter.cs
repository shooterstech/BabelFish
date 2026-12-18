using System.Text.Json;
using Scopos.BabelFish.DataModel.OrionMatch;

namespace Scopos.BabelFish.Converters.Microsoft {

    /// <summary>Historical scores can have an unknown or incomplete match ID.</summary>
    public sealed class ScoreHistoryMatchIdConverter : MatchIdConverter {
        public override bool HandleNull => true;

        public override MatchID Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options ) {
            var id = reader.GetString();
            if (string.IsNullOrEmpty( id ) || id == ".1")
                return MatchID.DEFAULT;

            return base.Read( ref reader, typeToConvert, options );
        }

        public override void Write( Utf8JsonWriter writer, MatchID value, JsonSerializerOptions options ) {
            if (value == null)
                writer.WriteNullValue();
            else
                base.Write( writer, value, options );
        }
    }
}
