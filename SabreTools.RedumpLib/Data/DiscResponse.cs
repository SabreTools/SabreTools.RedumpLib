#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif

namespace SabreTools.RedumpLib.Data
{
#if NET462_OR_GREATER || NETCOREAPP || NETSTANDARD2_0_OR_GREATER
    /// <summary>
    /// Serialization context for <see cref="DiscResponse"/>
    /// </summary>
    [JsonSerializable(typeof(DiscResponse))]
    [JsonSourceGenerationOptions(WriteIndented = true)]
    internal partial class DiscResponseContext : JsonSerializerContext { }
#endif

    /// <summary>
    /// Represents the data returned from an `/api/disc` query
    /// </summary>
    /// TODO: Add custom converters for things like System
    /// TODO: Verify the actual types of all of these properties
    public class DiscResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("system")]
        public string? System { get; set; }

        [JsonPropertyName("media_type")]
        public string? MediaType { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("tags")]
        public string[]? Tags { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("title_foreign")]
        public string? TitleForeign { get; set; }

        [JsonPropertyName("disc_title")]
        public string? DiscTitle { get; set; }

        [JsonPropertyName("disc_title_foreign")]
        public string? DiscTitleForeign { get; set; }

        [JsonPropertyName("disc_number")]
        public string? DiscNumber { get; set; }

        [JsonPropertyName("filename_suffix")]
        public string? FilenameSuffix { get; set; }

        [JsonPropertyName("serial")]
        public string[]? Serial { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }

        [JsonPropertyName("edition")]
        public string[]? Edition { get; set; }

        [JsonPropertyName("edition_foreign")]
        public string[]? EditionForeign { get; set; }

        [JsonPropertyName("barcode")]
        public string[]? Barcode { get; set; }

        [JsonPropertyName("exe_date")]
        public string? ExeDate { get; set; }

        [JsonPropertyName("internal_serial")]
        public string? InternalSerial { get; set; }

        [JsonPropertyName("volume_label")]
        public string? VolumeLabel { get; set; }

        [JsonPropertyName("error_count")]
        public int? ErrorCount { get; set; }

        [JsonPropertyName("edc")]
        public bool? Edc { get; set; }

        [JsonPropertyName("layerbreaks")]
        public int[]? Layerbreaks { get; set; }

        [JsonPropertyName("protection")]
        public string? Protection { get; set; }

        [JsonPropertyName("comments")]
        public string? Comments { get; set; }

        [JsonPropertyName("contents")]
        public string? Contents { get; set; }

        [JsonPropertyName("regions")]
        public string[]? Regions { get; set; }

        [JsonPropertyName("languages")]
        public string[]? Languages { get; set; }

        [JsonPropertyName("added_at")]
        public string? AddedAt { get; set; }

        [JsonPropertyName("modified_at")]
        public string? ModifiedAt { get; set; }

        [JsonPropertyName("files")]
        public DiscResponseFile[]? Files { get; set; }

        [JsonPropertyName("extras")]
        public DiscResponseExtra[]? Extras { get; set; }

        // TODO: Try to map or define the structure based on https://github.com/superg/vgindex/blob/main/src/routes/disc_view.rs
        [JsonPropertyName("ring_codes")]
        public object? RingCodes { get; set; }

        /// <remarks>Each range is returned as [start, end]</remarks>
        [JsonPropertyName("sector_ranges")]
        public int[][]? SectorRanges { get; set; }

        [JsonPropertyName("cue")]
        public string? Cue { get; set; }

        [JsonPropertyName("universal_hash")]
        public string? UniversalHash { get; set; }

        [JsonPropertyName("pvd")]
        public string? Pvd { get; set; }

        [JsonPropertyName("pic")]
        public string? Pic { get; set; }

        [JsonPropertyName("header")]
        public string? Header { get; set; }

        [JsonPropertyName("bca_mastering")]
        public string[]? BcaMastering { get; set; }
    }

    /// <summary>
    /// A single file entry in a disc response
    /// </summary>
    public class DiscResponseFile
    {
        // `null` indicates the cuesheet
        [JsonPropertyName("track_number")]
        public string? TrackNumber { get; set; }

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("crc32")]
        public string? Crc32 { get; set; }

        [JsonPropertyName("md5")]
        public string? Md5 { get; set; }

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }
    }

    /// <summary>
    /// A single extra entry in a disc response
    /// </summary>
    public class DiscResponseExtra
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("size")]
        public long? Size { get; set; }

        [JsonPropertyName("crc32")]
        public string? Crc32 { get; set; }

        [JsonPropertyName("md5")]
        public string? Md5 { get; set; }

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }
    }
}
