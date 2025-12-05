using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GraphQLTest.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configure HttpClient for GraphQL
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Register GraphQL client service
builder.Services.AddScoped<GraphQLClient>();

await builder.Build().RunAsync();



