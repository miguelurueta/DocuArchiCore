using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ListaDocumentosRadicadosRepositoryTests
{
    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_CuandoRequestValido_ConstruyeQueryOptionsParametrizado()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var captured = new List<QueryOptions>();

        dapper
            .Setup(engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(captured.Add)
            .ReturnsAsync(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new ListaDocumentosRadicadosLegacyRowDto
                    {
                        ID = 15416,
                        DBT = 778,
                        PAG = 4,
                        TIPODOCUMENTO = "Factura",
                        ESTADO_FIRMA_DIGITAL = "PENDIENTE",
                        ENLASE = "2500466700035"
                    }
                ]
            });

        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);
        var request = new ListaDocumentosRadicadosTreeQueryRequestDto
        {
            NombreGabinete = "WF_DOCS",
            CampoRadicado = "ENLASE",
            Radicado = "2500466700035",
            SortField = "NO_PERMITIDO",
            SortDir = "DESC",
            Page = 2,
            PageSize = 30,
            StructuredFilters =
            [
                new WorkflowStructuredFilterDto { Field = "TIPODOCUMENTO", Operator = "eq", Value = "Factura" },
                new WorkflowStructuredFilterDto { Field = "INYECCION_SQL", Operator = "=", Value = "X" },
                new WorkflowStructuredFilterDto { Field = "PAG", Operator = "like", Value = "4" }
            ]
        };

        var result = await repository.SolicitaDocumentosRelacionadosAsync(request, "DA");

        Assert.True(result.success);
        Assert.Equal("OK", result.message);
        Assert.Single(result.data.Rows);
        Assert.Equal(1, result.data.TotalRecords);
        Assert.Equal(2, captured.Count);
        var dataQuery = captured[0];
        Assert.Equal("WF_DOCS", dataQuery.TableName);
        Assert.Equal("DA", dataQuery.DefaultAlias);
        Assert.Equal(30, dataQuery.Limit);
        Assert.Equal(30, dataQuery.Offset);
        Assert.Contains("ID", dataQuery.Columns);
        Assert.Contains("ESTADO_FIRMA_DIGITAL", dataQuery.Columns);
        Assert.Single(dataQuery.OrderByFields);
        Assert.Equal("ID", dataQuery.OrderByFields[0].Column);
        Assert.Equal("DESC", dataQuery.OrderByFields[0].Direction);
        Assert.Equal("2500466700035", dataQuery.Filters["ENLASE"]);
        Assert.Equal("Factura", dataQuery.Filters["TIPODOCUMENTO"]);
        Assert.Contains(dataQuery.RawConditions, condition => condition.Contains("NOT EXISTS", StringComparison.OrdinalIgnoreCase));
        Assert.Equal("WF_DOCS", dataQuery.RawParameters["NombreGabineteAnexo"]);
        Assert.DoesNotContain("INYECCION_SQL", dataQuery.Filters.Keys, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("PAG", dataQuery.Filters.Keys, StringComparer.OrdinalIgnoreCase);
        Assert.Null(captured[1].Limit);
        Assert.Null(captured[1].Offset);
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_EnablePaginationFalse_NoAplicaLimitOffsetNiConsultaConteo()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;

        dapper
            .Setup(engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
            {
                Success = true,
                Data =
                [
                    new ListaDocumentosRadicadosLegacyRowDto { ID = 1 },
                    new ListaDocumentosRadicadosLegacyRowDto { ID = 9964 }
                ]
            });

        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                EnablePagination = false,
                DocumentRelationScope = "includeResponseAttachments"
            },
            "DA");

        Assert.True(result.success);
        Assert.Equal(2, result.data.TotalRecords);
        Assert.Equal(2, result.data.Rows.Count);
        Assert.NotNull(captured);
        Assert.Null(captured!.Limit);
        Assert.Null(captured.Offset);
        Assert.Empty(captured.RawConditions);
        dapper.Verify(
            engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()),
            Times.Once);
    }

    [Theory]
    [InlineData("documentsOnly", "AND NOT EXISTS")]
    [InlineData("responseAttachmentsOnly", "AND EXISTS")]
    public async Task SolicitaDocumentosRelacionadosAsync_AplicaScopeAnexosConParametro(string scope, string expectedCondition)
    {
        var dapper = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;

        dapper
            .Setup(engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured ??= options)
            .ReturnsAsync(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
            {
                Success = true,
                Data = []
            });

        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                DocumentRelationScope = scope
            },
            "DA");

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Contains(captured!.RawConditions, condition => condition.Contains(expectedCondition, StringComparison.OrdinalIgnoreCase));
        Assert.Equal("CORRESPO", captured.RawParameters["NombreGabineteAnexo"]);
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_ScopeInvalido_RetornaValidationYSinConsultarDapper()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "WF_DOCS",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                DocumentRelationScope = "invalid"
            },
            "DA");

        Assert.False(result.success);
        Assert.Equal("DocumentRelationScope invalido", result.message);
        dapper.Verify(
            engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_CuandoNombreGabineteEsInvalido_RetornaValidationYSinConsultarDapper()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "WF_DOCS;DROP TABLE X",
                Search = "ABC"
            },
            "DA");

        Assert.False(result.success);
        Assert.Equal("NombreGabinete invalido", result.message);
        Assert.Equal("validation", result.meta?.Status);
        Assert.Contains(result.errors!.OfType<AppError>(), error => error.Field == "NombreGabinete");
        dapper.Verify(
            engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_CuandoEngineFalla_RetornaErrorControlado()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        dapper
            .Setup(engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
            {
                Success = false,
                Message = "boom"
            });

        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "WF_DOCS",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035"
            },
            "DA");

        Assert.False(result.success);
        Assert.Equal("Error al consultar documentos relacionados", result.message);
        Assert.Equal("error", result.meta?.Status);
        Assert.Contains(result.errors!.OfType<AppError>(), error => error.Field == "SolicitaDocumentosRelacionadosAsync");
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_CuandoCampoRadicadoEsInvalido_RetornaValidationYSinConsultarDapper()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "WF_DOCS",
                CampoRadicado = "TIPODOCUMENTO",
                Radicado = "2500466700035"
            },
            "DA");

        Assert.False(result.success);
        Assert.Equal("CampoRadicado invalido", result.message);
        Assert.Equal("validation", result.meta?.Status);
        dapper.Verify(
            engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaDocumentosRelacionadosAsync_CuandoRadicadoEsVacioYHaySearch_RetornaValidationYSinFallback()
    {
        var dapper = new Mock<IDapperCrudEngine>();
        var repository = new ListaDocumentosRadicadosRepository(dapper.Object);

        var result = await repository.SolicitaDocumentosRelacionadosAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                NombreGabinete = "WF_DOCS",
                CampoRadicado = "ENLASE",
                Radicado = " ",
                Search = "2500466700035"
            },
            "DA");

        Assert.False(result.success);
        Assert.Equal("Radicado requerido", result.message);
        Assert.Equal("validation", result.meta?.Status);
        dapper.Verify(
            engine => engine.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()),
            Times.Never);
    }
}

