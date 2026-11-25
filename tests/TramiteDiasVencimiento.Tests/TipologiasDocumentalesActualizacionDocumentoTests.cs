using System.Data;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionDocumentoTests
{
    [Fact]
    public async Task Documento_e_inventario_validos_sin_expediente_se_conservan_y_no_se_crea_nada()
    {
        var (motor, consultas) = CrearMotor();
        var resultado = await Resolver(motor);
        Assert.Equal(123, resultado.Documento.IdDocumento);
        Assert.Equal(456, resultado.Inventario.IdRegistroProduccionDocumental);
        Assert.Null(resultado.Inventario.IdExpedienteDirecto);
        Assert.Equal("gab_sintetico", resultado.NombreGabinete);
        Assert.True(resultado.Columnas.ContainsKey("ID_TIPODOCUMENTO"));
        var documento = Assert.Single(consultas, x => x.TableName == "gab_sintetico");
        Assert.Equal(123L, documento.Filters["ID"]);
        Assert.Equal("RAD-SINTETICO", documento.Filters["ENLASE"]);
        Assert.Equal(2, documento.Limit);
        Assert.Equal(QueryLockMode.ForUpdate, documento.LockMode);
        Assert.Single(consultas, x => x.TableName == "registro_producion_documental");
        Assert.DoesNotContain(consultas, x => x.TableName.Contains("expediente", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(0, 1, "TIPDOC-UPD-DOCUMENT-NOT-FOUND")]
    [InlineData(2, 1, "TIPDOC-UPD-CONTEXT-AMBIGUOUS")]
    [InlineData(1, 0, "TIPDOC-UPD-INVENTORY-INVALID")]
    [InlineData(1, 2, "TIPDOC-UPD-INVENTORY-INVALID")]
    [InlineData(0, 0, "TIPDOC-UPD-DOCUMENT-NOT-FOUND")]
    public async Task Ausencia_o_multiplicidad_rechaza_sin_reparar_registros(int documentos, int inventarios, string codigo)
    {
        var (motor, _) = CrearMotor(documentos: documentos, inventarios: inventarios);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal(codigo, fallo.Codigo);
        // Mock estricto: cualquier llamada de escritura no configurada produciría un fallo.
        motor.Verify(x => x.CreateQuery(), Times.Never);
    }

    [Theory]
    [InlineData("ID", "varchar")]
    [InlineData("ESTADO_FIRMA_DIGITAL", "varchar")]
    [InlineData("TIPODOCUMENTO", "int")]
    [InlineData("ESTADO_FIRMA_DIGITAL", null)]
    public async Task Esquema_incompleto_o_incompatible_no_equivale_a_documento_sin_firma(string campo, string? tipo)
    {
        var (motor, consultas) = CrearMotor(campoAlterado: campo, tipoAlterado: tipo);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal("TIPDOC-UPD-CONFIGURATION-INVALID", fallo.Codigo);
        Assert.DoesNotContain(consultas, x => x.TableName == "gab_sintetico");
    }

    [Theory]
    [InlineData(999, "gab_sintetico", 0, 0)]
    [InlineData(123, "otro_gabinete", 0, 0)]
    [InlineData(123, "gab_sintetico", 1, 0)]
    [InlineData(123, "gab_sintetico", 0, 1)]
    public async Task Inventario_ajeno_eliminado_o_error_no_se_reutiliza(long documentoInventario, string gabineteInventario, int eliminado, int error)
    {
        var (motor, _) = CrearMotor(inventario: new()
        {
            IdRegistroProduccionDocumental = 456, IdDocumento = documentoInventario, NombreGabinete = gabineteInventario,
            EstadoEliminaProduccion = eliminado, EstadoErrorAlmacenamiento = error
        });
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Resolver(motor));
        Assert.Equal("TIPDOC-UPD-INVENTORY-INVALID", fallo.Codigo);
    }

    [Fact]
    public async Task Identificador_libre_no_llega_a_SQL_dinamico()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            new DocumentoInventarioTipologiaRepository(motor.Object).ResolverDocumentoInventarioAsync("gab; DROP TABLE x", 123,
                "RAD-SINTETICO", Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default));
        Assert.Empty(motor.Invocations);
    }

    private static Task<DocumentoInventarioTipologia> Resolver(Mock<IDapperCrudEngine> motor)
        => new DocumentoInventarioTipologiaRepository(motor.Object).ResolverDocumentoInventarioAsync("gab_sintetico", 123,
            "RAD-SINTETICO", Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static (Mock<IDapperCrudEngine> Motor, List<QueryOptions> Consultas) CrearMotor(int documentos = 1, int inventarios = 1,
        string? campoAlterado = null, string? tipoAlterado = null, InventarioDocumentoTipologiaRow? inventario = null)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var consultas = new List<QueryOptions>();
        Configurar<GabineteRegistradoTipologiaRow>(motor, consultas, [new() { Id = 7, Nombre = "gab_sintetico" }], true);
        Configurar<MotorTablaTipologiaRow>(motor, consultas, [new() { Motor = "InnoDB" }], false);
        var numeros = new[] { "ID", "ID_AREA", "ID_SERIE", "ID_SUB_SERIE", "ID_TIPODOCUMENTO", "ESTADO_FIRMA_DIGITAL" };
        var textos = new[] { "ENLASE", "NOMBREAREA", "NOMBRESERIE", "NOMBRESUBSERIE", "TIPODOCUMENTO" };
        var columnas = numeros.Concat(textos).Where(nombre => nombre != campoAlterado || tipoAlterado is not null)
            .Select(nombre => new ColumnaGabineteTipologiaRow
            {
                Nombre = nombre, Tipo = nombre == campoAlterado ? tipoAlterado : numeros.Contains(nombre) ? "int" : "varchar",
                AdmiteNull = "YES", LongitudMaxima = numeros.Contains(nombre) ? null : 255
            }).ToArray();
        Configurar(motor, consultas, columnas, false);
        Configurar(motor, consultas, Enumerable.Repeat(new DocumentoGabineteTipologiaRow { IdDocumento = 123, Radicado = "RAD-SINTETICO", EstadoFirmaDigital = 0 }, documentos).ToArray(), true);
        inventario ??= new() { IdRegistroProduccionDocumental = 456, IdDocumento = 123, NombreGabinete = "gab_sintetico", EstadoEliminaProduccion = 0, EstadoErrorAlmacenamiento = 0, EstadoFirmaDigital = 0 };
        Configurar(motor, consultas, Enumerable.Repeat(inventario, inventarios).ToArray(), true);
        return (motor, consultas);
    }

    private static void Configurar<TFila>(Mock<IDapperCrudEngine> motor, List<QueryOptions> consultas, TFila[] filas, bool bloquear) where TFila : class
        => motor.Setup(x => x.GetAllBeginTransAsync<TFila>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), bloquear))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, bool>((opciones, _, _, _) => consultas.Add(opciones))
            .ReturnsAsync(new QueryResult<TFila> { Success = true, Data = filas });
}
