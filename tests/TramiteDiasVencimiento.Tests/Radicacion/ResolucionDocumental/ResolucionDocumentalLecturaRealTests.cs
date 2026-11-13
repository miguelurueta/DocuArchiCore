using Dapper;
using Microsoft.Extensions.Configuration;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MySql.Data.MySqlClient;
using Xunit;
using Xunit.Abstractions;

namespace TramiteDiasVencimiento.Tests.Radicacion.ResolucionDocumental;

public sealed class Scrum491LecturaRealFactAttribute : FactAttribute
{
    public Scrum491LecturaRealFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM491_REAL_READ") != "1")
            Skip = "Opt-in SCRUM491_REAL_READ=1; lectura sin escrituras de una referencia local autorizada mediante variables SCRUM491_REAL_*.";
    }
}

public sealed class ResolucionDocumentalLecturaRealTests(ITestOutputHelper salida)
{
    [Scrum491LecturaRealFact]
    public async Task IdentidadLocalExistenteCoincideConConsultaIndependienteSinCambios()
    {
        var idPlantilla = int.Parse(Environment.GetEnvironmentVariable("SCRUM491_REAL_ID_PLANTILLA") ?? throw new InvalidOperationException("REAL_ID_PLANTILLA_REQUIRED"));
        var idDocumento = long.Parse(Environment.GetEnvironmentVariable("SCRUM491_REAL_ID_DOCUMENTO") ?? throw new InvalidOperationException("REAL_ID_DOCUMENTO_REQUIRED"));
        var consecutivo = Environment.GetEnvironmentVariable("SCRUM491_REAL_CONSECUTIVO") ?? throw new InvalidOperationException("REAL_CONSECUTIVO_REQUIRED");
        var cadena = EntornoResolucionMySql.LeerConexionLocal();
        var opciones = new MySqlConnectionStringBuilder(cadena);
        Assert.Contains(opciones.Server, new[] { "localhost", "127.0.0.1", "::1", Environment.MachineName }, StringComparer.OrdinalIgnoreCase);
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
            ["DbEngine"] = "mysql", ["ConnectionStrings:MySqlConnection_DA"] = cadena }).Build();
        var fabrica = new DbConnectionFactoryImpl(configuracion);
        var repo = new ResolucionDocumentoRadicacionRepository(fabrica, new DapperCrudEngine(fabrica), configuracion);
        using var independiente = await fabrica.GetOpenConnectionAsync("DA");
        const string contar = "SELECT COUNT(*) FROM ra_registro_general_radicacion WHERE System_Plantilla_Radicado_id_Plantilla=@idPlantilla AND id_Radicado_plantilla=@idDocumento AND Consecutivo_Rad=@consecutivo";
        var parametros = new { idPlantilla, idDocumento, consecutivo };
        var antes = await independiente.ExecuteScalarAsync<int>(contar, parametros);
        Assert.Equal(1, antes);
        var tablaEsperada = await independiente.ExecuteScalarAsync<string>("SELECT Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE id_Plantilla=@idPlantilla", new { idPlantilla });
        var captura = new DatabaseOperationDiagnostics();
        var tabla = await repo.ConsultarTablaPlantillaRadicacionAsync(idPlantilla, "DA", captura);
        var identidad = await repo.ConsultarIdentidadDocumentoRadicacionAsync(consecutivo, "DA", captura, idPlantilla, idDocumento);
        Assert.True(tabla.EsCorrecto, "Tabla: " + tabla.Motivo);
        Assert.True(identidad.EsCorrecto, "Identidad: " + identidad.Motivo);
        Assert.Equal(tablaEsperada, tabla.Valor!.Tabla);
        Assert.Equal(tablaEsperada, identidad.Valor!.Tabla);
        Assert.Equal(idPlantilla, identidad.Valor.IdPlantilla);
        Assert.Equal(idDocumento, identidad.Valor.IdDocumento);
        Assert.Equal(consecutivo, identidad.Valor.Consecutivo);
        Assert.False(captura.Failed);
        Assert.Equal(antes, await independiente.ExecuteScalarAsync<int>(contar, parametros));
        salida.WriteLine("Lectura REAL local: plantilla={0}; documento={1}; tabla configurada e identidad coinciden; referencia antes/después=1; ninguna sentencia de escritura. No es E2E HTTP/React.", idPlantilla, idDocumento);
    }
}
