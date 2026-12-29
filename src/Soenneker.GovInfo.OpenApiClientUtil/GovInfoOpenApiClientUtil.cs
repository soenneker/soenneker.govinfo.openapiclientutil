using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.GovInfo.HttpClients.Abstract;
using Soenneker.GovInfo.OpenApiClientUtil.Abstract;
using Soenneker.GovInfo.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.GovInfo.OpenApiClientUtil;

public sealed class GovInfoOpenApiClientUtil : IGovInfoOpenApiClientUtil
{
    private readonly AsyncSingleton<GovInfoOpenApiClient> _client;

    public GovInfoOpenApiClientUtil(IGovInfoOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<GovInfoOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new GovInfoOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<GovInfoOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
