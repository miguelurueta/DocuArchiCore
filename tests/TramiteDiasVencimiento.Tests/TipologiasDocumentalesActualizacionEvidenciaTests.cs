using System.Data;
using System.Text.Json;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionEvidenciaTests
{
    [Fact]
    public async Task PK_GUID_e_identidad_completos_acreditan_la_fila_exacta()
    {
        var esperado = Referencia();
        var evidencia = await Consultar(CrearMotor([Fila(Contenido(esperado.IdOperacion))]), esperado);
        Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Coincidente, evidencia.Estado);
    }

    [Theory]
    [InlineData("otro-guid")]
    [InlineData("duplicado")]
    [InlineData("malformado")]
    [InlineData("inventario-ajeno")]
    public async Task Evidencia_corrupta_o_ajena_es_contradictoria_nunca_ausente(string caso)
    {
        var referencia = Referencia();
        var campos = caso switch
        {
            "otro-guid" => Contenido(Guid.NewGuid()),
            "duplicado" => Contenido(referencia.IdOperacion)[..^1] + ",\"idoperacion\":\"" + referencia.IdOperacion + "\"}",
            "malformado" => "{JSON_INTERNO_INVALIDO",
            _ => Contenido(referencia.IdOperacion)
        };
        var fila = caso == "inventario-ajeno"
            ? new AuditoriaInventarioTipologiaRow { IdAuditoria = 15, IdInventario = 999, UsuarioId = 93, Campos = campos }
            : Fila(campos);
        var resultado = await Consultar(CrearMotor([fila]), referencia);
        Assert.Equal(EstadoEvidenciaAuditoriaTipologia.Contradictoria, resultado.Estado);
        if (caso == "malformado") Assert.IsAssignableFrom<JsonException>(resultado.Causa);
    }

    [Fact]
    public async Task Coleccion_vacia_acreditada_se_distingue_de_resultado_sin_datos()
    {
        Assert.Equal(EstadoEvidenciaAuditoriaTipologia.NoEncontrada, (await Consultar(CrearMotor([]), Referencia())).Estado);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Consultar(CrearMotor(null!), Referencia()));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", fallo.Codigo);
        Assert.Null(fallo.InnerException);
    }

    [Fact]
    public async Task Fallo_de_consulta_con_causa_disponible_no_se_convierte_en_ausencia()
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var causa = new TimeoutException("DIAGNOSTICO_INTERNO_FICTICIO");
        motor.Setup(x => x.GetAllBeginTransAsync<AuditoriaInventarioTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true)).ThrowsAsync(causa);
        var fallo = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() => Consultar(motor, Referencia()));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", fallo.Codigo);
        Assert.Same(causa, fallo.InnerException);
    }

    private static ReferenciaAuditoriaTipologia Referencia()
        => new() { IdAuditoriaInventario = 15, IdOperacion = Guid.Parse("f960d1a4-637e-4e32-a7f7-f4a8adb39c87"), IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", UsuarioId = 93, Contexto = "WORKFLOW" };

    private static string Contenido(Guid operacion)
        => JsonSerializer.Serialize(new { Formato = FormatoAuditoriaActualizacionTipologia.Version, IdOperacion = operacion,
            IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_sintetico", UsuarioId = 93, Contexto = "WORKFLOW" });

    private static AuditoriaInventarioTipologiaRow Fila(string campos)
        => new() { IdAuditoria = 15, IdInventario = 456, UsuarioId = 93, Campos = campos };

    private static Task<EvidenciaAuditoriaTipologia> Consultar(Mock<IDapperCrudEngine> motor, ReferenciaAuditoriaTipologia referencia)
        => new EvidenciaAuditoriaTipologiaRepository(motor.Object).ConsultarEvidenciaAuditoriaTipologiaAsync(referencia,
            Mock.Of<IDbConnection>(), Mock.Of<IDbTransaction>(), default);

    private static Mock<IDapperCrudEngine> CrearMotor(AuditoriaInventarioTipologiaRow[] filas)
    {
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllBeginTransAsync<AuditoriaInventarioTipologiaRow>(It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), true))
            .ReturnsAsync(new QueryResult<AuditoriaInventarioTipologiaRow> { Success = true, Data = filas });
        return motor;
    }
}
