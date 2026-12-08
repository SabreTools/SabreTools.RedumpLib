using System;
using System.Collections.Generic;
#if NET20 || NET35 || NET40 || NET452
using Newtonsoft.Json;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data.Sections;

namespace SabreTools.RedumpLib.Data
{
#if NET462_OR_GREATER || NETCOREAPP || NETSTANDARD2_0_OR_GREATER
    /// <summary>
    /// Serialization context for <see cref="SubmissionInfo"/>
    /// </summary>
    [JsonSerializable(typeof(SubmissionInfo))]
    [JsonSourceGenerationOptions(WriteIndented = true)]
    internal partial class SubmissionInfoContext : JsonSerializerContext { }
#endif

    /// <summary>
    /// redump.info submission page information
    /// </summary>
    public class SubmissionInfo : ICloneable
    {
        #region Model Information

        /// <summary>
        /// Version of the current schema
        /// </summary>
        /// <remarks>Versions 4 and above are wholly incompatible with versions 1-3</remarks>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "schema_version", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("schema_version"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public int SchemaVersion { get; set; } = 4;

        #endregion

        #region Matching Information

        /// <summary>
        /// List of fully-matched Redump IDs
        /// </summary>
        /// <remarks>
        /// Media is considered to be a "full match" if all hash data is a match.
        /// This means that media may also be considered a "full match"
        /// even if it is missing a track.
        /// </remarks>
        [JsonIgnore]
        public List<int>? FullyMatchedIDs { get; set; }

        /// <summary>
        /// List of partially-matched Redump IDs
        /// </summary>
        /// <remarks>
        /// Media is considered to be a "partial match" if at least some hash data
        /// is a match to another. In cases where there are shared tracks, this
        /// can lead to a high number of partial matches.
        /// </remarks>
        [JsonIgnore]
        public List<int>? PartiallyMatchedIDs { get; set; }

        /// <summary>
        /// DateTime of when the disc was added
        /// </summary>
        [JsonIgnore]
        public DateTime? Added { get; set; }

        /// <summary>
        /// DateTime of when the disc was last modified
        /// </summary>
        [JsonIgnore]
        public DateTime? LastModified { get; set; }

        #endregion

        #region Edit Form

        /// <summary>
        /// Disc identity section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_identity", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_identity"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public DiscIdentitySection DiscIdentity { get; set; } = new DiscIdentitySection();

        /// <summary>
        /// Regions and languages section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "regions_and_languages", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("regions_and_languages"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public RegionsAndLanguagesSection RegionsAndLanguages { get; set; } = new RegionsAndLanguagesSection();

        /// <summary>
        /// Disc identifiers section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "disc_identifiers", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("disc_identifiers"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public DiscIdentifiersSection DiscIdentifiers { get; set; } = new DiscIdentifiersSection();

        /// <summary>
        /// Ring codes section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "ring_codes", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("ring_codes"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public RingCodesSection RingCodes { get; set; } = new RingCodesSection();

        /// <summary>
        /// Dump metadata section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dump_metadata", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("dump_metadata"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public DumpMetadataSection DumpMetadata { get; set; } = new DumpMetadataSection();

        /// <summary>
        /// Dump metadata section
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "submission_controls", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("submission_controls"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public SubmissionControlsSection SubmissionControls { get; set; } = new SubmissionControlsSection();

        #endregion

        #region Moderator Information

        /// <summary>
        /// Dumping info section for moderation
        /// </summary>
#if NET20 || NET35 || NET40 || NET452
        [JsonProperty(PropertyName = "dumping_info", DefaultValueHandling = DefaultValueHandling.Ignore)]
#else
        [JsonPropertyName("dumping_info"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
#endif
        public DumpingInfoSection DumpingInfo { get; set; } = new DumpingInfoSection();

        #endregion

        /// <inheritdoc/>
        public object Clone()
        {
            return new SubmissionInfo
            {
                SchemaVersion = this.SchemaVersion,

                FullyMatchedIDs = this.FullyMatchedIDs,
                PartiallyMatchedIDs = this.PartiallyMatchedIDs,
                Added = this.Added,
                LastModified = this.LastModified,

                DiscIdentity = this.DiscIdentity?.Clone() as DiscIdentitySection ?? new DiscIdentitySection(),
                RegionsAndLanguages = this.RegionsAndLanguages?.Clone() as RegionsAndLanguagesSection ?? new RegionsAndLanguagesSection(),
                DiscIdentifiers = this.DiscIdentifiers?.Clone() as DiscIdentifiersSection ?? new DiscIdentifiersSection(),
                RingCodes = this.RingCodes?.Clone() as RingCodesSection ?? new RingCodesSection(),
                DumpMetadata = this.DumpMetadata?.Clone() as DumpMetadataSection ?? new DumpMetadataSection(),
                SubmissionControls = this.SubmissionControls?.Clone() as SubmissionControlsSection ?? new SubmissionControlsSection(),

                DumpingInfo = this.DumpingInfo?.Clone() as DumpingInfoSection ?? new DumpingInfoSection(),
            };
        }
    }
}
