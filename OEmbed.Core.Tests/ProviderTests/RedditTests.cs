namespace OEmbed.Core.Tests.ProviderTests;

public class RedditTests : IProviderTests
{
    
   [TestCase("https://www.reddit.com/r/Showerthoughts/comments/2safxv/we_should_start_keeping_giraffes_a_secret_from/cno7zic")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<RedditProvider>(url);
    }

#if NET481
    [Category("Integration")]

    
   [TestCase("https://www.reddit.com/r/Showerthoughts/comments/2safxv/we_should_start_keeping_giraffes_a_secret_from/cno7zic")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }
#endif

#if NET10_0_OR_GREATER
    [Category("Integration")]
    
   [TestCase("https://www.reddit.com/r/Showerthoughts/comments/2safxv/we_should_start_keeping_giraffes_a_secret_from/cno7zic")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}