

namespace OEmbed.Core;

#if NET481
using System.IO;
#endif

using System.Net;

#if NET10_0_OR_GREATER
using System.Net.Http;
using System.Diagnostics.CodeAnalysis;
#endif
using System.Runtime.Caching;
using System.Text.Json;

using global::OEmbed.Core.Interfaces;

/// <summary>
/// Class OEmbed.
/// Implements the <see cref="IOEmbed" />
/// </summary>
/// <seealso cref="IOEmbed" />
public class OEmbed : IOEmbed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OEmbed"/> class.
    /// </summary>
    public OEmbed() : this(new Options())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OEmbed"/> class.
    /// </summary>
    /// <param name="options">The options.</param>
    public OEmbed(Options options)
    {
        this.Providers = ProviderList.GetProviders();

        this._options = options ?? new Options();
    }

    private static string BuildUserAgent()
    {
        var type = typeof(OEmbed);
        var assemblyName = type.Assembly.GetName();

        return $"{type.Namespace}/{assemblyName.Version.Major}.{assemblyName.Version.Minor}";
    }

#if NET481
    private static readonly string _userAgent = BuildUserAgent();
#endif

#if NET10_0_OR_GREATER
    // Shared for the lifetime of the process, matching the officially recommended HttpClient usage pattern -
    // avoids one HttpClient (and its own socket pool) being created per OEmbed instance/DI scope and never disposed.
    private static readonly HttpClient SharedHttpClient = CreateHttpClient(null);

    private readonly HttpClient _httpClient = SharedHttpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="OEmbed"/> class that sends its requests through
    /// the given <paramref name="handler"/>. Intended for tests.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="handler">The HTTP message handler.</param>
    internal OEmbed(Options options, HttpMessageHandler handler) : this(options)
    {
        this._httpClient = CreateHttpClient(handler);
    }

    private static HttpClient CreateHttpClient(HttpMessageHandler handler)
    {
        var client = handler is null ? new HttpClient() : new HttpClient(handler);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(BuildUserAgent());
        return client;
    }
#endif

    private readonly Options _options;

    private static readonly MemoryCache Cache = MemoryCache.Default;

    /// <summary>
    /// Provider responses are not always strict JSON: property names in a different case,
    /// comments and trailing commas are accepted (as before with Newtonsoft.Json).
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>
    /// Reads the oEmbed JSON of a provider.
    /// </summary>
    /// <param name="content">The JSON.</param>
    /// <returns>The response, or <c>null</c> if the content is empty.</returns>
    internal static Response ParseResponse(string content)
    {
        return string.IsNullOrWhiteSpace(content) ? null : JsonSerializer.Deserialize<Response>(content, JsonOptions);
    }

    /// <summary>
    /// Gets or sets the providers.
    /// </summary>
    /// <value>The providers.</value>
    public List<Provider> Providers { get; set; }

    /// <summary>
    /// Check if url matches any Provider Host address
    /// </summary>
    /// <param name="url">The URL.</param>
    /// <returns><c>true</c> if this instance can embed the specified URL; otherwise, <c>false</c>.</returns>
    public bool CanEmbed(string url) => this.CanEmbed(new Uri(url));

    /// <summary>
    /// Check if url matches any Provider Host address
    /// </summary>
    /// <param name="uri">The URI.</param>
    /// <returns><c>true</c> if this instance can embed the specified URI; otherwise, <c>false</c>.</returns>
    public bool CanEmbed(Uri uri)
    {
        return this.Providers.Exists(p => p.CanHandleUrl(uri));
    }

#if NET481
    /// <summary>
    /// Embeds the specified URL.
    /// </summary>
    /// <param name="url">The URL.</param>
    /// <param name="hostUrl">The host URL.</param>
    /// <returns>Response.</returns>
    public Response Embed(string url, string hostUrl = null)
    {
        if (!IsValidUrl(url))
        {
            return null;
        }

        var uri = new Uri(url);

        var provider = Providers.Find(p => p.CanHandleUrl(uri));

        var match = provider?.MatchScheme(uri);

        if (match is null || !match.Success)
        {
            return null;
        }

        if (this._options.EnableCache && Cache.Contains(url))
        {
            return (Response)Cache.Get(url);
        }

        return string.IsNullOrEmpty(provider.Endpoint) ? provider.GetHtml(provider, match, url, hostUrl) : this.GetJson(provider, url);
    }
#endif

#if NET10_0_OR_GREATER
    /// <summary>
    /// Embeds the specified URL.
    /// </summary>
    /// <param name="url">The URL.</param>
    /// <param name="hostUrl">The host URL.</param>
    /// <returns>Response.</returns>
    public async Task<Response> EmbedAsync(string url, string hostUrl = null)
    {
        if (!IsValidUrl(url))
        {
            return null;
        }

        var uri = new Uri(url);

        var provider = this.Providers.Find(p => p.CanHandleUrl(uri));

        var match = provider?.MatchScheme(uri);

        if (match is null || !match.Success)
        {
            return null;
        }

        if (this._options.EnableCache && Cache.Contains(url))
        {
            return (Response)Cache.Get(url);
        }

        return string.IsNullOrEmpty(provider.Endpoint)
                   ? provider.GetHtml(provider, match, url, hostUrl)
                   : await this.GetJsonAsync(provider, url);
    }

#endif

#if NET481
    /// <summary>
    /// Get the oEmbed JSON
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="url">The URL.</param>
    /// <returns>Returns the JSON Response</returns>
    private Response GetJson(Provider provider, string url)
    {
        var endpoint = $"{provider.Endpoint}?url={WebUtility.UrlEncode(url)}&format=json";

        var webRequest = (HttpWebRequest)WebRequest.Create(endpoint);

        webRequest.UserAgent = _userAgent;

        try
        {
            var webResponse = (HttpWebResponse)webRequest.GetResponse();

            var responseStream = webResponse.GetResponseStream();

            if (responseStream == null)
            {
                return null;
            }

            var streamReader = new StreamReader(responseStream);

            var content = streamReader.ReadToEnd();

            var response = ParseResponse(content);

            if (this._options.EnableCache && response is not null)
            {
                Cache.Add(url, response, DateTimeOffset.Now.AddDays(1));
            }

            return response;
        }
        catch (Exception)
        {
            return null;
        }
    }
#endif

#if NET10_0_OR_GREATER
    /// <summary>
    /// Get the oEmbed JSON
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="url">The URL.</param>
    /// <returns>Returns the JSON Response</returns>
    private async Task<Response> GetJsonAsync(Provider provider, string url)
    {
        var endpoint = $"{provider.Endpoint}?url={WebUtility.UrlEncode(url)}&format=json";

        try
        {
            var content = await this._httpClient.GetStringAsync(endpoint);

            var response = ParseResponse(content);

            if (this._options.EnableCache && response is not null)
            {
                Cache.Add(url, response, DateTimeOffset.Now.AddDays(1));
            }

            return response;
        }
        catch (Exception)
        {
            return null;
        }
    }
#endif

    /// <summary>
    /// Checks if string is an valid Url.
    /// </summary>
    /// <param name="url">
    /// The url string to check
    /// </param>
    /// <returns>
    /// Returns indicating whether the value is a valid Url
    /// </returns>
#if NET481
    private static bool IsValidUrl(string url)
#else
    private static bool IsValidUrl([StringSyntax(StringSyntaxAttribute.Uri)] string url)
#endif

    {
        try
        {
            _ = new Uri(url, UriKind.Absolute);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}