using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

public sealed class DespachoIntegrationContractTests
{
    [Fact]
    public void DispatchMustBeExplicitlyEnabledAndHaveAPublisher()
    {
        var services = new ServiceCollection();
        services.AddLogging(); services.AddSingleton(Mock.Of<IDapperCrudEngine>());
        var disabled = new ConfigurationBuilder().Build();
        services.AddEmailDispatchEngine(disabled);
        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IServiceDespachoCorreo));
        var enabled = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["EmailDispatch:EnableDispatchService"] = "true" }).Build();
        services.AddEmailDispatchEngine(enabled);
        Assert.Throws<AggregateException>(() => services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true }));
        services.AddScoped(_ => Mock.Of<IServicioColaCorreo>());
        services.AddEmailDispatchEngine(enabled);
        using var root = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = root.CreateScope();
        Assert.IsType<ServicioDespachoCorreo>(scope.ServiceProvider.GetRequiredService<IServiceDespachoCorreo>());
        Assert.Single(services, d => d.ServiceType == typeof(IServiceDespachoCorreo));
        Assert.Single(services, d => d.ServiceType == typeof(IRepositorioCorreo));
    }

    [Fact]
    public async Task RepositoryPassesThreeEntitiesToOneAtomicOperation()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var atomic = engine.As<IDapperCrudDispatchTransactionEngine>();
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        atomic.Setup(e => e.InsertDispatchAtomicAsync(It.IsAny<QueryOptions>(), It.IsAny<QueryOptions>(), It.IsAny<QueryOptions>(), default))
            .Callback<QueryOptions, QueryOptions, QueryOptions, CancellationToken>((o, i, s, _) =>
            {
                Assert.Equal("ra_email_outbox", o.TableName); Assert.Equal("ra_email_idempotencia", i.TableName); Assert.Equal("ra_email_estado", s.TableName);
                Assert.Equal("key", i.ReglasValidacionCampo["idempotency_key"]);
                Assert.Equal("EN_COLA", s.ReglasValidacionCampo["estado_envio"]);
                Assert.Equal(o.ReglasValidacionCampo["created_at"], i.ReglasValidacionCampo["created_at"]);
                Assert.Equal(o.ReglasValidacionCampo["created_at"], s.ReglasValidacionCampo["created_at"]);
            }).ReturnsAsync(new QueryResult<int> { Success = true, Data = [71] });
        var repo = new RepositorioCorreo(engine.Object, NullLogger<RepositorioCorreo>.Instance);
        var result = await repo.RegistrarDespachoAtomicoAsync(
            new() { MessageId = "id", CorrelationId = "correlation", IdempotencyKey = "key", FromEmail = "a@example.com", ToEmails = "[]", Subject = "test" },
            new() { MessageId = "id", CorrelationId = "correlation", IdempotencyKey = "key" },
            new() { MessageId = "id", CorrelationId = "correlation", EstadoEnvio = "EN_COLA" }, "db");
        Assert.True(result.success); Assert.Equal(71, result.data);
        atomic.VerifyAll();
    }

    [Fact]
    public void GeneratedKeyIgnoresGeneratedIdentityAndRecipientOrderButNotPayload()
    {
        var factory = new IdempotencyKeyFactory();
        var first = new RaEmailOutbox { FromEmail = "a@example.com", Subject = "one", TextBody = "body",
            ToEmails = "[{\"Email\":\"b@example.com\"},{\"Email\":\"a@example.com\"}]" };
        var second = new RaEmailOutbox { FromEmail = "A@example.com", Subject = "one", TextBody = "body", MessageId = "generated", CorrelationId = "another",
            ToEmails = "[{\"Email\":\"a@example.com\"},{\"Email\":\"b@example.com\"}]" };
        Assert.Equal(factory.Crear(first, "db"), factory.Crear(second, "db"));
        Assert.NotEqual(factory.Crear(first, "db"), factory.Crear(first, "another-db"));
        second.TextBody = "different";
        Assert.False(factory.EsEquivalente(first, second, false));
        Assert.NotEqual(factory.Crear(first, "db"), factory.Crear(second, "db"));
    }
}
