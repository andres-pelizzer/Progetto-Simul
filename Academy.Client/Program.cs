using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Academy.Client;
using Academy.Client.Services;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// CAMBIA: prima puntava al client stesso (HostEnvironment.BaseAddress), ora punta all'API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5224") });

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AcademyAuthStateProvider>();
builder.Services.AddScoped<ApiService>();
// stessa istanza registrata anche come AuthenticationStateProvider: Blazor usa quella, noi la nostra
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AcademyAuthStateProvider>());
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();

