using Soenneker.GovInfo.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.GovInfo.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IGovInfoOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached GovInfo client.</summary>
    ValueTask<GovInfoOpenApiClient> Get(CancellationToken cancellationToken = default);
}
