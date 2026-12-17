using System;
using System.Text;
#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Endpoints
{
    public class Discs
    {
        [JsonPropertyName("system")]
        public PhysicalSystem? System { get; set; }

        [JsonPropertyName("region")]
        public RegionCode? Region { get; set; }

        [JsonPropertyName("language")]
        public LanguageCode? Language { get; set; }

        [JsonPropertyName("media")]
        public MediaType? Media { get; set; }

        [JsonPropertyName("category")]
        public DiscCategory? Category { get; set; }

        [JsonPropertyName("tags")]
        public DiscTag[]? Tags { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("tag_mode")]
        public string? TagMode { get; set; }

        [JsonPropertyName("not_tags")]
        public DiscTag[]? NotTags { get; set; }

        [JsonPropertyName("status")]
        public DumpStatus? Status { get; set; }

        [JsonPropertyName("letter")]
        public char? Letter { get; set; }

        [JsonPropertyName("dumper")]
        public string? Dumper { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("title_mode")]
        public string? TitleMode { get; set; }

        [JsonPropertyName("title_foreign")]
        public string? TitleForeign { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("title_foreign_mode")]
        public string? TitleForeignMode { get; set; }

        [JsonPropertyName("title_alternative")]
        public string? TitleAlternative { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("title_alternative_mode")]
        public string? TitleAlternativeMode { get; set; }

        [JsonPropertyName("disc_number")]
        public string? DiscNumber { get; set; }

        [JsonPropertyName("disc_title")]
        public string? DiscTitle { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("disc_title_mode")]
        public string? DiscTitleMode { get; set; }

        [JsonPropertyName("disc_title_foreign")]
        public string? DiscTitleForeign { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("disc_title_foreign_mode")]
        public string? DiscTitleForeignMode { get; set; }

        [JsonPropertyName("serial")]
        public string? Serial { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("serial_mode")]
        public string? SerialMode { get; set; }

        [JsonPropertyName("filename_suffix")]
        public string? FilenameSuffix { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("filename_suffix_mode")]
        public string? FilenameSuffixMode { get; set; }

        [JsonPropertyName("exe_date_min")]
        public string? ExeDateMin { get; set; }

        [JsonPropertyName("exe_date_max")]
        public string? ExeDateMax { get; set; }

        [JsonPropertyName("pvd_date_min")]
        public string? PvdDateMin { get; set; }

        [JsonPropertyName("pvd_date_max")]
        public string? PvdDateMax { get; set; }

        [JsonPropertyName("edition")]
        public string? Edition { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("edition_mode")]
        public string? EditionMode { get; set; }

        [JsonPropertyName("edition_foreign")]
        public string? EditionForeign { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("edition_foreign_mode")]
        public string? EditionForeignMode { get; set; }

        [JsonPropertyName("barcode")]
        public string? Barcode { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("barcode_mode")]
        public string? BarcodeMode { get; set; }

        [JsonPropertyName("universal_hash")]
        public string? UniversalHash { get; set; }

        [JsonPropertyName("tracks_min")]
        public long? TracksMin { get; set; }

        [JsonPropertyName("tracks_max")]
        public long? TracksMax { get; set; }

        [JsonPropertyName("errors_min")]
        public long? ErrorsMin { get; set; }

        [JsonPropertyName("errors_max")]
        public long? ErrorsMax { get; set; }

        [JsonPropertyName("edc")]
        public YesNo? Edc { get; set; }

        [JsonPropertyName("protection")]
        public string? Protection { get; set; }

        [JsonPropertyName("comments")]
        public string? Comments { get; set; }

        [JsonPropertyName("contents")]
        public string? Contents { get; set; }

        [JsonPropertyName("mastering_code")]
        public string? MasteringCode { get; set; }

        [JsonPropertyName("mastering_sid")]
        public string? MasteringSid { get; set; }

        [JsonPropertyName("toolstamp")]
        public string? Toolstamp { get; set; }

        [JsonPropertyName("mould_sid")]
        public string? MouldSid { get; set; }

        [JsonPropertyName("additional_mould")]
        public string? AdditionalMould { get; set; }

        [JsonPropertyName("offset_min")]
        public long? OffsetMin { get; set; }

        [JsonPropertyName("offset_max")]
        public long? OffsetMax { get; set; }

        [JsonPropertyName("volume_label")]
        public string? VolumeLabel { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("volume_label_mode")]
        public string? VolumeLabelMode { get; set; }

        [JsonPropertyName("internal_serial")]
        public string? InternalSerial { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("internal_serial_mode")]
        public string? InternalSerialMode { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }

        // TODO: Limit this to a set of a values?
        [JsonPropertyName("version_mode")]
        public string? VersionMode { get; set; }

        [JsonPropertyName("q")]
        public string? Query { get; set; }

        [JsonPropertyName("sort")]
        public SortCategory? Sort { get; set; }

        [JsonPropertyName("order")]
        public SortDirection? Order { get; set; }

        [JsonPropertyName("page")]
        public long? Page { get; set; }

        [JsonPropertyName("advanced")]
        public bool? Advanced { get; set; }

        /// <summary>
        /// Build a /discs/ path URL
        /// </summary>
        public string BuildUrl()
        {
            var ub = new UriBuilder
            {
                Scheme = "https",
                Host = "redump.info",
                Path = "discs",
                Query = BuildQuery(),
            };

            return ub.ToString();
        }

        /// <summary>
        /// Build a /discs/ path query
        /// </summary>
        /// <remarks>Ordered according to site source code</remarks>
        private string BuildQuery()
        {
            var sb = new StringBuilder();

            // System
            string? system = System?.Code;
            if (system is not null)
                sb.Append($"system={system}&");

            // Region
            string? region = Region?.Code;
            if (region is not null)
                sb.Append($"region={region}&");

            // Language
            string? langauge = Language?.TwoLetterCode;
            if (langauge is not null)
                sb.Append($"language={langauge}&");

            // Media
            string? media = Media.ShortName();
            if (media is not null)
                sb.Append($"media={media}&");

            // Category
            string? category = Category.LongName();
            if (category is not null)
                sb.Append($"category={category}&");

            // Tag Mode
            if (TagMode is not null)
                sb.Append($"tag_mode={TagMode}&");

            // Status
            string? status = Status.LongName();
            if (status is not null)
                sb.Append($"status={status}&");

            // Letter
            if (Letter is not null)
                sb.Append($"letter={char.ToUpperInvariant(Letter.Value)}&");

            // Dumper
            if (Dumper is not null)
                sb.Append($"dumper={Dumper}&");

            // Title
            if (Title is not null)
                sb.Append($"title={Title}&");
            if (TitleMode is not null)
                sb.Append($"title_mode={TitleMode}&");

            // Foreign Title
            if (TitleForeign is not null)
                sb.Append($"title_foreign={TitleForeign}&");
            if (TitleForeignMode is not null)
                sb.Append($"title_foreign_mode={TitleForeignMode}&");

            // Alternative Title
            if (TitleAlternative is not null)
                sb.Append($"title_alternative={TitleAlternative}&");
            if (TitleAlternativeMode is not null)
                sb.Append($"title_alternative_mode={TitleAlternativeMode}&");

            // Disc Number
            if (DiscNumber is not null)
                sb.Append($"disc_number={DiscNumber}&");

            // Disc Title
            if (DiscTitle is not null)
                sb.Append($"disc_title={DiscTitle}&");
            if (DiscTitleMode is not null)
                sb.Append($"disc_title_mode={DiscTitleMode}&");

            // Foreign Disc Title
            if (DiscTitleForeign is not null)
                sb.Append($"disc_title_foreign={DiscTitleForeign}&");
            if (DiscTitleForeignMode is not null)
                sb.Append($"disc_title_foreign_mode={DiscTitleForeignMode}&");

            // Serial
            if (Serial is not null)
                sb.Append($"serial={Serial}&");
            if (SerialMode is not null)
                sb.Append($"serial_mode={SerialMode}&");

            // Filename Suffix
            if (FilenameSuffix is not null)
                sb.Append($"filename_suffix={FilenameSuffix}&");
            if (FilenameSuffixMode is not null)
                sb.Append($"filename_suffix_mode={FilenameSuffixMode}&");

            // Edition
            if (Edition is not null)
                sb.Append($"edition={Edition}&");
            if (Edition is not null && EditionMode is not null)
                sb.Append($"edition_mode={EditionMode}&");

            // Foreign Edition
            if (EditionForeign is not null)
                sb.Append($"edition_foreign={EditionForeign}&");
            if (EditionForeign is not null && EditionForeignMode is not null)
                sb.Append($"edition_foreign_mode={EditionForeignMode}&");

            // Barcode
            if (Barcode is not null)
                sb.Append($"barcode={Barcode}&");
            if (Barcode is not null && BarcodeMode is not null)
                sb.Append($"barcode_mode={BarcodeMode}&");

            // Universal Hash
            if (UniversalHash is not null)
                sb.Append($"universal_hash={UniversalHash}&");

            // EXE Date
            if (ExeDateMin is not null)
                sb.Append($"exe_date_min={ExeDateMin}&");
            if (ExeDateMax is not null)
                sb.Append($"exe_date_max={ExeDateMax}&");

            // PVD Date
            if (PvdDateMin is not null)
                sb.Append($"pvd_date_min={PvdDateMin}&");
            if (PvdDateMax is not null)
                sb.Append($"pvd_date_max={PvdDateMax}&");

            // Track Count
            if (TracksMin is not null)
                sb.Append($"tracks_min={TracksMin}&");
            if (TracksMax is not null)
                sb.Append($"tracks_max={TracksMax}&");

            // Error Count
            if (ErrorsMin is not null)
                sb.Append($"errors_min={ErrorsMin}&");
            if (ErrorsMax is not null)
                sb.Append($"errors_max={ErrorsMax}&");

            // EDC
            if (Edc is not null && Edc != YesNo.NULL)
                sb.Append($"edc={Edc.LongName()}&");

            // Protection
            if (Protection is not null)
                sb.Append($"protection={Protection}&");

            // Comments
            if (Comments is not null)
                sb.Append($"comments={Comments}&");

            // Contents
            if (Contents is not null)
                sb.Append($"contents={Contents}&");

            // Mastering Code
            if (MasteringCode is not null)
                sb.Append($"mastering_code={MasteringCode}&");

            // Mastering SID
            if (MasteringSid is not null)
                sb.Append($"mastering_sid={MasteringSid}&");

            // Toolstamp
            if (Toolstamp is not null)
                sb.Append($"toolstamp={Toolstamp}&");

            // Mould SID
            if (MouldSid is not null)
                sb.Append($"mould_sid={MouldSid}&");

            // Additional Mould
            if (AdditionalMould is not null)
                sb.Append($"additional_mould={AdditionalMould}&");

            // Offset
            if (OffsetMin is not null)
                sb.Append($"offset_min={OffsetMin}&");
            if (OffsetMax is not null)
                sb.Append($"offset_max={OffsetMax}&");

            // Volume Label
            if (VolumeLabel is not null)
                sb.Append($"volume_label={VolumeLabel}&");
            if (VolumeLabelMode is not null)
                sb.Append($"volume_label_mode={VolumeLabelMode}&");

            // Internal Serial
            if (InternalSerial is not null)
                sb.Append($"internal_serial={InternalSerial}&");
            if (InternalSerialMode is not null)
                sb.Append($"internal_serial_mode={InternalSerialMode}&");

            // General Query
            if (Query is not null)
                sb.Append($"q={NormalizeQuery(Query)}&");

            // Sorting
            if (Sort is not null && Enum.IsDefined(typeof(SortCategory), Sort))
                sb.Append($"sort={Sort.ShortName()}&");

            // Sort Direction
            if (Order is not null && Enum.IsDefined(typeof(SortDirection), Order))
                sb.Append($"order={Order.ShortName()}&");

            // Page Number
            if (Page is not null)
                sb.Append($"page={Page}");

            // Advanced
            if (Advanced is not null)
                sb.Append($"advanced={(Advanced.Value ? "1" : "0")}&");

            // Tags
            if (Tags is not null && Tags.Length > 0)
            {
                foreach (var tag in Tags)
                {
                    // TODO: Should be URL encoded
                    sb.Append($"tag={tag}&");
                }
            }

            if (NotTags is not null && NotTags.Length > 0)
            {
                foreach (var tag in NotTags)
                {
                    // TODO: Should be URL encoded
                    sb.Append($"not_tag={tag}&");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Normalize a URL query string
        /// </summary>
        /// <param name="query">Query string to normalize</param>
        /// <returns>Normalized query</returns>
        private static string NormalizeQuery(string query)
        {
            // Strip quotes
            query = query!.Trim('"', '\'');

            // Special characters become dashes
            query = query.Replace(' ', '-');
            query = query.Replace('\\', '-');
            query = query.Replace('/', '-');

            // Lowercase is defined per language
            query = query.ToLowerInvariant();
            return query;
        }
    }
}
