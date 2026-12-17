using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SabreTools.RedumpLib.Data;
using SabreTools.RedumpLib.Data.Sections;

namespace SabreTools.RedumpLib.Tools
{
    public static class Formatter
    {
        /// <summary>
        /// Ordered set of comment codes for output
        /// </summary>
        internal static readonly SiteCode[] OrderedCommentCodes =
        [
            // Identifying Info
#pragma warning disable CS0618 // Type or member is obsolete
            SiteCode.AlternativeTitle,
#pragma warning restore CS0618 // Type or member is obsolete
            SiteCode.AlternativeForeignTitle,
#pragma warning disable CS0618 // Type or member is obsolete
            SiteCode.EditionNonLatin,
#pragma warning restore CS0618 // Type or member is obsolete
            SiteCode.InternalName,
            SiteCode.HighSierraVolumeDescriptor,
            SiteCode.Multisession,
            SiteCode.RingPerfectAudioOffset,

            SiteCode.XMID,
            SiteCode.XeMID,
            SiteCode.SSVersion,

            SiteCode.Filename,
            SiteCode.TitleID,

            SiteCode.Protection,

            SiteCode.BBFCRegistrationNumber,
            SiteCode.DiscHologramID,
            SiteCode.DNASDiscID,
            SiteCode.DiscID,
            SiteCode.CoverID,
            SiteCode.ISBN,
            SiteCode.ISSN,
            SiteCode.PEGIID,
            SiteCode.VETSFBID,

#pragma warning disable CS0618 // Type or member is obsolete
            SiteCode.CompatibleOS,
#pragma warning restore CS0618 // Type or member is obsolete
            SiteCode.AdditionalBCAData,

            // Legacy Codes
            SiteCode.Genre,
            SiteCode.Series,

            // Publisher / Company IDs
            SiteCode.TwoKGamesID,
            SiteCode.AcclaimID,
            SiteCode.AccoladeID,
            SiteCode.ActivisionID,
            SiteCode.BandaiID,
            SiteCode.BethesdaID,
            SiteCode.CDProjektID,
            SiteCode.DiceMultimedia,
            SiteCode.DisneyInteractiveID,
            SiteCode.EidosID,
            SiteCode.ElectronicArtsID,
            SiteCode.FocusMultimedia,
            SiteCode.FoxInteractiveID,
            SiteCode.GSPSoftware,
            SiteCode.GTInteractiveID,
            SiteCode.InterplayID,
            SiteCode.JASRACID,
            SiteCode.KingRecordsID,
            SiteCode.KoeiID,
            SiteCode.KonamiID,
            SiteCode.LucasArtsID,
            SiteCode.MicrosoftID,
            SiteCode.NaganoID,
            SiteCode.NamcoID,
            SiteCode.NipponIchiSoftwareID,
            SiteCode.OriginID,
            SiteCode.PonyCanyonID,
            SiteCode.SegaID,
            SiteCode.SelenID,
            SiteCode.SierraID,
            SiteCode.SteamAppID,
            SiteCode.TaitoID,
            SiteCode.UbisoftID,
            SiteCode.ValveID,

            // Standardized Comments
#pragma warning disable CS0618 // Type or member is obsolete
            SiteCode.PCMacHybrid,
#pragma warning restore CS0618 // Type or member is obsolete
        ];

        /// <summary>
        /// Ordered set of content codes for output
        /// </summary>
        internal static readonly SiteCode[] OrderedContentCodes =
        [
            // Applications
            SiteCode.Applications,

            // Games
            SiteCode.Games,
            SiteCode.NetYarozeGames,
            SiteCode.SteamSimSidDepotID,
            SiteCode.SteamCsmCsdDepotID,

            // Demos
            SiteCode.PlayableDemos,
            SiteCode.RollingDemos,
            SiteCode.TechDemos,

            // Video
#pragma warning disable CS0618 // Type or member is obsolete
            SiteCode.GameFootage,
#pragma warning restore CS0618 // Type or member is obsolete
            SiteCode.Videos,

            // Miscellaneous
            SiteCode.Patches,
            SiteCode.Savegames,
            SiteCode.Extras,
        ];

