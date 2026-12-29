using System.Threading.Tasks;
using Soenneker.GovInfo.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.GovInfo.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class GovInfoOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IGovInfoOpenApiClientUtil _openapiclientutil;

    public GovInfoOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IGovInfoOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Collections.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/collections");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
