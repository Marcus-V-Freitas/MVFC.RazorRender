namespace MVFC.RazorRender.Tests.Fixture;

public sealed class AppHostFixture : IAsyncLifetime
{
    private ProjectAppHost _appHost = default!;
    private HttpClient _appHttpClient = default!;

    internal IPlaygroundApiClient PlaygroundApi { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        _appHost = new ProjectAppHost();

        await _appHost.StartAsync().ConfigureAwait(false);

        _appHttpClient = _appHost.CreateHttpClient("razor-render-api");

        PlaygroundApi = RestService.ForGenerated<IPlaygroundApiClient>(_appHttpClient, new RefitSettings()
        {
            ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Converters =
                {
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                },
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            }),
        });
    }

    public async ValueTask DisposeAsync()
    {
        _appHttpClient?.Dispose();
        await _appHost.DisposeAsync().ConfigureAwait(false);
    }
}
