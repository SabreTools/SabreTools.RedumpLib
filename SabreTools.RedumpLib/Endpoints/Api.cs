using System;
#if NET20 || NET35 || NET40 || NET452
using JsonPropertyNameAttribute = Newtonsoft.Json.JsonPropertyAttribute;
#else
using System.Text.Json.Serialization;
#endif
using SabreTools.RedumpLib.Data;

namespace SabreTools.RedumpLib.Endpoints
{
    public class Api
    {
        [JsonPropertyName("subpath")]
        public ApiSubpath? Subpath { get; set; }

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("crc32")]
        public string? Crc32 { get; set; }

        [JsonPropertyName("md5")]
        public string? Md5 { get; set; }

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }

        /// <summary>
        /// Build a /disc/ path URL
        /// </summary>
        public string BuildUrl()
        {
            var ub = new UriBuilder
            {
                Scheme = "https",
                Host = "redump.info",
                Path = "api",
            };

            // `disc` endpoint returns JSON-encoded data
            if (Subpath == ApiSubpath.Disc)
            {
                ub.Path += "/disc";
                ub.Query = $"id={Math.Abs(Id)}";
            }

            // `discs` returns a JSON array of disc IDs
            else if (Subpath == ApiSubpath.Discs)
            {
                ub.Path += "/discs";
                if (Sha1 is not null)
                    ub.Query = $"sha1={Sha1}";
                else if (Md5 is not null)
                    ub.Query = $"md5={Md5}";
                else if (Crc32 is not null)
                    ub.Query = $"crc32={Crc32}";
            }

            return ub.ToString();
        }
    }
}
