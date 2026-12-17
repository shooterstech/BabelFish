using System.ComponentModel;

namespace Scopos.BabelFish.DataModel.Definitions {

    /// <summary>
    /// Each ATTRIBUTE defines a set of fields (formally called an AttributeField). A field can be defined to be one of
    /// many times, for example <see cref="AttributeFieldString">strings</see>, <see cref="AttributeFieldInteger">integers</see>, or
    /// <see cref="AttributeFieldDateTime">dates</see>. It may also be defined to be (for example) a
    /// <see cref="AttributeFieldStringList">list of strings</see>, a <see cref="AttributeFieldIntegerList">list of
    /// integers</see>, or a <see cref="AttributeFieldDateTimeList">list of dates</see>.
    /// <para>Each field must have a unique <see cref="AttributeFieldBase.FieldName"/> within this ATTRIBUTE. Usually, but not always
    /// the FieldName is the same as the <see cref="AttributeFieldBase.DisplayName"/>.</para>
    /// <para>Fields may be defined with a default value, may have validation logic, and may be constrained to a set of values.
    /// For example, you  could define a field to describe the type of rifle a marksment competes with, and specify the only two
    /// values may be Sporter or Precision.</para>
    /// <para>A <see cref="SimpleAttribute">"Simple Attribute"</see> is a special tyep of ATTRIBUTE 
    /// This is when <see cref="MultipleValues" /> is False, has only one <see cref="Fields">field defined</see>,
    /// and that field also has its <see cref="AttributeFieldBase.MultipleValues"/> set to False.</para>
    /// </summary>
    [Serializable]
    public abstract class AttributeField<T> : AttributeFieldBase {

        /// <summary>
        /// Public constructor.
        /// </summary>
        public AttributeField() : base() {

        }

        /// <summary>
        /// Returns a boolean indicating if the passed in value passes all validation tests for thei field.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public abstract bool ValidateFieldValue( T value );

        /// <summary>
        /// This is a helper function to return the value of .DefaultValue as a dynamic.
        /// </summary>
        /// <returns></returns>
        public abstract T GetDefaultValue();

        //internal abstract dynamic DeserializeFromJsonElement( G_STJ.JsonElement value );

        public override dynamic BaseGetDefaultValue() {
            return this.GetDefaultValue();
        }

        public override bool BaseValidateFieldValue( dynamic value ) {
            if (value is not T)
                return false;

            return this.ValidateFieldValue( (T)value );
        }

    }

    /// <summary>
    /// Common abstract class for all AttributeField generic classes. Primarly only exists to allow for Deserialization
    /// </summary>
    public abstract class AttributeFieldBase : IReconfigurableRulebookObject {

        protected Logger _logger = LogManager.GetCurrentClassLogger();

        public AttributeFieldBase() {
            Required = false;
            Key = false;
        }

        /// <summary>
        /// Name given to this field. It is unique within the parent ATTRIBUTE.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 1 )]
        [G_NS.JsonProperty( Order = 1 )]
        public string FieldName { get; set; } = string.Empty;

        private string _displayName = string.Empty;

        /// <summary>
        /// Human readable name for the field. This is the value that is displayed to users in a form 
        /// entering ATTRIBUTE VALUES. In a Simple Attribute, it is customarily the same value as 
        /// the parent's (ATTRIBUTE's) DisplayName.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 2 )]
        [G_NS.JsonProperty( Order = 2 )]
        public string DisplayName {
            get {
                if (string.IsNullOrEmpty( _displayName )) {
                    return this.FieldName;
                } else {
                    return _displayName;
                }
            }

            set {
                _displayName = value;
            }
        }

        /// <summary>
        /// The type of data that this field will hold.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 3 )]
        [G_NS.JsonProperty( Order = 3, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        public ValueType ValueType { get; protected set; } = ValueType.STRING;

        /// <summary>
        /// Human readable description of what this feild represents. 
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 4 )]
        [G_NS.JsonProperty( Order = 4 )]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// True if the user may enter multiple values in this field (in other words, its a list). 
        /// False if the user may only enter one value.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 5 )]
        [G_NS.JsonProperty( Order = 5, DefaultValueHandling = G_NS.DefaultValueHandling.Include )]
        [DefaultValue( false )]
        public bool MultipleValues { get; protected set; } = false;

        /* Json Ordering values 6 through 20 are reserved for the concrete classes to use for their own properties. */

        /// <summary>
        /// In an ATTRIBUTE that has MultipleValues set to true, Key determines the unique identifier in the list. 
        /// Exactly one AttributeField within an ATTRIBUTE must have Key set to true.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 21 )]
        [G_NS.JsonProperty( Order = 21 )]
        public bool Key { get; set; } = false;

        /// <summary>
        /// True if the user is required to enter a value. False if the user desn't have to. If the user doesn't have to, then the DefaultValue is applied.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 22 )]
        [G_NS.JsonProperty( Order = 22 )]
        public bool Required { get; set; } = false;

        /// <summary>
        /// Marks the field whose value is stored for user searches. At most one field may be
        /// marked, and both the attribute and the marked field must be single-valued.
        /// </summary>
        [G_STJ_SER.JsonPropertyOrder( 23 )]
        [G_STJ_SER.JsonIgnore( Condition = G_STJ_SER.JsonIgnoreCondition.WhenWritingDefault )]
        [G_NS.JsonProperty( Order = 23, DefaultValueHandling = G_NS.DefaultValueHandling.Ignore )]
        public bool StoredValue { get; set; } = false;

        /// <inheritdoc/>
        [G_NS.JsonProperty( Order = 99, DefaultValueHandling = G_NS.DefaultValueHandling.Ignore )]
        [DefaultValue( "" )]
        public string Comment { get; set; } = string.Empty;

        /// <inheritdoc/>
        public override string ToString() {
            if (MultipleValues)
                return $"'{FieldName}' of list of type {ValueType}";
            else if (Key)
                return $"'{FieldName}' of type {ValueType} KEY VALUE";
            else
                return $"'{FieldName}' of type {ValueType}";
        }

        /// <summary>
        /// When a AttributeValue is being serialized to be sent to the API, this function is called on each field value to allow for any necessary transformations before serialization.
        /// For example, if the field is a date, this function could be used to convert the date into a string format that the API expects.
        /// </summary>
        /// <param name="value">Field value to serialize.</param>
        /// <returns>Serialized field value.</returns>
        public virtual dynamic ValueForSerialization( dynamic value ) {
            return value;
        }

        internal abstract dynamic DeserializeFromJsonElement( G_STJ.JsonElement value );

        public abstract dynamic BaseGetDefaultValue();

        /// <summary>
        /// Validates whether a field value satisfies the base validation rules. Primarily, this checks if the value is of the correct type. If it is not, false is returned.
        /// If it is, then the ValidateFieldValue method is called to perform any additional validation.
        /// </summary>
        /// <param name="value">Field value to validate.</param>
        /// <returns>true if the value is valid according to the base rules; otherwise, false.</returns>
        public abstract bool BaseValidateFieldValue( dynamic value );

        /// <summary>
        /// If BaseValidateFieldValue() returns false this is the error message that should be displayed to the user.
        /// </summary>
        [G_STJ_SER.JsonIgnore]
        [G_NS.JsonIgnore]
        public abstract string ValidationErrorMessage { get; }
    }
}
