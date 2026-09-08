using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Models.Models.Radicacion.PlantillaValidacion;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion.Errors;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosDuplicidadValidacionServiceTests
{
    [Fact]
    public async Task EvaluarAsync_CuandoCamposModificadosNoIntersectanRegla_OmiteBusquedaDeCandidatos()
    {
        var repository = new Mock<ITercerosDuplicidadReglasRepository>();
        repository.Setup(x => x.ObtenerReglasActivasAsync(1, "DA", "req-360-skip"))
            .ReturnsAsync(new AppResponse<IReadOnlyList<TerceroReglaDuplicidad>>
            {
                Success = true,
                Data =
                [
                    new TerceroReglaDuplicidad
                    {
                        IdReglaDuplicidad = 20,
                        IdPlantillaValidacion = 1,
                        CodigoRegla = "UNQ_DOCUMENTO",
                        NombreRegla = "Documento unico",
                        TipoRegla = "DUPLICIDAD",
                        Accion = "BLOQUEAR",
                        Prioridad = 10,
                        Estado = 1,
                        Campos =
                        [
                            new TerceroReglaDuplicidadCampo
                            {
                                IdReglaDuplicidad = 20,
                                NombreCampo = "IDENTIFICACION",
                                CodigoNormalizador = "DOCUMENTO_COLOMBIA",
                                CodigoComparador = "EXACTO_NORMALIZADO",
                                RequiereUnicoCampo = 1,
                                Estado = 1
                            }
                        ]
                    }
                ]
            });

        var service = new TercerosDuplicidadValidacionService(repository.Object);

        var result = await service.EvaluarAsync(
            1,
            "destinatario_externo",
            "id_Dest_Ext",
            new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["CORREO"] = "nuevo@example.com" },
            [
                new CAMPOS_PLANTILLA_VALIDACION_PQR
                {
                    Nombre_Campo = "IDENTIFICACION",
                    Unico_campo = 1
                },
                new CAMPOS_PLANTILLA_VALIDACION_PQR
                {
                    Nombre_Campo = "CORREO"
                }
            ],
            "DA",
            10,
            ["CORREO"],
            "req-360-skip");

        Assert.True(result.Success);
        repository.Verify(x => x.BuscarCandidatosAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<IReadOnlyCollection<TerceroDuplicidadConsultaCampo>>(),
            It.IsAny<string>(),
            It.IsAny<int?>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EvaluarAsync_NombreSinSufijoJuridico_RemueveSecuenciaSaConPuntos()
    {
        var repository = new Mock<ITercerosDuplicidadReglasRepository>();
        repository.Setup(x => x.ObtenerReglasActivasAsync(1, "DA", "req-359-normalizador"))
            .ReturnsAsync(new AppResponse<IReadOnlyList<TerceroReglaDuplicidad>>
            {
                Success = true,
                Data =
                [
                    new TerceroReglaDuplicidad
                    {
                        IdReglaDuplicidad = 10,
                        IdPlantillaValidacion = 1,
                        CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                        NombreRegla = "Homonimia empresarial",
                        TipoRegla = "HOMONIMIA",
                        Accion = "PERMITIR_CON_CONFIRMACION",
                        Prioridad = 25,
                        Estado = 1,
                        Campos =
                        [
                            new TerceroReglaDuplicidadCampo
                            {
                                IdReglaDuplicidad = 10,
                                NombreCampo = "Nombre_Remitente",
                                CodigoNormalizador = "NOMBRE_SIN_SUFIJO_JURIDICO",
                                CodigoComparador = "EXACTO_NORMALIZADO",
                                RequiereUnicoCampo = 1,
                                Estado = 1
                            }
                        ]
                    }
                ]
            });

        repository.Setup(x => x.BuscarCandidatosAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                It.IsAny<IReadOnlyCollection<TerceroDuplicidadConsultaCampo>>(),
                "DA",
                null,
                "req-359-normalizador"))
            .ReturnsAsync(new AppResponse<IReadOnlyList<TerceroDuplicidadCandidateRow>>
            {
                Success = true,
                Data =
                [
                    new TerceroDuplicidadCandidateRow
                    {
                        IdRegistro = 7,
                        Valores = new Dictionary<string, object?>
                        {
                            ["Nombre_Remitente"] = "EMSA"
                        }
                    }
                ]
            });

        var service = new TercerosDuplicidadValidacionService(repository.Object);

        var result = await service.EvaluarAsync(
            1,
            "destinatario_externo",
            "id_Dest_Ext",
            new Dictionary<string, object?> { ["Nombre_Remitente"] = "EMSA S.A." },
            [
                new CAMPOS_PLANTILLA_VALIDACION_PQR
                {
                    Nombre_Campo = "Nombre_Remitente",
                    Unico_campo = 1
                }
            ],
            "DA",
            null,
            null,
            "req-359-normalizador");

        Assert.False(result.Success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision, result.ErrorCode);
        Assert.Equal("EMSA", result.Duplicidad?.Campos.Single().ValorNormalizado);
        Assert.Equal(7, result.Duplicidad?.Candidatos.Single().IdRegistro);
    }
}
