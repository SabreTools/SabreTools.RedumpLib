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
    /// Regions and languages edit form section
    /// </summary>
    public class RegionsAndLanguagesSection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "regions", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("regions"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(RegionConverter))]
        public RegionCode[]? Regions { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "languages", DefaultValueHandling = DefaultValueHandling.Include)]
#else
        [JsonPropertyName("languages"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        [JsonConverter(typeof(LanguageConverter))]
        public LanguageCode[]? Languages { get; set; }

        /// <inheritdoc/>
        public object Clone()
        {
            return new RegionsAndLanguagesSection
            {
                Regions = this.Regions?.Clone() as RegionCode[],
                Languages = this.Languages?.Clone() as LanguageCode[],
            };
        }
    }
}
