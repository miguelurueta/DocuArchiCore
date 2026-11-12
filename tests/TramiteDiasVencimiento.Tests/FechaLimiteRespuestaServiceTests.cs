using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public class FechaLimiteRespuestaServiceTests
{
    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoHayDatos_RetornaSuccessConFechaCalculada()
    {
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var diasRepo = new Mock<ITotalDiasVencimientoTramiteRepository>();
        var feriadosRepo = new Mock<IListaDiasFeriadosTramiteRepository>();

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

        diasRepo
            .Setup(r => r.SolicitaTotalDiasVencimientoTramite(100, 200, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "OK",
                data = 3,
                errors = []
            });

        var holiday = new DateTime(2026, 11, 2);
        feriadosRepo
            .Setup(r => r.SolicitaListaDiasFeriados("DA"))
            .ReturnsAsync(new AppResponses<List<string>>
            {
                success = true,
                message = "OK",
                data = [holiday.ToString("yyyy-MM-dd")],
                errors = []
            });

        var mapper = BuildMapper();
        var service = new FechaLimiteRespuestaService(
            plantillaRepo.Object,
            diasRepo.Object,
            feriadosRepo.Object,
            mapper.Object);

        var result = await service.SolicitaFechaLimiteRespuesta(200, "DA", new DateTime(2026, 11, 1));

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
        Assert.NotNull(result.data);
        Assert.Equal(200, result.data.IdTipoTramite);
        Assert.Equal(100, result.data.IdPlantilla);
        Assert.Equal(3, result.data.DiasVencimiento);

        Assert.Equal("2026-11-06", result.data.FechaLimiteRespuesta);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoNoHayDias_RetornaSinResultados()
    {
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var diasRepo = new Mock<ITotalDiasVencimientoTramiteRepository>();
        var feriadosRepo = new Mock<IListaDiasFeriadosTramiteRepository>();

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

        diasRepo
            .Setup(r => r.SolicitaTotalDiasVencimientoTramite(100, 999, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "Sin resultados",
                data = 0,
                errors = []
            });

        var mapper = BuildMapper();
        var service = new FechaLimiteRespuestaService(
            plantillaRepo.Object,
            diasRepo.Object,
            feriadosRepo.Object,
            mapper.Object);

        var result = await service.SolicitaFechaLimiteRespuesta(999, "DA");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Null(result.data);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoFechaBaseViene_CalculaDesdeFechaBase()
    {
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var diasRepo = new Mock<ITotalDiasVencimientoTramiteRepository>();
        var feriadosRepo = new Mock<IListaDiasFeriadosTramiteRepository>();
        var fechaBase = new DateTime(2026, 7, 16);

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

        diasRepo
            .Setup(r => r.SolicitaTotalDiasVencimientoTramite(100, 200, "DA"))
            .ReturnsAsync(new AppResponses<int>
            {
                success = true,
                message = "OK",
                data = 1,
                errors = []
            });

        feriadosRepo
            .Setup(r => r.SolicitaListaDiasFeriados("DA"))
            .ReturnsAsync(new AppResponses<List<string>>
            {
                success = true,
                message = "OK",
                data = [],
                errors = []
            });

        var mapper = BuildMapper();
        var service = new FechaLimiteRespuestaService(
            plantillaRepo.Object,
            diasRepo.Object,
            feriadosRepo.Object,
            mapper.Object);

        var result = await service.SolicitaFechaLimiteRespuesta(200, "DA", fechaBase);

        Assert.True(result.success);
        Assert.NotNull(result.data);
        Assert.Equal("2026-07-17", result.data.FechaLimiteRespuesta);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoIdTipoTramiteInvalido_RetornaValidacionSinConsultarRepos()
    {
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var diasRepo = new Mock<ITotalDiasVencimientoTramiteRepository>();
        var feriadosRepo = new Mock<IListaDiasFeriadosTramiteRepository>();

        var service = new FechaLimiteRespuestaService(
            plantillaRepo.Object,
            diasRepo.Object,
            feriadosRepo.Object,
            BuildMapper().Object);

        var result = await service.SolicitaFechaLimiteRespuesta(0, "DA");

        Assert.False(result.success);
        Assert.Contains(result.errors!.Cast<AppError>(), e => e.Field == "idTipoTramite" && e.Type == "Validation");
        plantillaRepo.Verify(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync(It.IsAny<string>(), MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()), Times.Never);
        diasRepo.Verify(r => r.SolicitaTotalDiasVencimientoTramite(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        feriadosRepo.Verify(r => r.SolicitaListaDiasFeriados(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaFechaLimiteRespuesta_CuandoHayExcepcion_RetornaErrorControlado()
    {
        var plantillaRepo = new Mock<ISystemPlantillaRadicadoR>();
        var diasRepo = new Mock<ITotalDiasVencimientoTramiteRepository>();
        var feriadosRepo = new Mock<IListaDiasFeriadosTramiteRepository>();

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

        diasRepo
            .Setup(r => r.SolicitaTotalDiasVencimientoTramite(100, 200, "DA"))
            .ThrowsAsync(new Exception("fallo simulado"));

        var mapper = BuildMapper();
        var service = new FechaLimiteRespuestaService(
            plantillaRepo.Object,
            diasRepo.Object,
            feriadosRepo.Object,
            mapper.Object);

        var result = await service.SolicitaFechaLimiteRespuesta(200, "DA");

        Assert.False(result.success);
        Assert.NotNull(result.errors);
        Assert.Contains(
            result.errors!.Cast<AppError>(),
            e => e.Field == "IdTipoTramite" && e.Message == "Error calculando fecha limite de respuesta");
        Assert.DoesNotContain(
            result.errors!.Cast<AppError>(),
            e => e.Message.Contains("fallo simulado", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("2026-11-01", 1, null, "2026-11-03")]
    [InlineData("2026-10-31", 1, null, "2026-11-03")]
    [InlineData("2026-07-16", 1, null, "2026-07-17")]
    [InlineData("2026-07-17", 1, null, "2026-07-20")]
    [InlineData("2026-07-17", 1, "2026-07-20", "2026-07-21")]
    [InlineData("2026-11-02", 1, "2026-11-02", "2026-11-04")]
    [InlineData("2026-12-31", 1, "2027-01-01", "2027-01-04")]
    public async Task VencimientoUsaReglaLaboralConEntradasExplicitas(string inicio,int dias,string? feriado,string esperado)
    {
        var plantilla=new Mock<ISystemPlantillaRadicadoR>();
        plantilla.Setup(r=>r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>())).ReturnsAsync(new AppResponses<SystemPlantillaRadicado>
        {success=true,data=new(){id_Plantilla=100,Nombre_Plantilla_Radicado="PRUEBA",Tipo_Plantilla="PRUEBA"}});
        var vencimiento=new Mock<ITotalDiasVencimientoTramiteRepository>();
        vencimiento.Setup(r=>r.SolicitaTotalDiasVencimientoTramite(100,200,"DA")).ReturnsAsync(new AppResponses<int>{success=true,data=dias});
        var feriados=new Mock<IListaDiasFeriadosTramiteRepository>();
        feriados.Setup(r=>r.SolicitaListaDiasFeriados("DA")).ReturnsAsync(new AppResponses<List<string>>{success=true,data=feriado==null?[]:[feriado]});
        var servicio=new FechaLimiteRespuestaService(plantilla.Object,vencimiento.Object,feriados.Object,BuildMapper().Object);
        var resultado=await servicio.SolicitaFechaLimiteRespuesta(200,"DA",DateTime.Parse(inicio));
        Assert.True(resultado.success);
        Assert.Equal(esperado,resultado.data.FechaLimiteRespuesta);
    }

    private static Mock<AutoMapper.IMapper> BuildMapper()
    {
        var mapper = new Mock<AutoMapper.IMapper>();
        mapper
            .Setup(m => m.Map<FechaLimiteRespuestaDto>(It.IsAny<object>()))
            .Returns((object source) =>
            {
                var model = (FechaLimiteRespuestaModel)source;
                return new FechaLimiteRespuestaDto
                {
                    IdTipoTramite = model.IdTipoTramite,
                    IdPlantilla = model.IdPlantilla,
                    DiasVencimiento = model.DiasVencimiento,
                    FechaLimiteRespuesta = model.FechaLimiteRespuesta
                };
            });

        return mapper;
    }

    private static DateTime NextWeekday(DateTime candidate)
    {
        var value = candidate.Date;
        while (value.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            value = value.AddDays(1);
        }

        return value;
    }

    private static DateTime CalculateBusinessDueDate(DateTime startDate, int businessDays, IEnumerable<DateTime> holidays)
    {
        var holidaySet = new HashSet<DateTime>(holidays.Select(h => h.Date));
        var current = startDate.Date;
        var added = 0;

        while (added < businessDays)
        {
            current = current.AddDays(1);
            if (current.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                continue;
            }

            if (holidaySet.Contains(current))
            {
                continue;
            }

            added++;
        }

        return current;
    }
}
