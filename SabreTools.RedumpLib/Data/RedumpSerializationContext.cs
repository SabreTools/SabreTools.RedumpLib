#if NET462_OR_GREATER || NETCOREAPP || NETSTANDARD2_0_OR_GREATER

using System.Collections.Generic;
using System.Net;
using System.Text.Json.Serialization;

namespace SabreTools.RedumpLib.Data
{
    /// <summary>
    /// Generic serialization context
    /// </summary>
    [JsonSerializable(typeof(CookieCollection))]
    [JsonSerializable(typeof(DiscResponse))]
    [JsonSerializable(typeof(List<int>))]
    [JsonSerializable(typeof(SubmissionInfo))]
    [JsonSourceGenerationOptions(WriteIndented = true)]
    internal partial class RedumpSerializationContext : JsonSerializerContext { }
}

#endif
