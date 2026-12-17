using System;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Converters;

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Disc identity edit form section
    /// </summary>
    public class DiscIdentitySection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "system_code", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("system_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(PhysicalSystemConverter))]
        public PhysicalSystem? System { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "media_type", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("media_type"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(MediaTypeConverter))]
        public MediaType? Media { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "category", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("category"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(DiscCategoryConverter))]
        public DiscCategory? Category { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "tags", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("tags"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(DiscTagConverter))]
        public DiscTag[]? Tags { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "title", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("title"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Title { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "title_foreign", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("title_foreign"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ForeignTitle { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "title_alternative", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("title_alternative"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? AlternativeTitle { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_number", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_number"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DiscNumber { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_title", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_title"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DiscTitle { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_title_foreign", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_title_foreign"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ForeignDiscTitle { get; set; }

        /// <remarks>May be removed in the future</remarks>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "filename_suffix", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("filename_suffix"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? FilenameSuffix { get; set; }

        /// <inheritdoc/>
        public object Clone()
        {
            return new DiscIdentitySection
            {
                System = this.System,
                Media = this.Media,
                Category = this.Category,
                Tags = this.Tags?.Clone() as DiscTag[],
                Title = this.Title,
                ForeignTitle = this.ForeignTitle,
                AlternativeTitle = this.AlternativeTitle,
                DiscNumber = this.DiscNumber,
                DiscTitle = this.DiscTitle,
                ForeignDiscTitle = this.ForeignDiscTitle,
                FilenameSuffix = this.FilenameSuffix,
            };
        }
    }
}
