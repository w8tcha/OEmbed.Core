namespace OEmbed.Core.Tests.ProviderTests;

public class SpeakerDeckTests : IProviderTests
{
   [TestCase("https://speakerdeck.com/jnunemaker/atom")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<SpeakerDeckProvider>(url);
    }

#if NET481
    [Category("Integration")]
   [TestCase("https://speakerdeck.com/jnunemaker/atom")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }
#endif

#if NET10_0_OR_GREATER
    [Category("Integration")]
   [TestCase("https://speakerdeck.com/jnunemaker/atom")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}