        /// <summary>
        /// Format the output data in a human readable way
        /// </summary>
        /// <param name="info">Information object that should contain normalized values</param>
        /// <returns>String representing each line of an output file, null on error</returns>
        public static string? FormatOutputData(SubmissionInfo? info, out string? status)
        {
            // Check to see if the inputs are valid
            if (info is null)
            {
                status = "Submission information was missing";
                return null;
            }

            try
            {
                // Create the string builder for output
                var output = new StringBuilder();

                // Disc Identity section
                FormatOutputData(output,
                    info.DiscIdentity,
                    info.DiscIdentifiers,
                    info.DumpMetadata,
                    info.FullyMatchedIDs,
                    info.PartiallyMatchedIDs);
                output.AppendLine();

                // Regions and Languages section
                FormatOutputData(output, info.RegionsAndLanguages);
                output.AppendLine();

                // Disc Identifiers section
                FormatOutputData(output, info.DiscIdentifiers);
                output.AppendLine();

                // Ring Codes section
                FormatOutputData(output,
                    info.RingCodes,
                    info.DiscIdentifiers,
                    info.DiscIdentity.Media.ToPhysicalMediaType());
                output.AppendLine();

                // Dump Metadata section
                FormatOutputData(output, info.DumpMetadata);
                output.AppendLine();

                // Submission Controls section
                FormatOutputData(output, info.SubmissionControls);
                output.AppendLine();

                // Dumping Info section
                FormatOutputData(output, info.DumpingInfo);

                status = "Formatting complete!";

                // Make sure there aren't any instances of two blank lines in a row
                return RemoveConsecutiveEmptyLines(output.ToString());
            }
            catch (Exception ex)
            {
                status = $"Error formatting submission info: {ex}";
                return null;
            }
        }

        /// <summary>
        /// Process any fields that have to be combined
        /// </summary>
        /// <param name="info">Information object to normalize</param>
        public static void ProcessSpecialFields(SubmissionInfo info)
        {
            // Process the comments field
            if (info.DumpMetadata.CommentsSpecialFields is not null && info.DumpMetadata.CommentsSpecialFields.Count > 0)
            {
                // If the field is missing, add an empty one to fill in
                info.DumpMetadata.Comments ??= string.Empty;

                // Add all special fields before any comments
                var orderedTags = OrderCommentTags(info.DumpMetadata.CommentsSpecialFields);
                var formattedTags = Array.ConvertAll(orderedTags, kvp => FormatSiteTag(kvp.Key, kvp.Value));
                info.DumpMetadata.Comments = string.Join("\n", formattedTags) + "\n" + info.DumpMetadata.Comments;

                // Normalize the assembled string
                info.DumpMetadata.Comments = info.DumpMetadata.Comments.Replace("\r\n", "\n");
                info.DumpMetadata.Comments = info.DumpMetadata.Comments.Replace("\n\n", "\n");
                info.DumpMetadata.Comments = info.DumpMetadata.Comments.Trim();

                // Wipe out the special fields dictionary
                info.DumpMetadata.CommentsSpecialFields.Clear();
            }

            // Process the contents field
            if (info.DumpMetadata.ContentsSpecialFields is not null && info.DumpMetadata.ContentsSpecialFields.Count > 0)
            {
                // If the field is missing, add an empty one to fill in
                info.DumpMetadata.Contents ??= string.Empty;

                // Add all special fields before any contents
                var orderedTags = OrderContentTags(info.DumpMetadata.ContentsSpecialFields);
                var formattedTags = Array.ConvertAll(orderedTags, kvp => FormatSiteTag(kvp.Key, kvp.Value));
                info.DumpMetadata.Contents = string.Join("\n", formattedTags) + "\n" + info.DumpMetadata.Contents;

                // Normalize the assembled string
                info.DumpMetadata.Contents = info.DumpMetadata.Contents.Replace("\r\n", "\n");
                info.DumpMetadata.Contents = info.DumpMetadata.Contents.Replace("\n\n", "\n");
                info.DumpMetadata.Contents = info.DumpMetadata.Contents.Trim();

                // Wipe out the special fields dictionary
                info.DumpMetadata.ContentsSpecialFields.Clear();
            }
        }

