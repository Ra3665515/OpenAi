namespace WebApplication1.Helper.Converters
{
    using System;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class SafeIntConverter : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            try
            {
                // لو رقم عادي
                if (reader.TokenType == JsonTokenType.Number)
                    return reader.GetInt32();

                // لو string
                if (reader.TokenType == JsonTokenType.String)
                {
                    var str = reader.GetString();

                    if (string.IsNullOrWhiteSpace(str))
                        return null;

                    var digits = new string(str.Where(char.IsDigit).ToArray());

                    if (int.TryParse(digits, out int value))
                        return value;
                }
            }
            catch
            {
                
            }

            return null;
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value ?? 0);
        }
    }
}
