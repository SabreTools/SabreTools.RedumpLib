using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SabreTools.RedumpLib.Attributes;

namespace SabreTools.RedumpLib.Data
{
    /// <summary>
    /// Information pertaining to Redump systems
    /// </summary>
    public static class Extensions
    {
        #region Non-Enumerable

        /// <summary>
        /// Extract the size from XML hash data
        /// </summary>
        /// <param name="hashData">String representing the combined hash data</param>
        /// <returns>Extracted size on success, -1 on error</returns>
        public static long ExtractSizeFromHashData(string? hashData)
        {
            if (string.IsNullOrEmpty(hashData))
                return -1;

            var hashreg = new Regex(@"<rom name="".*?"" size=""(.*?)"" crc=""(.*?)"" md5=""(.*?)"" sha1=""(.*?)""", RegexOptions.Compiled);
            Match m = hashreg.Match(hashData);
            if (m.Success)
            {
                if (long.TryParse(m.Groups[1].Value, out long size))
                    return size;
            }

            // Everything else is a failure case
            return -1;
        }

        /// <summary>
        /// Adjust the disc type based on size and layerbreak information
        /// </summary>
        /// <param name="info">Existing SubmissionInfo object to fill</param>
        /// <returns>Corrected disc type, if possible</returns>
        public static void NormalizeDiscType(this SubmissionInfo info)
        {
            // If we have nothing valid, do nothing
            if (info.DiscIdentity.Media is null)
                return;

            // Some systems have limitations on media type when there's ambiguity
            var system = info.DiscIdentity.System;

#pragma warning disable IDE0010
            switch (info.DiscIdentity.Media)
            {
                case MediaType.DVD5:
                case MediaType.DVD9:
                    // 2-layer
                    if (info.DiscIdentifiers.Layerbreak1 != default)
                        info.DiscIdentity.Media = MediaType.DVD9;

                    // 1-layer
                    else
                        info.DiscIdentity.Media = MediaType.DVD5;

                    break;

                case MediaType.BD25:
                case MediaType.BD33:
                case MediaType.BD50:
                case MediaType.BD66:
                case MediaType.BD100:
                case MediaType.BD128:
                    // Extract the size from the hashes
                    long size = ExtractSizeFromHashData(info.DumpMetadata.Dat);

                    // 4-layer
                    if (info.DiscIdentifiers.Layerbreak3 != default)
                        info.DiscIdentity.Media = MediaType.BD128;

                    // 3-layer
                    else if (info.DiscIdentifiers.Layerbreak2 != default)
                        info.DiscIdentity.Media = MediaType.BD100;

                    // 2-layer
                    else if (info.DiscIdentifiers.Layerbreak1 != default && info.DumpMetadata.PICIdentifier == "BDU")
                        info.DiscIdentity.Media = MediaType.BD66;
                    else if (info.DiscIdentifiers.Layerbreak1 != default && size > 50_050_629_632)
                        info.DiscIdentity.Media = MediaType.BD66;
                    else if (info.DiscIdentifiers.Layerbreak1 != default && system == PhysicalSystem.SonyPlayStation5)
                        info.DiscIdentity.Media = MediaType.BD66;
                    else if (info.DiscIdentifiers.Layerbreak1 != default)
                        info.DiscIdentity.Media = MediaType.BD50;

                    // 1-layer
                    else if (info.DumpMetadata.PICIdentifier == "BDU")
                        info.DiscIdentity.Media = MediaType.BD33;
                    else if (size > 25_025_314_816)
                        info.DiscIdentity.Media = MediaType.BD33;
                    else if (system == PhysicalSystem.SonyPlayStation5)
                        info.DiscIdentity.Media = MediaType.BD33;
                    else
                        info.DiscIdentity.Media = MediaType.BD25;
                    break;

                case MediaType.HDDVDSL:
                case MediaType.HDDVDDL:
                    // 2-layer
                    if (info.DiscIdentifiers.Layerbreak1 != default)
                        info.DiscIdentity.Media = MediaType.HDDVDDL;

                    // 1-layer
                    else
                        info.DiscIdentity.Media = MediaType.HDDVDSL;
                    break;

                case MediaType.UMDSL:
                case MediaType.UMDDL:
                    // 2-layer
                    if (info.DiscIdentifiers.Layerbreak1 != default)
                        info.DiscIdentity.Media = MediaType.UMDDL;

                    // 1-layer
                    else
                        info.DiscIdentity.Media = MediaType.UMDSL;

                    break;

                // All other disc types are not processed
                default:
                    break;
            }
#pragma warning restore IDE0010
        }