        /// <summary>
        /// Format a DiscIdentitySection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output,
            DiscIdentitySection section,
            DiscIdentifiersSection discIdentifiers,
            DumpMetadataSection dumpMetadata,
            List<int>? fullyMatchedIDs,
            List<int>? partiallyMatchedIDs)
        {
            // Extract the size from the hashes
            long size = Extensions.ExtractSizeFromHashData(dumpMetadata.Dat);

            output.AppendLine("Disc Identity:");

            AddIfExists(output, Template.SystemField, section.System?.Name, 1);
            AddIfExists(output, Template.MediaTypeField, GetFixedMediaType(
                    section.Media.ToPhysicalMediaType(),
                    dumpMetadata?.PICIdentifier,
                    size,
                    discIdentifiers?.Layerbreak1,
                    discIdentifiers?.Layerbreak2,
                    discIdentifiers?.Layerbreak3),
                1);
            AddIfExists(output, Template.CategoryField, section.Category.LongName(), 1);
            AddIfExists(output, Template.TagsField,
                section.Tags is null || section.Tags.Length == 0 ? [] : Array.ConvertAll(section.Tags, r => r.LongName()), 1);
            AddIfExists(output, Template.TitleField, section.Title, 1);
            AddIfExists(output, Template.ForeignTitleField, section.ForeignTitle, 1);
            AddIfExists(output, Template.AlternativeTitleField, section.AlternativeTitle, 1);
            AddIfExists(output, Template.DiscNumberField, section.DiscNumber, 1);
            AddIfExists(output, Template.DiscTitleField, section.DiscTitle, 1);
            AddIfExists(output, Template.ForeignDiscTitleField, section.ForeignDiscTitle, 1);
            AddIfExists(output, Template.FilenameSuffixField, section.FilenameSuffix, 1);

            AddIfExists(output, Template.FullyMatchingIDsField, fullyMatchedIDs, 1);
            AddIfExists(output, Template.PartiallyMatchingIDsField, partiallyMatchedIDs, 1);
        }

        /// <summary>
        /// Format a RegionsAndLanguagesSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output, RegionsAndLanguagesSection section)
        {
            output.AppendLine("Regions and Languages:");

            AddIfExists(output, Template.RegionsField,
                section.Regions is null || section.Regions.Length == 0 ? ["SPACE! (CHANGE THIS)"] : Array.ConvertAll(section.Regions, r => r.Name), 1);
            AddIfExists(output, Template.LanguagesField,
                section.Languages is null || section.Languages.Length == 0 ? ["ADD LANGUAGES HERE (ONLY IF YOU TESTED)"] : Array.ConvertAll(section.Languages, l => l.Name), 1);
        }

