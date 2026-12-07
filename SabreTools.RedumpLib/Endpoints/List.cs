using System;
#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Endpoints
{
    // TODO: Implement download and client extensions for these paths
    public class List
    {
        [JsonPropertyName("subpath")]
        public ListSubpath? Subpath { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("syscode")]
        public PhysicalSystem? System { get; set; }

        /// <summary>
        /// Build a /list/ path URL
        /// </summary>
        public string BuildUrl()
        {
            var ub = new UriBuilder
            {
                Scheme = "https",
                Host = "redump.info",
                Path = "list",
            };

            switch (Subpath)
            {
                case ListSubpath.Have:
                    ub.Path += "/have";
                    break;
                case ListSubpath.Cuesheets:
                    ub.Path += "/cues";
                    break;
                case ListSubpath.Datfile:
                    ub.Path += "/datfile";
                    break;

                // Nothing else is valid as a subpath
                default:
                    break;
            }

            ub.Path += $"/{Username}";
            if (System?.Code is not null)
                ub.Path += $"/{System.Code}";

            return ub.ToString();
        }
    }
}
