using System;
#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Endpoints
{
    public class Downloads
    {
        [JsonPropertyName("database")]
        public bool? Database { get; set; }

        [JsonPropertyName("pack")]
        public PackType? Pack { get; set; }

        [JsonPropertyName("system")]
        public PhysicalSystem? System { get; set; }

        /// <summary>
        /// Build a /downloads/ path URL
        /// </summary>
        /// <remarks>Also includes pack URLs, e.g. `/cues/`</remarks>
        public string BuildUrl()
        {
            // Handle pack downloads -- TODO: Separate into different endpoints
            if (Pack is not null)
            {
                var ub = new UriBuilder
                {
                    Scheme = "https",
                    Host = "redump.info",
                };

                string systemName = System?.Code ?? string.Empty;
                switch (Pack)
                {
                    case PackType.Cuesheets: ub.Path = $"cues/{systemName}"; break;
                    case PackType.Datfile: ub.Path = $"datfile/{systemName}"; break;
                    case PackType.Sbis: ub.Path = $"sbi/{systemName}"; break;
                    case PackType.BiosDatfile: ub.Path = $"bios/{systemName}"; break;
                    case PackType.ExtrasDatfile: ub.Path = $"extras/{systemName}"; break;

                    // Invalid
                    default: throw new ArgumentOutOfRangeException(nameof(Pack));
                }

                return ub.ToString();
            }

            // Otherwise, handle the default path
            else
            {
                var ub = new UriBuilder
                {
                    Scheme = "https",
                    Host = "redump.info",
                    Path = "downloads",
                };

                if (Database == true)
                    ub.Path += "/database";

                return ub.ToString();
            }
        }
    }
}
