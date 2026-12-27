var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("cache");

builder.AddDotnetProject("razor-render-api", "../MVFC.RazorRender.Playground.Api/MVFC.RazorRender.Playground.Api.csproj")
       .WaitFor(redis)
       .WithReference(redis);

await builder.Build().RunAsync().ConfigureAwait(false);
