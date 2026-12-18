namespace Scopos.BabelFish.DataModel.Definitions {
    public class AttributeFieldSetNameList : AttributeField<List<SetName>> {

        public AttributeFieldSetNameList() {
            MultipleValues = true;
            ValueType = ValueType.SETNAME;
        }

        /// <inheritdoc />
        [G_STJ_SER.JsonIgnore]
        [G_NS.JsonIgnore]
        public override string ValidationErrorMessage => "Enter a valid set name for each item.";

        public override List<SetName> GetDefaultValue() {
            return new List<SetName>();
        }

        public override bool ValidateFieldValue( List<SetName> value ) {
            return value is not null && value.All( AttributeFieldSetName.IsValidSetName );
        }

        internal override dynamic DeserializeFromJsonElement( G_STJ.JsonElement value ) {
            if (value.ValueKind != G_STJ.JsonValueKind.Array)
                throw new G_STJ.JsonException( "Expected an array of SetName strings." );

            var items = new List<SetName>();
            foreach (var item in value.EnumerateArray())
                items.Add( AttributeFieldSetName.ParseJsonSetName( item ) );

            return items;
        }
    }
}
