//*************************************************************************************************
//
//  Notes: Application entry point for the clinic booking API host.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Added NLog local-folder logging.
//  0003     2026-12-09   Werner Daniels      Registered Google reCAPTCHA verifier for login protection.
//*************************************************************************************************

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NLog.Web;
using WCG.Clinic.Booking.Api.Auth;
using WCG.Clinic.Booking.Api.Data;
using WCG.Clinic.Booking.Api.Logging;
using WCG.Clinic.Booking.Core.Contracts;
using WCG.Clinic.Booking.Core.Services;

NLog.LogManager.Setup().LoadConfigurationFromAppSettings();
var logger = NLog.LogManager.GetCurrentClassLogger();

try
{
    logger.Info(LogText.WithUtc("Starting WCG.Clinic.Booking.Api..."));

    var builder = WebApplication.CreateBuilder(args);

    builder.Logging.ClearProviders();
    builder.Host.UseNLog();
    builder.Services.AddSingleton(typeof(ILoggerRepository<>), typeof(LoggerRepository<>));

    builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
    builder.Services.Configure<RecaptchaOptions>(builder.Configuration.GetSection(RecaptchaOptions.SectionName));
    var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
        ?? throw new InvalidOperationException("Jwt configuration is missing.");

    builder.Services.AddDbContext<ClinicBookingDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicBooking")));

    builder.Services.AddScoped<IClinicBookingStore, ClinicBookingStore>();
    builder.Services.AddScoped<IBookingService, BookingService>();
    builder.Services.AddSingleton<JwtTokenIssuer>();
    builder.Services.AddHttpClient<IRecaptchaVerifier, RecaptchaVerifier>();

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

    builder.Services.AddAuthorization();
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.AddCors(options =>
    {
        // Assessment: allow the Blazor WASM launch URLs (different port = different origin).
        // Production: WithOrigins would be the real published WASM site only (e.g. https://booking.example.com),
        // never localhost, and never AllowAnyOrigin. Headers/methods would stay as tight as the client needs.
        options.AddPolicy("WasmClient", policy =>
        {
            policy.WithOrigins(
                    "https://localhost:7213",
                    "http://localhost:5295")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicBookingDbContext>();
        await DatabaseSeeder.SeedAsync(dbContext);
        logger.Info(LogText.WithUtc("Database ensure/seed completed."));
    }

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseCors("WasmClient");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, LogText.WithUtc("Stopped program because of exception."));
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
