using System;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Dumping info section for moderation
    /// </summary>
    /// <remarks>These do not map to existing fields in a submission form</remarks>
    public class DumpingInfoSection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "frontend_version", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("frontend_version"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? FrontendVersion { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dumping_program", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("dumping_program"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? DumpingProgram { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dumping_date", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("dumping_date"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? DumpingDate { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dumping_params", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("dumping_params"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? DumpingParameters { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "drive_manufacturer", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("drive_manufacturer"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Manufacturer { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "drive_model", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("drive_model"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Model { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "drive_firmware", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("drive_firmware"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Firmware { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "reported_disc_type", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("reported_disc_type"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? ReportedDiscType { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "errors_c2", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("errors_c2"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? C2ErrorsCount { get; set; }

        public object Clone()
        {
            return new DumpingInfoSection
            {
                FrontendVersion = this.FrontendVersion,
                DumpingProgram = this.DumpingProgram,
                DumpingDate = this.DumpingDate,
                DumpingParameters = this.DumpingParameters,
                Manufacturer = this.Manufacturer,
                Model = this.Model,
                Firmware = this.Firmware,
                ReportedDiscType = this.ReportedDiscType,
                C2ErrorsCount = this.C2ErrorsCount,
            };
        }
    }
}
