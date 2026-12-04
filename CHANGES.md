Changelog
====================

# OEmbed.Core v2.1.0
* Targets .NET Framework 4.8.1, .NET 10 and .NET 11 (.NET 9 dropped)
* Uses System.Text.Json instead of Newtonsoft.Json (no more Newtonsoft.Json dependency)
* Response properties now carry System.Text.Json attributes ([JsonPropertyName]) instead of Newtonsoft.Json [JsonProperty]
* Numbers sent as strings (and the other way round) are still accepted, as before
* Fixed Twitch clip embeds (now uses clips.twitch.tv/embed)
* Response.Render() now HTML-encodes photo/link values and ignores non-http(s) URLs
* Offline unit tests and code coverage

# OEmbed.Core v2.0.7
* Added Bluesky, Getty Images, Imgur, Issuu, Loom, Mixcloud, Scribd, Sketchfab, Speaker Deck, Streamable and TED Providers
* small fixes

# OEmbed.Core v2.0.6
* Validate Url


# OEmbed.Core v2.0.5
* Added CloudflareStream Provider

# OEmbed.Core v2.0.4
* bug fixes

# OEmbed.Core v2.0.3
* Fixed Twitch Provider

# OEmbed.Core v2.0.2
* Added Twitch Provider

# OEmbed.Core v2.0.1
* Added Instagram Provider
* Added Facebook Provider

# OEmbed.Core v2.0.0
* First Release