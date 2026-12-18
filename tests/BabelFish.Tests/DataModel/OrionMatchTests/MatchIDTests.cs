using Scopos.BabelFish.DataModel.OrionMatch;
using Scopos.BabelFish.DataModel.ScoreHistory;

namespace Scopos.BabelFish.Tests.DataModel.OrionMatchTests {
    [TestClass]
    public class MatchIDTests {

        [TestMethod]
        [DataRow( "\".1\"" )]
        [DataRow( "\"\"" )]
        [DataRow( "null" )]
        public void UnknownHistoryMatchKeepsTheResultAndScore( string matchIdJson ) {
            SerializerOptions.InitSerializers();
            Assert.IsFalse( MatchID.TryParse( ".1", out _ ) );
            var json = "{\"ConcreteClassId\":2,\"ResultCOFID\":\"result-1\",\"Score\":{\"I\":95},\"MatchID\":" + matchIdJson + "}";
            var stage = (ScoreHistoryStageStyleEntry)G_STJ.JsonSerializer.Deserialize<ScoreHistoryBase>(
                json, SerializerOptions.SystemTextJsonDeserializer );
            Assert.IsTrue( stage.MatchID.IsDefault );
            Assert.AreEqual( "result-1", stage.ResultCOFID );
            Assert.AreEqual( 95, stage.Score.I );
            var record = G_STJ.JsonSerializer.Deserialize<ScoreRecordEntry>( json, SerializerOptions.SystemTextJsonDeserializer );
            Assert.IsTrue( record.MatchID.IsDefault );
        }

        [TestMethod]
        [DataRow( "2.e637630e.2025061116040122.9" )]
        [DataRow( "2.00aBC123.2025061116040122.9" )]
        [DataRow( "2.00001234.2025061116040122.9" )]
        public void ManualScoreHistoryIdsRoundTripThroughBothConverters( string id ) {
            Assert.IsTrue( MatchID.TryParse( id, out var parsed ) );
            Assert.IsTrue( parsed.ManuallyEntered );
            Assert.AreEqual( id, parsed.ToString() );

            SerializerOptions.InitSerializers();
            string json = G_STJ.JsonSerializer.Serialize( parsed );
            Assert.AreEqual( $"\"{id}\"", json );
            var legacy = G_NS.JsonConvert.DeserializeObject<MatchID>( json );
            Assert.AreEqual( json, G_NS.JsonConvert.SerializeObject( legacy ) );

            // Follow the polymorphic ScoreHistoryBase path from the Score History page.
            var entry = G_STJ.JsonSerializer.Deserialize<Scopos.BabelFish.DataModel.ScoreHistory.ScoreHistoryBase>(
                "{\"ConcreteClassId\":1,\"MatchID\":" + json + "}", SerializerOptions.SystemTextJsonDeserializer );
            var history = (Scopos.BabelFish.DataModel.ScoreHistory.ScoreHistoryEventStyleEntry)entry;
            Assert.AreEqual( id, history.MatchID.ToString() );
            Assert.IsTrue( parsed.Equals( history.MatchID ) );
            Assert.AreEqual( parsed.GetHashCode(), history.MatchID.GetHashCode() );
        }

        [TestMethod]
        public void HexadecimalComponentIsSpecificToManualUserMatches() {
            Assert.IsFalse( MatchID.TryParse( "1.e637630e.123.9", out _ ) );
            Assert.IsFalse( MatchID.TryParse( "2.e637630e.123.1", out _ ) );
            Assert.IsFalse( MatchID.TryParse( "2.e637630g.123.9", out _ ) );
            Assert.IsFalse( MatchID.TryParse( "2.abc.123.9", out _ ) );
            Assert.AreEqual( 12345678L, new MatchID( "2.12345678.123.9" ).ComponentID );
            Assert.IsFalse( new MatchID( "2.00001234.123.9" ).Equals( new MatchID( "2.1234.123.9" ) ) );
        }

        [TestMethod]
        /// <summary>
        /// Tests that we can cast MatchID objects to strings and that the resulting string is in the correct format.
        /// </summary>
        public void SetNameCastingTests() {
            MatchID matchId = MatchID.Parse( "1.2000.12345678.1" );

            // Implicit cast
            string mIdAsString = matchId;

            // Explicit cast
            string mIdAsString2 = (string)matchId;

            Assert.AreEqual( "1.2000.12345678.1", mIdAsString );
            Assert.AreEqual( "1.2000.12345678.1", mIdAsString2 );
        }
    }
}
