using System.Threading.Tasks;
using Scopos.BabelFish.Converters.Microsoft;
using Scopos.BabelFish.DataActors.Specification.Definitions;
using Scopos.BabelFish.DataModel.Definitions;
using Attribute = Scopos.BabelFish.DataModel.Definitions.Attribute;

namespace Scopos.BabelFish.Tests.DataModel.Definition {
    [TestClass]
    public class AttributeStoredValueTests {
        [TestMethod]
        [DataRow( false, false, false, false, true )]
        [DataRow( true, false, false, false, true )]
        [DataRow( false, true, false, false, true )]
        [DataRow( false, true, true, false, false )]
        [DataRow( true, true, false, false, false )]
        [DataRow( false, false, false, true, false )]
        public async Task ValidateStoredFields( bool multipleValues, bool storeName, bool storeId, bool storeAliases, bool expected ) {
            var attribute = new Attribute {
                MultipleValues = multipleValues,
                Fields = {
                    new AttributeFieldString { FieldName = "Name", StoredValue = storeName },
                    new AttributeFieldInteger { FieldName = "Id", StoredValue = storeId },
                    new AttributeFieldStringList { FieldName = "Aliases", StoredValue = storeAliases }
                }
            };

            var specification = new IsAttributeStoredValueValid();
            Assert.AreEqual( expected, await specification.IsSatisfiedByAsync( attribute ) );
            Assert.AreEqual( expected, specification.Messages.Count == 0 );
        }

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
