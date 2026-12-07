using System;
#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Endpoints
{
    /// TODO: Handle submit path?
    public class Disc
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("subpath")]
        public DiscSubpath? Subpath { get; set; }

        /// <summary>
        /// Build a /disc/ path URL
        /// </summary>
        public string BuildUrl()
        {
            var ub = new UriBuilder
            {
                Scheme = "https",
                Host = "redump.info",
                Path = $"disc/{Math.Abs(Id)}",
            };

            switch (Subpath)
            {
                case DiscSubpath.Cuesheet:
                    ub.Path += "/cue";
                    break;
                case DiscSubpath.Edit:
                    ub.Path += "/edit";
                    break;
                case DiscSubpath.SBI:
                    ub.Path += "/sbi";
                    break;
                case DiscSubpath.LSD:
                    ub.Path += "/lsd";
                    break;
                case DiscSubpath.DMI:
                    ub.Path += "/dmi";
                    break;

                // History and null are invalid for a disc page
                case DiscSubpath.History:
                case null:
                default:
                    break;
            }

            return ub.ToString();
        }
    }
}
