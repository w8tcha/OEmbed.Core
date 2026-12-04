Changelog
====================

# OEmbed.Core v2.1.0
* Uses System.Text.Json instead of Newtonsoft.Json (no more Newtonsoft.Json dependency)
* Response properties now carry System.Text.Json attributes ([JsonPropertyName]) instead of Newtonsoft.Json [JsonProperty]
* Numbers sent as strings (and the other way round) are still accepted, as before

# OEmbed.Core v2.0.7
* Fixed Twitch clip embeds (now uses clips.twitch.tv/embed)
* Response.Render() now HTML-encodes photo/link values and ignores non-http(s) URLs
* Offline unit tests and code coverage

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