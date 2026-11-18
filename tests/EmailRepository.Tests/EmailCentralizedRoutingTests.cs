using System.Security.Claims;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Attachments;
using Xunit;

public sealed class EmailCentralizedRoutingTests
{
    [Fact]
    public void RepeatedConfigurationBindingDoesNotDuplicateAcceptedSources()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
            ["EmailDispatch:DefaultDbAlias"] = "DA", ["EmailDispatch:AcceptedSourceDbAliases:0"] = "WF" }).Build();
        var options = new EmailDispatchOptions();
        configuration.GetSection("EmailDispatch").Bind(options);
        configuration.GetSection("EmailDispatch").Bind(options);
        Assert.True(options.IsValid());
        Assert.Single(options.AcceptedSourceDbAliases);
    }

    [Fact]
    public void AttachmentAuthorizationUsesActualClaimAliasAndCompany()
    {
        var http = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
        http.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim("emp", "2"), new Claim("usuarioid", "9"), new Claim("defaulalias", "WF")], "test"));
        var accessor = new HttpEmailAttachmentContextAccessor(http);
        var request = new SolicitudEnvioCorreoDto { CodigoProceso = "TEST", EntidadNegocio = "workflow_tarea", IdEntidadNegocio = "123",
            CorrelationId = "routing-context", IdempotencyKey = "routing-context", Subject = "Context test", To = [] };
        var context = accessor.Get(request, "WF", 2);
        Assert.Equal("WF", context.DatabaseAlias);
        Assert.Equal(9, context.UserId);
        Assert.Throws<EmailAttachmentException>(() => accessor.Get(request, "DA", 2));
        Assert.Throws<EmailAttachmentException>(() => accessor.Get(request, "WF", 3));
    }

    [Fact]
    public void InvalidRoutingAllowlistCannotStart()
    {
        Assert.True(new EmailDispatchOptions().IsValid());
        Assert.True(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF"] }.IsValid());
        Assert.False(new EmailDispatchOptions { AcceptedSourceDbAliases = null! }.IsValid());
        Assert.False(new EmailDispatchOptions { AcceptedSourceDbAliases = [""] }.IsValid());
        Assert.False(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF", "wf"] }.IsValid());
        Assert.False(new EmailDispatchOptions { AcceptedSourceDbAliases = ["WF;DROP"] }.IsValid());
        Assert.False(new EmailDispatchOptions { AcceptedSourceDbAliases = [new string('a', 121)] }.IsValid());
    }
}
