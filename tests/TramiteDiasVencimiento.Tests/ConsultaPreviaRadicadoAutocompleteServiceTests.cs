using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Fields;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Core;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Autocomplete;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Repository.DataAccess;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaRadicadoAutocompleteServiceTests
{
    [Fact]
    public async Task GetAutocompleteAsync_RequestValido_UsaCatalogoHibridoYLimitePredeterminado()
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", 0, "DIGITACION"));
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult { Values = ["ABC123"], HasMore = false });
        var service = BuildService(estructura.Object, provider);

        var result = await service.GetAutocompleteAsync(
            10,
            "placa",
            new ConsultaPreviaRadicadoAutocompleteRequestDto { Tipo = " Entrante ", Texto = " AB " },
            "DA",
            5,
            "req-406",
            CancellationToken.None);

        Assert.True(result.success);
        var item = Assert.Single(result.data.Items);
        Assert.Equal("ABC123", item.Value);
        Assert.Equal("ABC123", item.Label);
        Assert.Equal(20, provider.LastQuery?.Limite);
        Assert.Equal("AB", provider.LastQuery?.Texto);
        Assert.Equal("r.CAMPO_PLACA", provider.LastQuery?.Campo.Columna);
        Assert.Equal("1", result.meta?.Metadata["catalogVersion"]);
    }

    [Theory]
    [InlineData("tipo")]
    [InlineData("contexto")]
    [InlineData("limiteMin")]
    [InlineData("limiteMax")]
    [InlineData("alias")]
    [InlineData("usuario")]
    public async Task GetAutocompleteAsync_RequestInvalido_RechazaAntesDeEstructuraYProvider(string caso)
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>(MockBehavior.Strict);
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var service = BuildService(estructura.Object, provider);
        var request = new ConsultaPreviaRadicadoAutocompleteRequestDto
        {
            Tipo = caso == "tipo" ? "interno" : "entrante",
            Texto = "AB",
            Limite = caso == "limiteMin" ? 0 : caso == "limiteMax" ? 51 : null,
            Contexto = caso == "contexto"
                ? new Dictionary<string, object?> { ["area"] = 1 }
                : new Dictionary<string, object?>()
        };

        var result = await service.GetAutocompleteAsync(
            10, "placa", request, caso == "alias" ? "" : "DA", caso == "usuario" ? 0 : 5,
            "req-406", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(0, provider.Calls);
        estructura.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, "DIGITACION")]
    [InlineData(1, "DIGITACION")]
    [InlineData(0, "LISTA")]
    public async Task GetAutocompleteAsync_MetadataNoAutorizada_NoInvocaProvider(
        int? campoSistema,
        string comportamiento)
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", campoSistema, comportamiento));
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var service = BuildService(estructura.Object, provider);

        var result = await service.GetAutocompleteAsync(
            10, "placa", Request(), "DA", 5, "req-406", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.AutocompleteNoHabilitado, result.meta?.Status);
        Assert.Equal(0, provider.Calls);
    }

    [Fact]
    public async Task GetAutocompleteAsync_TextoMenorAlMinimo_NoInvocaProvider()
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", 0, "DIGITACION"));
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var service = BuildService(estructura.Object, provider);

        var result = await service.GetAutocompleteAsync(
            10, "placa", new ConsultaPreviaRadicadoAutocompleteRequestDto { Tipo = "entrante", Texto = "A" },
            "DA", 5, "req-406", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(0, provider.Calls);
    }

    [Fact]
    public async Task RadicadoProvider_UsaConsecutivoRadYSinFallbackDistinct()
    {
        var repository = new Mock<IConsultaPreviaRadicadoAutocompleteRepository>();
        repository.Setup(repo => repo.GetDistinctValuesAsync(
                It.Is<ConsultaPreviaRadicadoAutocompleteQuery>(query =>
                    query.Campo.NombreCanonico == "radicado" &&
                    query.Campo.Columna == "r.Consecutivo_Rad" &&
                    query.IdPlantilla == 10 &&
                    query.Tipo == "saliente"),
                "DA", "req-406", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoAutocompleteResult
            {
                Values = ["2500466700035"]
            });
        var provider = new ConsultaPreviaRadicadoNumberProvider(repository.Object);

        var result = await provider.GetValuesAsync(
            new ConsultaPreviaRadicadoAutocompleteQuery
            {
                IdPlantilla = 10,
                Tipo = "saliente",
                Texto = "2500",
                Limite = 20,
                Campo = new ConsultaPreviaRadicadoCampoPermitido
                {
                    NombreCanonico = "radicado",
                    Columna = "r.Consecutivo_Rad",
                    Visible = true,
                    Consultable = true
                }
            },
            "DA", "req-406", CancellationToken.None);

        Assert.Equal("radicado", provider.Strategy);
        Assert.Equal("2500466700035", Assert.Single(result.Values));
        repository.VerifyAll();
    }

    [Fact]
    public async Task RadicadoProvider_RechazaOtraColumnaAntesDelRepository()
    {
        var repository = new Mock<IConsultaPreviaRadicadoAutocompleteRepository>(MockBehavior.Strict);
        var provider = new ConsultaPreviaRadicadoNumberProvider(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => provider.GetValuesAsync(
            new ConsultaPreviaRadicadoAutocompleteQuery
            {
                Campo = new ConsultaPreviaRadicadoCampoPermitido
                {
                    NombreCanonico = "radicado",
                    Columna = "r.Asunto"
                }
            },
            "DA", "req-406", CancellationToken.None));

        repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("remitente", "r.Remitente_Cor")]
    [InlineData("destinatario", "r.Destinatario_Cor")]
    public async Task ProveedorEspecializado_ConservaValorTextualFiltrable(
        string nombreCanonico,
        string columna)
    {
        var repository = new Mock<IConsultaPreviaRadicadoAutocompleteRepository>();
        repository.Setup(repo => repo.GetDistinctValuesAsync(
                It.Is<ConsultaPreviaRadicadoAutocompleteQuery>(query =>
                    query.Campo.NombreCanonico == nombreCanonico && query.Campo.Columna == columna),
                "DA", "req-406", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoAutocompleteResult { Values = ["EMS"] });
        IConsultaPreviaRadicadoAutocompleteProvider provider = nombreCanonico == "remitente"
            ? new ConsultaPreviaRadicadoRemitenteProvider(repository.Object)
            : new ConsultaPreviaRadicadoDestinatarioProvider(repository.Object);

        var result = await provider.GetValuesAsync(new ConsultaPreviaRadicadoAutocompleteQuery
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Texto = "EMS",
            Limite = 20,
            Campo = new ConsultaPreviaRadicadoCampoPermitido
            {
                NombreCanonico = nombreCanonico,
                Columna = columna,
                Visible = true,
                Consultable = true
            }
        }, "DA", "req-406", CancellationToken.None);

        Assert.Equal(nombreCanonico, provider.Strategy);
        Assert.Equal("EMS", Assert.Single(result.Values));
        repository.VerifyAll();
    }

    [Fact]
    public async Task Estructura_PublicaAutocompleteSoloSiMetadataPoliticaYProviderLoAutorizan()
    {
        var repository = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        repository.Setup(repo => repo.GetCamposEstructuraAsync(
                It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(), "DA", "req-406",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    NombreCampo = "CAMPO_PLACA",
                    Etiqueta = "Placa",
                    TipoCampo = "VARCHAR",
                    ComportamientoCampo = "DIGITACION",
                    CampoSistema = 0,
                    Visible = true,
                    Orden = 1
                },
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    NombreCampo = "CAMPO_BLOQUEADO",
                    Etiqueta = "Bloqueado",
                    TipoCampo = "VARCHAR",
                    ComportamientoCampo = "DIGITACION",
                    CampoSistema = null,
                    Visible = true,
                    Orden = 2
                }
            ]);
        var resolver = new ConsultaPreviaRadicadoFieldResolver();
        var distinct = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var radicado = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.Radicado,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var remitente = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.Remitente,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var destinatario = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.Destinatario,
            new ConsultaPreviaRadicadoAutocompleteResult());
        var service = new ConsultaPreviaRadicadoEstructuraService(
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            new ConsultaPreviaRadicadoAutocompleteCatalog(resolver),
            [distinct, radicado, remitente, destinatario]);

        var result = await service.GetEstructuraAsync(
            10, "entrante", "DA", 5, "req-406", CancellationToken.None);

        Assert.True(result.success);
        var placa = Assert.Single(result.data.Campos, campo => campo.NombreCanonico == "placa");
        Assert.Equal("autocomplete", placa.Control);
        Assert.True(placa.Autocomplete?.Enabled);
        var numero = Assert.Single(result.data.Campos, campo => campo.NombreCanonico == "radicado");
        Assert.Equal("autocomplete", numero.Control);
        Assert.True(result.data.Campos.Single(campo => campo.NombreCanonico == "remitente").Autocomplete?.Enabled);
        Assert.True(result.data.Campos.Single(campo => campo.NombreCanonico == "destinatario").Autocomplete?.Enabled);
        Assert.Equal("date", result.data.Campos.Single(campo => campo.NombreCanonico == "fechaRadicacion").Control);
        Assert.Null(result.data.Campos.Single(campo => campo.NombreCanonico == "fechaRadicacion").Autocomplete);
        Assert.Null(result.data.Campos.Single(campo => campo.NombreCanonico == "campoBloqueado").Autocomplete);
    }

    [Fact]
    public async Task Facade_GetAutocompleteAsync_DelegaContratoCompleto()
    {
        var autocomplete = new Mock<IConsultaPreviaRadicadoAutocompleteService>();
        var request = Request();
        autocomplete.Setup(service => service.GetAutocompleteAsync(
                10, "placa", request, "DA", 5, "req-406", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>
            {
                success = true,
                data = new ConsultaPreviaRadicadoAutocompleteResponseDto { NombreCanonico = "placa" },
                errors = []
            });
        var facade = new ConsultaPreviaRadicadoService(
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            autocompleteService: autocomplete.Object);

        var result = await facade.GetAutocompleteAsync(
            10, "placa", request, "DA", 5, "req-406", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("placa", result.data.NombreCanonico);
        autocomplete.VerifyAll();
    }

    [Fact]
    public void AddConsultaPreviaRadicado_ResuelveGrafoAutocompleteCompleto()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Mock.Of<IDapperCrudEngine>());
        services.AddConsultaPreviaRadicado(new ConfigurationBuilder().Build());
        ConsultaPreviaDependenciasPrueba.Registrar(services);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.IsType<ConsultaPreviaRadicadoAutocompleteService>(
            scope.ServiceProvider.GetRequiredService<IConsultaPreviaRadicadoAutocompleteService>());
        Assert.Equal(4, scope.ServiceProvider
            .GetServices<IConsultaPreviaRadicadoAutocompleteProvider>()
            .Count());
    }

    [Fact]
    public async Task GetAutocompleteAsync_ErrorProvider_SanitizaDetalleInterno()
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", 0, "DIGITACION"));
        var provider = new ThrowingProvider(
            ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new InvalidOperationException("SELECT secreto FROM tabla C:\\datos\\conexion.txt token=abc"));
        var service = BuildService(estructura.Object, provider);

        var result = await service.GetAutocompleteAsync(
            10, "placa", Request(), "DA", 5, "req-406", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.AutocompleteRepositoryError, result.meta?.Status);
        Assert.Contains("requestId=req-406", result.message);
        Assert.DoesNotContain("secreto", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("conexion.txt", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token=abc", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RequestDto_NoExponeIdentificadoresFisicosYPropiedadesExtraNoAlteranContrato()
    {
        var publicProperties = typeof(ConsultaPreviaRadicadoAutocompleteRequestDto)
            .GetProperties()
            .Select(property => property.Name)
            .OrderBy(name => name)
            .ToArray();
        const string json = """
            {
              "tipo":"entrante",
              "texto":"AB",
              "limite":20,
              "contexto":{},
              "defaultDbAlias":"OTRA",
              "tabla":"secreto",
              "columna":"password",
              "provider":"libre",
              "sql":"DROP TABLE x"
            }
            """;

        var request = JsonSerializer.Deserialize<ConsultaPreviaRadicadoAutocompleteRequestDto>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.Equal(["Contexto", "Limite", "Texto", "Tipo"], publicProperties);
        Assert.NotNull(request);
        Assert.Equal("entrante", request.Tipo);
        Assert.Equal("AB", request.Texto);
    }

    [Fact]
    public async Task GetAutocompleteAsync_CeroResultados_Retorna200Empty()
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", 0, "DIGITACION"));
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult { Values = [], HasMore = false });
        var service = BuildService(estructura.Object, provider);

        var result = await service.GetAutocompleteAsync(
            10, "placa", Request(), "DA", 5, "req-406", CancellationToken.None);

        Assert.True(result.success);
        Assert.Empty(result.data.Items);
        Assert.False(result.data.HasMore);
        Assert.Equal("empty", result.meta?.Status);
    }

    [Fact]
    public async Task GetAutocompleteAsync_PropagaHasMoreYLimiteExplicito()
    {
        var estructura = EstructuraCon(CampoDinamico("CAMPO_PLACA", "placa", 0, "DIGITACION"));
        var provider = new RecordingProvider(ConsultaPreviaRadicadoAutocompletePolicy.DistinctValues,
            new ConsultaPreviaRadicadoAutocompleteResult { Values = ["ABC"], HasMore = true });
        var service = BuildService(estructura.Object, provider);
        var request = Request();
        request.Limite = 50;

        var result = await service.GetAutocompleteAsync(
            10, "placa", request, "DA", 5, "req-406", CancellationToken.None);

        Assert.True(result.success);
        Assert.True(result.data.HasMore);
        Assert.Equal(50, provider.LastQuery?.Limite);
    }

    private static ConsultaPreviaRadicadoAutocompleteService BuildService(
        IConsultaPreviaRadicadoEstructuraService estructura,
        params IConsultaPreviaRadicadoAutocompleteProvider[] providers)
    {
        var resolver = new ConsultaPreviaRadicadoFieldResolver();
        return new ConsultaPreviaRadicadoAutocompleteService(
            estructura,
            new ConsultaPreviaRadicadoAutocompleteCatalog(resolver),
            providers,
            new ConsultaPreviaRadicadoErrorResponseFactory(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());
    }

    private static Mock<IConsultaPreviaRadicadoEstructuraService> EstructuraCon(
        ConsultaPreviaRadicadoCampoDto campo)
    {
        var mock = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        mock.Setup(service => service.GetEstructuraAsync(
                10, "entrante", "DA", 5, "req-406", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos = [campo]
                },
                errors = []
            });
        return mock;
    }

    private static ConsultaPreviaRadicadoCampoDto CampoDinamico(
        string nombreCampo,
        string nombreCanonico,
        int? campoSistema,
        string comportamiento)
    {
        return new ConsultaPreviaRadicadoCampoDto
        {
            NombreCampo = nombreCampo,
            NombreCanonico = nombreCanonico,
            Etiqueta = nombreCanonico,
            TipoDato = "text",
            Visible = true,
            CampoSistema = campoSistema,
            ComportamientoCampo = comportamiento,
            EsFijo = false
        };
    }

    private static ConsultaPreviaRadicadoAutocompleteRequestDto Request() => new()
    {
        Tipo = "entrante",
        Texto = "AB"
    };

    private sealed class RecordingProvider : IConsultaPreviaRadicadoAutocompleteProvider
    {
        private readonly ConsultaPreviaRadicadoAutocompleteResult _result;

        public RecordingProvider(string strategy, ConsultaPreviaRadicadoAutocompleteResult result)
        {
            Strategy = strategy;
            _result = result;
        }

        public string Strategy { get; }
        public int Calls { get; private set; }
        public ConsultaPreviaRadicadoAutocompleteQuery? LastQuery { get; private set; }

        public Task<ConsultaPreviaRadicadoAutocompleteResult> GetValuesAsync(
            ConsultaPreviaRadicadoAutocompleteQuery query,
            string defaultDbAlias,
            string requestId,
            CancellationToken cancellationToken)
        {
            Calls++;
            LastQuery = query;
            return Task.FromResult(_result);
        }
    }

    private sealed class ThrowingProvider : IConsultaPreviaRadicadoAutocompleteProvider
    {
        private readonly Exception _exception;

        public ThrowingProvider(string strategy, Exception exception)
        {
            Strategy = strategy;
            _exception = exception;
        }

        public string Strategy { get; }

        public Task<ConsultaPreviaRadicadoAutocompleteResult> GetValuesAsync(
            ConsultaPreviaRadicadoAutocompleteQuery query,
            string defaultDbAlias,
            string requestId,
            CancellationToken cancellationToken)
        {
            return Task.FromException<ConsultaPreviaRadicadoAutocompleteResult>(_exception);
        }
    }
}
