using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.UsaSpending.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for UsaSpending.
/// </summary>
public interface IUsaSpendingOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for public USAspending requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


