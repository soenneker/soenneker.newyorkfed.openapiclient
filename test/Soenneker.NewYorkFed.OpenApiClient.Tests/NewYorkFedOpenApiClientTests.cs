using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.NewYorkFed.OpenApiClient.Tests;

public sealed class NewYorkFedOpenApiClientTests
{
    [Test]
    public async Task SetsDefaultServerAndPreservesOverrides()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        _ = new NewYorkFedOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl.TrimEnd('/')).IsEqualTo("https://markets.newyorkfed.org");
        adapter.BaseUrl = "https://example.org";
        _ = new NewYorkFedOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl).IsEqualTo("https://example.org");
    }
}