        /// <summary>
        /// Format a DiscIdentifiersSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output, DiscIdentifiersSection section)
        {
            output.AppendLine("Disc Identifiers:");

            AddIfExists(output, Template.DiscSerialsField, section.DiscSerials, 1);
            AddIfExists(output, Template.EditionsField, section.Editions, 1);
            AddIfExists(output, Template.ForeignEditionsField, section.ForeignEditions, 1);
            AddIfExists(output, Template.BarcodesField, section.Barcodes, 1);
            AddIfExists(output, Template.VersionField, section.Version, 1);
            AddIfExists(output, Template.ErrorCountField, section.ErrorCount, 1);
            AddIfExists(output, Template.EXEDate, section.EXEDate, 1);
            AddIfExists(output, Template.InternalSerialField, section.InternalSerial, 1);
            AddIfExists(output, Template.VolumeLabelField, section.VolumeLabel, 1);
            if (section.EDC is not null && section.EDC != YesNo.NULL)
                AddIfExists(output, Template.EDCField, section.EDC.LongName(), 1);
            AddIfExists(output, Template.LayerbreakField, section.Layerbreak1, 1);
            AddIfExists(output, $"{Template.LayerbreakField} 2", section.Layerbreak2, 1);
            AddIfExists(output, $"{Template.LayerbreakField} 3", section.Layerbreak3, 1);
            AddIfExists(output, Template.DiscIDField, section.DiscID, 1);
            AddIfExists(output, Template.DiscKeyField, section.DiscKey, 1);
            AddIfExists(output, Template.UniversalHashField, section.UniversalHash, 1);
        }

