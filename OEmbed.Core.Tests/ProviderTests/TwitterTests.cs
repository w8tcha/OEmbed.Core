namespace OEmbed.Core.Tests.ProviderTests;

public class TwitterTests : IProviderTests
{
    
   [TestCase("http://twitter.com/panpianoatelier/status/1500450869590241286")]
   [TestCase("http://www.twitter.com/panpianoatelier/status/1500450869590241286")]
   [TestCase("https://twitter.com/panpianoatelier/status/1500450869590241286")]
   [TestCase("https://mobile.twitter.com/panpianoatelier/status/1500450869590241286")]
   [TestCase("https://twitter.com/panpianoatelier/status/1500450869590241286?s=20&t=piEth1McNILTUdD9Tf-48w")]
    public void CanEmbedTest(string url)
    {
        ProviderAssert.Handles<TwitterProvider>(url);
    }

#if NET481
    [Category("Integration")]
    
   [TestCase("https://x.com/SpaceX/status/1732824684683784516")]
    public void EmbedTest(string url)
    {
        var embed = new OEmbed();

        var actual = embed.Embed(url);

        actual.Should().NotBeNull();
    }
#endif

#if NET10_0_OR_GREATER
    [Category("Integration")]
    
   [TestCase("https://x.com/SpaceX/status/1732824684683784516")]
    public async Task EmbedAsyncTest(string url)
    {
        var embed = new OEmbed();

        var actual = await embed.EmbedAsync(url);

        actual.Should().NotBeNull();
    }
#endif
}