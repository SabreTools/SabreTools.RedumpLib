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
    /// Disc identifiers edit form section
    /// </summary>
    public class DiscIdentifiersSection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "serial", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("serial"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DiscSerials { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "edition", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("edition"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Editions { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "edition_foreign", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("edition_foreign"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ForeignEditions { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "barcode", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("barcode"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Barcodes { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "version", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("version"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Version { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "error_count", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("error_count"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ErrorCount { get; set; }

        /// <remarks>Should be in YYYY-MM-DD or YYYY-MM format</remarks>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "exe_date", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("exe_date"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? EXEDate { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "internal_serial", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("internal_serial"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? InternalSerial { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "volume_label", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("volume_label"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? VolumeLabel { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "edc", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("edc"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        [JsonConverter(typeof(YesNoConverter))]
        public YesNo? EDC { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layerbreak", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layerbreak"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public long[]? Layerbreaks { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_id", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DiscID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_key", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_key"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? DiscKey { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "universal_hash", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("universal_hash"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? UniversalHash { get; set; }

        #region Layerbreak Auto-Properties

        /// <summary>
        /// Index into <see cref="Layerbreaks"/> to access the first layerbreak
        /// </summary>
        [JsonIgnore]
        public long Layerbreak1
        {
            get
            {
                return Layerbreaks is not null && Layerbreaks.Length > 0 ? Layerbreaks[0] : default;
            }
            set
            {
                Layerbreaks ??= new long[3];
                Layerbreaks[0] = value;
            }
        }

        /// <summary>
        /// Index into <see cref="Layerbreaks"/> to access the second layerbreak
        /// </summary>
        [JsonIgnore]
        public long Layerbreak2
        {
            get
            {
                return Layerbreaks is not null && Layerbreaks.Length > 1 ? Layerbreaks[1] : default;
            }
            set
            {
                Layerbreaks ??= new long[3];
                Layerbreaks[1] = value;
            }
        }

        /// <summary>
        /// Index into <see cref="Layerbreaks"/> to access the third layerbreak
        /// </summary>
        [JsonIgnore]
        public long Layerbreak3
        {
            get
            {
                return Layerbreaks is not null && Layerbreaks.Length > 2 ? Layerbreaks[2] : default;
            }
            set
            {
                Layerbreaks ??= new long[3];
                Layerbreaks[2] = value;
            }
        }

        #endregion

        public object Clone()
        {
            return new DiscIdentifiersSection
            {
                DiscSerials = this.DiscSerials,
                Editions = this.Editions,
                ForeignEditions = this.ForeignEditions,
                Barcodes = this.Barcodes,
                Version = this.Version,
                ErrorCount = this.ErrorCount,
                EXEDate = this.EXEDate,
                InternalSerial = this.InternalSerial,
                VolumeLabel = this.VolumeLabel,
                EDC = this.EDC,
                Layerbreaks = this.Layerbreaks?.Clone() as long[],
                DiscID = this.DiscID,
                DiscKey = this.DiscKey,
                UniversalHash = this.UniversalHash,
            };
        }
    }
}