        /// <summary>
        /// Format a RingCodesSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output,
            RingCodesSection section,
            DiscIdentifiersSection discIdentifiers,
            PhysicalMediaType? mediaType)
        {
            output.AppendLine("Ring Codes:");

            // If we have a quad-layer disc or a generic media type case
            if (discIdentifiers.Layerbreak3 != default || mediaType == null)
            {
                AddIfExists(output, $"Layer 0 {Template.MasteringCodeField}", section.Layer0MasteringCode, 1);
                AddIfExists(output, $"Layer 0 {Template.MasteringSIDField}", section.Layer0MasteringSID, 1);
                AddIfExists(output, $"Layer 0 {Template.ToolstampsField}", section.Layer0Toolstamps, 1);
                AddIfExists(output, $"Layer 0 {Template.MouldSIDsField}", section.Layer0MouldSIDs, 1);
                AddIfExists(output, $"Layer 0 {Template.AdditionalMouldsField}", section.Layer0AdditionalMoulds, 1);

                AddIfExists(output, $"Layer 1 {Template.MasteringCodeField}", section.Layer1MasteringCode, 1);
                AddIfExists(output, $"Layer 1 {Template.MasteringSIDField}", section.Layer1MasteringSID, 1);
                AddIfExists(output, $"Layer 1 {Template.ToolstampsField}", section.Layer1Toolstamps, 1);

                AddIfExists(output, $"Layer 2 {Template.MasteringCodeField}", section.Layer2MasteringCode, 1);
                AddIfExists(output, $"Layer 2 {Template.MasteringSIDField}", section.Layer2MasteringSID, 1);
                AddIfExists(output, $"Layer 2 {Template.ToolstampsField}", section.Layer2Toolstamps, 1);

                AddIfExists(output, $"Layer 3 {Template.MasteringCodeField}", section.Layer3MasteringCode, 1);
                AddIfExists(output, $"Layer 3 {Template.MasteringSIDField}", section.Layer3MasteringSID, 1);
                AddIfExists(output, $"Layer 3 {Template.ToolstampsField}", section.Layer3Toolstamps, 1);
            }

            // If we have a triple-layer disc
            else if (discIdentifiers.Layerbreak2 != default)
            {
                AddIfExists(output, $"Layer 0 {Template.MasteringCodeField}", section.Layer0MasteringCode, 1);
                AddIfExists(output, $"Layer 0 {Template.MasteringSIDField}", section.Layer0MasteringSID, 1);
                AddIfExists(output, $"Layer 0 {Template.ToolstampsField}", section.Layer0Toolstamps, 1);
                AddIfExists(output, $"Layer 0 {Template.MouldSIDsField}", section.Layer0MouldSIDs, 1);
                AddIfExists(output, $"Layer 0 {Template.AdditionalMouldsField}", section.Layer0AdditionalMoulds, 1);

                AddIfExists(output, $"Layer 1 {Template.MasteringCodeField}", section.Layer1MasteringCode, 1);
                AddIfExists(output, $"Layer 1 {Template.MasteringSIDField}", section.Layer1MasteringSID, 1);
                AddIfExists(output, $"Layer 1 {Template.ToolstampsField}", section.Layer1Toolstamps, 1);

                AddIfExists(output, $"Layer 2 {Template.MasteringCodeField}", section.Layer2MasteringCode, 1);
                AddIfExists(output, $"Layer 2 {Template.MasteringSIDField}", section.Layer2MasteringSID, 1);
                AddIfExists(output, $"Layer 2 {Template.ToolstampsField}", section.Layer2Toolstamps, 1);
            }

            // If we have a dual-layer disc or a UMD
            else if (discIdentifiers.Layerbreak1 != default || mediaType == PhysicalMediaType.UMD)
            {
                AddIfExists(output, $"Layer 0 {Template.MasteringCodeField}", section.Layer0MasteringCode, 1);
                AddIfExists(output, $"Layer 0 {Template.MasteringSIDField}", section.Layer0MasteringSID, 1);
                AddIfExists(output, $"Layer 0 {Template.ToolstampsField}", section.Layer0Toolstamps, 1);
                AddIfExists(output, $"Layer 0 {Template.MouldSIDsField}", section.Layer0MouldSIDs, 1);
                AddIfExists(output, $"Layer 0 {Template.AdditionalMouldsField}", section.Layer0AdditionalMoulds, 1);

                AddIfExists(output, $"Layer 1 {Template.MasteringCodeField}", section.Layer1MasteringCode, 1);
                AddIfExists(output, $"Layer 1 {Template.MasteringSIDField}", section.Layer1MasteringSID, 1);
                AddIfExists(output, $"Layer 1 {Template.ToolstampsField}", section.Layer1Toolstamps, 1);
            }

            // If we have a single-layer disc
            else
            {
                AddIfExists(output, $"Layer 0 {Template.MasteringCodeField}", section.Layer0MasteringCode, 1);
                AddIfExists(output, $"Layer 0 {Template.MasteringSIDField}", section.Layer0MasteringSID, 1);
                AddIfExists(output, $"Layer 0 {Template.ToolstampsField}", section.Layer0Toolstamps, 1);
                AddIfExists(output, $"Layer 0 {Template.MouldSIDsField}", section.Layer0MouldSIDs, 1);
                AddIfExists(output, $"Layer 0 {Template.AdditionalMouldsField}", section.Layer0AdditionalMoulds, 1);
            }

            // Label Side
            AddIfExists(output, $"Label Side {Template.MasteringCodeField}", section.LabelSideMasteringCode, 1);
            AddIfExists(output, $"Label Side {Template.MasteringSIDField}", section.LabelSideMasteringSID, 1);
            AddIfExists(output, $"Label Side {Template.ToolstampsField}", section.LabelSideToolstamps, 1);
            AddIfExists(output, $"Label Side {Template.MouldSIDsField}", section.LabelSideMouldSIDs, 1);
            AddIfExists(output, $"Label Side {Template.AdditionalMouldsField}", section.LabelSideAdditionalMoulds, 1);

            var offset = section.WriteOffset;
            if (int.TryParse(offset, out int i))
                offset = i.ToString("+#;-#;0");

            AddIfExists(output, Template.WriteOffsetField, offset, 1);
            AddIfExists(output, Template.SampleStartField, section.SampleStart, 1);
        }

        /// <summary>
        /// Format a DumpMetadataSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output, DumpMetadataSection section)
        {
            output.AppendLine("Dump Metadata:");

            AddIfExists(output, Template.CommentsField, section.Comments?.Trim(), 1);
            AddIfExists(output, Template.ContentsField, section.Contents?.Trim(), 1);
            AddIfExists(output, Template.ProtectionField, section.Protection, 1);
            AddIfExists(output, Template.SectorRangesField, section.SectorRanges, 1);
            AddIfExists(output, Template.SBIField, section.SBI, 1);
            AddIfExists(output, Template.PVDField, section.PVD, 1);
            AddIfExists(output, Template.HeaderField, section.Header, 1);
            AddIfExists(output, Template.BCAField, section.BCA, 1);
            AddIfExists(output, Template.PICField, section.PIC, 1);
            AddIfExists(output, Template.DMIField, section.DMI, 1);
            AddIfExists(output, Template.CuesheetField, section.Cuesheet, 1);
            AddIfExists(output, Template.DatField, section.Dat + "\n", 1);
            AddIfExists(output, Template.ExtrasDatField, section.ExtrasDat + "\n", 1);
        }

        /// <summary>
        /// Format a SubmissionControlsSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output, SubmissionControlsSection section)
        {
            output.AppendLine("Submission Controls:");

            AddIfExists(output, Template.DumpLogField, section.DumpLog, 1);
            AddIfExists(output, Template.LogsArchiveURLField, section.LogsArchiveURL, 1);
            AddIfExists(output, Template.ReviewCommentField, section.ReviewComment, 1);
            AddIfExists(output, Template.SubmissionCommentField, section.SubmissionComment, 1);
            AddIfExists(output, Template.SubmitAsField, section.SubmitAs, 1);
        }

        /// <summary>
        /// Format a DumpingInfoSection
        /// </summary>
        internal static void FormatOutputData(StringBuilder output, DumpingInfoSection section)
        {
            output.AppendLine("Dumping Info:");

            AddIfExists(output, Template.FrontendVersionField, section.FrontendVersion, 1);
            AddIfExists(output, Template.DumpingProgramField, section.DumpingProgram, 1);
            AddIfExists(output, Template.DumpingDateField, section.DumpingDate, 1);
            AddIfExists(output, Template.DumpingParametersField, section.DumpingParameters, 1);
            AddIfExists(output, Template.DumpingDriveManufacturer, section.Manufacturer, 1);
            AddIfExists(output, Template.DumpingDriveModel, section.Model, 1);
            AddIfExists(output, Template.DumpingDriveFirmware, section.Firmware, 1);
            AddIfExists(output, Template.ReportedDiscType, section.ReportedDiscType, 1);
            AddIfExists(output, Template.C2ErrorCount, section.C2ErrorsCount, 1);
        }

        #region Helpers

        /// <summary>
        /// Normalize whitespace for consistent output
        /// </summary>
        /// <param name="value">Value to normalize</param>
        /// <returns>Whitespace-normalized text</returns>
        internal static string? NormalizeWhitespace(string? value)
        {
            // Ignore null values
            if (value is null)
                return value;

            // Convert to tabs
#if NETCOREAPP
            value = value.Replace("<tab>", "\t", StringComparison.OrdinalIgnoreCase);
#else
            value = value.Replace("<tab>", "\t");
            value = value.Replace("<TAB>", "\t");
            value = value.Replace("<Tab>", "\t");
#endif
            value = value.Replace("  ", "\t");

            // Sanitize whitespace around tabs
            value = Regex.Replace(value, @"\s*\t\s*", "\t", RegexOptions.Compiled);

            return value;
        }

        /// <summary>
        /// Add the properly formatted key and value, if possible
        /// </summary>
        /// <param name="output">String builder representing the output</param>
        /// <param name="key">Name of the output key to write</param>
        /// <param name="value">Name of the output value to write</param>
        /// <param name="indent">Number of tabs to indent the line</param>
        private static void AddIfExists(StringBuilder output, string key, string? value, int indent)
        {
            // If there's no valid value to write
            if (value is null)
                return;

            string prefix = string.Empty;
            for (int i = 0; i < indent; i++)
            {
                prefix += "\t";
            }

            // Skip fields that need to keep internal whitespace intact
            if (key != Template.PVDField && key != Template.HeaderField && key != Template.CuesheetField)
                value = NormalizeWhitespace(value) ?? string.Empty;

            // If the value contains a newline
            value = value.Replace("\r\n", "\n");
#if NETCOREAPP || NETSTANDARD2_1_OR_GREATER
            if (value.Contains('\n'))
#else
            if (value.Contains("\n"))
#endif
            {
                output.AppendLine(prefix + key + ":"); output.AppendLine();
                string[] values = value.Split('\n');
                foreach (string val in values)
                {
                    output.AppendLine(val);
                }

                output.AppendLine();
            }

            // For all regular values
            else
            {
                output.AppendLine(prefix + key + ": " + value);
            }
        }

        /// <summary>
        /// Add the properly formatted key and value, if possible
        /// </summary>
        /// <param name="output">String builder representing the output</param>
        /// <param name="key">Name of the output key to write</param>
        /// <param name="value">Name of the output value to write</param>
        /// <param name="indent">Number of tabs to indent the line</param>
        private static void AddIfExists(StringBuilder output, string key, string?[]? value, int indent)
        {
            // If there's no valid value to write
            if (value is null || value.Length == 0)
                return;

            AddIfExists(output, key, string.Join(", ", value), indent);
        }

        /// <summary>
        /// Add the properly formatted key and value, if possible
        /// </summary>
        /// <param name="output">String builder representing the output</param>
        /// <param name="key">Name of the output key to write</param>
        /// <param name="value">Name of the output value to write</param>
        /// <param name="indent">Number of tabs to indent the line</param>
        private static void AddIfExists(StringBuilder output, string key, long? value, int indent)
        {
            // If there's no valid value to write
            if (value is null || value == default(long))
                return;

            string prefix = string.Empty;
            for (int i = 0; i < indent; i++)
            {
                prefix += "\t";
            }

            output.AppendLine(prefix + key + ": " + value);
        }

        /// <summary>
        /// Add the properly formatted key and value, if possible
        /// </summary>
        /// <param name="output">String builder representing the output</param>
        /// <param name="key">Name of the output key to write</param>
        /// <param name="value">Name of the output value to write</param>
        /// <param name="indent">Number of tabs to indent the line</param>
        private static void AddIfExists(StringBuilder output, string key, List<int>? value, int indent)
        {
            // If there's no valid value to write
            if (value is null || value.Count == 0)
                return;

            AddIfExists(output, key, string.Join(", ", [.. value.ConvertAll(o => o.ToString())]), indent);
        }

        /// <summary>
        /// Format a single site tag to string
        /// </summary>
        /// <param name="code">Site tag to format</param>
        /// <param name="value">String value to use</param>
        /// <returns>String-formatted tag and value</returns>
        internal static string FormatSiteTag(SiteCode code, string value)
        {
            // Do not format empty tags
            if (value.Length == 0)
                return string.Empty;

            string line = $"{code.Code ?? code.HTML}{(code.IsMultiLine ? "\n" : " ")}";

            // Special case for boolean fields
            if (code.IsBoolean)
            {
                if (value != true.ToString())
                    return string.Empty;

                return line.Trim();
            }

            return $"{line}{value}{(code.IsMultiLine ? "\n" : string.Empty)}";
        }

        /// <summary>
        /// Get the adjusted name of the media based on layers, if applicable
        /// </summary>
        /// <param name="mediaType">MediaType to get the proper name for</param>
        /// <param name="picIdentifier">PIC identifier string (BD only)</param>
        /// <param name="size">Size of the current media</param>
        /// <param name="layerbreak">First layerbreak value, as applicable</param>
        /// <param name="layerbreak2">Second layerbreak value, as applicable</param>
        /// <param name="layerbreak3">Third layerbreak value, as applicable</param>
        /// <returns>String representation of the media, including layer specification</returns>
        internal static string? GetFixedMediaType(PhysicalMediaType? mediaType,
            string? picIdentifier,
            long? size,
            long? layerbreak,
            long? layerbreak2,
            long? layerbreak3)
        {
            if (mediaType == PhysicalMediaType.DVD)
            {
                if (layerbreak != default && layerbreak != default(long))
                    return $"{mediaType.Name}-9";
                else
                    return $"{mediaType.Name}-5";
            }
            else if (mediaType == PhysicalMediaType.BluRay)
            {
                if (layerbreak3 != default && layerbreak3 != default(long))
                    return $"{mediaType.Name}-128";
                else if (layerbreak2 != default && layerbreak2 != default(long))
                    return $"{mediaType.Name}-100";
                else if (layerbreak != default && layerbreak != default(long) && picIdentifier == "BDU")
                    return $"{mediaType.Name}-66";
                else if (layerbreak != default && layerbreak != default(long) && size > 53_687_063_712)
                    return $"{mediaType.Name}-66";
                else if (layerbreak != default && layerbreak != default(long))
                    return $"{mediaType.Name}-50";
                else if (picIdentifier == "BDU")
                    return $"{mediaType.Name}-33";
                else if (size > 26_843_531_856)
                    return $"{mediaType.Name}-33";
                else
                    return $"{mediaType.Name}-25";
            }
            else if (mediaType == PhysicalMediaType.HDDVD)
            {
                if (layerbreak != default && layerbreak != default(long))
                    return $"{mediaType.Name}-DL";
                else
                    return $"{mediaType.Name}-SL";
            }
            else if (mediaType == PhysicalMediaType.UMD)
            {
                if (layerbreak != default && layerbreak != default(long))
                    return $"{mediaType.Name}-DL";
                else
                    return $"{mediaType.Name}-SL";
            }

            return mediaType?.Name;
        }

        /// <summary>
        /// Order comment code tags according to Redump requirements
        /// </summary>
        /// <returns>Ordered list of KeyValuePairs representing the tags and values</returns>
        internal static KeyValuePair<SiteCode, string>[] OrderCommentTags(Dictionary<SiteCode, string> tags)
        {
            // If the input is invalid, just return an empty set
            if (tags is null || tags.Count == 0)
                return [];

            // Loop through the ordered set of codes and add if needed
            var sorted = new List<KeyValuePair<SiteCode, string>>();
            foreach (var code in OrderedCommentCodes)
            {
                // Only add if it exists
                if (!tags.ContainsKey(code))
                    continue;

                // Get the tag value
                string value = tags[code];
                if (value.Length == 0)
                    continue;

                // Add to the set
                sorted.Add(new KeyValuePair<SiteCode, string>(code, value));
            }

            return [.. sorted];
        }

        /// <summary>
        /// Order content code tags according to Redump requirements
        /// </summary>
        /// <returns>Ordered list of KeyValuePairs representing the tags and values</returns>
        internal static KeyValuePair<SiteCode, string>[] OrderContentTags(Dictionary<SiteCode, string> tags)
        {
            // If the input is invalid, just return an empty set
            if (tags is null || tags.Count == 0)
                return [];

            // Loop through the ordered set of codes and add if needed
            var sorted = new List<KeyValuePair<SiteCode, string>>();
            foreach (var code in OrderedContentCodes)
            {
                // Only add if it exists
                if (!tags.ContainsKey(code))
                    continue;

                // Get the tag value
                string value = tags[code];
                if (value.Length == 0)
                    continue;

                // Add to the set
                sorted.Add(new KeyValuePair<SiteCode, string>(code, value));
            }

            return [.. sorted];
        }

        /// <summary>
        /// Make sure there aren't any instances of two blank lines in a row
        /// </summary>
        internal static string RemoveConsecutiveEmptyLines(string str)
        {
            str = Regex.Replace(str, @"(\r\n){2,}", "\r\n\r\n");
            return Regex.Replace(str, @"(\n){2,}", "\n\n");
        }

        #endregion
    }
}
