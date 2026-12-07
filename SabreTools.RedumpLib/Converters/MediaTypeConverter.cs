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
    /// Serialize MediaType enum values
    /// </summary>
    public class MediaTypeConverter : JsonConverter<MediaType?>
    {
#if NET20 || NET35 || NET40 || NET452
        /// <inheritdoc />
        public override bool CanRead { get { return true; } }

        /// <inheritdoc />
        public override MediaType? ReadJson(JsonReader reader, Type objectType, MediaType? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // If we have a value already, don't overwrite it
            if (hasExistingValue)
                return existingValue;

            // Read the value
            if (reader.Value is not string value)
                return null;

            // Try to parse the value
            return value.ToMediaType();
        }

        /// <inheritdoc />
        public override void WriteJson(JsonWriter writer, MediaType? value, JsonSerializer serializer)
        {
            JToken t = JToken.FromObject(value.ShortName() ?? value.LongName() ?? string.Empty);
            t.WriteTo(writer);
        }
#else
        /// <inheritdoc />
        public override MediaType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Read the value
            if (reader.GetString() is not string value)
                return null;

            // Try to parse the value
            return value.ToMediaType();
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, MediaType? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ShortName() ?? value.LongName() ?? string.Empty);
        }
#endif
    }
}
