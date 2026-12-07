using System;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#else
using System.Text.Json;
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Converters
{
    /// <summary>
    /// Serialize YesNo enum values
    /// </summary>
    public class YesNoConverter : JsonConverter<YesNo?>
    {
#if NET20 || NET35 || NET40 || NET452
        /// <inheritdoc />
        public override bool CanRead { get { return true; } }

        /// <inheritdoc />
        public override YesNo? ReadJson(JsonReader reader, Type objectType, YesNo? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // If we have a value already, don't overwrite it
            if (hasExistingValue)
                return existingValue;

            // Read the value
            if (reader.Value is bool bVal)
                return bVal.ToYesNo();
            else if (reader.Value is string sVal)
                return sVal.ToYesNo();

            return null;
        }

        /// <inheritdoc />
        public override void WriteJson(JsonWriter writer, YesNo? value, JsonSerializer serializer)
        {
            JToken t = JToken.FromObject(value.LongName() ?? string.Empty);
            t.WriteTo(writer);
        }
#else
        /// <inheritdoc />
        public override YesNo? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Read the value
            if (reader.TokenType == JsonTokenType.True)
                return YesNo.Yes;
            else if (reader.TokenType == JsonTokenType.False)
                return YesNo.No;
            else if (reader.GetString() is string sVal)
                return sVal.ToYesNo();

            return null;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, YesNo? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.LongName() ?? string.Empty);
        }
#endif
    }
}
