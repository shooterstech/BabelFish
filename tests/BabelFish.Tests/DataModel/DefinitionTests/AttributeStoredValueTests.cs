using Scopos.BabelFish.Converters.Microsoft;
using Scopos.BabelFish.DataModel.Definitions;

namespace Scopos.BabelFish.Tests.DataModel.Definition {
    [TestClass]
    public class AttributeStoredValueTests {
        [TestMethod]
        [DataRow( false )]
        [DataRow( true )]
        public void StoredValueRoundTripsThroughFieldConverter( bool storedValue ) {
            var options = new G_STJ.JsonSerializerOptions {
                Converters = { new AttributeFieldConverter(), new G_STJ_SER.JsonStringEnumConverter() }
            };
            AttributeFieldBase field = new AttributeFieldString();
            Assert.IsFalse( field.StoredValue );
            field.StoredValue = storedValue;

            foreach (var json in new[] { G_NS.JsonConvert.SerializeObject( field, new G_NS_CONV.StringEnumConverter() ), G_STJ.JsonSerializer.Serialize( field, options ) }) {
                Assert.AreEqual( storedValue, json.Contains( nameof( field.StoredValue ) ) );
                Assert.AreEqual( storedValue, G_STJ.JsonSerializer.Deserialize<AttributeFieldBase>( json, options ).StoredValue );
            }
        }
    }
}
