using Scopos.BabelFish.DataModel.Common;
using Attribute = Scopos.BabelFish.DataModel.Definitions.Attribute;

namespace Scopos.BabelFish.Tests.DataModel.Definition {
    [TestClass]
    public class AttributeVisibilityTests {
        [TestMethod]
        [DataRow( VisibilityOption.PUBLIC, new[] { VisibilityOption.PUBLIC, VisibilityOption.PROTECTED, VisibilityOption.PRIVATE } )]
        [DataRow( VisibilityOption.INTERNAL, new[] { VisibilityOption.PROTECTED, VisibilityOption.PRIVATE } )]
        [DataRow( VisibilityOption.PROTECTED, new[] { VisibilityOption.PROTECTED, VisibilityOption.PRIVATE } )]
        [DataRow( VisibilityOption.PRIVATE, new[] { VisibilityOption.PRIVATE } )]
        public void GetVisibilityOptionsExcludesInternalAndRespectsMaximum( VisibilityOption maximum, VisibilityOption[] expected ) {
            var attribute = new Attribute { MaxVisibility = maximum, DefaultVisibility = VisibilityOption.PRIVATE };

            CollectionAssert.AreEqual( expected, attribute.GetVisibilityOptions() );
        }
    }
}