        #endregion

        #region Cross-Enumeration

        /// <summary>
        /// Convert currently known Redump disc types to master list of all media types
        /// </summary>
        /// <param name="discType">DiscType value to check</param>
        /// <returns>MediaType if possible, null on error</returns>
        public static PhysicalMediaType? ToPhysicalMediaType(this MediaType? discType)
        {
            // Explicitly return null for the NONE case
            if (discType == MediaType.NONE)
                return null;

            // Find the first physical media type that can map to the site media type
            return Array.Find(PhysicalMediaType.AllMediaTypes,
                m => Array.Exists(m.MappedMediaTypes, t => t == discType));
        }

        #endregion

        #region Disc Category

        /// <summary>
        /// Get the Redump longnames for each known category
        /// </summary>
        public static string? LongName(this DiscCategory discCategory)
            => ((DiscCategory?)discCategory).LongName();

        /// <summary>
        /// Get the Redump longnames for each known category
        /// </summary>
        public static string? LongName(this DiscCategory? discCategory)
            => discCategory is null ? null : AttributeHelper<DiscCategory>.GetHumanReadableAttribute(discCategory.Value)?.LongName;

        /// <summary>
        /// Get the Category enum value for a given string
        /// </summary>
        /// <param name="discCategory">String value to convert</param>
        /// <returns>Category represented by the string, if possible</returns>
        public static DiscCategory? ToDiscCategory(this string? discCategory)
        {
            // No value means no match
            if (discCategory is null || discCategory.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var discCategories = Enum.GetValues<DiscCategory>();
#else
            var discCategories = (DiscCategory[])Enum.GetValues(typeof(DiscCategory));
#endif
            var longNames = Array.ConvertAll(discCategories, dc => dc.LongName());

            // Check long names
            int index = Array.FindIndex(longNames, dc => discCategory.Equals(dc, StringComparison.InvariantCultureIgnoreCase)
                || discCategory.Equals(dc?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return discCategories[index];

            return null;
        }

        #endregion

        #region Disc Tag

        /// <summary>
        /// Get the Redump longnames for each known tag
        /// </summary>
        public static string? LongName(this DiscTag discTag)
            => ((DiscTag?)discTag).LongName();

        /// <summary>
        /// Get the Redump longnames for each known tag
        /// </summary>
        public static string? LongName(this DiscTag? discTag)
            => discTag is null ? null : AttributeHelper<DiscTag>.GetHumanReadableAttribute(discTag.Value)?.LongName;

        /// <summary>
        /// Get the DiscTag enum value for a given string
        /// </summary>
        /// <param name="discTag">String value to convert</param>
        /// <returns>DiscTag represented by the string, if possible</returns>
        public static DiscTag? ToDiscTag(this string? discTag)
        {
            // No value means no match
            if (discTag is null || discTag.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var discTags = Enum.GetValues<DiscTag>();
#else
            var discTags = (DiscTag[])Enum.GetValues(typeof(DiscTag));
#endif
            var longNames = Array.ConvertAll(discTags, dt => dt.LongName());

            // Check long names
            int index = Array.FindIndex(longNames, dt => discTag.Equals(dt, StringComparison.InvariantCultureIgnoreCase)
                || discTag.Equals(dt?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return discTags[index];

            return null;
        }

        #endregion

        #region Dump Status

        /// <summary>
        /// Get the human readable name for a DumpStatus
        /// </summary>
        /// <param name="dumpStatus"></param>
        /// <returns></returns>
        public static string? LongName(this DumpStatus dumpStatus)
            => AttributeHelper<DumpStatus>.GetHumanReadableAttribute(dumpStatus)?.LongName;

        /// <summary>
        /// Get the human readable name for a DumpStatus
        /// </summary>
        /// <param name="dumpStatus"></param>
        /// <returns></returns>
        public static string? LongName(this DumpStatus? dumpStatus)
            => dumpStatus is null ? null : AttributeHelper<DumpStatus>.GetHumanReadableAttribute(dumpStatus.Value)?.LongName;

        /// <summary>
        /// Get the URL path part for a DumpStatus
        /// </summary>
        /// <param name="dumpStatus"></param>
        /// <returns></returns>
        public static string? ShortName(this DumpStatus dumpStatus)
            => AttributeHelper<DumpStatus>.GetHumanReadableAttribute(dumpStatus)?.ShortName;

        /// <summary>
        /// Get the URL path part for a DumpStatus
        /// </summary>
        /// <param name="dumpStatus"></param>
        /// <returns></returns>
        public static string? ShortName(this DumpStatus? dumpStatus)
            => dumpStatus is null ? null : AttributeHelper<DumpStatus>.GetHumanReadableAttribute(dumpStatus.Value)?.ShortName;

        /// <summary>
        /// Get the Region enum value for a given string
        /// </summary>
        /// <param name="dumpStatus">String value to convert</param>
        /// <returns>Region represented by the string, if possible</returns>
        public static DumpStatus? ToDumpStatus(this string? dumpStatus)
        {
            // No value means no match
            if (dumpStatus is null || dumpStatus.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var dumpStatuses = Enum.GetValues<DumpStatus>();
#else
            var dumpStatuses = (DumpStatus[])Enum.GetValues(typeof(DumpStatus));
#endif
            var shortNames = Array.ConvertAll(dumpStatuses, ds => ds.ShortName());
            var longNames = Array.ConvertAll(dumpStatuses, ds => ds.LongName());

            // Check short names
            int index = Array.FindIndex(shortNames, ds => dumpStatus.Equals(ds, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return dumpStatuses[index];

            // Check long names
            index = Array.FindIndex(longNames, ds => dumpStatus.Equals(ds, StringComparison.InvariantCultureIgnoreCase)
                || dumpStatus.Equals(ds?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return dumpStatuses[index];

            // Check numeric values
            if (int.TryParse(dumpStatus, out int dumpStatusInt) && Enum.IsDefined(typeof(DumpStatus), dumpStatusInt))
                return (DumpStatus)dumpStatusInt;

            return null;
        }

        #endregion

        #region Language Code

        /// <summary>
        /// Get the LanguageCode value for a given string
        /// </summary>
        /// <param name="lang">String value to convert</param>
        /// <returns>Language represented by the string, if possible</returns>
        public static LanguageCode? ToLanguageCode(this string? lang)
        {
            // No value means no match
            if (lang is null || lang.Length == 0)
                return null;

            var languages = LanguageCode.AllLanguages;

            // Check ISO 639-1 codes
            int index = Array.FindIndex(languages, l => lang.Equals(l.TwoLetterCode, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return languages[index];

            // Check standard ISO 639-2 codes
            index = Array.FindIndex(languages, l => lang.Equals(l.ThreeLetterCode, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return languages[index];

            // Check alternate ISO 639-2 codes
            index = Array.FindIndex(languages, l => lang.Equals(l.ThreeLetterCodeAlt, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return languages[index];

            return null;
        }

        #endregion

        #region Media Type

        /// <summary>
        /// Get the Redump longnames for each known media type
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public static string? LongName(this MediaType mediaType)
            => ((MediaType?)mediaType).LongName();

        /// <summary>
        /// Get the Redump longnames for each known media type
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public static string? LongName(this MediaType? mediaType)
            => mediaType is null ? null : AttributeHelper<MediaType>.GetHumanReadableAttribute(mediaType.Value)?.LongName;

        /// <summary>
        /// Get the Redump shortnames for each known media type
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public static string? ShortName(this MediaType mediaType)
            => AttributeHelper<MediaType>.GetHumanReadableAttribute(mediaType)?.ShortName;

        /// <summary>
        /// Get the Redump shortnames for each known media type
        /// </summary>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public static string? ShortName(this MediaType? mediaType)
            => mediaType is null ? null : AttributeHelper<MediaType>.GetHumanReadableAttribute(mediaType.Value)?.ShortName;

        /// <summary>
        /// Get the MediaType enum value for a given string
        /// </summary>
        /// <param name="mediaType">String value to convert</param>
        /// <returns>MediaType represented by the string, if possible</returns>
        public static MediaType? ToMediaType(this string? mediaType)
        {
            // No value means no match
            if (mediaType is null || mediaType.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var mediaTypes = Enum.GetValues<MediaType>();
#else
            var mediaTypes = (MediaType[])Enum.GetValues(typeof(MediaType));
#endif
            var shortNames = Array.ConvertAll(mediaTypes, mt => mt.ShortName());
            var longNames = Array.ConvertAll(mediaTypes, mt => mt.LongName());

            // Check short names
            int index = Array.FindIndex(shortNames, mt => mediaType.Equals(mt, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return mediaTypes[index];

            // Check long names
            index = Array.FindIndex(longNames, mt => mediaType.Equals(mt, StringComparison.InvariantCultureIgnoreCase)
                || mediaType.Equals(mt?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase)
                || mediaType.Equals(mt?.Replace("-", string.Empty), StringComparison.InvariantCultureIgnoreCase)
                || mediaType.Equals(mt?.Replace(" ", string.Empty)?.Replace("-", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return mediaTypes[index];

            // Check numeric values
            if (int.TryParse(mediaType, out int mediaTypeInt) && Enum.IsDefined(typeof(MediaType), mediaTypeInt))
                return (MediaType)mediaTypeInt;

            // Special cases
            return mediaType.ToLowerInvariant() switch
            {
                "bd"
                    or "bdrom"
                    or "bd-rom"
                    or "bluray"
                    or "blu-ray" => MediaType.BD25,
                "cdrom"
                    or "cd-rom" => MediaType.CD,
                "dvd"
                    or "dvd-rom" => MediaType.DVD5,
                "gc" => MediaType.NintendoGameCubeGameDisc,
                "gd" => MediaType.GDROM,
                "hddvd"
                    or "hd-dvd" => MediaType.HDDVDSL,
                "umd" => MediaType.UMDSL,
                "wii" => MediaType.NintendoWiiOpticalDiscSL,

                _ => null,
            };
        }

        #endregion

        #region Physical Media Type

        /// <summary>
        /// List all media types with their short usable names
        /// </summary>
        public static List<string> ListMediaTypes()
        {
            var knownMediaTypes = Array.FindAll(PhysicalMediaType.AllMediaTypes, s => s.Available);
            Array.Sort(knownMediaTypes, (x, y) => x.Name.CompareTo(y.Name));
            return [.. Array.ConvertAll(knownMediaTypes, val => $"{val.Code} - {val.Name}")];
        }

        /// <summary>
        /// Get the PhysicalMediaType enum value for a given string
        /// </summary>
        /// <param name="physicalMediaType">String value to convert</param>
        /// <returns>PhysicalMediaType represented by the string, if possible</returns>
        public static PhysicalMediaType? ToPhysicalMediaType(this string? physicalMediaType)
        {
            // No value means no match
            if (physicalMediaType is null || physicalMediaType.Length == 0)
                return null;

            // Check short names
            int index = Array.FindIndex(PhysicalMediaType.AllMediaTypes, pmt => physicalMediaType.Equals(pmt.Code, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return PhysicalMediaType.AllMediaTypes[index];

            // Check long names
            index = Array.FindIndex(PhysicalMediaType.AllMediaTypes, pmt => physicalMediaType.Equals(pmt.Name, StringComparison.InvariantCultureIgnoreCase)
                || physicalMediaType.Equals(pmt.Name.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return PhysicalMediaType.AllMediaTypes[index];

            return null;
        }

        #endregion

        #region Physical System

        /// <summary>
        /// Determine if a system is okay if it's not detected by Windows
        /// </summary>
        /// <param name="physicalSystem">PhysicalSystem value to check</param>
        /// <returns>True if Windows show see a disc when dumping, false otherwise</returns>
        public static bool DetectedByWindows(this PhysicalSystem? physicalSystem)
        {
            // Disc-Based Consoles
            if (physicalSystem == PhysicalSystem.AppleBandaiPippin)
                return false;
            else if (physicalSystem == PhysicalSystem.AtariJaguarCDInteractiveMultimediaSystem)
                return false;
            else if (physicalSystem == PhysicalSystem.BandaiPlaydiaQuickInteractiveSystem)
                return false;
            else if (physicalSystem == PhysicalSystem.HasbroVideoNow)
                return false;
            else if (physicalSystem == PhysicalSystem.HasbroVideoNowColor)
                return false;
            else if (physicalSystem == PhysicalSystem.HasbroVideoNowJr)
                return false;
            else if (physicalSystem == PhysicalSystem.HasbroVideoNowXP)
                return false;
            else if (physicalSystem == PhysicalSystem.NintendoGameCube)
                return false;
            else if (physicalSystem == PhysicalSystem.NintendoWii)
                return false;
            else if (physicalSystem == PhysicalSystem.NintendoWiiU)
                return false;
            else if (physicalSystem == PhysicalSystem.Panasonic3DOInteractiveMultiplayer)
                return false;
            else if (physicalSystem == PhysicalSystem.PhilipsCDi)
                return false;
            else if (physicalSystem == PhysicalSystem.PioneerLaserActive)
                return false;
            else if (physicalSystem == PhysicalSystem.MarkerDiscBasedConsoleEnd)
                return false;

            // Computers
            if (physicalSystem == PhysicalSystem.AppleMacintosh)
                return false;
            else if (physicalSystem == PhysicalSystem.MarkerComputerEnd)
                return false;

            // Arcade
            if (physicalSystem == PhysicalSystem.AmericanLaserGames3DO)
                return false;
            else if (physicalSystem == PhysicalSystem.Atari3DO)
                return false;
            else if (physicalSystem == PhysicalSystem.NewJatreCDi)
                return false;
            else if (physicalSystem == PhysicalSystem.PanasonicM2)
                return false;
            else if (physicalSystem == PhysicalSystem.MarkerArcadeEnd)
                return false;

            // Other
            if (physicalSystem == PhysicalSystem.DatelPlayStationCheatDeviceUpdates)
                return false;
            else if (physicalSystem == PhysicalSystem.SuperAudioCD)
                return false;
            else if (physicalSystem == PhysicalSystem.MarkerOtherEnd)
                return false;
            else if (physicalSystem == null)
                return false;

            return true;
        }

        /// <summary>
        /// Determine if a system is considered XGD
        /// </summary>
        /// <param name="physicalSystem">PhysicalSystem value to check</param>
        /// <returns>True if the system is XGD, false otherwise</returns>
        public static bool IsXGD(this PhysicalSystem? physicalSystem)
        {
            if (physicalSystem == PhysicalSystem.MicrosoftXbox)
                return true;
            else if (physicalSystem == PhysicalSystem.MicrosoftXbox360)
                return true;
            else if (physicalSystem == PhysicalSystem.MicrosoftXboxOne)
                return true;
            else if (physicalSystem == PhysicalSystem.MicrosoftXboxSeriesXS)
                return true;

            return false;
        }

        /// <summary>
        /// List all systems with their short usable names
        /// </summary>
        public static List<string> ListSystems()
        {
            var knownSystems = Array.FindAll(PhysicalSystem.AllSystems, s => !s.IsMarker && s.Category != SystemCategory.NONE);
            Array.Sort(knownSystems, (x, y) => x.Name.CompareTo(y.Name));
            return [.. Array.ConvertAll(knownSystems, val => $"{val.Code} - {val.Name}")];
        }

        /// <summary>
        /// Get the PhysicalSystem enum value for a given string
        /// </summary>
        /// <param name="physicalSystem">String value to convert</param>
        /// <returns>PhysicalSystem represented by the string, if possible</returns>
        public static PhysicalSystem? ToPhysicalSystem(this string? physicalSystem)
        {
            // No value means no match
            if (physicalSystem is null || physicalSystem.Length == 0)
                return null;

            // Check codes
            int index = Array.FindIndex(PhysicalSystem.AllSystems, s => physicalSystem.Equals(s.Code, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return PhysicalSystem.AllSystems[index];

            // Check names
            index = Array.FindIndex(PhysicalSystem.AllSystems, s => physicalSystem.Equals(s.Name, StringComparison.InvariantCultureIgnoreCase)
                || physicalSystem.Equals(s.Name.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return PhysicalSystem.AllSystems[index];

            return null;
        }

        #endregion

        #region Region Code

        /// <summary>
        /// Get the RegionCode value for a given string
        /// </summary>
        /// <param name="regionCode">String value to convert</param>
        /// <returns>Region represented by the string, if possible</returns>
        public static RegionCode? ToRegionCode(this string? regionCode)
        {
            // No value means no match
            if (regionCode is null || regionCode.Length == 0)
                return null;

            // Check short names
            int index = Array.FindIndex(RegionCode.AllRegions, rc => regionCode.Equals(rc.Code, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return RegionCode.AllRegions[index];

            // Check long names
            index = Array.FindIndex(RegionCode.AllRegions, rc => regionCode.Equals(rc.Name, StringComparison.InvariantCultureIgnoreCase)
                || regionCode.Equals(rc.Name.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return RegionCode.AllRegions[index];

            return null;
        }

        #endregion

        #region Site Code

        /// <summary>
        /// List all site codes with their short usable names
        /// </summary>
        public static List<string> ListSiteCodes()
        {
            var siteCodes = new List<string>();

            foreach (var val in SiteCode.AllSiteCodes)
            {
                string longName = val.HTML.TrimEnd(':');

                // Invalid codes should be skipped
                if (longName is null)
                    continue;

                // Handle site tags
                string siteCode;
                if (val.Code is null)
                    siteCode = "***".PadRight(16, ' ');
                else
                    siteCode = val.Code.PadRight(16, ' ');

                // Handle expanded tags
                siteCode += longName.PadRight(32, ' ');

                // Include special indicators, if necessary
                var additionalInfo = new List<string>();
                if (val.IsCommentCode)
                    additionalInfo.Add("Comment Field");
                if (val.IsContentCode)
                    additionalInfo.Add("Content Field");
                if (val.IsMultiLine)
                    additionalInfo.Add("Multiline");
                if (additionalInfo.Count > 0)
                    siteCode += $"[{string.Join(", ", [.. additionalInfo])}]";

                // Add the formatted site code
                siteCodes.Add(siteCode);
            }

            return siteCodes;
        }

        #endregion

        #region Sort Category

        /// <summary>
        /// Get the human readable name for a SortCategory
        /// </summary>
        /// <param name="sortCategory"></param>
        /// <returns></returns>
        public static string? LongName(this SortCategory sortCategory)
            => AttributeHelper<SortCategory>.GetHumanReadableAttribute(sortCategory)?.LongName;

        /// <summary>
        /// Get the human readable name for a SortCategory
        /// </summary>
        /// <param name="sortCategory"></param>
        /// <returns></returns>
        public static string? LongName(this SortCategory? sortCategory)
            => sortCategory is null ? null : AttributeHelper<SortCategory>.GetHumanReadableAttribute(sortCategory.Value)?.LongName;

        /// <summary>
        /// Get the URL path part for a SortCategory
        /// </summary>
        /// <param name="sortCategory"></param>
        /// <returns></returns>
        public static string? ShortName(this SortCategory sortCategory)
            => AttributeHelper<SortCategory>.GetHumanReadableAttribute(sortCategory)?.ShortName;

        /// <summary>
        /// Get the URL path part for a SortCategory
        /// </summary>
        /// <param name="sortCategory"></param>
        /// <returns></returns>
        public static string? ShortName(this SortCategory? sortCategory)
            => sortCategory is null ? null : AttributeHelper<SortCategory>.GetHumanReadableAttribute(sortCategory.Value)?.ShortName;

        /// <summary>
        /// Get the Region enum value for a given string
        /// </summary>
        /// <param name="sortCategory">String value to convert</param>
        /// <returns>Region represented by the string, if possible</returns>
        public static SortCategory? ToSortCategory(this string? sortCategory)
        {
            // No value means no match
            if (sortCategory is null || sortCategory.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var sortCategories = Enum.GetValues<SortCategory>();
#else
            var sortCategories = (SortCategory[])Enum.GetValues(typeof(SortCategory));
#endif
            var shortNames = Array.ConvertAll(sortCategories, sc => sc.ShortName());
            var longNames = Array.ConvertAll(sortCategories, sc => sc.LongName());

            // Check short names
            int index = Array.FindIndex(shortNames, sc => sortCategory.Equals(sc, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return sortCategories[index];

            // Check long names
            index = Array.FindIndex(longNames, sc => sortCategory.Equals(sc, StringComparison.InvariantCultureIgnoreCase)
                || sortCategory.Equals(sc?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return sortCategories[index];

            return null;
        }

        #endregion

        #region Sort Direction

        /// <summary>
        /// Get the human readable name for a SortDirection
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        public static string? LongName(this SortDirection sortDirection)
            => AttributeHelper<SortDirection>.GetHumanReadableAttribute(sortDirection)?.LongName;

        /// <summary>
        /// Get the human readable name for a SortDirection
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        public static string? LongName(this SortDirection? sortDirection)
            => sortDirection is null ? null : AttributeHelper<SortDirection>.GetHumanReadableAttribute(sortDirection.Value)?.LongName;

        /// <summary>
        /// Get the URL path part for a SortDirection
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        public static string? ShortName(this SortDirection sortDirection)
            => AttributeHelper<SortDirection>.GetHumanReadableAttribute(sortDirection)?.ShortName;

        /// <summary>
        /// Get the URL path part for a SortDirection
        /// </summary>
        /// <param name="sortDirection"></param>
        /// <returns></returns>
        public static string? ShortName(this SortDirection? sortDirection)
            => sortDirection is null ? null : AttributeHelper<SortDirection>.GetHumanReadableAttribute(sortDirection.Value)?.ShortName;

        /// <summary>
        /// Get the Region enum value for a given string
        /// </summary>
        /// <param name="sortDirection">String value to convert</param>
        /// <returns>Region represented by the string, if possible</returns>
        public static SortDirection? ToSortDirection(this string? sortDirection)
        {
            // No value means no match
            if (sortDirection is null || sortDirection.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var sortDirections = Enum.GetValues<SortDirection>();
#else
            var sortDirections = (SortDirection[])Enum.GetValues(typeof(SortDirection));
#endif
            var shortNames = Array.ConvertAll(sortDirections, sd => sd.ShortName());
            var longNames = Array.ConvertAll(sortDirections, sd => sd.LongName());

            // Check short names
            int index = Array.FindIndex(shortNames, sd => sortDirection.Equals(sd, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return sortDirections[index];

            // Check long names
            index = Array.FindIndex(longNames, sd => sortDirection.Equals(sd, StringComparison.InvariantCultureIgnoreCase)
                || sortDirection.Equals(sd?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return sortDirections[index];

            return null;
        }

        #endregion

        #region Submission Type

        /// <summary>
        /// Get the human readable name for a SubmissionType
        /// </summary>
        /// <param name="submissionType"></param>
        /// <returns></returns>
        public static string? LongName(this SubmissionType submissionType)
            => AttributeHelper<SubmissionType>.GetHumanReadableAttribute(submissionType)?.LongName;

        /// <summary>
        /// Get the human readable name for a SubmissionType
        /// </summary>
        /// <param name="submissionType"></param>
        /// <returns></returns>
        public static string? LongName(this SubmissionType? submissionType)
            => submissionType is null ? null : AttributeHelper<SubmissionType>.GetHumanReadableAttribute(submissionType.Value)?.LongName;

        /// <summary>
        /// Get the URL path part for a SubmissionType
        /// </summary>
        /// <param name="submissionType"></param>
        /// <returns></returns>
        public static string? ShortName(this SubmissionType submissionType)
            => AttributeHelper<SubmissionType>.GetHumanReadableAttribute(submissionType)?.ShortName;

        /// <summary>
        /// Get the URL path part for a SubmissionType
        /// </summary>
        /// <param name="submissionType"></param>
        /// <returns></returns>
        public static string? ShortName(this SubmissionType? submissionType)
            => submissionType is null ? null : AttributeHelper<SubmissionType>.GetHumanReadableAttribute(submissionType.Value)?.ShortName;

        /// <summary>
        /// Get the Region enum value for a given string
        /// </summary>
        /// <param name="sortDirection">String value to convert</param>
        /// <returns>Region represented by the string, if possible</returns>
        public static SubmissionType? ToSubmissionType(this string? sortDirection)
        {
            // No value means no match
            if (sortDirection is null || sortDirection.Length == 0)
                return null;

            // Cache all enum and string values
#if NET5_0_OR_GREATER
            var submissionTypes = Enum.GetValues<SubmissionType>();
#else
            var submissionTypes = (SubmissionType[])Enum.GetValues(typeof(SubmissionType));
#endif
            var shortNames = Array.ConvertAll(submissionTypes, st => st.ShortName());
            var longNames = Array.ConvertAll(submissionTypes, st => st.LongName());

            // Check short names
            int index = Array.FindIndex(shortNames, st => sortDirection.Equals(st, StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return submissionTypes[index];

            // Check long names
            index = Array.FindIndex(longNames, st => sortDirection.Equals(st, StringComparison.InvariantCultureIgnoreCase)
                || sortDirection.Equals(st?.Replace(" ", string.Empty), StringComparison.InvariantCultureIgnoreCase));
            if (index > -1)
                return submissionTypes[index];

            return null;
        }

        #endregion

        #region System Category

        /// <summary>
        /// Get the string representation of the system category
        /// </summary>
        /// <param name="systemCategory"></param>
        /// <returns></returns>
        public static string? LongName(this SystemCategory? systemCategory)
            => systemCategory is null ? null : AttributeHelper<SystemCategory>.GetHumanReadableAttribute(systemCategory.Value)?.LongName;

        #endregion

        #region Yes/No

        /// <summary>
        /// Get the string representation of the YesNo value
        /// </summary>
        /// <param name="yesno"></param>
        /// <returns></returns>
        public static string LongName(this YesNo? yesno)
        {
            return yesno switch
            {
                YesNo.NULL => "Yes/No",
                YesNo.No => "No",
                YesNo.Yes => "Yes",
                _ => "Yes/No",
            };
        }

        /// <summary>
        /// Get the YesNo enum value for a given nullable boolean
        /// </summary>
        /// <param name="yesno">Nullable boolean value to convert</param>
        /// <returns>YesNo represented by the nullable boolean, if possible</returns>
        public static YesNo ToYesNo(this bool yesno)
        {
            return yesno switch
            {
                false => YesNo.No,
                true => YesNo.Yes,
            };
        }

        /// <summary>
        /// Get the YesNo enum value for a given nullable boolean
        /// </summary>
        /// <param name="yesno">Nullable boolean value to convert</param>
        /// <returns>YesNo represented by the nullable boolean, if possible</returns>
        public static YesNo? ToYesNo(this bool? yesno)
        {
            return yesno switch
            {
                false => YesNo.No,
                true => YesNo.Yes,
                _ => YesNo.NULL,
            };
        }

        /// <summary>
        /// Get the YesNo enum value for a given string
        /// </summary>
        /// <param name="yesno">String value to convert</param>
        /// <returns>YesNo represented by the string, if possible</returns>
        public static YesNo? ToYesNo(this string? yesno)
        {
            return (yesno?.ToLowerInvariant()) switch
            {
                "no" or "false" => YesNo.No,
                "yes" or "true" => YesNo.Yes,
                _ => YesNo.NULL,
            };
        }

        #endregion
    }
}
