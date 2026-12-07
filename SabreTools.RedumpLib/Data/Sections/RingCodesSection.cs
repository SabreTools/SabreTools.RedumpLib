using System;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Ring codes edit form section
    /// </summary>
    /// <remarks>Property names are guessed for now</remarks>
    public class RingCodesSection : ICloneable
    {
        #region Layer 0

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_0_mastering_code", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("layer_0_mastering_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Layer0MasteringCode { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_0_mastering_sid", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_0_mastering_sid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer0MasteringSID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_0_toolstamps", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_0_toolstamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer0Toolstamps { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_0_mould_sids", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_0_mould_sids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer0MouldSIDs { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_0_additional_moulds", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_0_additional_moulds"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer0AdditionalMoulds { get; set; }

        #endregion

        #region Layer 1

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_1_mastering_code", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("layer_1_mastering_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Layer1MasteringCode { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_1_mastering_sid", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_1_mastering_sid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer1MasteringSID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_1_toolstamps", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_1_toolstamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer1Toolstamps { get; set; }

        #endregion

        #region Layer 2

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_2_mastering_code", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("layer_2_mastering_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Layer2MasteringCode { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_2_mastering_sid", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_2_mastering_sid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer2MasteringSID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_2_toolstamps", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_2_toolstamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer2Toolstamps { get; set; }

        #endregion

        #region Layer 3

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_3_mastering_code", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("layer_3_mastering_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? Layer3MasteringCode { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_3_mastering_sid", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_3_mastering_sid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer3MasteringSID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "layer_3_toolstamps", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("layer_3_toolstamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? Layer3Toolstamps { get; set; }

        #endregion

        #region Label Side

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "label_side_mastering_code", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("label_side_mastering_code"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? LabelSideMasteringCode { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "label_side_mastering_sid", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("label_side_mastering_sid"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? LabelSideMasteringSID { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "label_side_toolstamps", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("label_side_toolstamps"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? LabelSideToolstamps { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "label_side_mould_sids", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("label_side_mould_sids"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? LabelSideMouldSIDs { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "label_side_additional_moulds", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("label_side_additional_moulds"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? LabelSideAdditionalMoulds { get; set; }

        #endregion

        #region Miscellaneous

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "write_offset", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("write_offset"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? WriteOffset { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "sample_start", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("sample_start"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? SampleStart { get; set; }

        #endregion

        public object Clone()
        {
            return new RingCodesSection
            {
                Layer0MasteringCode = this.Layer0MasteringCode,
                Layer0MasteringSID = this.Layer0MasteringSID,
                Layer0Toolstamps = this.Layer0Toolstamps,
                Layer0MouldSIDs = this.Layer0MouldSIDs,
                Layer0AdditionalMoulds = this.Layer0AdditionalMoulds,

                Layer1MasteringCode = this.Layer1MasteringCode,
                Layer1MasteringSID = this.Layer1MasteringSID,
                Layer1Toolstamps = this.Layer1Toolstamps,

                Layer2MasteringCode = this.Layer2MasteringCode,
                Layer2MasteringSID = this.Layer2MasteringSID,
                Layer2Toolstamps = this.Layer2Toolstamps,

                Layer3MasteringCode = this.Layer3MasteringCode,
                Layer3MasteringSID = this.Layer3MasteringSID,
                Layer3Toolstamps = this.Layer3Toolstamps,

                LabelSideMasteringCode = this.LabelSideMasteringCode,
                LabelSideMasteringSID = this.LabelSideMasteringSID,
                LabelSideToolstamps = this.LabelSideToolstamps,
                LabelSideMouldSIDs = this.LabelSideMouldSIDs,
                LabelSideAdditionalMoulds = this.LabelSideAdditionalMoulds,

                WriteOffset = this.WriteOffset,
                SampleStart = this.SampleStart,
            };
        }
    }
}
