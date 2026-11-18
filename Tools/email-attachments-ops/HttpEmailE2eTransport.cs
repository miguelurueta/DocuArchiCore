using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using DocuArchi.Api.Controllers.Email.Despacho;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;

// Subsystem E2E host: actual controller, JWT validation and production email services.
// Synthetic identity/source only; never changes application authentication or document permissions.
internal static class HttpEmailE2eTransport
{
    internal static async Task<AppResponses<RespuestaEnvioCorreoDto>> SendAsync(
        IServiceDespachoCorreo dispatch, IHttpContextAccessor accessor, SolicitudEnvioCorreoDto request,
        IDictionary<string, object?> report, CancellationToken ct)
    {
        var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64));
        const string issuer = "scrum246-loopback-e2e";
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production", Args = [] });
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddSingleton(accessor);
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
        builder.Services.AddSingleton(dispatch);
        builder.Services.AddControllers().AddApplicationPart(typeof(ControladorCorreo).Assembly);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters {
                ValidateIssuer = true, ValidIssuer = issuer, ValidateAudience = true, ValidAudience = issuer,
                ValidateIssuerSigningKey = true, IssuerSigningKey = key, ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero, ValidAlgorithms = [SecurityAlgorithms.HmacSha256] };
        });
        builder.Services.AddAuthorization();
        await using var app = builder.Build();
        app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        await app.StartAsync(ct);
        try
        {
            var url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            using var client = new HttpClient { BaseAddress = new Uri(url), Timeout = TimeSpan.FromSeconds(50) };
            using (var denied = await client.PostAsJsonAsync("/api/correo/enviar", request, ct))
            {
                if (denied.StatusCode != HttpStatusCode.Unauthorized) throw new InvalidOperationException("EMAIL_TEST_HTTP_AUTH_NOT_ENFORCED");
                report["unauthenticatedHttpStatus"] = (int)denied.StatusCode;
            }
            var jwt = new JwtSecurityToken(issuer, issuer,
                [new Claim("emp", "2"), new Claim("usuarioid", "9"), new Claim("defaulalias", "email_local")],
                DateTime.UtcNow.AddSeconds(-5), DateTime.UtcNow.AddMinutes(3), new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
            client.DefaultRequestHeaders.Add("X-Request-Id", request.CorrelationId);
            using var response = await client.PostAsJsonAsync("/api/correo/enviar", request, ct);
            report["httpStatus"] = (int)response.StatusCode;
            report["httpApiExercised"] = true;
            report["httpHostScope"] = "loopback subsystem host with actual controller; full application bootstrap and frontend excluded";
            var result = await response.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>(ct);
            if (!response.IsSuccessStatusCode || result?.success != true || result.data?.CorrelationId != request.CorrelationId)
                throw new InvalidOperationException("EMAIL_TEST_HTTP_DISPATCH_NOT_CONFIRMED_NO_RESEND");
            report["httpCorrelationVerified"] = true;
            report["httpRequestIdPresent"] = !string.IsNullOrWhiteSpace(result.meta?.RequestId);
            // Intentional same-key replay must return the same Outbox, without a second email.
            using var replay = await client.PostAsJsonAsync("/api/correo/enviar", request, ct);
            var repeated = await replay.Content.ReadFromJsonAsync<AppResponses<RespuestaEnvioCorreoDto>>(ct);
            if (!replay.IsSuccessStatusCode || repeated?.success != true || repeated.data?.IdEmailOutbox != result.data.IdEmailOutbox
                || repeated.data.MessageId != result.data.MessageId)
                throw new InvalidOperationException("EMAIL_TEST_HTTP_IDEMPOTENCY_FAILED_NO_RESEND");
            report["httpIdempotentReplaySameOutbox"] = true;
            return result;
        }
        finally { using var shutdown = new CancellationTokenSource(TimeSpan.FromSeconds(10)); await app.StopAsync(shutdown.Token); }
    }
}
