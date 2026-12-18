using System.ComponentModel;

namespace Scopos.BabelFish.DataModel.Definitions {

    /// <summary>
    /// AttributeValidation are rules that are applied to entered data in an ATTRIBUTE VALUE to determine if the value is acceptable.
    /// </summary>
    public abstract class AttributeValidation<T> : IReconfigurableRulebookObject {

        internal const string DEFAULT_ERROR_MESSAGE = "The value entered is not valid for this field.";

        internal static string GetErrorMessage( AttributeValidation<T>? validation ) {
            var message = validation?.ErrorMessage;
            return string.IsNullOrEmpty( message ) ? DEFAULT_ERROR_MESSAGE : message;
        }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AttributeValidation() {
        }

        /// <summary>
        /// Message to be displayed to user when validation fails.
        /// </summary>
        [G_NS.JsonProperty( Order = 10 )]
        public string ErrorMessage { get; set; } = string.Empty;


        /// <inheritdoc/>
        [G_NS.JsonProperty( Order = 100 )]
        [DefaultValue( "" )]
        public string Comment { get; set; } = string.Empty;

        /// <summary>
        /// Checks a single attribute field value against the configured validation rules.
        /// </summary>
        /// <param name="value">The field value or individual list item to check. Time spans are expressed in seconds.</param>
        /// <returns>
        /// <see langword="true"/> if <paramref name="value"/> satisfies the rules,
        /// or <see langword="false"/> if it fails a check.
        /// </returns>
        /// <remarks>
        /// <para>Integer, float, date, date/time, and time span validators reject values below
        /// <c>MinValue</c> or above <c>MaxValue</c>. Both bounds are inclusive and optional.
        /// A missing bound leaves that end of the range unrestricted.</para>
        /// <para>The string validator accepts a value if the configured regular expression
        /// matches anywhere in the string. The default empty pattern matches every non-null string.</para>
        /// </remarks>
        /// <exception cref="System.ArgumentNullException">
        /// The string validator received a null value or pattern.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// The string validator's pattern is not a valid regular expression.
        /// </exception>
        public abstract bool ValidateFieldValue( T value );

    }
}
