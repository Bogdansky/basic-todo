using Frontend;
using Frontend.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var backendApiBaseUrl = builder.Configuration["BackendApiBaseUrl"] ?? "http://localhost:5288/";
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(backendApiBaseUrl, UriKind.Absolute)
});
builder.Services.AddScoped<TodoApiClient>();

await builder.Build().RunAsync();
