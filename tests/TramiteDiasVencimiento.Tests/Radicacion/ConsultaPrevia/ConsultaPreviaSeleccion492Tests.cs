using System.Reflection;
using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Query;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Fields;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Query;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Unidad/controlados: no sustituyen la aceptación API/JWT/MySQL ni la interacción real de React.
public sealed class ConsultaPreviaSeleccion492Tests
{
    [Fact]
    public void Catalogo_AgrupaEtiquetasSinPerderIdsHistoricos()
    {
        var result = SeleccionConsultaPreviaService.AgruparOpcionesSeleccionConsultaPrevia([
            new() { IdValor = 9, Texto = " WEB " }, new() { IdValor = 2, Texto = "Web" },
            new() { IdValor = 3, Texto = "Ventanilla" }, new() { IdValor = 2, Texto = "Web" }
        ]);
        Assert.Equal(2, result.Count);
        var web = result[0];
        Assert.Equal("2", web.Valor);
        Assert.Equal("Web", web.Etiqueta);
        Assert.Contains("9", web.Equivalencias);
        Assert.Contains("2", web.Equivalencias);
        Assert.Contains("WEB", web.Equivalencias, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(1, web.Equivalencias.Count(v => v == "2"));
    }

    [Theory]
    [InlineData("id_reutilizado")]
    [InlineData("id_texto_ambiguo")]
    [InlineData("id_invalido")]
    [InlineData("etiqueta_vacia")]
    public void Catalogo_RechazaAmbiguedadSinElegirArbitrariamente(string caso)
    {
        RegistroSeleccionConsultaPrevia[] rows = caso switch
        {
            "id_reutilizado" => [new() { IdValor = 1, Texto = "Web" }, new() { IdValor = 1, Texto = "Papel" }],
            "id_texto_ambiguo" => [new() { IdValor = 1, Texto = "Web" }, new() { IdValor = 2, Texto = "1" }],
            "id_invalido" => [new() { IdValor = 0, Texto = "Web" }],
            _ => [new() { IdValor = 1, Texto = " " }]
        };
        var error = Assert.Throws<DatabaseOperationDiagnosticException>(() => SeleccionConsultaPreviaService.AgruparOpcionesSeleccionConsultaPrevia(rows));
        Assert.Equal("consulta-previa-documental-EsquemaIncompatible", error.Diagnostic.Operation);
        Assert.Null(error.InnerException);
    }

    [Theory]
    [InlineData("GRUPOSOCIAL", "tipoPoblacion")]
    [InlineData("MEDIORECEPCION", "tipoRecepcion")]
    public async Task Estructura_PublicaSelectCanonicoConOpcionesDelCatalogo(string physical, string canonical)
    {
        var (estructura, _, catalogo) = CrearServicios(physical);
        var result = await estructura.GetEstructuraAsync(10, "entrante", "DA", 5, "492:seleccion", default);
        Assert.True(result.success);
        var field = Assert.Single(result.data.Campos, c => c.NombreCampo == physical);
        Assert.Equal(canonical, field.NombreCanonico);
        Assert.Equal("select", field.Control);
        Assert.Equal("equals", field.Operador);
        Assert.Null(field.Autocomplete);
        Assert.Equal("2", Assert.Single(field.Opciones).Value);
        Assert.Equal("Web", Assert.Single(field.Opciones).Label);
        var json = JsonSerializer.Serialize(field);
        Assert.DoesNotContain("Equivalencias", json);
        Assert.DoesNotContain("ComportamientoCampo", json);
        catalogo.Verify(r => r.ConsultarOpcionesCampoSeleccionAsync(10, physical, "DA", default), Times.Once);
    }

    [Theory]
    [InlineData("2")]
    [InlineData("9")]
    [InlineData("Web")]
    [InlineData(" WEB ")]
    public async Task Query_AcreditaIdOTextoComoUnGrupoUnico(string value)
    {
        var (estructura, seleccion, _) = CrearServicios("GRUPOSOCIAL");
        ConsultaPreviaRadicadoQuery? plan = null;
        var repo = new Mock<IConsultaPreviaRadicadoRepository>();
        repo.Setup(r => r.QueryRadicadosAsync(It.IsAny<ConsultaPreviaRadicadoQuery>(), "DA", "492:seleccion", default))
            .Callback<ConsultaPreviaRadicadoQuery, string, string, CancellationToken>((q, _, _, _) => plan = q)
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult());
        var service = new ConsultaPreviaRadicadoQueryService(estructura, repo.Object, new(), new ConsultaPreviaRadicadoFieldResolver(),
            ConsultaPreviaDependenciasPrueba.CrearResolucion(), seleccion: seleccion);
        var result = await service.QueryAsync(Request(value), "DA", 5, "492:seleccion", default);
        Assert.True(result.success);
        var filter = Assert.Single(plan!.Filtros);
        Assert.Equal("equals", filter.Operador);
        Assert.Equal("r.GRUPOSOCIAL", filter.Columna);
        Assert.Contains("2", filter.ValoresEquivalentes);
        Assert.Contains("9", filter.ValoresEquivalentes);
        Assert.Contains("Web", filter.ValoresEquivalentes, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("Equivalencias", JsonSerializer.Serialize(result));
    }

    [Theory]
    [InlineData("002", "equals", ConsultaPreviaRadicadoErrorCatalog.QueryRequestInvalido)]
    [InlineData("OTRA_OPCION", "equals", ConsultaPreviaRadicadoErrorCatalog.QueryRequestInvalido)]
    [InlineData("Web", "contains", ConsultaPreviaRadicadoErrorCatalog.QueryOperadorInvalido)]
    public async Task Query_NoConvierteNumerosNiAdmiteOpcionesAjenas(string value, string operation, string expected)
    {
        var (estructura, seleccion, _) = CrearServicios("GRUPOSOCIAL");
        var repo = new Mock<IConsultaPreviaRadicadoRepository>(MockBehavior.Strict);
        var service = new ConsultaPreviaRadicadoQueryService(estructura, repo.Object, new(), new ConsultaPreviaRadicadoFieldResolver(),
            ConsultaPreviaDependenciasPrueba.CrearResolucion(), seleccion: seleccion);
        var request = Request(value);request.Filtros[0].Operador = operation;
        var result = await service.QueryAsync(request, "DA", 5, "492:seleccion", default);
        Assert.False(result.success);
        Assert.Equal(expected, result.meta?.Status);
        Assert.Empty(repo.Invocations);
    }

    [Fact]
    public async Task Query_SeleccionVaciaNoAgregaPredicado()
    {
        var (estructura, seleccion, _) = CrearServicios("GRUPOSOCIAL");
        var repo = new Mock<IConsultaPreviaRadicadoRepository>();
        repo.Setup(r => r.QueryRadicadosAsync(It.Is<ConsultaPreviaRadicadoQuery>(q => q.Filtros.Count == 0), "DA", "492:seleccion", default))
            .ReturnsAsync(new ConsultaPreviaRadicadoQueryResult());
        var service = new ConsultaPreviaRadicadoQueryService(estructura, repo.Object, new(), new ConsultaPreviaRadicadoFieldResolver(),
            ConsultaPreviaDependenciasPrueba.CrearResolucion(), seleccion: seleccion);
        Assert.True((await service.QueryAsync(Request(" "), "DA", 5, "492:seleccion", default)).success);
        repo.VerifyAll();
    }

    [Theory]
    [InlineData("campo_ajeno", "select", true, 0)]
    [InlineData("GRUPOSOCIAL", "text", true, 0)]
    [InlineData("GRUPOSOCIAL", "select", false, 0)]
    [InlineData("GRUPOSOCIAL", "select", true, 1)]
    public void Whitelist_SeleccionNoHabilitaCamposFueraDePolitica(string physical, string control, bool visible, int sistema)
    {
        Assert.Empty(new ConsultaPreviaRadicadoFieldResolver().ResolveAllowedFields([new()
        {
            NombreCampo = physical, NombreCanonico = "tipoPoblacion", ComportamientoCampo = "SELECCION",
            Control = control, Visible = visible, CampoSistema = sistema
        }]));
    }

    [Fact]
    public async Task Catalogo_VacioEsValidoSinOpcionesInventadas()
    {
        var repo = new Mock<ICatalogoSeleccionConsultaPreviaRepository>();
        repo.Setup(r => r.ConsultarOpcionesCampoSeleccionAsync(10, "GRUPOSOCIAL", "DA", default)).ReturnsAsync([]);
        Assert.Empty(await new SeleccionConsultaPreviaService(repo.Object).ConsultarOpcionesSeleccionConsultaPreviaAsync(10, "GRUPOSOCIAL", "DA", default));
    }

    [Fact]
    public async Task Catalogo_NoComparteOpcionesEntreAliasNiPlantillas()
    {
        var repo = new Mock<ICatalogoSeleccionConsultaPreviaRepository>(MockBehavior.Strict);
        repo.Setup(r => r.ConsultarOpcionesCampoSeleccionAsync(10, "GRUPOSOCIAL", "DA", default))
            .ReturnsAsync([new() { IdValor = 2, Texto = "Web" }]);
        repo.Setup(r => r.ConsultarOpcionesCampoSeleccionAsync(10, "GRUPOSOCIAL", "OTRO", default))
            .ReturnsAsync([new() { IdValor = 3, Texto = "Papel" }]);
        repo.Setup(r => r.ConsultarOpcionesCampoSeleccionAsync(11, "GRUPOSOCIAL", "DA", default))
            .ReturnsAsync([new() { IdValor = 4, Texto = "Portal" }]);
        var service = new SeleccionConsultaPreviaService(repo.Object);
        Assert.Equal("2", Assert.Single(await service.ConsultarOpcionesSeleccionConsultaPreviaAsync(10, "GRUPOSOCIAL", "DA", default)).Valor);
        Assert.Equal("3", Assert.Single(await service.ConsultarOpcionesSeleccionConsultaPreviaAsync(10, "GRUPOSOCIAL", "OTRO", default)).Valor);
        Assert.Equal("4", Assert.Single(await service.ConsultarOpcionesSeleccionConsultaPreviaAsync(11, "GRUPOSOCIAL", "DA", default)).Valor);
        repo.VerifyAll();
    }

    [Theory]
    [InlineData("exception")]
    [InlineData("cause")]
    [InlineData("no_cause")]
    public async Task Repository_CatalogoFallidoConservaCausaSinExitoVacio(string caso)
    {
        var motor = new Mock<IDapperCrudEngine>();
        var causa = new TimeoutException("SELECT sensible password=NO_PUBLICAR_492");
        var setup = motor.Setup(r => r.GetAllAsync<RegistroSeleccionConsultaPrevia>(It.IsAny<QueryOptions>()));
        if (caso == "exception") setup.ThrowsAsync(causa);
        else
        {
            var result = new QueryResult<RegistroSeleccionConsultaPrevia> { Success = false, ErrorMessage = "NO_PUBLICAR_492" };
            if (caso == "cause") typeof(QueryResult<RegistroSeleccionConsultaPrevia>).GetProperty("Cause", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(result, causa);
            setup.ReturnsAsync(result);
        }
        var repo = new CatalogoSeleccionConsultaPreviaRepository(motor.Object);
        var error = await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.ConsultarOpcionesCampoSeleccionAsync(10, "GRUPOSOCIAL", "DA", default));
        Assert.Same(caso == "no_cause" ? null : causa, error.Diagnostic.Cause);
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();
        var response = factory.CrearFalloLecturaConsultaPrevia<object>(ConsultaPreviaRadicadoErrorCatalog.QueryRepositoryError, "catalogo", "492", "query", error);
        Assert.Equal(caso == "no_cause" ? "DOCUMENTAL_CAUSA_NO_DISPONIBLE" : "DOCUMENTAL_CONSULTA_TIMEOUT", response.meta!.Metadata!["TechnicalCode"]);
        Assert.DoesNotContain("NO_PUBLICAR_492", JsonSerializer.Serialize(response));
        var options = Assert.IsType<QueryOptions>(Assert.Single(motor.Invocations).Arguments[0]);
        Assert.Equal(10L, options.Filters["System_Plantilla_Radicado_id_Plantilla"]);
        Assert.Equal("GRUPOSOCIAL", options.Filters["Campo_Plantilla"]);
        Assert.Equal("DA", options.DefaultAlias);
        Assert.False(options.EnableAudit);
        Assert.Null(options.Limit);
    }

    [Fact]
    public async Task Repository_SeleccionConstruyeMismoPredicadoParaFilasYCount()
    {
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(r => r.GetAllAsync<object>(It.IsAny<QueryOptions>())).ReturnsAsync(new QueryResult<object> { Success = true });
        var repo = new ConsultaPreviaRadicadoRepository(motor.Object, ConsultaPreviaDependenciasPrueba.CrearFuente());
        // El COUNT no se simula exitoso: se inspecciona el plan emitido y se conserva su fallo sin causa.
        await Assert.ThrowsAsync<DatabaseOperationDiagnosticException>(() => repo.QueryRadicadosAsync(new()
        {
            IdPlantilla = 10, Tipo = "entrante", PageSize = 5, Sort = new() { Columna = "r.Consecutivo_Rad" },
            Filtros = [new() { NombreCanonico = "tipoPoblacion", Columna = "r.GRUPOSOCIAL", Operador = "equals", ValoresEquivalentes = ["2", "9", "Web"] }]
        }, "DA", "492", default));
        var calls = motor.Invocations.Select(i => Assert.IsType<QueryOptions>(i.Arguments[0])).ToArray();
        Assert.Equal(2, calls.Length);
        Assert.Equal(calls[0].TableName, calls[1].TableName);
        Assert.Equal(calls[0].SubQuery, calls[1].SubQuery);
        Assert.Contains("LTRIM(RTRIM(CAST(r.GRUPOSOCIAL AS CHAR))) IN (", calls[0].SubQuery);
        Assert.DoesNotContain("Web", calls[0].SubQuery);
        Assert.Equal(calls[0].RawParameters.OrderBy(p => p.Key), calls[1].RawParameters.OrderBy(p => p.Key));
        Assert.All(calls[0].RawParameters.Where(p => p.Key.Contains("Seleccion")), p => Assert.IsType<string>(p.Value));
    }

    private static ConsultaPreviaRadicadoQueryRequestDto Request(string value) => new()
    {
        IdPlantilla = 10, Tipo = "entrante", Page = 1, PageSize = 25,
        Filtros = [new() { NombreCanonico = "tipoPoblacion", Operador = "equals", Valor = value }]
    };

    private static (ConsultaPreviaRadicadoEstructuraService, ISeleccionConsultaPreviaService, Mock<ICatalogoSeleccionConsultaPreviaRepository>) CrearServicios(string physical)
    {
        var metadata = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        metadata.Setup(r => r.GetCamposEstructuraAsync(It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(), "DA", "492:seleccion", default))
            .ReturnsAsync([new() { IdPlantilla = 10, NombreCampo = physical, Etiqueta = "Selección", TipoCampo = "VARCHAR", ComportamientoCampo = "SELECCION", Visible = true, CampoSistema = 0 }]);
        var catalogo = new Mock<ICatalogoSeleccionConsultaPreviaRepository>();
        catalogo.Setup(r => r.ConsultarOpcionesCampoSeleccionAsync(10, physical, "DA", default))
            .ReturnsAsync([new() { IdValor = 2, Texto = "Web" }, new() { IdValor = 9, Texto = " WEB " }]);
        var seleccion = new SeleccionConsultaPreviaService(catalogo.Object);
        return (new(metadata.Object, new(), seleccion: seleccion), seleccion, catalogo);
    }
}
