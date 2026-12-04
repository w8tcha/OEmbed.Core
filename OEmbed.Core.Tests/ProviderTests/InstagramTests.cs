namespace OEmbed.Core.Tests.ProviderTests;

public class InstagramTests : IProviderTests
{
    
   [TestCase("https://www.instagram.com/dlwlrma/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/")]
   [TestCase("https://www.instagram.com/tv/CHLVnWVAF9I/")]
   [TestCase("https://www.instagram.com/reel/CW0gZu2rouF/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/?utm_source=ig_web_button_share_sheet")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<InstagramProvider>(url);
    }

#if NET481
    
   [TestCase("https://www.instagram.com/dlwlrma/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/")]
   [TestCase("https://www.instagram.com/tv/CHLVnWVAF9I/")]
   [TestCase("https://www.instagram.com/reel/CW0gZu2rouF/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/?utm_source=ig_web_button_share_sheet")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }

#endif

#if NET10_0_OR_GREATER
    
   [TestCase("https://www.instagram.com/dlwlrma/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/")]
   [TestCase("https://www.instagram.com/tv/CHLVnWVAF9I/")]
   [TestCase("https://www.instagram.com/reel/CW0gZu2rouF/")]
   [TestCase("https://www.instagram.com/p/1XSKgBAGz-/?utm_source=ig_web_button_share_sheet")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}