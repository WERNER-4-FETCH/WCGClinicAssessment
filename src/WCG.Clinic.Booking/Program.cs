//*************************************************************************************************
//
//  Notes: Application entry point for the clinic booking Blazor WASM client.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Hardcoded API base URL in Program.cs; removed wwwroot appsettings.
//  0003     2026-12-09   Werner Daniels      Registered client error reporter for server-side UI fault logging.
//  0004     2026-12-09   Werner Daniels      Switched auth session store to in-memory (no browser durable storage).
//  0005     2026-12-09   Werner Daniels      Registered auth session store as singleton so HttpClient handler shares the JWT.
//*************************************************************************************************

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using WCG.Clinic.Booking;
using WCG.Clinic.Booking.Auth;
using WCG.Clinic.Booking.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();
builder.Services.AddAuthorizationCore();
// Singleton: IHttpClientFactory builds handlers in a separate scope; a scoped store would leave
// AuthorizedHttpMessageHandler with an empty session after login (401 on the next API call).
builder.Services.AddSingleton<IAuthSessionStore, InMemoryAuthSessionStore>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthorizedHttpMessageHandler>();
builder.Services.AddScoped<ClientErrorReporter>();

const string apiBaseUrl = "https://localhost:7052/";


builder.Services
    .AddHttpClient<ClinicBookingApiClient>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    })
    .AddHttpMessageHandler<AuthorizedHttpMessageHandler>();


await builder.Build().RunAsync();
