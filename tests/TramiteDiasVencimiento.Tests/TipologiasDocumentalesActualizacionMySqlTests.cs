using Dapper;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using MySql.Data.MySqlClient;
using Testcontainers.MySql;
using TramiteDiasVencimiento.Tests.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionMySqlTests
{
    [DockerRequiredFact]
    public async Task Auditoria_real_por_PK_GUID_e_identidad_distingue_commit_registrado_ausencia_y_corrupcion()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        var cadena = contenedor.GetConnectionString();
        var idOperacion = Guid.NewGuid();
        long idAuditoria;
        using (var preparacion = new MySqlConnection(cadena))
        {
            await preparacion.OpenAsync();
            var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
            await preparacion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
            await preparacion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
            var campos = System.Text.Json.JsonSerializer.Serialize(new
            {
                Formato = FormatoAuditoriaActualizacionTipologia.Version, IdOperacion = idOperacion, IdDocumento = 123,
                IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", UsuarioId = 93, Contexto = "WORKFLOW"
            });
            idAuditoria = await preparacion.ExecuteScalarAsync<long>("INSERT INTO ra_log_inventario (ID_USER,DATE_TRANS,ID_REGISTRO_PRODUCCION,CAMPOS,HORA_REGISTRO,MODULO_REGISTRO) VALUES (93,CURRENT_DATE(),456,@Campos,'12:00:00','WORKFLOW'); SELECT LAST_INSERT_ID()", new { Campos = campos });
        }
        using var conexion = new MySqlConnection(cadena);
        await conexion.OpenAsync();
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var motor = new DapperCrudEngine(fabrica.Object);
        var lector = new EvidenciaAuditoriaTipologiaRepository(motor);
        ReferenciaAuditoriaTipologia Referencia(long id, Guid operacion) => new()
        {
            IdAuditoriaInventario = id, IdOperacion = operacion, IdDocumento = 123,
            IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", UsuarioId = 93, Contexto = "WORKFLOW"
        };
        using (var transaccion = conexion.BeginTransaction())
        {
            await new DocumentoInventarioTipologiaRepository(motor).ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
            Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Coincidente,
                (await lector.ConsultarEvidenciaAuditoriaTipologiaAsync(Referencia(idAuditoria, idOperacion), conexion, transaccion, default)).Estado);
            Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Contradictoria,
                (await lector.ConsultarEvidenciaAuditoriaTipologiaAsync(Referencia(idAuditoria, Guid.NewGuid()), conexion, transaccion, default)).Estado);
            Assert.Equal(EstadoEvidenciaAuditoriaTipologia.NoEncontrada,
                (await lector.ConsultarEvidenciaAuditoriaTipologiaAsync(Referencia(idAuditoria + 999, idOperacion), conexion, transaccion, default)).Estado);
            await conexion.ExecuteAsync("UPDATE ra_log_inventario SET CAMPOS='{JSON_INVALIDO' WHERE id_tran=@Id", new { Id = idAuditoria }, transaction: transaccion);
            var corrupta = await lector.ConsultarEvidenciaAuditoriaTipologiaAsync(Referencia(idAuditoria, idOperacion), conexion, transaccion, default);
            Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Contradictoria, corrupta.Estado);
            Assert.IsAssignableFrom<System.Text.Json.JsonException>(corrupta.Causa);
            transaccion.Rollback();
        }
        // Fallo real de fuente dentro del contenedor: no equivale a auditoría ausente.
        await conexion.ExecuteAsync("DROP TABLE ra_log_inventario");
        using var falloTransaccion = conexion.BeginTransaction();
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            lector.ConsultarEvidenciaAuditoriaTipologiaAsync(Referencia(idAuditoria, idOperacion), conexion, falloTransaccion, default));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", fallo.Codigo);
        Assert.Equal("1146", fallo.CodigoTecnico);
        Assert.IsType<MySqlException>(fallo.InnerException);
        falloTransaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Unicidad_real_excluye_documento_actual_y_respeta_serie_y_subserie_de_la_regla()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var motor = new DapperCrudEngine(fabrica.Object);
        using var transaccion = conexion.BeginTransaction();
        var documento = await new DocumentoInventarioTipologiaRepository(motor)
            .ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
        var regla = await new ReglaActualizacionTipologiaRepository(motor).ResolverReglaTipologiaAsync(3, true, 45, conexion, transaccion, default);
        var unicidad = new UnicidadActualizacionTipologiaRepository(motor);
        await unicidad.ComprobarUnicidadTipologiaAsync(documento, regla, "RAD-SINTETICO", conexion, transaccion, default);
        await conexion.ExecuteAsync("INSERT INTO gab_sintetico (ID,ENLASE,ID_SERIE,ID_SUB_SERIE,ID_TIPODOCUMENTO,ESTADO_FIRMA_DIGITAL) VALUES (124,'RAD-SINTETICO',8,10,45,0)", transaction: transaccion);
        var repetida = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => unicidad.ComprobarUnicidadTipologiaAsync(documento, regla, "RAD-SINTETICO", conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-TYPOLOGY-NOT-UNIQUE", repetida.Codigo);
        await conexion.ExecuteAsync("UPDATE gab_sintetico SET ID_SERIE=9 WHERE ID=124", transaction: transaccion);
        await unicidad.ComprobarUnicidadTipologiaAsync(documento, regla, "RAD-SINTETICO", conexion, transaccion, default);
        await conexion.ExecuteAsync("UPDATE gab_sintetico SET ID_SERIE=8,ID_SUB_SERIE=11 WHERE ID=124", transaction: transaccion);
        await unicidad.ComprobarUnicidadTipologiaAsync(documento, regla, "RAD-SINTETICO", conexion, transaccion, default);
        transaccion.Rollback();
    }

    [DockerRequiredFact]
    public async Task Dos_participantes_con_transaccion_recibida_no_confirman_dos_asignaciones_UNICO()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        var cadena = contenedor.GetConnectionString();
        using (var preparacion = new MySqlConnection(cadena))
        {
            await preparacion.OpenAsync();
            var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
            await preparacion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
            await preparacion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
            await preparacion.ExecuteAsync("UPDATE gab_sintetico SET ID_TIPODOCUMENTO=NULL,TIPODOCUMENTO=NULL; UPDATE registro_producion_documental SET ID_TIPO_DOCUMENTO=NULL,DESCRIPCION_TIPO_DOCUMENTO=NULL; INSERT INTO gab_sintetico VALUES (124,'RAD-SINTETICO',2,'Area sintetica',8,'Serie sintetica',10,'Subserie de regla',NULL,NULL,0); INSERT INTO registro_producion_documental VALUES (457,124,'gab_sintetico',2,'Area sintetica',8,'Serie sintetica',10,'Subserie de regla',NULL,NULL,NULL,0,0,0)");
        }
        var preparados = 0;
        var inicio = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<bool> IntentarAsignacion(long idDocumento)
        {
            using var conexion = new MySqlConnection(cadena);
            await conexion.OpenAsync();
            if (Interlocked.Increment(ref preparados) == 2) inicio.SetResult();
            await inicio.Task.WaitAsync(TimeSpan.FromSeconds(30));
            using var transaccion = conexion.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
            fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
            var motor = new DapperCrudEngine(fabrica.Object);
            try
            {
                // Orden positivo del recorrido propio: regla antes del documento; conservar ambos bloqueos al escribir.
                var regla = await new ReglaActualizacionTipologiaRepository(motor).ResolverReglaTipologiaAsync(3, true, 45, conexion, transaccion, default);
                var documento = await new DocumentoInventarioTipologiaRepository(motor).ResolverDocumentoInventarioAsync("gab_sintetico", idDocumento, "RAD-SINTETICO", conexion, transaccion, default);
                await new UnicidadActualizacionTipologiaRepository(motor).ComprobarUnicidadTipologiaAsync(documento, regla, "RAD-SINTETICO", conexion, transaccion, default);
                await conexion.ExecuteAsync("UPDATE gab_sintetico SET ID_TIPODOCUMENTO=45,TIPODOCUMENTO='Tipologia sintetica' WHERE ID=@Id; UPDATE registro_producion_documental SET ID_TIPO_DOCUMENTO=45,DESCRIPCION_TIPO_DOCUMENTO='Tipologia sintetica' WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=@Id", new { Id = idDocumento }, transaction: transaccion);
                transaccion.Commit();
                return true;
            }
            catch (FalloActualizacionTipologiaException fallo) when (fallo.Codigo == "TIPDOC-UPD-TYPOLOGY-NOT-UNIQUE")
            {
                transaccion.Rollback();
                return false;
            }
        }
        var resultados = await Task.WhenAll(IntentarAsignacion(123), IntentarAsignacion(124));
        Assert.Single(resultados, x => x);
        using var comprobacion = new MySqlConnection(cadena);
        await comprobacion.OpenAsync();
        Assert.Equal(1, await comprobacion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM gab_sintetico WHERE ID_TIPODOCUMENTO=45 AND ID_SERIE=8 AND ID_SUB_SERIE=10 AND ENLASE='RAD-SINTETICO'"));
        Assert.Equal(1, await comprobacion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM registro_producion_documental WHERE ID_TIPO_DOCUMENTO=45"));
    }

    [DockerRequiredFact]
    public async Task Expedientes_reales_unen_vinculos_y_distinguen_ausencia_de_cierre_o_referencia_rota()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var motor = new DapperCrudEngine(fabrica.Object);
        using var transaccion = conexion.BeginTransaction();
        var documentos = new DocumentoInventarioTipologiaRepository(motor);
        var expedientes = new ExpedienteActualizacionTipologiaRepository(motor);
        var documento = await documentos.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
        Assert.Empty(await expedientes.ResolverExpedientesDisponiblesAsync(documento, conexion, transaccion, default));
        await conexion.ExecuteAsync("UPDATE registro_producion_documental SET EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=10; INSERT INTO expediente_archivo VALUES (10,1,0,NULL),(20,0,2,1); INSERT INTO ra_cert_indice_expediente VALUES (1,456,20,'Anterior')", transaction: transaccion);
        documento = await documentos.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
        var cerrado = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => expedientes.ResolverExpedientesDisponiblesAsync(documento, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE", cerrado.Codigo);
        await conexion.ExecuteAsync("UPDATE expediente_archivo SET ESTADO_EXPEDIENTE=1 WHERE ID_EXPEDIENTE=20", transaction: transaccion);
        var rutaBase = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "scrum500-ruta-sintetica", Guid.NewGuid().ToString("N")));
        await conexion.ExecuteAsync("INSERT INTO ra_ruta_expediente VALUES ('000000001',@Ruta)", new { Ruta = rutaBase }, transaction: transaccion);
        var relaciones = await expedientes.ResolverExpedientesDisponiblesAsync(documento, conexion, transaccion, default);
        Assert.Equal(new long[] { 10, 20 }, relaciones.Select(x => x.IdExpediente));
        Assert.False(relaciones[0].AplicaXml);
        Assert.Equal(Path.Combine(rutaBase, "000000001", "000000020.xml"), relaciones[1].RutaXml);
        Assert.False(Directory.Exists(rutaBase));
        await conexion.ExecuteAsync("UPDATE registro_producion_documental SET EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=999", transaction: transaccion);
        documento = await documentos.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
        var roto = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => expedientes.ResolverExpedientesDisponiblesAsync(documento, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", roto.Codigo);
        transaccion.Rollback();
        Assert.Equal(0, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_indice_expediente"));
        Assert.Equal(0, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM expediente_archivo"));
    }

    [DockerRequiredFact]
    public async Task Firmas_reales_distinguen_historia_de_actual_y_no_confunden_revocacion_con_retirada()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var motor = new DapperCrudEngine(fabrica.Object);
        using var transaccion = conexion.BeginTransaction();
        var documento = await new DocumentoInventarioTipologiaRepository(motor)
            .ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
        var lector = new RestriccionesFirmaTipologiaRepository(motor);
        await lector.ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default);
        await conexion.ExecuteAsync("INSERT INTO ra_cert_certificado VALUES (12,1); INSERT INTO ra_ver_version_documento VALUES (100,123,'gab_sintetico',0,0,1),(200,123,'gab_sintetico',1,0,0); INSERT INTO ra_cert_registro_certificado_archivo VALUES (11,12,456,123,'gab_sintetico',100)", transaction: transaccion);
        await lector.ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default);
        await conexion.ExecuteAsync("UPDATE ra_cert_registro_certificado_archivo SET id_registro_version=200", transaction: transaccion);
        var actual = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => lector.ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-DOCUMENT-SIGNED", actual.Codigo);
        await conexion.ExecuteAsync("UPDATE ra_cert_registro_certificado_archivo SET id_registro_version=999", transaction: transaccion);
        var rota = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => lector.ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-RELATION-INCONSISTENT", rota.Codigo);
        await conexion.ExecuteAsync("DELETE FROM ra_cert_registro_certificado_archivo; UPDATE ra_ver_version_documento SET ESTADO_FIRMA_DIGITAL=1 WHERE id_registro_version=200", transaction: transaccion);
        var digital = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => lector.ComprobarDocumentoSinFirmasAsync(documento, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-DOCUMENT-SIGNED", digital.Codigo);
        transaccion.Rollback();
        Assert.Equal(0, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_cert_registro_certificado_archivo"));
        Assert.Equal(0, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_ver_version_documento"));
    }

    [DockerRequiredFact]
    public async Task Documento_e_inventario_reales_son_obligatorios_y_sin_expediente_no_se_reconstruyen()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var lector = new DocumentoInventarioTipologiaRepository(new DapperCrudEngine(fabrica.Object));
        using (var transaccion = conexion.BeginTransaction())
        {
            var resultado = await lector.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default);
            Assert.Equal(456, resultado.Inventario.IdRegistroProduccionDocumental);
            Assert.Null(resultado.Inventario.IdExpedienteDirecto);
            Assert.Equal("Tipologia sintetica", resultado.Documento.DescripcionTipologia);
            await conexion.ExecuteAsync("DELETE FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=456", transaction: transaccion);
            var sinInventario = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
                lector.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default));
            Assert.Equal("TIPDOC-UPD-INVENTORY-INVALID", sinInventario.Codigo);
            transaccion.Rollback();
        }
        using (var transaccion = conexion.BeginTransaction())
        {
            await conexion.ExecuteAsync("DELETE FROM gab_sintetico WHERE ID=123", transaction: transaccion);
            var sinDocumento = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
                lector.ResolverDocumentoInventarioAsync("gab_sintetico", 123, "RAD-SINTETICO", conexion, transaccion, default));
            Assert.Equal("TIPDOC-UPD-DOCUMENT-NOT-FOUND", sinDocumento.Codigo);
            transaccion.Rollback();
        }
        Assert.Equal(1, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM gab_sintetico"));
        Assert.Equal(1, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM registro_producion_documental"));
        fabrica.Verify(x => x.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
    }

    [DockerRequiredFact]
    public async Task Lectores_reales_distinguen_politica_y_clasificacion_de_regla_sin_tocar_bases_externas()
    {
        await using var contenedor = new MySqlBuilder().WithImage("mysql:8.0.36").Build();
        using var inicioContenedor = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        await contenedor.StartAsync(inicioContenedor.Token);
        using var conexion = new MySqlConnection(contenedor.GetConnectionString());
        await conexion.OpenAsync();
        var carpeta = Path.Combine(AppContext.BaseDirectory, "Database", "ActualizacionTipologia500");
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "schema.sql")));
        await conexion.ExecuteAsync(await File.ReadAllTextAsync(Path.Combine(carpeta, "seed.sql")));
        var fabrica = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        fabrica.Setup(x => x.ProviderBsd()).Returns("mysql");
        var motor = new DapperCrudEngine(fabrica.Object);
        using var transaccion = conexion.BeginTransaction();
        var politica = new PoliticaRetiradaTipologiaRepository(motor);
        Assert.False(await politica.ConsultarExigenciaTipologiaAsync(3, true, conexion, transaccion, default));
        Assert.True(await politica.ConsultarExigenciaTipologiaAsync(4, false, conexion, transaccion, default));
        var regla = await new ReglaActualizacionTipologiaRepository(motor)
            .ResolverReglaTipologiaAsync(3, true, 45, conexion, transaccion, default);
        Assert.Equal(71, regla.IdRegla);
        Assert.Equal(8, regla.Clasificacion.IdSerie);
        Assert.Equal(10, regla.Clasificacion.IdSubSerie);
        Assert.Equal(45, regla.Clasificacion.IdTipologiaDocumental);
        Assert.True(regla.Unico);
        Assert.True(regla.Obligatorio);
        await conexion.ExecuteAsync("INSERT INTO ra_dig_config_digitalizacion VALUES (9,3,NULL,0)", transaction: transaccion);
        var ambiguo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            politica.ConsultarExigenciaTipologiaAsync(3, true, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", ambiguo.Codigo);
        var inexistente = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            politica.ConsultarExigenciaTipologiaAsync(999, true, conexion, transaccion, default));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", inexistente.Codigo);
        transaccion.Rollback();
        Assert.Equal(2, await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_dig_config_digitalizacion"));
        Assert.Equal(99, await conexion.ExecuteScalarAsync<int>("SELECT sub_serie_id_serie FROM tipo_doc_series WHERE Id_Tipo_Doc_Series=45 AND Series_Documentales_Id_Series=8"));
        fabrica.Verify(x => x.GetOpenConnectionAsync(It.IsAny<string>()), Times.Never);
    }
}
