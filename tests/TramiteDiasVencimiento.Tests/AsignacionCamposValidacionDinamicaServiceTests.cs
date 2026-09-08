using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.PlantillaValidacion;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AsignacionCamposValidacionDinamicaServiceTests
{
    [Fact]
    public async Task AsignarCamposAsync_IdScriptInvalido_RetornaErrorFuncional()
    {
        var service = CrearService();

        var result = await service.AsignarCamposAsync(
            new AsignacionCamposValidacionDinamicaRequestDto
            {
                IdScript = 0,
                CampoRadicacion = "Destinatario_Cor",
                IdPlantillaRadicacion = 5,
                IdRegistroValidacion = "123"
            },
            "empresa_test",
            "req-1");

        Assert.False(result.success);
        Assert.Equal("VALIDACION_DINAMICA_REQUEST_INVALID", result.meta?.Status);
    }

    [Fact]
    public async Task AsignarCamposAsync_SinDefaultAlias_RetornaErrorClaim()
    {
        var service = CrearService();

        var result = await service.AsignarCamposAsync(
            new AsignacionCamposValidacionDinamicaRequestDto
            {
                IdScript = 12,
                CampoRadicacion = "Destinatario_Cor",
                IdPlantillaRadicacion = 5,
                IdRegistroValidacion = "123"
            },
            "",
            "req-2");

        Assert.False(result.success);
        Assert.Equal("VALIDACION_DINAMICA_CLAIM_REQUIRED", result.meta?.Status);
    }

    [Fact]
    public async Task AsignarCamposAsync_CamposDestinoConfigurados_RetornaSoloLecturaYTruncaPorLongitudDestino()
    {
        var scriptR = new Mock<IRaScriptActividadesR>();
        var plantillaR = new Mock<IPlantillaValidacionR>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var detalleR = new Mock<IDetallePlantillaRadicadoR>();

        scriptR.Setup(x => x.SolicitaEstructuraScripValidacion(12, "empresa_test"))
            .ReturnsAsync(new AppResponse<RaScriptActividades>
            {
                Success = true,
                Message = "YES",
                Data = new RaScriptActividades
                {
                    Id_Script = 12,
                    system_plantilla_radicado_id_Plantilla = 5,
                    NOMBRE_PLANTILLA = "RADICACION",
                    NOMBRE_CAMPO = "Destinatario_Cor",
                    TIPO_SCRIPT = "TOMSELECT",
                    COMBINACION_TECLA = "",
                    Valor_Script = "",
                    Estado_Script = 1,
                    PLATAFORMA_SCRIPT = "WEB"
                }
            });

        plantillaR.Setup(x => x.SolicitaRelacionCamposValidacionDinamica(12, "empresa_test"))
            .ReturnsAsync(new AppResponse<List<RelCamposValRadic>>
            {
                Success = true,
                Message = "YES",
                Data = new List<RelCamposValRadic>
                {
                    new()
                    {
                        id_rel_val_radic = 1,
                        Plantilla_Validacion_Id_Plantilla_Validacion = 9,
                        Script_actividades_Id_Script = 12,
                        Campo_Fuente_Plan_Valid = "IDENTIFICACION",
                        Tipo_Campo_Fuente_Plan_valid = "VARCHAR",
                        Campo_Destino_Plan_Radic = "IDENTIFICACION_REMITENTE",
                        Tipo_Campo_Destino_Plan_Radic = "VARCHAR"
                    }
                }
            });

        plantillaR.Setup(x => x.SolicitaNombrePlantillaValidacion(12, "empresa_test"))
            .ReturnsAsync(new AppResponse<string> { Success = true, Message = "YES", Data = "plantilla_validacion_tercero" });

        camposR.Setup(x => x.RetornaCampoPrimarykeyPlantillaValidacion(9, "empresa_test"))
            .ReturnsAsync(new AppResponse<string> { Success = true, Message = "YES", Data = "ID_TERCERO" });

        plantillaR.Setup(x => x.SolictaDatosFuenteDestinoPlantillaValidacionRemitennte(
                123,
                "plantilla_validacion_tercero",
                "ID_TERCERO",
                It.IsAny<List<RelCamposValRadic>>(),
                "empresa_test"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Message = "YES",
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        { "IDENTIFICACION", "1234567890" }
                    }
                }
            });

        detalleR.Setup(x => x.RetornaDetalleCampoPlantillaRadicacion(5, "IDENTIFICACION_REMITENTE", "empresa_test"))
            .ReturnsAsync(new AppResponse<DetallePlantillaRadicado>
            {
                Success = true,
                Message = "YES",
                Data = new DetallePlantillaRadicado
                {
                    System_Plantilla_Radicado_id_Plantilla = 5,
                    Campo_Plantilla = "IDENTIFICACION_REMITENTE",
                    Tipo_Campo = "VARCHAR",
                    Comportamiento_Campo = "DIGITACION",
                    Alias_Campo = "Identificacion",
                    Orden_Campo = 1,
                    Estado_Campo = 1,
                    Descripcion_Campo = "",
                    Campo_Obligatorio = 0,
                    Campo_rad_interno = 1,
                    Campo_rad_externo = 1,
                    Campo_rad_simple = 1,
                    tam_campo = 5,
                    id_detalle_plantilla_radicado = 10,
                    TagSesion = "CREMIT"
                }
            });

        var service = CrearService(scriptR, plantillaR, camposR, detalleR);

        var result = await service.AsignarCamposAsync(
            new AsignacionCamposValidacionDinamicaRequestDto
            {
                IdScript = 12,
                CampoRadicacion = "Destinatario_Cor",
                IdPlantillaRadicacion = 5,
                IdRegistroValidacion = "123"
            },
            "empresa_test",
            "req-3");

        Assert.True(result.success);
        var campo = Assert.Single(result.data.Campos);
        Assert.Equal("IDENTIFICACION_REMITENTE", campo.NombreCampo);
        Assert.Equal("12345", campo.Valor);
        Assert.True(campo.SoloLectura);
        Assert.Equal("VALIDACION_DINAMICA", campo.Origen);
    }

    private static AsignacionCamposValidacionDinamicaService CrearService(
        Mock<IRaScriptActividadesR>? scriptR = null,
        Mock<IPlantillaValidacionR>? plantillaR = null,
        Mock<ICamposPlantillaValidacionR>? camposR = null,
        Mock<IDetallePlantillaRadicadoR>? detalleR = null)
    {
        return new AsignacionCamposValidacionDinamicaService(
            (scriptR ?? new Mock<IRaScriptActividadesR>()).Object,
            (plantillaR ?? new Mock<IPlantillaValidacionR>()).Object,
            (camposR ?? new Mock<ICamposPlantillaValidacionR>()).Object,
            (detalleR ?? new Mock<IDetallePlantillaRadicadoR>()).Object);
    }
}
