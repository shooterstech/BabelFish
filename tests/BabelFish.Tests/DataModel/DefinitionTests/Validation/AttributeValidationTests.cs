using System.Threading.Tasks;
using Scopos.BabelFish.APIClients;
using Scopos.BabelFish.DataActors.Specification.Definitions;
using Scopos.BabelFish.DataModel.Common;
using Scopos.BabelFish.DataModel.Definitions;
using Attribute = Scopos.BabelFish.DataModel.Definitions.Attribute;

namespace Scopos.BabelFish.Tests.DataModel.Definition.Validation {
    [TestClass]
    public class AttributeApiValidationTests : BaseTestClass {

        [TestMethod]
        public async Task HappyPathAttributeValid() {

            var client = new DefinitionAPIClient();
            var setName = SetName.Parse( "v1.0:ntparc:Three-Position Air Rifle Type" );

            var candidate = (await client.GetAttributeDefinitionAsync( setName )).Value;

            var validation = new IsAttributeValid();

            var valid = await validation.IsSatisfiedByAsync( candidate );

            Assert.IsTrue( valid, string.Join( ", ", validation.Messages ) );
        }

    }

    [TestClass]
    public class AttributeValidationTests {
        [TestMethod]
        [DataRow( false, false, false, false, true, DisplayName = "No stored field" )]
        [DataRow( true, false, false, false, true, DisplayName = "Multi-valued attribute without a stored field" )]
        [DataRow( false, true, false, false, true, DisplayName = "One stored field alongside an unmarked list" )]
        [DataRow( false, true, true, false, false, DisplayName = "Two stored fields" )]
        [DataRow( true, true, false, false, false, DisplayName = "Stored field on a multi-valued attribute" )]
        [DataRow( false, false, false, true, false, DisplayName = "Stored list field" )]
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
        public async Task DefaultFieldValueTests() {
            var fieldTypeClosed = new AttributeFieldString() {
                FieldType = FieldType.CLOSED,
                DefaultValue = "AAAA"
            };

            var fieldTypeOpen = new AttributeFieldString() {
                FieldType = FieldType.OPEN,
                DefaultValue = "AAAA"
            };

            var fieldTypeSuggest = new AttributeFieldString() {
                FieldType = FieldType.SUGGEST,
                DefaultValue = "AAAA"
            };

            fieldTypeClosed.Values.Add( new AttributeValueOption<string>() { Name = "AAAA", Value = "AAAA" } );
            fieldTypeClosed.Values.Add( new AttributeValueOption<string>() { Name = "BBBB", Value = "BBBB" } );
            fieldTypeClosed.Values.Add( new AttributeValueOption<string>() { Name = "CCCC", Value = "CCCC" } );

            fieldTypeSuggest.Values.Add( new AttributeValueOption<string>() { Name = "AAAA", Value = "AAAA" } );
            fieldTypeSuggest.Values.Add( new AttributeValueOption<string>() { Name = "BBBB", Value = "BBBB" } );
            fieldTypeSuggest.Values.Add( new AttributeValueOption<string>() { Name = "CCCC", Value = "CCCC" } );

            var specification = new IsAttributeFieldDefaultValueValid();

            var attr1 = new Attribute();
            attr1.Fields.Add( fieldTypeClosed );
            fieldTypeClosed.DefaultValue = "AAAA";
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attr1 ), "Closed Field with a Default Value that's in the .Values list. Should pass." );

            fieldTypeClosed.DefaultValue = "DDDD";
            Assert.IsFalse( await specification.IsSatisfiedByAsync( attr1 ), "Closed Field with a Default Value that's not in the .Values list. Should fail." );

            var attr2 = new Attribute();
            attr2.Fields.Add( fieldTypeOpen );
            fieldTypeClosed.DefaultValue = "AAAA";
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attr2 ), "Open Field with a Default Value. Should always pass regardless of value." );

            fieldTypeClosed.DefaultValue = "DDDD";
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attr2 ), "Open Field with a Default Value. Should always pass regardless of value." );

            var attr3 = new Attribute();
            attr3.Fields.Add( fieldTypeOpen );
            fieldTypeClosed.DefaultValue = "AAAA";
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attr3 ), "Suggest Field with a Default Value in the list. Should always pass regardless of value." );

            fieldTypeClosed.DefaultValue = "DDDD";
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attr3 ), "Suggest Field with a Default Value not in the list. Should always pass regardless of value." );
        }

        [TestMethod]
        public async Task DefaultVisibilityTests() {
            var attribute = new Attribute();
            IsAttributeDefaultVisibilityValid specification = new IsAttributeDefaultVisibilityValid();

            attribute.DefaultVisibility = VisibilityOption.PUBLIC;
            attribute.MaxVisibility = VisibilityOption.PUBLIC;
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attribute ), "Default Visibility is the same as Max Visibility. Should pass." );

            attribute.DefaultVisibility = VisibilityOption.PUBLIC;
            attribute.MaxVisibility = VisibilityOption.PROTECTED;
            Assert.IsFalse( await specification.IsSatisfiedByAsync( attribute ), "Default Visibility is more restrictive than Max Visibility. Should fail." );

            attribute.DefaultVisibility = VisibilityOption.PROTECTED;
            attribute.MaxVisibility = VisibilityOption.PUBLIC;
            Assert.IsTrue( await specification.IsSatisfiedByAsync( attribute ), "Default Visibility is less restrictive than Max Visibility. Should pass." );
        }
    }
}
