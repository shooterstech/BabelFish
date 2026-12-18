namespace Scopos.BabelFish.DataModel.Definitions {
    public class AttributeFieldSetName : AttributeField<SetName> {

        public AttributeFieldSetName() {
            MultipleValues = false;
            ValueType = ValueType.SETNAME;
        }

        /// <inheritdoc />
        [G_STJ_SER.JsonIgnore]
        [G_NS.JsonIgnore]
        public override string ValidationErrorMessage => "Enter a valid set name.";

        [G_NS.JsonProperty( Order = 12 )]
        public SetName? DefaultValue { get; set; }

        public override SetName GetDefaultValue() {
            return DefaultValue ?? new SetName();
        }

        public override bool ValidateFieldValue( SetName value ) {
            return IsValidSetName( value );
        }

        internal static bool IsValidSetName( SetName? value ) {
            return ParseSetName( value?.ToString() ) is not null;
        }

        /// <inheritdoc />
        public override dynamic ValueForSerialization( dynamic value ) {
            return ( (SetName)value ).ToString();
        }

        internal override dynamic DeserializeFromJsonElement( G_STJ.JsonElement value ) {
            return ParseJsonSetName( value );
        }

        internal static SetName ParseJsonSetName( G_STJ.JsonElement value ) {
            if (value.ValueKind != G_STJ.JsonValueKind.String)
                throw new G_STJ.JsonException( "Expected a SetName string." );

            return ParseSetName( value.GetString() )
                ?? throw new G_STJ.JsonException( "The value could not be parsed as a SetName." );
        }

        private static SetName? ParseSetName( string? value ) {
            if (value is null)
                return null;

            try {
                return SetName.Parse( value, throwExceptionOnError: true );
            } catch (ArgumentException) {
                return null;
            }
        }
    }
}
