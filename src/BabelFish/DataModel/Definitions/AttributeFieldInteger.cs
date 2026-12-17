using System.ComponentModel;
using System.Text.Json;

namespace Scopos.BabelFish.DataModel.Definitions {
    public class AttributeFieldInteger : AttributeField<int> {

        /// <summary>
        /// Public default constructor
        /// </summary>
        public AttributeFieldInteger() {
            MultipleValues = false;
            ValueType = ValueType.INTEGER;
        }

        /// <summary>
        /// The default value for this field. It is the value assigned to the field if the user does not enter one.
        /// </summary>
        [G_NS.JsonProperty( Order = 11 )]
        public int DefaultValue { get; set; } = 0;


        [G_NS.JsonProperty( Order = 12 )]
        public AttributeValidationInteger Validation { get; set; } = new AttributeValidationInteger();

        /// <summary>
        /// NewtonSoft helper method, indicates whether validation settings contain serializable range constraints.
        /// </summary>
        /// <remarks>Used by serializers that follow the <c>ShouldSerialize*</c> pattern to determine
        /// whether to include validation data.</remarks>
        /// <returns><c>true</c> when <c>Validation</c> is not <c>null</c> and either <c>MinValue</c> or <c>MaxValue</c> is set;
        /// otherwise, <c>false</c>.</returns>
        public bool ShouldSerializeValidation() {
            return Validation != null && (Validation.MinValue != null || Validation.MaxValue != null);
        }

        internal override dynamic DeserializeFromJsonElement( JsonElement value ) {
            if (value.ValueKind == JsonValueKind.Number) {
                return value.GetInt32();
            } else {
                _logger.Error( $"Got passed an unexpected JsonElement of type {value.ValueKind}." );
                return DefaultValue;
            }
        }

        /// <inheritdoc />
        public override int GetDefaultValue() {
            return DefaultValue;
        }

        /// <inheritdoc />
        public override bool ValidateFieldValue( int value ) {
            if (Validation == null)
                return true;

            return Validation.ValidateFieldValue( value );
        }

        /// <inheritdoc />
        [G_STJ_SER.JsonIgnore]
        [G_NS.JsonIgnore]
        public override string ValidationErrorMessage => AttributeValidationInteger.GetErrorMessage( Validation );
    }

    public class AttributeValidationInteger : AttributeValidation<int> {

        public AttributeValidationInteger() {
        }

        /// <summary>
        /// The minimum value
        /// </summary>
        [G_NS.JsonProperty( Order = 3 )]
        [DefaultValue( null )]
        public int? MinValue { get; set; } = null;

        /// <summary>
        /// The maximum value
        /// </summary>
        [G_NS.JsonProperty( Order = 4 )]
        [DefaultValue( null )]
        public int? MaxValue { get; set; } = null;

        public override bool ValidateFieldValue( int value ) {
            if (MinValue != null && value < MinValue)
                return false;

            if (MaxValue != null && value > MaxValue)
                return false;

            return true;
        }
    }
}
