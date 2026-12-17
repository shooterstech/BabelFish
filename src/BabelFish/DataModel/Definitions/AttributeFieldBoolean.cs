using System.Text.Json;

namespace Scopos.BabelFish.DataModel.Definitions {
    public class AttributeFieldBoolean : AttributeField<bool> {

        /// <summary>
        /// Public default constructor
        /// </summary>
        public AttributeFieldBoolean() {
            MultipleValues = false;
            ValueType = ValueType.BOOLEAN;
        }

        /// <summary>
        /// The default value for this field. It is the value assigned to the field if the user does not enter one.
        /// </summary>
        [G_NS.JsonProperty( Order = 12 )]
        public bool DefaultValue { get; set; } = false;

        /// <inheritdoc />
        internal override dynamic DeserializeFromJsonElement( JsonElement value ) {
            if (value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False) {
                return value.GetBoolean();
            } else {
                _logger.Error( $"Got passed an unexpected JsonElement of type {value.ValueKind}." );
                return DefaultValue;
            }
        }

        /*
         * Nothing to validate with ValueType Boolean. The value is always valid.
         */

        /// <inheritdoc />
        public override bool GetDefaultValue() {
            return DefaultValue;
        }

        public override bool ValidateFieldValue( bool value ) {
            return true;
        }

        /// <inheritdoc />
        [G_STJ_SER.JsonIgnore]
        [G_NS.JsonIgnore]
        public override string ValidationErrorMessage {
            get {
                return AttributeValidation<bool>.DEFAULT_ERROR_MESSAGE;
            }
        }
    }
}
