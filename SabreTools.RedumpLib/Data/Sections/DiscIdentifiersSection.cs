using System;
using Newtonsoft.Json;
using SabreTools.RedumpLib.Converters;

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Disc identifiers edit form section
    /// </summary>
    public class DiscIdentifiersSection : ICloneable
    {
        [JsonProperty(PropertyName = "serial", NullValueHandling = NullValueHandling.Ignore)]
        public string? DiscSerials { get; set; }

        [JsonProperty(PropertyName = "edition", NullValueHandling = NullValueHandling.Ignore)]
        public string? Editions { get; set; }

        [JsonProperty(PropertyName = "edition_foreign", NullValueHandling = NullValueHandling.Ignore)]
        public string? ForeignEditions { get; set; }

        [JsonProperty(PropertyName = "barcode", NullValueHandling = NullValueHandling.Ignore)]
        public string? Barcodes { get; set; }

        [JsonProperty(PropertyName = "version", NullValueHandling = NullValueHandling.Ignore)]
        public string? Version { get; set; }

        [JsonProperty(PropertyName = "error_count", NullValueHandling = NullValueHandling.Ignore)]
        public string? ErrorCount { get; set; }

        /// <remarks>Should be in YYYY-MM-DD or YYYY-MM format</remarks>
        [JsonProperty(PropertyName = "exe_date", NullValueHandling = NullValueHandling.Ignore)]
        public string? EXEDate { get; set; }

        [JsonProperty(PropertyName = "internal_serial", NullValueHandling = NullValueHandling.Ignore)]
        public string? InternalSerial { get; set; }

        [JsonProperty(PropertyName = "volume_label", NullValueHandling = NullValueHandling.Ignore)]
        public string? VolumeLabel { get; set; }

        [JsonProperty(PropertyName = "edc", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(YesNoConverter))]
        public YesNo? EDC { get; set; }

        [JsonProperty(PropertyName = "layerbreak", NullValueHandling = NullValueHandling.Ignore)]
        public long[]? Layerbreaks { get; set; }

        [JsonProperty(PropertyName = "disc_id", NullValueHandling = NullValueHandling.Ignore)]
        public string? DiscID { get; set; }

        [JsonProperty(PropertyName = "disc_key", NullValueHandling = NullValueHandling.Ignore)]
        public string? DiscKey { get; set; }

        [JsonProperty(PropertyName = "universal_hash", NullValueHandling = NullValueHandling.Ignore)]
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
