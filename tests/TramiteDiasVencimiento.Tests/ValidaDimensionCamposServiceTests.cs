using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Radicacion.Tramite.Configuracion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ValidaDimensionCamposServiceTests
{
    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoDatosValidos_RetornaSuccess()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asunto"] = 240,
                    ["CampoDinamico"] = 10
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.Campos.Add(new CampoRadicacionDto { NombreCampo = "CampoDinamico", Valor = "1234567890" });

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
        Assert.NotNull(result.data);
        Assert.Empty(result.data!);
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoSinResultados_RetornaSinResultados()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "Sin resultados",
                data = null
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var result = await service.ValidaDimensionCamposAsync(BuildRequest(), "DA", []);

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Null(result.data);
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoExcepcion_RetornaErrorControlado()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        var service = new ValidaDimensionCamposService(repo.Object);
        var result = await service.ValidaDimensionCamposAsync(BuildRequest(), "DA", []);

        Assert.False(result.success);
        Assert.Equal("Error validando dimension de campos", result.message);
        Assert.NotNull(result.errors);
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoDescripcionVieneEnTipoTramite_ValidaLongitudContraDescripcionDocumento()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Descripcion_Documento"] = 10
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.Campos = [];
        request.Tipo_tramite = new TipoTramiteRadicacionDto
        {
            Descripcion = "DERECHOS DE PETECION",
            tipo_doc_entrante = 1
        };

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.Equal("Validacion fallida", result.message);
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_UsaSemanticaFisicaLegacyParaResponsableYRemitente()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Destinatario_Externo_id_Dest_Ext"] = 3,
                    ["Remit_Dest_Interno_id_Remit_Dest_Int"] = 3
                }
            });
        var request = BuildRequest();
        request.Remitente!.id_Dest_Ext = 12;
        request.Destinatario!.id_Remit_Dest_Int = 3456;

        var result = await new ValidaDimensionCamposService(repo.Object)
            .ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.Contains(result.data!, error =>
            error.Field == "Destinatario_Externo_id_Dest_Ext");
        Assert.DoesNotContain(result.data!, error =>
            error.Field == "Remit_Dest_Interno_id_Remit_Dest_Int");
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoSuperaLongitudCampoFijo_UsaAliasEnMensaje()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["FECHALIMITERESPUESTA"] = 5
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.FECHALIMITERESPUESTA = "2026-12-31";

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.NotNull(result.data);
        Assert.Contains(result.data!, e =>
            e.Field == "FECHALIMITERESPUESTA"
            && e.Message == "Campo Fecha Límite Respuesta: supera la longitud máxima permitida.");
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoAsuntoSuperaSesenta_RetornaMaxLength()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asunto"] = 240
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.ASUNTO = new string('A', 61);

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.NotNull(result.data);
        Assert.Contains(result.data!, e =>
            e.Field == "Asunto"
            && e.Message == "Campo Asunto: supera la longitud máxima permitida.");
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoAnexosSuperaSesenta_RetornaMaxLength()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Anexos_Cor"] = 100
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.ANEXOS_COR = new string('A', 61);

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.NotNull(result.data);
        Assert.Contains(result.data!, e =>
            e.Field == "Anexos_Cor"
            && e.Message == "Campo Anexos del Radicado: supera la longitud máxima permitida.");
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoAsuntoTieneConfiguracion_UsaLongitudFuncionalConfigurada()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asunto"] = 240
                }
            });

        var policy = new RadicacionCampoFijoPolicyService(
            new StaticOptionsMonitor<RadicacionCamposFijosOptions>(
                new RadicacionCamposFijosOptions
                {
                    ["Asunto"] = new()
                    {
                        Alias = "Asunto",
                        MaxLength = 80,
                        Equivalentes = ["ASUNTO"]
                    }
                }));

        var service = new ValidaDimensionCamposService(repo.Object, policy);
        var request = BuildRequest();
        request.ASUNTO = new string('A', 81);

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.False(result.success);
        Assert.NotNull(result.data);
        Assert.Contains(result.data!, e =>
            e.Field == "Asunto"
            && e.Message == "Campo Asunto: supera la longitud máxima permitida.");
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoDestinatarioCorSuperaLongitud_NoValidaDimensionDelRequest()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asunto"] = 240,
                    ["Destinatario_Cor"] = 5
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.Destinatario = new DestinatarioRadicacionDto
        {
            Destinatario = "DESTINATARIO ENVIADO POR FRONT CON LONGITUD MAYOR A CINCO",
            id_Remit_Dest_Int = 2
        };

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
    }

    [Fact]
    public async Task ValidaDimensionCamposAsync_CuandoRemitenteIncluyeIdentificacion_ValidaSoloNombre()
    {
        var repo = new Mock<IValidaDimensionCamposRepository>();
        repo.Setup(r => r.SolicitaLongitudesCamposAsync(100, "DA", It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>()))
            .ReturnsAsync(new AppResponses<Dictionary<string, int>?>
            {
                success = true,
                message = "OK",
                data = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Remitente_Cor"] = 27
                }
            });

        var service = new ValidaDimensionCamposService(repo.Object);
        var request = BuildRequest();
        request.Remitente = new RemitenteRadicacionDto
        {
            Nombre = "Miguel Angel Urueta Miranda|9097497",
            id_Dest_Ext = 9097497
        };

        var result = await service.ValidaDimensionCamposAsync(request, "DA", []);

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
    }

    private static RegistrarRadicacionEntranteRequestDto BuildRequest()
    {
        return new RegistrarRadicacionEntranteRequestDto
        {
            IdPlantilla = 100,
            ASUNTO = "Asunto corto",
            ANEXOS_COR = "A",
            FECHALIMITERESPUESTA = "2026-12-31",
            numeroFolios = 1,
            Remitente = new RemitenteRadicacionDto { Nombre = "Remitente", id_Dest_Ext = 1 },
            Destinatario = new DestinatarioRadicacionDto { Destinatario = "Destino", id_Remit_Dest_Int = 2 },
            TipoRadicado = new TipoRadicadoEntradaDto { IdTipoRadicado = 3, TipoRadicacion = "ENTRANTE" },
            TipoPlantillaRadicado = new TipoPlantillaRadicadoDto { IdTipoPlantillaRdicado = 1, TipoPlantillaRadicado = "RAD" },
            Campos =
            [
                new CampoRadicacionDto { NombreCampo = "Descripcion_Documento", Valor = "Desc" }
            ]
        };
    }

    private sealed class StaticOptionsMonitor<T>(T value) : Microsoft.Extensions.Options.IOptionsMonitor<T>
    {
        public T CurrentValue { get; } = value;

        public T Get(string? name)
        {
            return CurrentValue;
        }

        public IDisposable? OnChange(Action<T, string?> listener)
        {
            return null;
        }
    }
}
