using Scopos.BabelFish.DataModel.Definitions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Scopos.BabelFish.Converters.Microsoft {
    public class AttributeFieldConverter : JsonConverter<AttributeFieldBase> {
        public override AttributeFieldBase? Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options ) {

            using (JsonDocument doc = JsonDocument.ParseValue( ref reader )) {
                JsonElement root = doc.RootElement;
                bool multipleValues;
                string valueType;

                if (root.TryGetProperty( "MultipleValues", out JsonElement mv ) 
                    && (mv.ValueKind == JsonValueKind.True || mv.ValueKind == JsonValueKind.False) )
                    multipleValues = mv.GetBoolean();
                else
                    multipleValues = false;

                if (root.TryGetProperty( "ValueType", out JsonElement vt )
                    && vt.ValueKind == JsonValueKind.String )
                    valueType = vt.GetString();
                else
                    valueType = "STIRNG";

                switch (valueType) {
                    case "DATE":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldDateList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldDate>( root.GetRawText(), options );

                    case "DATE TIME":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldDateTimeList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldDateTime>( root.GetRawText(), options );

                    case "TIME SPAN":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldTimeSpanList>( root.GetRawText(), options );
                        else 
                            return JsonSerializer.Deserialize<AttributeFieldTimeSpan>( root.GetRawText(), options );

                    case "SET NAME":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldSetNameList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldSetName>( root.GetRawText(), options );

                    case "STRING":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldStringList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldString>( root.GetRawText(), options );

                    case "BOOLEAN":
                        //NOTE: We do not allow lists of booleans
                        return JsonSerializer.Deserialize<AttributeFieldBoolean>( root.GetRawText(), options );

                    case "INTEGER":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldIntegerList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldInteger>( root.GetRawText(), options );

                    case "FLOAT":
                        if (multipleValues)
                            return JsonSerializer.Deserialize<AttributeFieldFloatList>( root.GetRawText(), options );
                        else
                            return JsonSerializer.Deserialize<AttributeFieldFloat>( root.GetRawText(), options );

                    default:

                        //If we get here, give up. 
                        throw new NotImplementedException( $"Unable to convert type '{valueType}' to an Abstract class AttributeField." );
                }
            }
        }

        public override void Write( Utf8JsonWriter writer, AttributeFieldBase value, JsonSerializerOptions options ) {
            JsonSerializer.Serialize( writer, value, value.GetType(), options );
        }
    }
}
