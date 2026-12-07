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
    /// Serialize Language enum values
    /// </summary>
    public class LanguageConverter : JsonConverter<LanguageCode[]>
    {
#if NET20 || NET35 || NET40 || NET452
        /// <inheritdoc />
        public override bool CanRead { get { return true; } }

        /// <inheritdoc />
        public override LanguageCode[]? ReadJson(JsonReader reader, Type objectType, LanguageCode[]? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            // If we have a value already, don't overwrite it
            if (hasExistingValue)
                return existingValue ?? [];

            // Get the current depth for checking
            int currentDepth = reader.Depth;

            // Read the array while it exists
            List<LanguageCode> languages = [];
            while (reader.Read() && reader.Depth > currentDepth)
            {
                if (reader.Value is not string value)
                    continue;

                LanguageCode? lang = value.ToLanguageCode();
                if (lang is not null)
                    languages.Add(lang);
            }

            return [.. languages];
        }

        /// <inheritdoc />
        public override void WriteJson(JsonWriter writer, LanguageCode[]? value, JsonSerializer serializer)
        {
            if (value is null)
                return;

            JArray array = [];
            foreach (var val in value)
            {
                JToken t = JToken.FromObject(val.TwoLetterCode ?? string.Empty);
                array.Add(t);
            }

            array.WriteTo(writer);
        }
#else
        /// <inheritdoc />
        public override LanguageCode[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // If an array is provided
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                // Read the array while it exists
                List<LanguageCode> languages = [];
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.GetString() is not string arrValue)
                        continue;

                    LanguageCode? lang = arrValue.ToLanguageCode();
                    if (lang is not null)
                        languages.Add(lang);
                }

                return [.. languages];
            }

            // If a string is provided
            if (reader.GetString() is string value)
            {
                var lang = value.ToLanguageCode();
                if (lang is not null)
                    return [lang];
            }

            return null;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, LanguageCode[]? value, JsonSerializerOptions options)
        {
            if (value is null)
                return;

            writer.WriteStartArray();

            foreach (var val in value)
            {
                writer.WriteStringValue(val.TwoLetterCode ?? string.Empty);
            }

            writer.WriteEndArray();
        }
#endif
    }
}
