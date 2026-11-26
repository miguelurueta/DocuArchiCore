using Dapper;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ListaDocumentosRadicadosRepositoryIntegrationTests
{
    [Fact]
    public async Task ConsultaReal_AislaRadicadosEnFilasYTotal_AnteFiltrosDeRelacionYPaginacion()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36")
            .WithDatabase("scrum503_aislamiento").WithUsername("root")
            .WithPassword("isolated-test-only").Build();
        await contenedor.StartAsync();
        await using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        await conexion.ExecuteAsync("""
            CREATE TABLE CORRESPO (
                ID BIGINT PRIMARY KEY, DBT INT NOT NULL, PAG INT NOT NULL,
                TIPODOCUMENTO VARCHAR(60), ESTADO_FIRMA_DIGITAL VARCHAR(10), ENLASE VARCHAR(40)
            ) ENGINE=InnoDB;
            CREATE TABLE ra_anexos_respuesta (
                nombre_gabinete VARCHAR(60), id_imagen_gabinete BIGINT
            ) ENGINE=InnoDB;
            INSERT INTO CORRESPO VALUES
                (101, 1, 1, 'Factura', '0', 'R-1'),
                (102, 1, 2, 'Factura', '0', 'R-1'),
                (103, 2, 1, 'Anexo', '0', 'R-1'),
                (201, 1, 1, 'Factura', '0', 'R-2'),
                (202, 1, 2, 'Factura', '0', 'R-2');
            INSERT INTO ra_anexos_respuesta VALUES ('CORRESPO', 103);
            """);
        var fabrica = new ExpedienteSubserieLookupMySqlTests.TestConnectionFactory(contenedor.GetConnectionString());
        var repositorio = new ListaDocumentosRadicadosRepository(new DapperCrudEngine(fabrica));

        foreach (var campo in new[] { "ENLASE", "enlase", "EnLaSe", "RADICADO", "radicado" })
        {
            foreach (var pagina in new[] { 1, 2, 3 })
            {
                var solicitud = CrearSolicitud(campo);
                solicitud.Page = pagina;
                var resultado = await repositorio.SolicitaDocumentosRelacionadosAsync(solicitud, "da");

                Assert.True(resultado.success, resultado.message);
                Assert.Equal(2, resultado.data!.TotalRecords);
                Assert.Equal(pagina < 3 ? new long[] { 100 + pagina } : [],
                    resultado.data.Rows.Select(fila => fila.ID).ToArray());
                Assert.All(resultado.data.Rows, fila => Assert.Equal("R-1", fila.ENLASE));
            }
        }

        foreach (var (ambito, esperados) in new[]
        {
            ("documentsOnly", new long[] { 101, 102 }),
            ("includeResponseAttachments", new long[] { 101, 102, 103 }),
            ("responseAttachmentsOnly", new long[] { 103 })
        })
        {
            var solicitud = CrearSolicitud("RADICADO");
            solicitud.EnablePagination = false;
            solicitud.DocumentRelationScope = ambito;
            var resultado = await repositorio.SolicitaDocumentosRelacionadosAsync(solicitud, "da");
            Assert.True(resultado.success, resultado.message);
            Assert.Equal(esperados.Length, resultado.data!.TotalRecords);
            Assert.Equal(esperados, resultado.data.Rows.Select(fila => fila.ID).ToArray());
        }

        var filtroPresentacion = CrearSolicitud("ENLASE");
        filtroPresentacion.StructuredFilters.Add(new WorkflowStructuredFilterDto
            { Field = "PAG", Operator = "eq", Value = 2 });
        var filtrado = await repositorio.SolicitaDocumentosRelacionadosAsync(filtroPresentacion, "da");
        Assert.True(filtrado.success, filtrado.message);
        Assert.Equal(1, filtrado.data!.TotalRecords);
        Assert.Equal(102, Assert.Single(filtrado.data.Rows).ID);
    }

    private static ListaDocumentosRadicadosTreeQueryRequestDto CrearSolicitud(string campo) => new()
    {
        NombreGabinete = "CORRESPO", CampoRadicado = "ENLASE", Radicado = "R-1",
        Page = 1, PageSize = 1, EnablePagination = true,
        StructuredFilters = [new WorkflowStructuredFilterDto { Field = campo, Operator = "eq", Value = "R-2" }]
    };
}

