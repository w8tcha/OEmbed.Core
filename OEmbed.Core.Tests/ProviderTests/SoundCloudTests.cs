namespace OEmbed.Core.Tests.ProviderTests;

public class SoundCloudTests : IProviderTests
{
    
   [TestCase("https://soundcloud.com/blackpinkofficial")]
   [TestCase("https://soundcloud.com/blackpinkofficial/whistle")]
   [TestCase("https://soundcloud.com/blackpinkofficial?utm_source=clipboard&utm_medium=text&utm_campaign=social_sharing")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<SoundCloudProvider>(url);
    }

#if NET481
    [Category("Integration")]

    
   [TestCase("https://soundcloud.com/blackpinkofficial")]
   [TestCase("https://soundcloud.com/blackpinkofficial/whistle")]
   [TestCase("https://soundcloud.com/blackpinkofficial?utm_source=clipboard&utm_medium=text&utm_campaign=social_sharing")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }
#endif

#if NET10_0_OR_GREATER
    [Category("Integration")]
    
   [TestCase("https://soundcloud.com/blackpinkofficial")]
   [TestCase("https://soundcloud.com/blackpinkofficial/whistle")]
   [TestCase("https://soundcloud.com/blackpinkofficial?utm_source=clipboard&utm_medium=text&utm_campaign=social_sharing")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}