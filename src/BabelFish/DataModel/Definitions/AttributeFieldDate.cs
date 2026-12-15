
namespace Scopos.BabelFish.DataModel.Definitions {
    public class AttributeFieldDate : AttributeField<DateTime> {

        /// <summary>
        /// Public default constructor
        /// </summary>
        public AttributeFieldDate() {
            MultipleValues = false;
            ValueType = ValueType.DATE;
            Validation = new AttributeValidationDate();
        }

        /// <summary>
        /// The default value for this field. It is the value assigned to the field if the user does not enter one.
        /// </summary>
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateOnlyConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateConverter ) )]
        [G_NS.JsonProperty( Order = 11 )]
        public DateTime? DefaultValue { get; set; } = null;

        [G_NS.JsonProperty( Order = 12 )]
        public AttributeValidationDate Validation { get; set; } = null;

        internal override dynamic DeserializeFromJsonElement( G_STJ.JsonElement value ) {
            if (value.ValueKind == G_STJ.JsonValueKind.String) {
                //EKA NOTE Jan 2025: May need a JsonSerializerOptions specifying a custom DateTiem format
                return G_STJ.JsonSerializer.Deserialize<DateTime>( value );
            } else {
                _logger.Error( $"Got passed an unexpected JsonElement of type {value.ValueKind}." );
                return GetDefaultValue();
            }
        }

        /// <inheritdoc />
        public override DateTime GetDefaultValue() {
            if (DefaultValue == null)
                return DateTime.Today;

            return (DateTime)DefaultValue;
        }

        /// <inheritdoc />
        public override string ValidationErrorMessage {
            get {
                if (Validation == null)
                    return DEFAULT_ERROR_MESSAGE;
                return Validation.ErrorMessage;
            }
        }

        public override bool ValidateFieldValue( DateTime value ) {
            if (Validation == null)
                return true;

            return Validation.ValidateFieldValue( value );
        }

        /// <summary>
        /// When a DateTime value is being serialized to be sent to the API, we need to convert it into a string format that the API expects.
        /// This method handles that conversion, specifically to the "yyyy-MM-dd" format for dates.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override dynamic ValueForSerialization( dynamic value ) {
            // Convert the DateTime value into a string format that the API expects. Assuming the API expects dates in "yyyy-MM-dd" format, we can do the following:
            if (value is DateTime dateTimeValue) {
                return dateTimeValue.ToString( DateTimeFormats.DATE_FORMAT );
            }

            // We shouldn't ever get here, b/c the value should always be a DateTime instance. But if we do, we can log an error and return the value as-is.
            _logger.Warn( $"Value for serialization is not a DateTime instance. Value: {value}. Returning value as-is." );
            return value;
        }
    }

    public class AttributeValidationDate : AttributeValidation<DateTime> {

        public AttributeValidationDate() {
        }

        /// <summary>
        /// The minimum value
        /// </summary>
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateOnlyConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateConverter ) )]
        [G_NS.JsonProperty( Order = 3 )]
        public DateTime? MinValue { get; set; } = null;

        /// <summary>
        /// The maximum value
        /// </summary>
        [G_STJ_SER.JsonConverter( typeof( G_BF_STJ_CONV.ScoposDateOnlyConverter ) )]
        [G_NS.JsonConverter( typeof( G_BF_NS_CONV.DateConverter ) )]
        [G_NS.JsonProperty( Order = 4 )]
        public DateTime? MaxValue { get; set; } = null;

        /// <inheritdoc />
        public override bool ValidateFieldValue( DateTime value ) {
            if (MinValue != null && value < MinValue)
                return false;

            if (MaxValue != null && value > MaxValue)
                return false;

            return true;
        }
    }
}
