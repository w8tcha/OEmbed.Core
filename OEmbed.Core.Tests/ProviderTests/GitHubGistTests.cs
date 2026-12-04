namespace OEmbed.Core.Tests.ProviderTests;

public class GitHubGistTests : IProviderTests
{
    
   [TestCase("https://gist.github.com/skabber/54099")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<GitHubGistProvider>(url);
    }

#if NET481

    
   [TestCase("https://gist.github.com/skabber/54099")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }
#endif

#if NET10_0_OR_GREATER
    
   [TestCase("https://gist.github.com/skabber/54099")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}