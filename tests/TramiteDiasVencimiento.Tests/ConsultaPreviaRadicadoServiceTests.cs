using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Autocomplete;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Query;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Core;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Detalle;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Fields;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Query;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Text.Json;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ConsultaPreviaRadicadoServiceTests
{
    [Fact]
    public async Task GetEstructuraAsync_CuandoMetadataLegacy_RetornaCamposCanonicos()
    {
        var repository = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        repository
            .Setup(r => r.GetCamposEstructuraAsync(
                It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(),
                "DA",
                "req-350",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    IdPlantilla = 10,
                    NombreCampo = "CONSECUTIVO_RADICADO",
                    Etiqueta = "CONSECUTIVO RADICADO",
                    TipoCampo = "VARCHAR",
                    Orden = 1,
                    Visible = true,
                    Requerido = false,
                    LongitudMaxima = 50
                },
                new ConsultaPreviaRadicadoCampoMetadata
                {
                    IdPlantilla = 10,
                    NombreCampo = "FECHALIMITERESPUESTA",
                    Etiqueta = "FECHA LIMITE RESPUESTA",
                    TipoCampo = "DATE",
                    Orden = 2,
                    Visible = true,
                    Requerido = true,
                    LongitudMaxima = 20
                }
            ]);

        var service = new ConsultaPreviaRadicadoEstructuraService(
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.GetEstructuraAsync(10, "Entrante", "DA", 5, "req-350", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("entrante", result.data.Tipo);
        Assert.Equal(11, result.data.Campos.Count);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "CONSECUTIVO_RADICADO" && c.NombreCanonico == "radicado" && c.EsFijo && c.Origen == "constante");
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "CODIGO_BARRAS" && c.NombreCanonico == "codigoBarras" && c.EsFijo);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "FECHA_RADICACION" && c.NombreCanonico == "fechaRadicacion" && c.EsFijo && c.PermiteRango);
        Assert.Contains(result.data.Campos, c => c.NombreCampo == "FECHALIMITERESPUESTA" && c.NombreCanonico == "fechaLimiteRespuesta" && c.PermiteRango && !c.EsFijo && c.Origen == "plantilla");
        Assert.Equal(1, result.data.Campos.Count(c => c.NombreCanonico == "radicado"));
        Assert.All(result.data.Campos, c => Assert.NotNull(c.Opciones));
    }

    [Theory]
    [InlineData(0, "entrante", ConsultaPreviaRadicadoErrorCatalog.IdPlantillaInvalido)]
    [InlineData(10, "interno", ConsultaPreviaRadicadoErrorCatalog.TipoInvalido)]
    public async Task GetEstructuraAsync_CuandoRequestInvalido_RetornaCodigoCatalogado(
        long idPlantilla,
        string tipo,
        string expectedCode)
    {
        var service = new ConsultaPreviaRadicadoEstructuraService(
            Mock.Of<IConsultaPreviaRadicadoEstructuraRepository>(),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.GetEstructuraAsync(idPlantilla, tipo, "DA", 5, "req-350", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public void ErrorResponseFactory_SanitizaSqlPathsYSecretos()
    {
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();

        var result = factory.Repository<ConsultaPreviaRadicadoEstructuraDto>(
            "req-350",
            "SELECT * FROM tabla; password=abc C:\\temp\\file.txt at Namespace.Type.Method()");

        Assert.False(result.success);
        Assert.DoesNotContain("SELECT *", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password=abc", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("C:\\temp", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Controller_CuandoTipoInvalido_RetornaBadRequestCatalogado()
    {
        var controller = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "5").Object,
            new ConsultaPreviaRadicadoService(new ConsultaPreviaRadicadoEstructuraService(
                Mock.Of<IConsultaPreviaRadicadoEstructuraRepository>(),
                new ConsultaPreviaRadicadoErrorResponseFactory())),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await controller.GetEstructuraAsync(10, "interno", CancellationToken.None);

        var badRequest = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(400, badRequest.StatusCode);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>(badRequest.Value);
        Assert.False(payload.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.TipoInvalido, payload.meta?.Status);
    }

    [Fact]
    public void AddConsultaPreviaRadicado_RegistraServiceRepositoryFactory()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddConsultaPreviaRadicado(configuration);

        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoEstructuraRepository) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoEstructuraRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoRepository) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoActionRepository) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoActionRepository) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoEstructuraService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoEstructuraService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoQueryService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoQueryService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoDetalleService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoDetalleService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoActionService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoActionService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(IConsultaPreviaRadicadoService) &&
            x.ImplementationType == typeof(ConsultaPreviaRadicadoService) &&
            x.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, x =>
            x.ServiceType == typeof(ConsultaPreviaRadicadoErrorResponseFactory) &&
            x.Lifetime == ServiceLifetime.Scoped);
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoCompatible_RetornaCamposYDetectaSobrescritura()
    {
        var detalle = new Mock<IConsultaPreviaRadicadoDetalleService>();
        detalle
            .Setup(s => s.GetDetalleAsync("2796", 10, "entrante", "DA", 5, "req-353", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoDetalleDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoDetalleDto
                {
                    Radicado = "2796",
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos =
                    [
                        new ConsultaPreviaRadicadoDetalleCampoDto
                        {
                            NombreCampo = "CONSECUTIVO_RADICADO",
                            NombreCanonico = "radicado",
                            Etiqueta = "Radicado",
                            Valor = "2796",
                            Visible = true,
                            Orden = 1
                        },
                        new ConsultaPreviaRadicadoDetalleCampoDto
                        {
                            NombreCampo = "PLACA",
                            NombreCanonico = "placa",
                            Etiqueta = "Placa",
                            Valor = "ABC123",
                            Visible = true,
                            Orden = 2
                        },
                        new ConsultaPreviaRadicadoDetalleCampoDto
                        {
                            NombreCampo = "CAMPO_SIN_DESTINO",
                            NombreCanonico = "campoSinDestino",
                            Etiqueta = "Sin destino",
                            Valor = "X",
                            Visible = true,
                            Orden = 3
                        }
                    ]
                },
                errors = []
            });

        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(20, "entrante", "DA", 5, "req-353", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 20,
                    Tipo = "entrante",
                    Campos =
                    [
                        Campo("PLACA_DESTINO", "placa", "Placa destino", "text", 1, visible: true),
                        Campo("CAMPO_OCULTO", "campoSinDestino", "Oculto", "text", 2, visible: false)
                    ]
                },
                errors = []
            });

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.CopiarDatosAsync(
            new ConsultaPreviaRadicadoCopiarDatosRequestDto
            {
                RadicadoOrigen = " 2796 ",
                IdPlantillaOrigen = 10,
                IdPlantillaDestino = 20,
                TipoDestino = "Entrante",
                Modo = "remplaza",
                CamposDestinoActuales = new Dictionary<string, object?>
                {
                    ["placa"] = "ZZZ999"
                }
            },
            "DA",
            5,
            "req-353",
            CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("2796", result.data.RadicadoOrigen);
        Assert.Equal(20, result.data.IdPlantillaDestino);
        Assert.Equal("entrante", result.data.TipoDestino);
        Assert.Equal("remplaza", result.data.Modo);
        var campo = Assert.Single(result.data.Campos);
        Assert.Equal("PLACA", campo.NombreCampoOrigen);
        Assert.Equal("PLACA_DESTINO", campo.NombreCampoDestino);
        Assert.Equal("placa", campo.NombreCanonico);
        Assert.Equal("ABC123", campo.Valor);
        Assert.True(campo.SobrescribeValorExistente);
        Assert.True(result.data.RequiereConfirmacionSobrescritura);
        Assert.Contains(result.data.CamposNoMapeados, c => c.NombreCanonico == "radicado" && c.Motivo == "campo_operativo_no_copiable");
        Assert.Contains(result.data.CamposNoMapeados, c => c.NombreCanonico == "campoSinDestino" && c.Motivo == "sin_campo_destino_compatible");
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoRemitenteExternoExiste_RetornaReferenciaSinUsarCamposDestinoActuales()
    {
        var detalle = BuildDetalleEspecial("remitente");
        var estructura = BuildEstructuraEspecial("remitente");
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetReferenciasEspecialesOrigenAsync("2796", 10, "entrante", "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearReferenciasCopiaPrueba(externo: 321));
        repository
            .Setup(r => r.TerceroExternoExistsAsync(321, "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object);

        var result = await service.CopiarDatosAsync(new ConsultaPreviaRadicadoCopiarDatosRequestDto
        {
            RadicadoOrigen = "2796",
            IdPlantillaOrigen = 10,
            IdPlantillaDestino = 20,
            TipoDestino = "entrante",
            Modo = "agrega",
            CamposDestinoActuales = new Dictionary<string, object?>
            {
                ["Destinatario_Externo_id_Dest_Ext"] = 999999L
            }
        }, "DA", 5, "req-391", CancellationToken.None);

        var campo = Assert.Single(result.data.Campos);
        Assert.NotNull(campo.Referencia);
        Assert.Equal("remitente", campo.Referencia.Rol);
        Assert.Equal("tercero_externo", campo.Referencia.Tipo);
        Assert.Equal(321, campo.Referencia.Id);
        Assert.Equal("Destinatario_Externo_id_Dest_Ext", campo.Referencia.NombreCampoIdDestino);
        repository.Verify(r => r.TerceroExternoExistsAsync(321, "DA", "req-391", It.IsAny<CancellationToken>()), Times.Once);
        repository.Verify(r => r.TerceroExternoExistsAsync(999999, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(321)]
    public async Task CopiarDatosAsync_CuandoRemitenteExternoNoExiste_OmiteReferenciaDelJson(long idTerceroExterno)
    {
        var detalle = BuildDetalleEspecial("remitente");
        var estructura = BuildEstructuraEspecial("remitente");
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetReferenciasEspecialesOrigenAsync("2796", 10, "entrante", "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearReferenciasCopiaPrueba(externo: idTerceroExterno));
        repository
            .Setup(r => r.TerceroExternoExistsAsync(321, "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object);

        var result = await service.CopiarDatosAsync(BuildCopiarDatosEspecialRequest(), "DA", 5, "req-391", CancellationToken.None);

        var campo = Assert.Single(result.data.Campos);
        Assert.Null(campo.Referencia);
        var json = JsonSerializer.Serialize(campo, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        Assert.DoesNotContain("\"referencia\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoDestinatarioInternoActivo_RetornaReferencia()
    {
        var detalle = BuildDetalleEspecial("destinatario");
        var estructura = BuildEstructuraEspecial("destinatario");
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetReferenciasEspecialesOrigenAsync("2796", 10, "entrante", "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearReferenciasCopiaPrueba(interno: 40));
        var interno = new Mock<IRemitDestInternoR>();
        interno
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(40, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(RespuestaUsuarioInterno(existe: true, estado: 1));

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object,
            null,
            interno.Object);

        var result = await service.CopiarDatosAsync(BuildCopiarDatosEspecialRequest(), "DA", 5, "req-391", CancellationToken.None);

        var campo = Assert.Single(result.data.Campos);
        Assert.NotNull(campo.Referencia);
        Assert.Equal("destinatario", campo.Referencia.Rol);
        Assert.Equal("remitente_interno", campo.Referencia.Tipo);
        Assert.Equal(40, campo.Referencia.Id);
        Assert.Equal("Remit_Dest_Interno_id_Remit_Dest_Int", campo.Referencia.NombreCampoIdDestino);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    public async Task CopiarDatosAsync_CuandoDestinatarioInternoNoEstaDisponible_OmiteReferencia(bool existe, int estado)
    {
        var detalle = BuildDetalleEspecial("destinatario");
        var estructura = BuildEstructuraEspecial("destinatario");
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetReferenciasEspecialesOrigenAsync("2796", 10, "entrante", "DA", "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(CrearReferenciasCopiaPrueba(interno: 40));
        var interno = new Mock<IRemitDestInternoR>();
        interno
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(40, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(RespuestaUsuarioInterno(existe, estado));

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object,
            null,
            interno.Object);

        var result = await service.CopiarDatosAsync(BuildCopiarDatosEspecialRequest(), "DA", 5, "req-391", CancellationToken.None);

        Assert.Null(Assert.Single(result.data.Campos).Referencia);
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoCampoOrdinario_OmiteReferenciaSinConsultarIdentificadoresTecnicos()
    {
        var detalle = BuildDetalleEspecial("placa");
        var estructura = BuildEstructuraEspecial("placa");
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object);

        var result = await service.CopiarDatosAsync(BuildCopiarDatosEspecialRequest(), "DA", 5, "req-391", CancellationToken.None);

        Assert.True(result.success);
        Assert.Null(Assert.Single(result.data.Campos).Referencia);
        repository.Verify(r => r.GetReferenciasEspecialesOrigenAsync(
            It.IsAny<string>(),
            It.IsAny<long>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("", 10, 20, "entrante", "remplaza", ConsultaPreviaRadicadoErrorCatalog.CopiarRadicadoOrigenInvalido)]
    [InlineData("2796", 0, 20, "entrante", "remplaza", ConsultaPreviaRadicadoErrorCatalog.CopiarPlantillaOrigenInvalida)]
    [InlineData("2796", 10, 0, "entrante", "remplaza", ConsultaPreviaRadicadoErrorCatalog.CopiarPlantillaDestinoInvalida)]
    [InlineData("2796", 10, 20, "interno", "remplaza", ConsultaPreviaRadicadoErrorCatalog.CopiarTipoDestinoInvalido)]
    [InlineData("2796", 10, 20, "entrante", "merge", ConsultaPreviaRadicadoErrorCatalog.CopiarModoInvalido)]
    public async Task CopiarDatosAsync_CuandoRequestInvalido_RetornaCodigoCatalogado(
        string radicado,
        long idPlantillaOrigen,
        long idPlantillaDestino,
        string tipoDestino,
        string modo,
        string expectedCode)
    {
        var service = new ConsultaPreviaRadicadoActionService(
            Mock.Of<IConsultaPreviaRadicadoDetalleService>(),
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.CopiarDatosAsync(
            new ConsultaPreviaRadicadoCopiarDatosRequestDto
            {
                RadicadoOrigen = radicado,
                IdPlantillaOrigen = idPlantillaOrigen,
                IdPlantillaDestino = idPlantillaDestino,
                TipoDestino = tipoDestino,
                Modo = modo
            },
            "DA",
            5,
            "req-353",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoOrigenNoExiste_RetornaNotFoundCatalogado()
    {
        var detalle = new Mock<IConsultaPreviaRadicadoDetalleService>();
        detalle
            .Setup(s => s.GetDetalleAsync("2796", 10, "entrante", "DA", 5, "req-353", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoErrorResponseFactory().FromDescriptor<ConsultaPreviaRadicadoDetalleDto>(
                ConsultaPreviaRadicadoErrorCatalog.Get(ConsultaPreviaRadicadoErrorCatalog.DetalleNotFound),
                "radicado",
                "req-353"));

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.CopiarDatosAsync(
            new ConsultaPreviaRadicadoCopiarDatosRequestDto
            {
                RadicadoOrigen = "2796",
                IdPlantillaOrigen = 10,
                IdPlantillaDestino = 20,
                TipoDestino = "entrante",
                Modo = "agrega"
            },
            "DA",
            5,
            "req-353",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.CopiarRadicadoOrigenNotFound, result.meta?.Status);
        Assert.Equal(404, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(result.meta?.Status));
    }

    [Fact]
    public async Task CopiarDatosAsync_CuandoNoHayCompatibles_RetornaConflict()
    {
        var detalle = new Mock<IConsultaPreviaRadicadoDetalleService>();
        detalle
            .Setup(s => s.GetDetalleAsync(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoDetalleDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoDetalleDto
                {
                    Campos =
                    [
                        new ConsultaPreviaRadicadoDetalleCampoDto
                        {
                            NombreCampo = "CONSECUTIVO_RADICADO",
                            NombreCanonico = "radicado",
                            Etiqueta = "Radicado",
                            Valor = "2796",
                            Visible = true
                        }
                    ]
                },
                errors = []
            });

        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto { Campos = [] },
                errors = []
            });

        var service = new ConsultaPreviaRadicadoActionService(
            detalle.Object,
            estructura.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await service.CopiarDatosAsync(
            new ConsultaPreviaRadicadoCopiarDatosRequestDto
            {
                RadicadoOrigen = "2796",
                IdPlantillaOrigen = 10,
                IdPlantillaDestino = 20,
                TipoDestino = "entrante",
                Modo = "agrega"
            },
            "DA",
            5,
            "req-353",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.CopiarSinCamposCompatibles, result.meta?.Status);
        Assert.Equal(409, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(result.meta?.Status));
    }

    [Fact]
    public async Task Controller_CopiarDatosAsync_DelegaYMapeaStatus()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>();
        service
            .Setup(s => s.CopiarDatosAsync(
                It.Is<ConsultaPreviaRadicadoCopiarDatosRequestDto>(r => r.RadicadoOrigen == "2796"),
                "DA",
                5,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoCopiarDatosResponseDto
                {
                    RadicadoOrigen = "2796",
                    IdPlantillaOrigen = 10,
                    IdPlantillaDestino = 20,
                    TipoDestino = "entrante",
                    Modo = "agrega",
                    Campos = []
                },
                errors = []
            });

        var controller = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "5").Object,
            service.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await controller.CopiarDatosAsync(
            new ConsultaPreviaRadicadoCopiarDatosRequestDto
            {
                RadicadoOrigen = "2796",
                IdPlantillaOrigen = 10,
                IdPlantillaDestino = 20,
                TipoDestino = "entrante",
                Modo = "agrega"
            },
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>>(ok.Value);
        Assert.True(payload.success);
    }

    [Fact]
    public async Task AnexarExpedienteAsync_CuandoConfirmarFalse_RetornaRequiereConfirmacionSinPersistir()
    {
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetRadicadoAsync("2500466700033", "DA", "req-354", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoRelacionRadicadoModel
            {
                Found = true,
                IdRadicado = 852,
                IdPlantilla = 67,
                Radicado = "2500466700033",
                IdExpediente = 526,
                CodigoExpediente = "Egresos mayo 16-31 2025",
                AliasDa = "DA",
                IdentidadDocumental = new IdentidadDocumentalRadicacion { IdDocumento = 852, IdPlantilla = 67, Consecutivo = "2500466700033", Tabla = "RAD_GESTION" }
            });
        repository
            .Setup(r => r.GetRadicadoAsync("2500496700032", "DA", "req-354", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoRelacionRadicadoModel { Found = true, IdRadicado = 853, IdPlantilla = 67,
                Radicado = "2500496700032", AliasDa = "DA", IdentidadDocumental = new IdentidadDocumentalRadicacion {
                    IdDocumento = 853, IdPlantilla = 67, Consecutivo = "2500496700032", Tabla = "RAD_GESTION" } });
        repository
            .Setup(r => r.AnexarExpedienteAsync(It.Is<ConsultaPreviaRadicadoAnexarExpedienteCommand>(c => !c.Confirmar), "DA", "req-354", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoRelacionResult
            {
                Aplicado = false,
                RequiereConfirmacion = true,
                TotalRelaciones = 0,
                IdExpediente = 526,
                CodigoExpediente = "Egresos mayo 16-31 2025"
            });

        var service = new ConsultaPreviaRadicadoActionService(
            Mock.Of<IConsultaPreviaRadicadoDetalleService>(),
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object);

        var result = await service.AnexarExpedienteAsync(
            new ConsultaPreviaRadicadoAnexarExpedienteRequestDto
            {
                RadicadoOrigen = "2500466700033",
                RadicadoDestino = "2500496700032",
                Modo = "agrega"
            },
            "DA",
            5,
            [MiApp.Services.Service.Seguridad.Autorizacion.Claims.DocuArchiRAClaims.ConsultaPreviaAnexarExpediente],
            "req-354",
            CancellationToken.None);

        Assert.True(result.success);
        Assert.False(result.data.Aplicado);
        Assert.True(result.data.RequiereConfirmacion);
        Assert.Equal("Egresos mayo 16-31 2025", result.data.ExpedienteRelacionado);
    }

    [Fact]
    public async Task RelacionarAsync_CuandoPermisoInsuficiente_RetornaForbidden()
    {
        var service = new ConsultaPreviaRadicadoActionService(
            Mock.Of<IConsultaPreviaRadicadoDetalleService>(),
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            Mock.Of<IConsultaPreviaRadicadoActionRepository>());

        var result = await service.RelacionarAsync(
            new ConsultaPreviaRadicadoRelacionRequestDto
            {
                RadicadoOrigen = "2500466700033",
                RadicadoDestino = "2500496700032",
                Modo = "agrega",
                TipoRelacion = "relacionado"
            },
            "DA",
            5,
            [],
            "req-354",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.RelacionForbidden, result.meta?.Status);
        Assert.Equal(403, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(result.meta?.Status));
    }

    [Fact]
    public async Task RelacionarAsync_CuandoDuplicadoAgrega_RetornaDuplicadoEvitado()
    {
        var repository = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repository
            .Setup(r => r.GetRadicadoAsync(It.IsAny<string>(), "DA", "req-354", It.IsAny<CancellationToken>()))
            .ReturnsAsync((string secuencia, string alias, string correlacion, CancellationToken cancelacion) =>
                new ConsultaPreviaRadicadoRelacionRadicadoModel { Found = true, IdRadicado = secuencia.EndsWith("33") ? 852 : 853,
                    IdPlantilla = 67, Radicado = secuencia, AliasDa = alias, IdentidadDocumental = new IdentidadDocumentalRadicacion {
                        IdDocumento = secuencia.EndsWith("33") ? 852 : 853, IdPlantilla = 67, Consecutivo = secuencia, Tabla = "RAD_GESTION" } });
        repository
            .Setup(r => r.RelacionarRadicadosAsync(It.Is<ConsultaPreviaRadicadoRelacionCommand>(c => c.Modo == "agrega"), "DA", "req-354", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoRelacionResult
            {
                Aplicado = false,
                RequiereConfirmacion = false,
                DuplicadoEvitado = true,
                TotalRelaciones = 1
            });

        var service = new ConsultaPreviaRadicadoActionService(
            Mock.Of<IConsultaPreviaRadicadoDetalleService>(),
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            repository.Object);

        var result = await service.RelacionarAsync(
            new ConsultaPreviaRadicadoRelacionRequestDto
            {
                RadicadoOrigen = "2500466700033",
                RadicadoDestino = "2500496700032",
                Modo = "agrega",
                TipoRelacion = "relacionado",
                Confirmar = true
            },
            "DA",
            5,
            [MiApp.Services.Service.Seguridad.Autorizacion.Claims.DocuArchiRAClaims.ConsultaPreviaRelacionarRadicado],
            "req-354",
            CancellationToken.None);

        Assert.True(result.success);
        Assert.False(result.data.Aplicado);
        Assert.True(result.data.DuplicadoEvitado);
        Assert.Equal(1, result.data.TotalRelaciones);
    }

    [Theory]
    [InlineData("merge", "relacionado", ConsultaPreviaRadicadoErrorCatalog.RelacionModoInvalido)]
    [InlineData("agrega", "legacy", ConsultaPreviaRadicadoErrorCatalog.RelacionTipoInvalido)]
    public async Task RelacionarAsync_CuandoRequestInvalido_RetornaCodigoCatalogado(
        string modo,
        string tipoRelacion,
        string expectedCode)
    {
        var service = new ConsultaPreviaRadicadoActionService(
            Mock.Of<IConsultaPreviaRadicadoDetalleService>(),
            Mock.Of<IConsultaPreviaRadicadoEstructuraService>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            Mock.Of<IConsultaPreviaRadicadoActionRepository>());

        var result = await service.RelacionarAsync(
            new ConsultaPreviaRadicadoRelacionRequestDto
            {
                RadicadoOrigen = "2500466700033",
                RadicadoDestino = "2500496700032",
                Modo = modo,
                TipoRelacion = tipoRelacion
            },
            "DA",
            5,
            [MiApp.Services.Service.Seguridad.Autorizacion.Claims.DocuArchiRAClaims.ConsultaPreviaRelacionarRadicado],
            "req-354",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public async Task QueryAsync_CuandoRequestValido_RetornaDynamicUiTableConAcciones()
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(10, "entrante", "DA", 5, "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos =
                    [
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "CONSECUTIVO_RADICADO",
                            NombreCanonico = "radicado",
                            Etiqueta = "Radicado",
                            TipoDato = "text",
                            Orden = 1,
                            Visible = true,
                            EsFijo = true
                        },
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "PLACA",
                            NombreCanonico = "placa",
                            Etiqueta = "Placa",
                            TipoDato = "text",
                            Orden = 2,
                            Visible = true,
                            CampoSistema = 0,
                            ComportamientoCampo = "DIGITACION"
                        }
                    ]
                },
                errors = []
            });

        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.QueryRadicadosAsync(
                It.Is<ConsultaPreviaRadicadoQuery>(q =>
                    q.IdPlantilla == 10 &&
                    q.Filtros.Any(f => f.NombreCanonico == "radicado") &&
                    q.Sort.NombreCanonico == "radicado"),
                "DA",
                "req-351",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult
            {
                Total = 1,
                Rows =
                [
                    new ConsultaPreviaRadicadoRowModel
                    {
                        Id = "77",
                        Values = new Dictionary<string, object?>
                        {
                            ["idRadicado"] = 77,
                            ["radicado"] = "2500466700035",
                            ["idPlantilla"] = 10,
                            ["tipo"] = "entrante",
                            ["codigoBarras"] = "2500466700035",
                            ["placa"] = "ABC123",
                            ["acciones"] = null
                        }
                    }
                ]
            });

        var service = new ConsultaPreviaRadicadoQueryService(
            estructura.Object,
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            new ConsultaPreviaRadicadoFieldResolver(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.QueryAsync(
            new ConsultaPreviaRadicadoQueryRequestDto
            {
                IdPlantilla = 10,
                Tipo = "Entrante",
                Page = 1,
                PageSize = 25,
                SortField = "radicado",
                SortDir = "desc",
                Filtros =
                [
                    new ConsultaPreviaRadicadoFiltroDto
                    {
                        NombreCanonico = "radicado",
                        Operador = "contains",
                        Valor = "2500"
                    }
                ]
            },
            "DA",
            5,
            "req-351",
            CancellationToken.None);

        Assert.True(result.success);
        var table = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Equal("consultaPreviaRadicados", table.TableId);
        Assert.Contains(table.Columns, c => c.Key == "placa");
        Assert.Contains(table.Columns, c => c.Key == "acciones" && c.IsActionColumn && c.Pinned == "right" && !c.Sortable && !c.Filterable);
        Assert.Single(table.Rows);
        Assert.Equal(1, table.Pagination?.Total);
        Assert.Equal("radicado", table.Sorting?.SortField);
        Assert.Contains(table.CellActions, a => a.ColumnKey == "acciones" && a.Action.ActionId == "acciones_consulta_previa");
        Assert.Equal(
            ["detalle_radicado", "copiar_datos_radicado", "anexar_expediente", "relacionar_radicado"],
            table.MenuActions.Select(a => a.ActionId).ToArray());
    }

    [Fact]
    public async Task QueryAsync_CuandoCampoNoPermitido_RetornaErrorCatalogado()
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(10, "entrante", "DA", 5, "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos =
                    [
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "CONSECUTIVO_RADICADO",
                            NombreCanonico = "radicado",
                            Etiqueta = "Radicado",
                            TipoDato = "text",
                            Orden = 1,
                            Visible = true,
                            EsFijo = true
                        }
                    ]
                },
                errors = []
            });

        var service = new ConsultaPreviaRadicadoQueryService(
            estructura.Object,
            Mock.Of<IConsultaPreviaRadicadoRepository>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            new ConsultaPreviaRadicadoFieldResolver(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.QueryAsync(
            new ConsultaPreviaRadicadoQueryRequestDto
            {
                IdPlantilla = 10,
                Tipo = "entrante",
                Page = 1,
                PageSize = 25,
                Filtros =
                [
                    new ConsultaPreviaRadicadoFiltroDto
                    {
                        NombreCanonico = "sqlInjected",
                        Operador = "contains",
                        Valor = "x"
                    }
                ]
            },
            "DA",
            5,
            "req-351",
            CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.QueryCampoNoPermitido, result.meta?.Status);
    }

    [Fact]
    public async Task QueryAsync_CuandoSearchGeneral_RetornaResultadosSinNombreCanonico()
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(10, "entrante", "DA", 5, "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos =
                    [
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "CONSECUTIVO_RADICADO",
                            NombreCanonico = "radicado",
                            Etiqueta = "Radicado",
                            TipoDato = "text",
                            Orden = 1,
                            Visible = true,
                            EsFijo = true
                        },
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "IDENTIFICACION_REMITENTE",
                            NombreCanonico = "identificacionRemitente",
                            Etiqueta = "Identificacion",
                            TipoDato = "text",
                            Orden = 2,
                            Visible = true,
                            CampoSistema = 0,
                            ComportamientoCampo = "DIGITACION"
                        },
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "FECHALIMITERESPUESTA",
                            NombreCanonico = "fechaLimiteRespuesta",
                            Etiqueta = "Fecha limite",
                            TipoDato = "date",
                            Orden = 3,
                            Visible = true
                        },
                        new ConsultaPreviaRadicadoCampoDto
                        {
                            NombreCampo = "CAMPO_OCULTO",
                            NombreCanonico = "campoOculto",
                            Etiqueta = "Campo oculto",
                            TipoDato = "text",
                            Orden = 4,
                            Visible = false
                        }
                    ]
                },
                errors = []
            });

        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.QueryRadicadosAsync(
                It.Is<ConsultaPreviaRadicadoQuery>(q =>
                    q.Search == "892002" &&
                    q.Filtros.Count == 0 &&
                    q.SearchFields.Any(f => f.NombreCanonico == "radicado") &&
                    q.SearchFields.Any(f => f.NombreCanonico == "identificacionRemitente") &&
                    !q.SearchFields.Any(f => f.NombreCanonico == "fechaLimiteRespuesta") &&
                    !q.SearchFields.Any(f => f.NombreCanonico == "campoOculto")),
                "DA",
                "req-351",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult
            {
                Total = 1,
                Rows =
                [
                    new ConsultaPreviaRadicadoRowModel
                    {
                        Id = "77",
                        Values = new Dictionary<string, object?>
                        {
                            ["idRadicado"] = 77,
                            ["radicado"] = "RAD-3341",
                            ["idPlantilla"] = 10,
                            ["tipo"] = "entrante",
                            ["codigoBarras"] = "RAD-3341",
                            ["identificacionRemitente"] = "892002",
                            ["acciones"] = null
                        }
                    }
                ]
            });

        var service = new ConsultaPreviaRadicadoQueryService(
            estructura.Object,
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            new ConsultaPreviaRadicadoFieldResolver(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.QueryAsync(
            new ConsultaPreviaRadicadoQueryRequestDto
            {
                IdPlantilla = 10,
                Tipo = "entrante",
                Search = " 892002 ",
                Page = 1,
                PageSize = 25,
                SortField = "radicado",
                SortDir = "desc"
            },
            "DA",
            5,
            "req-351",
            CancellationToken.None);

        Assert.True(result.success);
        var table = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Single(table.Rows);
        repository.VerifyAll();
    }

    [Fact]
    public async Task Controller_QueryAsync_ValidaRequestNullClaimsYServiceOk()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>();
        service
            .Setup(s => s.QueryAsync(
                It.Is<ConsultaPreviaRadicadoQueryRequestDto>(r => r.IdPlantilla == 10),
                "DA",
                5,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<DynamicUiTableDto>
            {
                success = true,
                message = "OK",
                data = new DynamicUiTableDto { TableId = "consultaPreviaRadicados" },
                errors = []
            });

        var controller = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "5").Object,
            service.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var okResult = await controller.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25
        }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(okResult.Result);
        var okPayload = Assert.IsType<AppResponses<DynamicUiTableDto>>(ok.Value);
        Assert.True(okPayload.success);

        var nullResult = await controller.QueryAsync(null!, CancellationToken.None);
        var nullBadRequest = Assert.IsType<BadRequestObjectResult>(nullResult.Result);
        Assert.Equal(400, nullBadRequest.StatusCode);
        var nullPayload = Assert.IsType<AppResponses<DynamicUiTableDto>>(nullBadRequest.Value);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.QueryRequestInvalido, nullPayload.meta?.Status);

        var missingAliasController = new ConsultaPreviaRadicadoController(
            BuildClaimService(string.Empty, "5").Object,
            service.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());
        var missingAliasResult = await missingAliasController.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25
        }, CancellationToken.None);
        var missingAliasBadRequest = Assert.IsType<BadRequestObjectResult>(missingAliasResult.Result);
        var missingAliasPayload = Assert.IsType<AppResponses<DynamicUiTableDto>>(missingAliasBadRequest.Value);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.QueryClaimRequired, missingAliasPayload.meta?.Status);

        var invalidUserController = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "abc").Object,
            service.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());
        var invalidUserResult = await invalidUserController.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25
        }, CancellationToken.None);
        var invalidUserBadRequest = Assert.IsType<BadRequestObjectResult>(invalidUserResult.Result);
        var invalidUserPayload = Assert.IsType<AppResponses<DynamicUiTableDto>>(invalidUserBadRequest.Value);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.QueryClaimRequired, invalidUserPayload.meta?.Status);
    }

    [Fact]
    public async Task QueryAsync_CuandoFiltroRangoFecha_NormalizaHastaFinDeDia()
    {
        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.QueryRadicadosAsync(
                It.Is<ConsultaPreviaRadicadoQuery>(q =>
                    q.Filtros.Single().NombreCanonico == "fechaRadicacion" &&
                    (DateTime)q.Filtros.Single().ValorDesde! == new DateTime(2026, 7, 1) &&
                    (DateTime)q.Filtros.Single().ValorHasta! == new DateTime(2026, 7, 28).AddDays(1).AddTicks(-1)),
                "DA",
                "req-351",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult { Total = 0, Rows = [] });

        var service = BuildQueryService(repository.Object, BuildDefaultEstructuraService());

        var result = await service.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25,
            SortField = "radicado",
            SortDir = "desc",
            Filtros =
            [
                new ConsultaPreviaRadicadoFiltroDto
                {
                    NombreCanonico = "fechaRadicacion",
                    Operador = "range",
                    ValorDesde = "2026-07-01",
                    ValorHasta = "2026-07-28"
                }
            ]
        }, "DA", 5, "req-351", CancellationToken.None);

        Assert.True(result.success);
        repository.VerifyAll();
    }

    [Fact]
    public async Task QueryAsync_CuandoCampoFrecuenteAusente_NoCreaColumnaArtificial()
    {
        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.QueryRadicadosAsync(It.IsAny<ConsultaPreviaRadicadoQuery>(), "DA", "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult { Total = 0, Rows = [] });

        var service = BuildQueryService(repository.Object, BuildEstructuraService([
            Campo("CONSECUTIVO_RADICADO", "radicado", "Radicado", "text", 1, visible: true, fijo: true),
            Campo("PLACA", "placa", "Placa", "text", 2, visible: true)
        ]));

        var result = await service.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25,
            SortField = "radicado",
            SortDir = "desc"
        }, "DA", 5, "req-351", CancellationToken.None);

        var table = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Contains(table.Columns, c => c.Key == "placa");
        Assert.DoesNotContain(table.Columns, c => c.Key == "codigoCliente");
        Assert.DoesNotContain(table.Columns, c => c.Key == "identificacionRemitente");
    }

    [Theory]
    [InlineData("campoInexistente", "contains", 1, 25, "radicado", "desc", ConsultaPreviaRadicadoErrorCatalog.QueryCampoNoPermitido)]
    [InlineData("remitente", "contains", 1, 25, "radicado", "desc", ConsultaPreviaRadicadoErrorCatalog.QueryCampoNoVisible)]
    [InlineData("radicado", "startsWith", 1, 25, "radicado", "desc", ConsultaPreviaRadicadoErrorCatalog.QueryOperadorInvalido)]
    [InlineData("radicado", "contains", 0, 25, "radicado", "desc", ConsultaPreviaRadicadoErrorCatalog.QueryRequestInvalido)]
    [InlineData("radicado", "contains", 1, 501, "radicado", "desc", ConsultaPreviaRadicadoErrorCatalog.QueryPageSizeInvalido)]
    [InlineData("radicado", "contains", 1, 25, "campoOculto", "desc", ConsultaPreviaRadicadoErrorCatalog.QuerySortInvalido)]
    [InlineData("radicado", "contains", 1, 25, "radicado", "sideways", ConsultaPreviaRadicadoErrorCatalog.QuerySortInvalido)]
    public async Task QueryAsync_CuandoValidacionInvalida_RetornaCodigoEsperado(
        string campo,
        string operador,
        int page,
        int pageSize,
        string sortField,
        string sortDir,
        string expectedCode)
    {
        var service = BuildQueryService(Mock.Of<IConsultaPreviaRadicadoRepository>(), BuildDefaultEstructuraService());

        var result = await service.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = page,
            PageSize = pageSize,
            SortField = sortField,
            SortDir = sortDir,
            Filtros =
            [
                new ConsultaPreviaRadicadoFiltroDto
                {
                    NombreCanonico = campo,
                    Operador = operador,
                    Valor = "RAD"
                }
            ]
        }, "DA", 5, "req-351", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public async Task QueryAsync_CuandoSinResultados_RetornaTablaVaciaConAcciones()
    {
        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.QueryRadicadosAsync(It.IsAny<ConsultaPreviaRadicadoQuery>(), "DA", "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult { Total = 0, Rows = [] });

        var service = BuildQueryService(repository.Object, BuildDefaultEstructuraService());

        var result = await service.QueryAsync(new ConsultaPreviaRadicadoQueryRequestDto
        {
            IdPlantilla = 10,
            Tipo = "entrante",
            Page = 1,
            PageSize = 25,
            SortField = "radicado",
            SortDir = "desc"
        }, "DA", 5, "req-351", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("empty", result.meta?.Status);
        var table = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Empty(table.Rows);
        Assert.Equal(0, table.Pagination?.Total);
        Assert.Contains(table.Columns, c => c.Key == "acciones");
        Assert.NotEmpty(table.CellActions);
        Assert.Equal(4, table.MenuActions.Count);
    }

    [Fact]
    public async Task Repository_QueryRadicadosAsync_UsaQueryOptionsParametrosYWhitelist()
    {
        var dapper = new CapturingDapperCrudEngine();
        var repository = new ConsultaPreviaRadicadoRepository(dapper, fuente: ConsultaPreviaDependenciasPrueba.CrearFuente());
        var query = new ConsultaPreviaRadicadoQuery
        {
            IdPlantilla = 67,
            Tipo = "entrante",
            Page = 2,
            PageSize = 10,
            Search = "2796",
            Sort = new ConsultaPreviaRadicadoSortNormalizado
            {
                NombreCanonico = "radicado",
                Columna = "r.Consecutivo_Rad",
                Direction = "DESC"
            },
            Filtros =
            [
                new ConsultaPreviaRadicadoFiltroNormalizado
                {
                    NombreCanonico = "remitente",
                    Columna = "r.Remitente_Cor",
                    Operador = "contains",
                    Valor = "ANA"
                }
            ],
            SearchFields =
            [
                CampoPermitido("radicado", "r.Consecutivo_Rad"),
                CampoPermitido("remitente", "r.Remitente_Cor")
            ],
            CamposPermitidos =
            [
                CampoPermitido("radicado", "r.Consecutivo_Rad"),
                CampoPermitido("remitente", "r.Remitente_Cor"),
                CampoPermitido("campoOculto", "r.CAMPO_OCULTO", visible: false)
            ]
        };

        var result = await repository.QueryRadicadosAsync(query, "DA", "req-351", CancellationToken.None);

        Assert.Single(result.Rows);
        Assert.True(dapper.Captured.Count >= 2);
        var dataQuery = dapper.Captured[0];
        Assert.Equal(ConsultaPreviaDependenciasPrueba.Tabla + " AS r", dataQuery.TableName);
        Assert.Equal("DA", dataQuery.DefaultAlias);
        Assert.Equal(10, dataQuery.Limit);
        Assert.Equal(10, dataQuery.Offset);
        Assert.Equal("r.Consecutivo_Rad", dataQuery.OrderByFields.Single().Column);
        Assert.Equal("DESC", dataQuery.OrderByFields.Single().Direction);
        Assert.Contains("r.Consecutivo_Rad AS radicado", dataQuery.RawSelect);
        Assert.Contains("r.Remitente_Cor AS remitente", dataQuery.RawSelect);
        Assert.DoesNotContain("CAMPO_OCULTO", dataQuery.RawSelect);
        Assert.Contains("r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla", dataQuery.SubQuery);
        Assert.DoesNotContain("Tipo_radicado_plantilla", dataQuery.SubQuery);
        Assert.Contains("(r.Consecutivo_Rad LIKE @search OR r.Remitente_Cor LIKE @search)", dataQuery.SubQuery);
        Assert.Contains("r.Remitente_Cor LIKE @f0", dataQuery.SubQuery);
        Assert.Equal(67L, dataQuery.RawParameters["idPlantilla"]);
        Assert.False(dataQuery.RawParameters.ContainsKey("tipoCodigo"));
        Assert.Equal("%2796%", dataQuery.RawParameters["search"]);
        Assert.Equal("%ANA%", dataQuery.RawParameters["f0"]);
        Assert.DoesNotContain("SELECT", dataQuery.SubQuery, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ORDER BY", dataQuery.SubQuery, StringComparison.OrdinalIgnoreCase);

        var countQuery = dapper.Captured[1];
        Assert.Equal("COUNT(1) AS Total", countQuery.RawSelect);
        Assert.Equal(dataQuery.SubQuery, countQuery.SubQuery);
        Assert.Equal(dataQuery.RawParameters["search"], countQuery.RawParameters["search"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Repository_QueryEntrePlantillasNoReutilizaFuenteNiParametros(bool tablaCompartida)
    {
        var motor = new CapturingDapperCrudEngine();
        var repo = new ConsultaPreviaRadicadoRepository(motor, ConsultaPreviaDependenciasPrueba.CrearFuente());
        // Misma instancia: detecta contaminación de contexto entre solicitudes consecutivas.
        foreach (var id in new[] { 67, 69 })
        {
            var tabla = tablaCompartida || id == 67 ? "documentos_compartidos" : "documentos_salientes";
            var tipo = id == 67 ? "entrante" : "saliente";
            await repo.QueryRadicadosAsync(new()
            {
                IdPlantilla = id, Tipo = tipo, Page = 2, PageSize = 5, AliasResuelto = "DA",
                PlantillaResuelta = new()
                {
                    IdPlantilla = id, Tabla = tabla, Activa = false,
                    Direccion = id == 67
                        ? MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante
                        : MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Saliente
                },
                Sort = new() { Columna = "r.Consecutivo_Rad", Direction = "ASC" },
                CamposPermitidos = [CampoPermitido("radicado", "r.Consecutivo_Rad")],
                SearchFields = [CampoPermitido("radicado", "r.Consecutivo_Rad")],
                Search = "0001", Filtros = [new() { Columna = "r.Consecutivo_Rad", Operador = "equals", Valor = "0001" }]
            }, "DA", "492:aislamiento", default);
            var filas = motor.Captured[^2];
            var total = motor.Captured[^1];
            Assert.Equal(tabla + " AS r", filas.TableName);
            Assert.Equal(filas.TableName, total.TableName);
            Assert.Equal(filas.SubQuery, total.SubQuery);
            Assert.Equal(filas.RawParameters.OrderBy(p => p.Key), total.RawParameters.OrderBy(p => p.Key));
            Assert.Equal((long)id, filas.RawParameters["idPlantilla"]);
            Assert.Contains("r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla", filas.SubQuery);
            Assert.DoesNotContain("Tipo_radicado_plantilla", filas.SubQuery);
            Assert.DoesNotContain("TipoRadicado", filas.SubQuery);
            Assert.Equal(5, filas.Limit);
            Assert.Equal(5, filas.Offset);
            Assert.Null(total.Limit);
            Assert.Empty(total.OrderByFields);
        }
        Assert.Equal(4, motor.Captured.Count);
        Assert.Equal(67L, motor.Captured[0].RawParameters["idPlantilla"]);
        Assert.Equal(69L, motor.Captured[2].RawParameters["idPlantilla"]);
    }

    [Fact]
    public async Task EstructuraRepository_ProyectaCampoSistemaComoMetadataNullable()
    {
        var dapper = new CapturingDapperCrudEngine();
        var repository = new ConsultaPreviaRadicadoEstructuraRepository(dapper);

        await repository.GetCamposEstructuraAsync(
            new ConsultaPreviaRadicadoEstructuraQuery { IdPlantilla = 10 },
            "DA",
            "req-406",
            CancellationToken.None);

        var query = Assert.Single(dapper.Captured);
        Assert.Contains(
            "CASE WHEN Campo_Plantilla IN ('CITARADICADO', 'FECHALIMITERESPUESTA') THEN 1 ELSE 0 END AS CampoSistema",
            query.RawSelect);
        Assert.Null(new ConsultaPreviaRadicadoCampoMetadata().CampoSistema);
        Assert.Equal(0, new ConsultaPreviaRadicadoCampoMetadata { CampoSistema = 0 }.CampoSistema);
        Assert.Equal(1, new ConsultaPreviaRadicadoCampoMetadata { CampoSistema = 1 }.CampoSistema);
    }

    [Fact]
    public void FieldResolver_MapeaCamposFijosYRechazaDinamicosNoAutorizados()
    {
        var resolver = new ConsultaPreviaRadicadoFieldResolver();
        var fixedNames = new[]
        {
            "radicado", "codigoBarras", "fechaRadicacion", "remitente", "destinatario",
            "cargoDestinatario", "areaDestinatario", "asunto", "expedienteRelacionado",
            "descripcionTramite"
        };
        var fields = fixedNames
            .Select((name, index) => Campo(name, name, name, "text", index, visible: true, fijo: true))
            .Concat(
            [
                Campo("CAMPO_VALIDO", "campoValido", "Valido", "text", 20, visible: true),
                Campo("CAMPO_SISTEMA", "campoSistema", "Sistema", "text", 21, visible: true),
                Campo("CAMPO_NULO", "campoNulo", "Nulo", "text", 22, visible: true),
                Campo("CAMPO_NO_DIGITACION", "campoNoDigitacion", "No digitacion", "text", 23, visible: true),
                Campo("CAMPO;DROP", "campoInseguro", "Inseguro", "text", 24, visible: true)
            ])
            .ToArray();
        fields.Single(field => field.NombreCanonico == "campoValido").CampoSistema = 0;
        fields.Single(field => field.NombreCanonico == "campoValido").ComportamientoCampo = "DIGITACION";
        fields.Single(field => field.NombreCanonico == "campoSistema").CampoSistema = 1;
        fields.Single(field => field.NombreCanonico == "campoSistema").ComportamientoCampo = "DIGITACION";
        fields.Single(field => field.NombreCanonico == "campoNulo").CampoSistema = null;
        fields.Single(field => field.NombreCanonico == "campoNulo").ComportamientoCampo = "DIGITACION";
        fields.Single(field => field.NombreCanonico == "campoNoDigitacion").CampoSistema = 0;
        fields.Single(field => field.NombreCanonico == "campoNoDigitacion").ComportamientoCampo = "LISTA";
        fields.Single(field => field.NombreCanonico == "campoInseguro").CampoSistema = 0;
        fields.Single(field => field.NombreCanonico == "campoInseguro").ComportamientoCampo = "DIGITACION";

        var result = resolver.ResolveAllowedFields(fields);

        Assert.All(fixedNames, name => Assert.Contains(result, field => field.NombreCanonico == name));
        Assert.Contains(result, field => field.NombreCanonico == "campoValido" && field.Columna == "r.CAMPO_VALIDO");
        Assert.DoesNotContain(result, field => field.NombreCanonico is "campoSistema" or "campoNulo" or "campoNoDigitacion" or "campoInseguro");
    }

    [Fact]
    public async Task AutocompleteRepository_UsaDistinctParametrosYLimitMasUno()
    {
        var dapper = new CapturingDapperCrudEngine
        {
            AutocompleteValues = ["ANA", "ana", "ANDREA", "ANTONIO"]
        };
        var repository = new ConsultaPreviaRadicadoAutocompleteRepository(dapper, fuente: ConsultaPreviaDependenciasPrueba.CrearFuente());

        var result = await repository.GetDistinctValuesAsync(
            new ConsultaPreviaRadicadoAutocompleteQuery
            {
                IdPlantilla = 67,
                Tipo = "entrante",
                Texto = "AN'; DROP TABLE rad_gestion--",
                Limite = 2,
                Campo = CampoPermitido("asunto", "r.Asunto")
            },
            "DA",
            "req-406",
            CancellationToken.None);

        var query = Assert.Single(dapper.Captured);
        Assert.Equal(ConsultaPreviaDependenciasPrueba.Tabla + " AS r", query.TableName);
        Assert.Equal("DISTINCT CAST(r.Asunto AS CHAR) AS Value", query.RawSelect);
        Assert.Equal(3, query.Limit);
        Assert.Equal("Value", query.OrderByFields.Single().Column);
        Assert.Contains("r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla", query.SubQuery);
        Assert.DoesNotContain("Tipo_radicado_plantilla", query.SubQuery);
        Assert.Contains("CAST(r.Asunto AS CHAR) LIKE @texto", query.SubQuery);
        Assert.Equal(67L, query.RawParameters["idPlantilla"]);
        Assert.False(query.RawParameters.ContainsKey("tipoCodigo"));
        Assert.Equal("%AN'; DROP TABLE rad_gestion--%", query.RawParameters["texto"]);
        Assert.DoesNotContain("DROP TABLE", query.SubQuery, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(["ANA", "ANDREA"], result.Values);
        Assert.True(result.HasMore);
    }

    [Fact]
    public async Task AutocompleteRepository_RechazaColumnaNoResueltaAntesDeConsultar()
    {
        var dapper = new CapturingDapperCrudEngine();
        var repository = new ConsultaPreviaRadicadoAutocompleteRepository(dapper, fuente: ConsultaPreviaDependenciasPrueba.CrearFuente());
        var query = new ConsultaPreviaRadicadoAutocompleteQuery
        {
            IdPlantilla = 67,
            Tipo = "entrante",
            Limite = 20,
            Campo = CampoPermitido("asunto", "otra_tabla.secreto")
        };

        await Assert.ThrowsAsync<ArgumentException>(() => repository.GetDistinctValuesAsync(
            query, "DA", "req-406", CancellationToken.None));
        Assert.Empty(dapper.Captured);
    }

    [Fact]
    public async Task GetDetalleAsync_CuandoExiste_RetornaCamposVerticalesYDestacados()
    {
        var estructura = BuildEstructuraService([
            Campo("CONSECUTIVO_RADICADO", "radicado", "Radicado", "text", 1, visible: true, fijo: true),
            Campo("FECHA_RADICACION", "fechaRadicacion", "Fecha", "date", 2, visible: true, fijo: true),
            Campo("CAMPO_OCULTO", "campoOculto", "Oculto", "text", 3, visible: false),
            Campo("PLACA", "placa", "Placa", "text", 4, visible: true)
        ]);
        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.GetDetalleRadicadoAsync(
                It.Is<ConsultaPreviaRadicadoDetalleQuery>(q =>
                    q.Radicado == "2796" &&
                    q.IdPlantilla == 10 &&
                    q.Tipo == "entrante" &&
                    q.CamposPermitidos.Any(c => c.NombreCanonico == "radicado") &&
                    q.CamposPermitidos.Any(c => c.NombreCanonico == "placa") &&
                    !q.CamposPermitidos.Any(c => c.NombreCanonico == "campoOculto" && c.Visible)),
                "DA",
                "req-351",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoDetalleResult
            {
                Found = true,
                Radicado = "2796",
                IdRadicado = 88,
                IdPlantilla = 10,
                Tipo = "entrante",
                NombrePlantilla = "Plantilla 10",
                Campos =
                [
                    new ConsultaPreviaRadicadoDetalleCampoModel
                    {
                        NombreCampo = "CONSECUTIVO_RADICADO",
                        NombreCanonico = "radicado",
                        Etiqueta = "Radicado",
                        Valor = "2796",
                        TipoDato = "text",
                        Orden = 1,
                        Visible = true
                    },
                    new ConsultaPreviaRadicadoDetalleCampoModel
                    {
                        NombreCampo = "PLACA",
                        NombreCanonico = "placa",
                        Etiqueta = "Placa",
                        Valor = "ABC123",
                        TipoDato = "text",
                        Orden = 4,
                        Visible = true
                    }
                ]
            });

        var service = new ConsultaPreviaRadicadoDetalleService(
            estructura,
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.GetDetalleAsync(" 2796 ", 10, "Entrante", "DA", 5, "req-351", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("2796", result.data.Radicado);
        Assert.Equal(88, result.data.IdRadicado);
        Assert.Equal("entrante", result.data.Tipo);
        Assert.Equal("req-351", result.data.RequestId);
        Assert.Equal(2, result.data.Campos.Count);
        Assert.Contains(result.data.Campos, c => c.NombreCanonico == "radicado" && c.Destacado);
        Assert.Contains(result.data.Campos, c => c.NombreCanonico == "placa" && !c.Destacado);
        Assert.DoesNotContain(result.data.Campos, c => c.NombreCanonico == "campoOculto");
        Assert.True(result.data.AccionesDisponibles.PuedeVerDocumentos);
        Assert.True(result.data.AccionesDisponibles.PuedeCopiarDatos);
        repository.VerifyAll();
    }

    [Theory]
    [InlineData("", 10, "entrante", ConsultaPreviaRadicadoErrorCatalog.DetalleRadicadoInvalido)]
    [InlineData("2796", 0, "entrante", ConsultaPreviaRadicadoErrorCatalog.DetalleIdPlantillaInvalido)]
    [InlineData("2796", 10, "interno", ConsultaPreviaRadicadoErrorCatalog.DetalleTipoInvalido)]
    public async Task GetDetalleAsync_CuandoRequestInvalido_RetornaCodigoCatalogado(
        string radicado,
        long idPlantilla,
        string tipo,
        string expectedCode)
    {
        var service = new ConsultaPreviaRadicadoDetalleService(
            BuildDefaultEstructuraService(),
            Mock.Of<IConsultaPreviaRadicadoRepository>(),
            new ConsultaPreviaRadicadoErrorResponseFactory(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.GetDetalleAsync(radicado, idPlantilla, tipo, "DA", 5, "req-352", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(expectedCode, result.meta?.Status);
    }

    [Fact]
    public async Task GetDetalleAsync_CuandoNoExiste_RetornaNotFoundCatalogado()
    {
        var repository = new Mock<IConsultaPreviaRadicadoRepository>();
        repository
            .Setup(r => r.GetDetalleRadicadoAsync(It.IsAny<ConsultaPreviaRadicadoDetalleQuery>(), "DA", "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsultaPreviaRadicadoDetalleResult
            {
                Found = false,
                Radicado = "2796",
                IdPlantilla = 10,
                Tipo = "entrante",
                Campos = []
            });

        var service = new ConsultaPreviaRadicadoDetalleService(
            BuildDefaultEstructuraService(),
            repository.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());

        var result = await service.GetDetalleAsync("2796", 10, "entrante", "DA", 5, "req-351", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.DetalleNotFound, result.meta?.Status);
        Assert.Equal(404, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(result.meta?.Status));
    }

    [Fact]
    public async Task Controller_GetDetalleAsync_DelegaYMapeaStatus()
    {
        var service = new Mock<IConsultaPreviaRadicadoService>();
        service
            .Setup(s => s.GetDetalleAsync(
                "2796",
                10,
                "entrante",
                "DA",
                5,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoDetalleDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoDetalleDto { Radicado = "2796", IdPlantilla = 10, Tipo = "entrante" },
                errors = []
            });

        var controller = new ConsultaPreviaRadicadoController(
            BuildClaimService("DA", "5").Object,
            service.Object,
            new ConsultaPreviaRadicadoErrorResponseFactory());

        var result = await controller.GetDetalleAsync("2796", 10, "entrante", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<ConsultaPreviaRadicadoDetalleDto>>(ok.Value);
        Assert.True(payload.success);
    }

    [Fact]
    public async Task Repository_GetDetalleRadicadoAsync_UsaQueryOptionsParametrosYWhitelist()
    {
        var dapper = new CapturingDapperCrudEngine();
        var repository = new ConsultaPreviaRadicadoRepository(dapper, fuente: ConsultaPreviaDependenciasPrueba.CrearFuente());
        var query = new ConsultaPreviaRadicadoDetalleQuery
        {
            Radicado = "2796",
            IdPlantilla = 10,
            Tipo = "entrante",
            CamposPermitidos =
            [
                CampoPermitido("radicado", "r.Consecutivo_Rad"),
                CampoPermitido("remitente", "r.Remitente_Cor"),
                CampoPermitido("campoOculto", "r.CAMPO_OCULTO", visible: false)
            ]
        };

        var result = await repository.GetDetalleRadicadoAsync(query, "DA", "req-352", CancellationToken.None);

        Assert.True(result.Found);
        var dataQuery = dapper.Captured.Last();
        Assert.Equal(ConsultaPreviaDependenciasPrueba.Tabla + " AS r", dataQuery.TableName);
        Assert.Equal("DA", dataQuery.DefaultAlias);
        Assert.Equal(2, dataQuery.Limit);
        Assert.Equal(77L, dataQuery.RawParameters["idDocumento"]);
        Assert.Contains("r.id_Radicado = @idDocumento", dataQuery.SubQuery);
        Assert.Contains("r.Consecutivo_Rad AS radicado", dataQuery.RawSelect);
        Assert.Contains("r.Remitente_Cor AS remitente", dataQuery.RawSelect);
        Assert.DoesNotContain("CAMPO_OCULTO", dataQuery.RawSelect);
        Assert.Contains("r.System_Plantilla_Radicado_id_Plantilla = @idPlantilla", dataQuery.SubQuery);
        Assert.DoesNotContain("Tipo_radicado_plantilla", dataQuery.SubQuery);
        Assert.Contains("r.Consecutivo_Rad = @radicado", dataQuery.SubQuery);
        Assert.Equal(10L, dataQuery.RawParameters["idPlantilla"]);
        Assert.False(dataQuery.RawParameters.ContainsKey("tipoCodigo"));
        Assert.Equal("2796", dataQuery.RawParameters["radicado"]);
    }

    [Fact]
    public async Task ActionRepository_ReferenciasEspeciales_UsaConsultasParametrizadasDelOrigen()
    {
        var dapper = new CapturingDapperCrudEngine();
        var resolvedor = new Mock<IResolucionDocumentoRadicacionRepository>();
        resolvedor.Setup(x => x.ConsultarIdentidadDocumentoRadicacionAsync("2796", "DA", It.IsAny<DatabaseOperationDiagnostics>(),
            null, null, null, null, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion> { Valor = CrearReferenciasCopiaPrueba().IdentidadDocumental });
        var repository = new ConsultaPreviaRadicadoActionRepository(dapper, Mock.Of<IDbConnectionFactory>(), resolvedor.Object);

        await repository.GetReferenciasEspecialesOrigenAsync("2796", 10, "entrante", "DA", "req-391", CancellationToken.None);
        await repository.TerceroExternoExistsAsync(321, "DA", "req-391", CancellationToken.None);

        var origen = dapper.Captured[0];
        Assert.Equal("doc_copia_prueba AS r", origen.TableName);
        Assert.Equal("DA", origen.DefaultAlias);
        Assert.Equal(2, origen.Limit);
        Assert.Contains("Destinatario_Externo_id_Dest_Ext", origen.RawSelect);
        Assert.Contains("Remit_Dest_Interno_id_Remit_Dest_Int", origen.RawSelect);
        Assert.Contains("@idPlantilla", origen.SubQuery);
        Assert.DoesNotContain("@tipoCodigo", origen.SubQuery);
        Assert.Contains("@idDocumento", origen.SubQuery);
        Assert.Contains("@radicado", origen.SubQuery);
        Assert.Equal(10L, Convert.ToInt64(origen.RawParameters["idPlantilla"]));
        Assert.False(origen.RawParameters.ContainsKey("tipoCodigo"));
        Assert.Equal(77L, origen.RawParameters["idDocumento"]);
        Assert.Contains("r.Remit_Dest_Interno_id_Remit_Dest_Int, 0) AS IdTerceroExterno", origen.RawSelect);
        Assert.Contains("r.Destinatario_Externo_id_Dest_Ext, 0) AS IdRemitenteInterno", origen.RawSelect);
        Assert.Equal("2796", origen.RawParameters["radicado"]);

        var tercero = dapper.Captured[1];
        Assert.Equal("destinatario_externo", tercero.TableName);
        Assert.Equal("DA", tercero.DefaultAlias);
        Assert.Equal(321L, tercero.Filters["id_Dest_Ext"]);
        Assert.Equal(1, tercero.Limit);
    }

    [Fact]
    public async Task ActionRepository_ReferenciasEspeciales_CuandoCancelado_NoConsultaDatos()
    {
        var dapper = new CapturingDapperCrudEngine();
        var repository = new ConsultaPreviaRadicadoActionRepository(dapper, Mock.Of<IDbConnectionFactory>());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => repository.GetReferenciasEspecialesOrigenAsync(
            "2796",
            10,
            "entrante",
            "DA",
            "req-391",
            cancellation.Token));

        Assert.Empty(dapper.Captured);
    }

    private static Mock<IClaimValidationService> BuildClaimService(string alias, string usuarioId)
    {
        var claimService = new Mock<IClaimValidationService>();
        claimService
            .Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = alias,
                Response = new AppResponses<string> { success = true, message = "OK", data = alias }
            });
        claimService
            .Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = usuarioId,
                Response = new AppResponses<string> { success = true, message = "OK", data = usuarioId }
            });

        return claimService;
    }

    private static ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel CrearReferenciasCopiaPrueba(long? externo = null, long? interno = null)
        => new()
        {
            IdRadicado = 77, IdPlantilla = 10, Radicado = "2796", AliasDa = "DA", MapeoAcreditado = true,
            RemitenteTexto = "valor visible", DestinatarioTexto = "valor visible", NombreTerceroExterno = "valor visible", IdTerceroExterno = externo, IdRemitenteInterno = interno,
            IdentidadDocumental = new IdentidadDocumentalRadicacion
            {
                IdDocumento = 77, IdPlantilla = 10, Consecutivo = "2796", Tabla = "doc_copia_prueba", Direccion = DireccionPlantillaRadicacion.Entrante
            }
        };

    private static Mock<IConsultaPreviaRadicadoDetalleService> BuildDetalleEspecial(string nombreCanonico)
    {
        var detalle = new Mock<IConsultaPreviaRadicadoDetalleService>();
        detalle
            .Setup(s => s.GetDetalleAsync("2796", 10, "entrante", "DA", 5, "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoDetalleDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoDetalleDto
                {
                    IdRadicado = 77,
                    Radicado = "2796",
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos =
                    [
                        new ConsultaPreviaRadicadoDetalleCampoDto
                        {
                            NombreCampo = nombreCanonico.ToUpperInvariant(),
                            NombreCanonico = nombreCanonico,
                            Etiqueta = nombreCanonico,
                            Valor = "valor visible",
                            Visible = true,
                            Orden = 1
                        }
                    ]
                },
                errors = []
            });
        return detalle;
    }

    private static Mock<IConsultaPreviaRadicadoEstructuraService> BuildEstructuraEspecial(string nombreCanonico)
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(20, "entrante", "DA", 5, "req-391", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 20,
                    Tipo = "entrante",
                    Campos = [Campo(nombreCanonico.ToUpperInvariant() + "_DESTINO", nombreCanonico, nombreCanonico, "text", 1, visible: true)]
                },
                errors = []
            });
        return estructura;
    }

    private static ConsultaPreviaRadicadoCopiarDatosRequestDto BuildCopiarDatosEspecialRequest()
    {
        return new ConsultaPreviaRadicadoCopiarDatosRequestDto
        {
            RadicadoOrigen = "2796",
            IdPlantillaOrigen = 10,
            IdPlantillaDestino = 20,
            TipoDestino = "entrante",
            Modo = "agrega"
        };
    }

    private static AppResponses<RemitDestInterno> RespuestaUsuarioInterno(bool existe, int estado)
    {
        if (!existe)
        {
            return new AppResponses<RemitDestInterno>
            {
                success = false,
                message = "NO",
                data = null!,
                errors = []
            };
        }

        var usuario = new Mock<RemitDestInterno>();
        usuario.Object.Estado_Usuario = estado;
        usuario.Object.Nombre_Remitente = "valor visible";
        return new AppResponses<RemitDestInterno>
        {
            success = true,
            message = "OK",
            data = usuario.Object,
            errors = []
        };
    }

    private static ConsultaPreviaRadicadoQueryService BuildQueryService(
        IConsultaPreviaRadicadoRepository repository,
        IConsultaPreviaRadicadoEstructuraService estructuraService)
    {
        return new ConsultaPreviaRadicadoQueryService(
            estructuraService,
            repository,
            new ConsultaPreviaRadicadoErrorResponseFactory(),
            new ConsultaPreviaRadicadoFieldResolver(), resolucion: ConsultaPreviaDependenciasPrueba.CrearResolucion());
    }

    private static IConsultaPreviaRadicadoEstructuraService BuildDefaultEstructuraService()
    {
        return BuildEstructuraService([
            Campo("CONSECUTIVO_RADICADO", "radicado", "Radicado", "text", 1, visible: true, fijo: true),
            Campo("FECHA_RADICACION", "fechaRadicacion", "Fecha radicacion", "date", 2, visible: true, fijo: true),
            Campo("CAMPO_OCULTO", "campoOculto", "Campo oculto", "text", 3, visible: false),
            Campo("REMITENTE", "remitente", "Remitente oculto", "text", 5, visible: false, fijo: true),
            Campo("PLACA", "placa", "Placa", "text", 4, visible: true)
        ]);
    }

    private static IConsultaPreviaRadicadoEstructuraService BuildEstructuraService(IReadOnlyList<ConsultaPreviaRadicadoCampoDto> campos)
    {
        var estructura = new Mock<IConsultaPreviaRadicadoEstructuraService>();
        estructura
            .Setup(s => s.GetEstructuraAsync(10, "entrante", "DA", 5, "req-351", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<ConsultaPreviaRadicadoEstructuraDto>
            {
                success = true,
                message = "OK",
                data = new ConsultaPreviaRadicadoEstructuraDto
                {
                    IdPlantilla = 10,
                    Tipo = "entrante",
                    Campos = campos.ToList()
                },
                errors = []
            });

        return estructura.Object;
    }

    private static ConsultaPreviaRadicadoCampoDto Campo(
        string nombreCampo,
        string nombreCanonico,
        string etiqueta,
        string tipoDato,
        int orden,
        bool visible,
        bool fijo = false)
    {
        return new ConsultaPreviaRadicadoCampoDto
        {
            NombreCampo = nombreCampo,
            NombreCanonico = nombreCanonico,
            Etiqueta = etiqueta,
            TipoDato = tipoDato,
            Orden = orden,
            Visible = visible,
            EsFijo = fijo,
            CampoSistema = fijo ? 1 : 0,
            ComportamientoCampo = fijo ? string.Empty : "DIGITACION"
        };
    }

    private static ConsultaPreviaRadicadoCampoPermitido CampoPermitido(
        string nombreCanonico,
        string columna,
        bool visible = true)
    {
        return new ConsultaPreviaRadicadoCampoPermitido
        {
            NombreCampo = columna.Replace("r.", string.Empty, StringComparison.Ordinal),
            NombreCanonico = nombreCanonico,
            Columna = columna,
            Etiqueta = nombreCanonico,
            TipoDato = "text",
            Orden = 1,
            Visible = visible,
            Consultable = visible,
            Sortable = visible,
            Filterable = visible
        };
    }

    private sealed class CapturingDapperCrudEngine : IDapperCrudEngine
    {
        public List<QueryOptions> Captured { get; } = [];
        public IReadOnlyList<string> AutocompleteValues { get; init; } = [];

        public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
        {
            Captured.Add(option);

            if (typeof(T) == typeof(ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel))
                return Task.FromResult(new QueryResult<T> { Success = true, Data = [(T)(object)CrearReferenciasCopiaPrueba()] });

            if (typeof(T).Name == "ConsultaPreviaRadicadoReferenciaExisteRow")
            {
                return Task.FromResult(new QueryResult<T> { Success = true, Data = [] });
            }

            if (typeof(T) == typeof(ConsultaPreviaRadicadoAutocompleteRow))
            {
                var rows = AutocompleteValues
                    .Select(value => new ConsultaPreviaRadicadoAutocompleteRow { Value = value })
                    .Cast<T>()
                    .ToArray();
                return Task.FromResult(new QueryResult<T> { Success = true, Data = rows });
            }

            if (typeof(T) == typeof(object))
            {
                var rows = new object[]
                {
                    new Dictionary<string, object>
                    {
                        ["idRadicado"] = 77,
                        ["radicado"] = "RAD-77",
                        ["codigoBarras"] = "RAD-77"
                    }
                };

                return Task.FromResult(new QueryResult<T>
                {
                    Success = true,
                    Data = rows.Cast<T>()
                });
            }

            var item = Activator.CreateInstance(typeof(T));
            var totalProperty = typeof(T).GetProperty("Total");
            totalProperty?.SetValue(item, 1);

            return Task.FromResult(new QueryResult<T>
            {
                Success = true,
                Data = item == null ? [] : [(T)item]
            });
        }

        public QueryOptions CreateQuery() => new();

        public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions option, T entity, string usuario, System.Data.IDbConnection conn, System.Data.IDbTransaction trans, bool returnKey = true, string keyName = "") =>
            throw new NotSupportedException();

        public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions option, System.Data.IDbConnection conn, System.Data.IDbTransaction trans, bool optionForUpdate) =>
            throw new NotSupportedException();

        public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions option, System.Data.IDbConnection conn, System.Data.IDbTransaction trans, string usuario) =>
            throw new NotSupportedException();

        public Task<QueryResult<int>> InsertAsync<T>(QueryOptions option, T entity, string usuario, bool returnKey = true) =>
            throw new NotSupportedException();

        public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions option, string usuario, bool returnKey = false, string keyName = "") =>
            throw new NotSupportedException();

        public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions option, T entity, string usuario) =>
            throw new NotSupportedException();

        public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions option, string usuario) =>
            throw new NotSupportedException();

        public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions option, System.Data.IDbConnection conn, System.Data.IDbTransaction trans) =>
            throw new NotSupportedException();

        public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions option) =>
            throw new NotSupportedException();
    }
}
