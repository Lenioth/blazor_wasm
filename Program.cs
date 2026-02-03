using blazor;
using blazor.Auth;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ✅ LocalStorage primeiro
builder.Services.AddBlazoredLocalStorage();

// ✅ Auth
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<JwtAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthStateProvider>());

// HttpClient (opcional pro login fixo)
builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("https://SUA-API-AQUI/") });

await builder.Build().RunAsync();
