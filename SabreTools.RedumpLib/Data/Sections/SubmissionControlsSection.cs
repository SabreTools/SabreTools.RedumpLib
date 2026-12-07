using System;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif

namespace SabreTools.RedumpLib.Data.Sections
{
    /// <summary>
    /// Submission controls edit form section
    /// </summary>
    public class SubmissionControlsSection : ICloneable
    {
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dump_log", NullValueHandling = NullValueHandling.Include)]
#else
        [JsonPropertyName("dump_log"), JsonIgnore(Condition = JsonIgnoreCondition.Never)]
#endif
        public string? DumpLog { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "extra_upload_url", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("extra_upload_url"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? LogsArchiveURL { get; set; }

        /// <remarks>Hidden from submission</remarks>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "review_comment", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("review_comment"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? ReviewComment { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "submission_comment", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("submission_comment"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? SubmissionComment { get; set; }

#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "submit_as", NullValueHandling = NullValueHandling.Ignore)]
#else
        [JsonPropertyName("submit_as"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
#endif
        public string? SubmitAs { get; set; }

        /// <inheritdoc/>
        public object Clone()
        {
            return new SubmissionControlsSection
            {
                DumpLog = this.DumpLog,
                LogsArchiveURL = this.LogsArchiveURL,
                ReviewComment = this.ReviewComment,
                SubmissionComment = this.SubmissionComment,
                SubmitAs = this.SubmitAs,
            };
        }
    }
}
