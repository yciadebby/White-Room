using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WhiteRoom.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped<ViewNavigation>();
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<AccountApiService>();
builder.Services.AddScoped<PracticeApiService>();
builder.Services.AddScoped<BrowserPracticeStorageService>();

await builder.Build().RunAsync();
