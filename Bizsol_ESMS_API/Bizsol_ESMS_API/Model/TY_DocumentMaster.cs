using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;



namespace Bizsol_ESMS_API.Model
{
    public class TY_DocumentMaster
    {
        [JsonConverter(typeof(FlexibleIntConverter))]
        public int Code { get; set; }

        public string? DocumentParticulars { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentRevision { get; set; }
        public string? DocumentID { get; set; }
        public string? Remarks { get; set; }

        public string? MasterTableName { get; set; }

        [JsonConverter(typeof(FlexibleIntConverter))]
        public int MasterTableCode { get; set; }

        public string? DetailTableName { get; set; }

        [JsonConverter(typeof(FlexibleIntConverter))]
        public int DetailTableCode { get; set; }

        public string? LinkedWith { get; set; }

        [JsonConverter(typeof(FlexibleByteArrayConverter))]
        public byte[]? DocumentContent { get; set; }

        [JsonConverter(typeof(FlexibleStringConverter))]
        public string? EntryNo { get; set; }

        public DateTime? EntryDate { get; set; }

        [JsonConverter(typeof(FlexibleIntConverter))]
        public int F_DefaultAttachmentOption_Code { get; set; }
    }

    /// <summary>Reads an int from a JSON number, a numeric string, an empty string or null (-> 0).</summary>
    public sealed class FlexibleIntConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int i)) return i;
                    return (int)reader.GetDouble();
                case JsonTokenType.String:
                    return int.TryParse(reader.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) ? s : 0;
                case JsonTokenType.Null:
                    return 0;
                default:
                    throw new JsonException("Expected a number.");
            }
        }

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
            => writer.WriteNumberValue(value);
    }

    /// <summary>Reads a string from a JSON string, number, boolean or null.</summary>
    public sealed class FlexibleStringConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();
                case JsonTokenType.Number:
                    return Encoding.UTF8.GetString(reader.HasValueSequence ? reader.ValueSequence.ToArray() : reader.ValueSpan.ToArray());
                case JsonTokenType.True:
                    return "true";
                case JsonTokenType.False:
                    return "false";
                case JsonTokenType.Null:
                    return null;
                default:
                    throw new JsonException("Expected a string.");
            }
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
            => writer.WriteStringValue(value);
    }

    /// <summary>
    /// Reads file bytes from either a JSON array of numbers (what FileReader/Uint8Array produces in the JS)
    /// or a base64 string.
    /// </summary>
    public sealed class FlexibleByteArrayConverter : JsonConverter<byte[]?>
    {
        public override byte[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.String:
                    return reader.GetBytesFromBase64();
                case JsonTokenType.StartArray:
                    using (var ms = new MemoryStream())
                    {
                        while (reader.Read())
                        {
                            if (reader.TokenType == JsonTokenType.EndArray) break;
                            if (reader.TokenType != JsonTokenType.Number)
                                throw new JsonException("Expected a byte value.");
                            ms.WriteByte((byte)reader.GetInt32());
                        }
                        return ms.ToArray();
                    }
                default:
                    throw new JsonException("Expected a byte array or base64 string.");
            }
        }

        public override void Write(Utf8JsonWriter writer, byte[]? value, JsonSerializerOptions options)
        {
            if (value == null) writer.WriteNullValue();
            else writer.WriteBase64StringValue(value);
        }
    }
}
