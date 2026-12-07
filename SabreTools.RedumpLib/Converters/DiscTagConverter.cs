using System;
using System.Collections.Generic;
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
    /// Serialize DiscTag enum values
    /// </summary>
    public class DiscTagConverter : JsonConverter<DiscTag[]>
    {
#if NET20 || NET35 || NET40 || NET452
        /// <inheritdoc />
        public override bool CanRead { get { return true; } }

        /// <inheritdoc />
        public override DiscTag[]? ReadJson(JsonReader reader, Type objectType, DiscTag[]? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // If we have a value already, don't overwrite it
            if (hasExistingValue)
                return existingValue ?? [];

            // Get the current depth for checking
            int currentDepth = reader.Depth;

            // Read the array while it exists
            List<DiscTag> discTags = [];
            while (reader.Read() && reader.Depth > currentDepth)
            {
                if (reader.Value is not string value)
                    continue;

                DiscTag? discTag = value.ToDiscTag();
                if (discTag is not null)
                    discTags.Add(discTag.Value);
            }

            return [.. discTags];
        }

        /// <inheritdoc />
        public override void WriteJson(JsonWriter writer, DiscTag[]? value, JsonSerializer serializer)
        {
            if (value is null)
                return;

            JArray array = [];
            foreach (var val in value)
            {
                JToken t = JToken.FromObject(val.LongName() ?? string.Empty);
                array.Add(t);
            }

            array.WriteTo(writer);
        }
#else
        /// <inheritdoc />
        public override DiscTag[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // If an array is provided
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                // Read the array while it exists
                List<DiscTag> discTags = [];
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.GetString() is not string arrValue)
                        continue;

                    DiscTag? discTag = arrValue.ToDiscTag();
                    if (discTag is not null)
                        discTags.Add(discTag.Value);
                }

                return [.. discTags];
            }

            // If a string is provided
            if (reader.GetString() is string value)
            {
                var discTag = value.ToDiscTag();
                if (discTag is not null)
                    return [discTag.Value];
            }

            return null;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, DiscTag[]? value, JsonSerializerOptions options)
        {
            if (value is null)
                return;

            writer.WriteStartArray();

            foreach (var val in value)
            {
                writer.WriteStringValue(val.LongName() ?? string.Empty);
            }

            writer.WriteEndArray();
        }
#endif
    }
}
