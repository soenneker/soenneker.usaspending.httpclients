using Soenneker.UsaSpending.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.UsaSpending.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UsaSpendingOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IUsaSpendingOpenApiHttpClient _httpclient;

    public UsaSpendingOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IUsaSpendingOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task PublicClientDoesNotRequireCredentials()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.Host).IsEqualTo("api.usaspending.gov");
        await Assert.That(client.DefaultRequestHeaders.Authorization).IsNull();
    }
}
