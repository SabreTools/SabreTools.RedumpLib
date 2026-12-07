using System;

namespace SabreTools.RedumpLib.Endpoints
{
    public class About
    {
        /// <summary>
        /// Build a /about/ path URL
        /// </summary>
        public string BuildUrl()
        {
            var ub = new UriBuilder
            {
                Scheme = "https",
                Host = "redump.info",
                Path = "about",
            };

            return ub.ToString();
        }
    }
}
