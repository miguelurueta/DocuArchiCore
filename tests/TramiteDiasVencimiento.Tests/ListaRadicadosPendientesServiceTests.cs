using AutoMapper;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.UI.MuiTable;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public class ListaRadicadosPendientesServiceTests
{
    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoHayDatos_RetornaTablaDinamica()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();
        DynamicUiTableBuildInput? capturedInput = null;

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));

        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });

        pendientesRepo
            .Setup(r => r.SolicitaListaRadicadosPendientes(
                100,
                55,
                "DA",
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new ListaRadicadosPendientesRow
                    {
                        id_estado_radicado = 1,
                        consecutivo_radicado = "RAD-1",
                        remitente = "Juan",
                        tramite = "Peticion",
                        fecha_registro = new DateTime(2026, 3, 2),
                        id_tarea_workflow = 77
                    }
                ],
                errors = []
            });

        mapper
            .Setup(m => m.Map<List<ListaRadicadosPendientesDto>>(It.IsAny<List<ListaRadicadosPendientesRow>>()))
            .Returns(
            [
                new ListaRadicadosPendientesDto
                {
                    id_estado_radicado = 1,
                    consecutivo_radicado = "RAD-1",
                    remitente = "Juan",
                    tramite = "Peticion",
                    fecha_registro = "2026-03-02",
                    id_tarea_workflow = 77
                }
            ]);

        builder
            .Setup(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()))
            .Callback<DynamicUiTableBuildInput>(input => capturedInput = input)
            .ReturnsAsync(new DynamicUiTableDto
            {
                TableId = "lista-radicados-pendientes",
                Rows =
                [
                    new UiRowDto
                    {
                        Id = "1",
                        Values = new Dictionary<string, object?>
                        {
                            ["id_estado_radicado"] = 1L,
                            ["consecutivo_radicado"] = "RAD-1"
                        }
                    }
                ],
                CellActions =
                [
                    new UiCellActionDto
                    {
                        ColumnKey = "actions",
                        Action = new UiActionDto
                        {
                            ActionId = "asignacion-tarea",
                            Request = new DynamicUiActionRequestDto
                            {
                                RowIdField = "id_estado_radicado"
                            }
                        }
                    }
                ]
            });

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(10, "DA");

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
        Assert.NotNull(result.data);
        Assert.Equal("lista-radicados-pendientes", result.data.TableId);
        Assert.NotNull(capturedInput);
        Assert.Equal("lista-radicados-pendientes", capturedInput!.Request.TableId);
        Assert.Single(capturedInput.CellActions);
        Assert.Equal("actions", capturedInput.CellActions[0].ColumnKey);
        var actionRequest = Assert.IsType<DynamicUiActionRequestDto>(capturedInput.CellActions[0].Action.Request);
        Assert.Equal("id_estado_radicado", actionRequest.RowIdField);
        Assert.Equal("id_estado_radicado", actionRequest.PayloadFields!["id_estado_radicado"]);
        Assert.Equal("id_tarea_workflow", actionRequest.PayloadFields["id_tarea_workflow"]);
        Assert.Equal("consecutivo_radicado", actionRequest.PayloadFields["consecutivo_radicado"]);
        Assert.Contains(capturedInput.Columns, c => c.Key == "tramite" && c.Visible);
        Assert.Contains(capturedInput.Columns, c => c.Key == "id_tarea_workflow" && !c.Visible);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoNoHayRegistros_RetornaSinResultados()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));

        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });

        pendientesRepo
            .Setup(r => r.SolicitaListaRadicadosPendientes(
                100,
                55,
                "DA",
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>>
            {
                success = true,
                message = "Sin resultados",
                data = null!,
                errors = []
            });

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(10, "DA");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Null(result.data);
        builder.Verify(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_PostServerSide_CuandoNoHayRegistros_RetornaTablaVaciaConPaginacion()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();
        DynamicUiTableBuildInput? capturedInput = null;

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));

        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });

        pendientesRepo
            .Setup(r => r.SolicitaListaRadicadosPendientes(
                100,
                55,
                "DA",
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>>
            {
                success = true,
                message = "Sin resultados",
                data = null!,
                errors = []
            });

        pendientesRepo
            .Setup(r => r.CuentaListaRadicadosPendientes(100, 55, "DA", "2200466700018"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "OK",
                data = 0,
                errors = []
            });

        builder
            .Setup(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()))
            .Callback<DynamicUiTableBuildInput>(input => capturedInput = input)
            .ReturnsAsync(new DynamicUiTableDto
            {
                TableId = "lista-radicados-pendientes",
                Rows = [],
                Pagination = new PaginationDto { Page = 1, PageSize = 5, Total = 0 }
            });

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(
            10,
            "DA",
            new DynamicUiTableQueryRequestDto
            {
                Page = 1,
                PageSize = 5,
                Search = "2200466700018"
            });

        Assert.True(result.success, result.message);
        Assert.Equal("OK", result.message);
        Assert.NotNull(result.data);
        Assert.NotNull(capturedInput);
        Assert.Empty(capturedInput!.Rows);
        Assert.Equal(0, capturedInput.Total);
        Assert.Contains(capturedInput.Columns, c => c.Key == "tramite");
        Assert.Single(capturedInput.CellActions);
        mapper.Verify(
            m => m.Map<List<ListaRadicadosPendientesDto>>(It.IsAny<List<ListaRadicadosPendientesRow>>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoUsuarioRadicadorRelacionadoEsInvalido_RetornaErrorValidacion()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(0));

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(10, "DA");

        Assert.False(result.success);
        Assert.Equal("El usuario radicador relacionado al usuario de gestión es null o 0", result.message);
        Assert.NotNull(result.errors);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Field == "usuarioGestion.data.Relacion_Id_Usuario_Radicacion");
        Assert.Null(result.data);

        plantillaRepo.Verify(
            p => p.ConsultarPlantillaPredeterminadaPorDireccionAsync(It.IsAny<string>(), MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()),
            Times.Never);
        pendientesRepo.Verify(
            p => p.SolicitaListaRadicadosPendientes(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
        builder.Verify(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoBuilderLanzaExcepcion_RetornaErrorControlado()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));

        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });

        pendientesRepo
            .Setup(r => r.SolicitaListaRadicadosPendientes(
                100,
                55,
                "DA",
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new ListaRadicadosPendientesRow
                    {
                        id_estado_radicado = 1,
                        consecutivo_radicado = "RAD-1",
                        remitente = "Juan",
                        tramite = "Peticion",
                        fecha_registro = new DateTime(2026, 3, 2),
                        id_tarea_workflow = 77
                    }
                ],
                errors = []
            });

        mapper
            .Setup(m => m.Map<List<ListaRadicadosPendientesDto>>(It.IsAny<List<ListaRadicadosPendientesRow>>()))
            .Returns(
            [
                new ListaRadicadosPendientesDto
                {
                    id_estado_radicado = 1,
                    consecutivo_radicado = "RAD-1",
                    remitente = "Juan",
                    tramite = "Peticion",
                    fecha_registro = "2026-03-02",
                    id_tarea_workflow = 77
                }
            ]);

        builder
            .Setup(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()))
            .ThrowsAsync(new InvalidOperationException("boom"));

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(10, "DA");

        Assert.False(result.success);
        Assert.Equal("Error al obtener radicados pendientes", result.message);
        Assert.NotNull(result.errors);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Type == "Exception" && e.Message == "boom");
        Assert.Null(result.data);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_PostServerSide_NormalizaRequestYUsaTotalFiltrado()
    {
        var remitRepo = new Mock<IRemitDestInternoR>();
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var pendientesRepo = new Mock<IListaRadicadosPendientesRepository>();
        var builder = new Mock<IDynamicUiTableBuilder>();
        var mapper = new Mock<IMapper>();
        DynamicUiTableBuildInput? capturedInput = null;

        remitRepo
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
            .ReturnsAsync(BuildUsuarioGestionResponse(55));

        plantillaRepo
            .Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
            {
                success = true,
                message = "YES",
                data = new SystemPlantillaRadicado
                {
                    id_Plantilla = 100,
                    Nombre_Plantilla_Radicado = "Default",
                    Tipo_Plantilla = "GEN"
                },
                errors = []
            });

        pendientesRepo
            .Setup(r => r.SolicitaListaRadicadosPendientes(100, 55, "DA", 10, 20, "RAD", "tramite", "asc"))
            .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>>
            {
                success = true,
                message = "OK",
                data =
                [
                    new ListaRadicadosPendientesRow
                    {
                        id_estado_radicado = 1,
                        consecutivo_radicado = "RAD-1",
                        remitente = "Juan",
                        tramite = "Peticion",
                        fecha_registro = new DateTime(2026, 3, 2),
                        id_tarea_workflow = 77
                    }
                ],
                errors = []
            });

        pendientesRepo
            .Setup(r => r.CuentaListaRadicadosPendientes(100, 55, "DA", "RAD"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "OK",
                data = 34,
                errors = []
            });

        mapper
            .Setup(m => m.Map<List<ListaRadicadosPendientesDto>>(It.IsAny<List<ListaRadicadosPendientesRow>>()))
            .Returns(
            [
                new ListaRadicadosPendientesDto
                {
                    id_estado_radicado = 1,
                    consecutivo_radicado = "RAD-1",
                    remitente = "Juan",
                    tramite = "Peticion",
                    fecha_registro = "2026-03-02",
                    id_tarea_workflow = 77
                }
            ]);

        builder
            .Setup(b => b.BuildAsync(It.IsAny<DynamicUiTableBuildInput>()))
            .Callback<DynamicUiTableBuildInput>(input => capturedInput = input)
            .ReturnsAsync(new DynamicUiTableDto
            {
                TableId = "lista-radicados-pendientes",
                Pagination = new PaginationDto { Page = 3, PageSize = 10, Total = 34 }
            });

        var service = new ListaRadicadosPendientesService(
            remitRepo.Object,
            plantillaRepo.Object,
            pendientesRepo.Object,
            builder.Object,
            mapper.Object);

        var result = await service.SolicitaListaRadicadosPendientes(
            10,
            "DA",
            new DynamicUiTableQueryRequestDto
            {
                Page = 3,
                PageSize = 10,
                Search = " RAD ",
                SortField = "tramite",
                SortDir = "ASC"
            });

        Assert.True(result.success);
        Assert.NotNull(capturedInput);
        Assert.Equal(3, capturedInput!.Request.Page);
        Assert.Equal(10, capturedInput.Request.PageSize);
        Assert.Equal("RAD", capturedInput.Request.Search);
        Assert.Equal("tramite", capturedInput.Request.SortField);
        Assert.Equal("asc", capturedInput.Request.SortDir);
        Assert.Equal(34, capturedInput.Total);
    }

    private static AppResponses<RemitDestInterno> BuildUsuarioGestionResponse(int idUsuarioRadicacion) =>
        new()
        {
            success = true,
            message = "YES",
            data = new RemitDestInterno
            {
                Id_Remit_Dest_Int = 10,
                Relacion_Id_Usuario_Radicacion = idUsuarioRadicacion,
                Nombre_Remitente = string.Empty,
                Cargo_Remite = string.Empty,
                Login_Usuario = string.Empty,
                Pasw_Usuario = string.Empty,
                Correo_Electronico = string.Empty,
                Telefono_Usuario = string.Empty,
                Firma_Usuario = [],
                Pasw_Encript = string.Empty,
                Relacion_Workflow_Login = string.Empty,
                Relacion_Da_Login = string.Empty,
                Relacion_Login_Radicacion = string.Empty,
                Identificacion = string.Empty,
                Direccion = string.Empty,
                Relacion_Workflow_Login_Extend = string.Empty
            },
            errors = []
        };
}
