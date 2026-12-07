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
    /// Serialize Region enum values
    /// </summary>
    public class RegionConverter : JsonConverter<RegionCode[]>
    {
#if NET20 || NET35 || NET40 || NET452
        /// <inheritdoc />
        public override bool CanRead { get { return true; } }

        /// <inheritdoc />
        public override RegionCode[]? ReadJson(JsonReader reader, Type objectType, RegionCode[]? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // If we have a value already, don't overwrite it
            if (hasExistingValue)
                return existingValue ?? [];

            // Get the current depth for checking
            int currentDepth = reader.Depth;

            // Read the array while it exists
            List<RegionCode> regions = [];
            while (reader.Read() && reader.Depth > currentDepth)
            {
                if (reader.Value is not string value)
                    continue;

                RegionCode? region = value.ToRegionCode();
                if (region is not null)
                    regions.Add(region);
            }

            return [.. regions];
        }

        /// <inheritdoc />
        public override void WriteJson(JsonWriter writer, RegionCode[]? value, JsonSerializer serializer)
        {
            if (value is null)
                return;

            JArray array = [];
            foreach (var val in value)
            {
                JToken t = JToken.FromObject(val.Code ?? string.Empty);
                array.Add(t);
            }

            array.WriteTo(writer);
        }
#else
        /// <inheritdoc />
        public override RegionCode[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // If an array is provided
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                // Read the array while it exists
                List<RegionCode> regions = [];
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.GetString() is not string arrValue)
                        continue;

                    RegionCode? region = arrValue.ToRegionCode();
                    if (region is not null)
                        regions.Add(region);
                }

                return [.. regions];
            }

            // If a string is provided
            if (reader.GetString() is string value)
            {
                var regionCode = value.ToRegionCode();
                if (regionCode is not null)
                    return [regionCode];
            }

            return null;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, RegionCode[]? value, JsonSerializerOptions options)
        {
            if (value is null)
                return;

            writer.WriteStartArray();

            foreach (var val in value)
            {
                writer.WriteStringValue(val.Code ?? string.Empty);
            }

            writer.WriteEndArray();
        }
#endif
    }
}
