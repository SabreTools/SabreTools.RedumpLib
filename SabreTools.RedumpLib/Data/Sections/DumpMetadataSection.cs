using System;
using System.Collections.Generic;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Dump metadata edit form section
    /// </summary>
    public class DumpMetadataSection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "comments", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("comments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Comments { get; set; }

        /// <remarks>
        /// These should be formatted and included in <see cref="Comments"/>
        /// </remarks>
        [JsonIgnore]
        public Dictionary<SiteCode, string> CommentsSpecialFields { get; set; } = [];

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "contents", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("contents"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Contents { get; set; }

        /// <remarks>
        /// These should be formatted and included in <see cref="Contents"/>
        /// </remarks>
        [JsonIgnore]
        public Dictionary<SiteCode, string> ContentsSpecialFields { get; set; } = [];

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "protection", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("protection"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Protection { get; set; }

        /// <remarks>This is a non-standard field</remarks>
        [JsonIgnore]
        public Dictionary<string, List<string>?>? FullProtections { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "sector_ranges", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("sector_ranges"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? SectorRanges { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "sbi", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("sbi"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? SBI { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "pvd", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("pvd"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? PVD { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "header", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("header"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Header { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "bca", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("bca"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? BCA { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "pic", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("pic"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? PIC { get; set; }

        /// <remarks>This is a non-standard field</remarks>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "pic_identifier", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("pic_identifier"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? PICIdentifier { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dmi", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("dmi"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DMI { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "cuesheet", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("cuesheet"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Cuesheet { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dat", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("dat"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Dat { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "extras", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("extras"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ExtrasDat { get; set; }

        /// <inheritdoc/>
        public object Clone()
        {
            Dictionary<SiteCode, string> commentsSpecialFields = [];
            foreach (var kvp in this.CommentsSpecialFields)
            {
                commentsSpecialFields[kvp.Key] = kvp.Value;
            }

            Dictionary<SiteCode, string> contentsSpecialFields = [];
            foreach (var kvp in this.ContentsSpecialFields)
            {
                contentsSpecialFields[kvp.Key] = kvp.Value;
            }

            Dictionary<string, List<string>?>? fullProtections = null;
            if (this.FullProtections is not null)
            {
                fullProtections = [];
                foreach (var kvp in this.FullProtections)
                {
                    fullProtections[kvp.Key] = kvp.Value;
                }
            }

            return new DumpMetadataSection
            {
                Comments = this.Comments,
                CommentsSpecialFields = commentsSpecialFields,
                Contents = this.Contents,
                ContentsSpecialFields = contentsSpecialFields,
                Protection = this.Protection,
                FullProtections = fullProtections,
                SectorRanges = this.SectorRanges,
                SBI = this.SBI,
                PVD = this.PVD,
                Header = this.Header,
                BCA = this.BCA,
                PIC = this.PIC,
                PICIdentifier = this.PICIdentifier,
                DMI = this.DMI,
                Cuesheet = this.Cuesheet,
                Dat = this.Dat,
                ExtrasDat = this.ExtrasDat,
            };
        }
    }
}
