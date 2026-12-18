using System.Linq;
using Scopos.BabelFish.DataModel.Definitions;

namespace Scopos.BabelFish.Tests.DataModel.Definition {
    [TestClass]
    public class AttributeFieldSerializationTests {
        [TestMethod]
        public void ValidationErrorMessageIsExcludedFromJson() {
            var baseType = typeof( AttributeFieldBase );
            var fieldTypes = baseType.Assembly.GetTypes().Where( t => !t.IsAbstract && baseType.IsAssignableFrom( t ) );

            foreach ( var type in fieldTypes ) {
                var field = (AttributeFieldBase)Activator.CreateInstance( type );
                var property = nameof( AttributeFieldBase.ValidationErrorMessage );

                Assert.IsFalse( G_STJ.JsonSerializer.Serialize( field ).Contains( property ), type.Name );
                Assert.IsFalse( G_STJ.JsonSerializer.Serialize( field, type ).Contains( property ), type.Name );
                Assert.IsFalse( G_NS.JsonConvert.SerializeObject( field ).Contains( property ), type.Name );
            }
        }
    }
}
