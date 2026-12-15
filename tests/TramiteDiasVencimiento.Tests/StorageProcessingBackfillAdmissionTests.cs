using System.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingBackfillAdmissionTests
{
    [StorageProcessingMySqlFact]
    public async Task Worker_avanza_backfill_admitido_en_MySql_sin_sesion_http_y_conserva_actor_y_correlacion()
    {
        await using var basePrueba = await StorageProcessingDispatchRepositoryTests.DispatchDb.Create();
        await basePrueba.Execute("CREATE TABLE G(ID BIGINT UNSIGNED NOT NULL PRIMARY KEY) ENGINE=InnoDB");
        await basePrueba.Execute("INSERT INTO G(ID) VALUES(1),(2),(3)");
        var usuario = new Mock<ICurrentUserService>(MockBehavior.Strict);
        usuario.Setup(x => x.HasPermission(PermisosAdministrativosProcesamientoAlmacenamiento.Operar)).Returns(true);
        usuario.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(77);
        usuario.Setup(x => x.ResolveAliasOrThrow()).Returns("da");
        var identidad = new StorageProcessingIdentity(basePrueba.Scope, "G", 1);
        var identidades = new Mock<IStorageProcessingIdentityResolver>(MockBehavior.Strict);
        identidades.Setup(x => x.ResolveAsync("da", "G", 1, It.IsAny<CancellationToken>())).ReturnsAsync(identidad);
        var preparacion = new Mock<IStorageProcessingBackfillPreparation>(MockBehavior.Strict);
        preparacion.Setup(x => x.PrepareAsync(basePrueba.Scope, It.IsAny<StorageProcessingBackfill>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StorageProcessingScope _, StorageProcessingBackfill operacion, long documento, CancellationToken _) =>
                new StorageProcessingBackfillItem(documento, null, Skip: true));
        var repositorio = new StorageProcessingBackfillRepository(basePrueba.Store, basePrueba.Intents);
        var servicio = new StorageProcessingBackfillService(usuario.Object, identidades.Object,
            Options.Create(new StorageProcessingOptions { Enabled = true, BaseScopes = new() { ["da"] = basePrueba.Scope.ScopeKey } }),
            Options.Create(new StorageProcessingDispatchOptions { Enabled = true }), basePrueba.PolicyRepository, repositorio, preparacion.Object,
            NullLogger<StorageProcessingBackfillService>.Instance);
        var admitida = await servicio.StartAsync("G", "worker-without-http", 2, "scrum509-worker");
        Assert.Equal(77, admitida.ActorId); Assert.Equal("scrum509-worker", admitida.RequestId);
        usuario.Reset(); // No queda principal ni configuración de claims disponible para el worker.
        Assert.Equal(admitida.Id, await servicio.RunPageAsync("da"));
        var primera = await repositorio.GetAsync(basePrueba.Scope, "G", admitida.Id);
        Assert.NotNull(primera); Assert.Equal(2, primera.LastDocumentId); Assert.Equal(2, primera.SkippedCount);
        Assert.Equal(admitida.Id, await servicio.RunPageAsync("da"));
        var final = await repositorio.GetAsync(basePrueba.Scope, "G", admitida.Id);
        Assert.NotNull(final); Assert.Equal("completed", final.Status); Assert.Equal(3, final.LastDocumentId);
        Assert.Equal(3, final.SkippedCount); Assert.Equal(77, final.ActorId); Assert.Equal("scrum509-worker", final.RequestId);
        Assert.Equal(0, await basePrueba.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        usuario.VerifyNoOtherCalls();
        preparacion.Verify(x => x.PrepareAsync(basePrueba.Scope, It.IsAny<StorageProcessingBackfill>(), It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Theory]
    [InlineData(false, "")]
    [InlineData(true, "")]
    [InlineData(false, "gd.manager.configuracion")]
    [InlineData(true, "gd.manager.configuracion")]
    [InlineData(false, PermisosAdministrativosProcesamientoAlmacenamiento.Consultar)]
    [InlineData(true, PermisosAdministrativosProcesamientoAlmacenamiento.Consultar)]
    [InlineData(false, PermisosAdministrativosProcesamientoAlmacenamiento.Configurar)]
    [InlineData(true, PermisosAdministrativosProcesamientoAlmacenamiento.Configurar)]
    public async Task Admision_sin_operar_rechaza_antes_de_identidad_y_persistencia(bool reanudar, string permiso)
    {
        var contexto = new Contexto(permiso);
        var error = await Assert.ThrowsAsync<SecurityException>(() => reanudar
            ? contexto.Servicio.ResumeAsync("G", 9, 3, "request")
            : contexto.Servicio.StartAsync("G", "key", 10, "request"));
        Assert.Equal("STORAGE_PROCESSING_ADMIN_REQUIRED", error.Message);
        contexto.Usuario.Verify(x => x.HasPermission(PermisosAdministrativosProcesamientoAlmacenamiento.Operar), Times.Once);
        contexto.Usuario.VerifyNoOtherCalls(); contexto.Identidades.VerifyNoOtherCalls();
        contexto.Politicas.VerifyNoOtherCalls(); contexto.Repositorio.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Operar_admite_y_conserva_actor_correlacion_identidad_y_checkpoint(bool reanudar)
    {
        var contexto = new Contexto(PermisosAdministrativosProcesamientoAlmacenamiento.Operar);
        contexto.Usuario.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(77);
        contexto.Usuario.Setup(x => x.ResolveAliasOrThrow()).Returns("da");
        contexto.Identidades.Setup(x => x.ResolveAsync("da", "G", 1, It.IsAny<CancellationToken>())).ReturnsAsync(contexto.Identidad);
        contexto.Politicas.Setup(x => x.GetAsync(contexto.Ambito, "", It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingPolicy { Mode = "enabled" });
        contexto.Politicas.Setup(x => x.GetAsync(contexto.Ambito, "G", It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingPolicy?)null);
        var esperado = new StorageProcessingBackfill { Id = 9, LastDocumentId = 42, ActorId = 77, RequestId = "request", Revision = 4 };
        if (reanudar)
            contexto.Repositorio.Setup(x => x.ResumeAsync(contexto.Ambito, "G", 9, 3, 77, "request", It.IsAny<CancellationToken>())).ReturnsAsync(esperado);
        else
            contexto.Repositorio.Setup(x => x.StartAsync(contexto.Identidad, "key", 10, 77, "request", It.IsAny<CancellationToken>(), false)).ReturnsAsync(esperado);
        var resultado = reanudar ? await contexto.Servicio.ResumeAsync("G", 9, 3, "request") : await contexto.Servicio.StartAsync("G", "key", 10, "request");
        Assert.Same(esperado, resultado); Assert.Equal(42, resultado.LastDocumentId);
        contexto.Repositorio.VerifyAll(); contexto.Usuario.Verify(x => x.HasPermission(It.IsAny<string>()), Times.Once);
        contexto.Preparacion.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Operar_con_correlacion_invalida_rechaza_antes_de_actor_y_datos(bool reanudar)
    {
        var contexto = new Contexto(PermisosAdministrativosProcesamientoAlmacenamiento.Operar);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => reanudar
            ? contexto.Servicio.ResumeAsync("G", 9, 3, "invalid request")
            : contexto.Servicio.StartAsync("G", "key", 10, "invalid request"));
        Assert.Equal("STORAGE_PROCESSING_REQUEST_ID_INVALID", error.Code);
        contexto.Usuario.Verify(x => x.HasPermission(PermisosAdministrativosProcesamientoAlmacenamiento.Operar), Times.Once);
        contexto.Usuario.VerifyNoOtherCalls(); contexto.Identidades.VerifyNoOtherCalls(); contexto.Repositorio.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Worker_recorre_pagina_sin_sesion_http_y_sin_consultar_claims()
    {
        var contexto = new Contexto("");
        contexto.Repositorio.Setup(x => x.PageAsync(contexto.Ambito, 0, 1, It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<StorageProcessingBackfill>());
        Assert.Equal(0, await contexto.Servicio.RunPageAsync("DA"));
        contexto.Usuario.VerifyNoOtherCalls(); contexto.Identidades.VerifyNoOtherCalls(); contexto.Politicas.VerifyNoOtherCalls();
        contexto.Repositorio.VerifyAll();
    }

    private sealed class Contexto
    {
        public StorageProcessingScope Ambito { get; } = new("da", "scope");
        public StorageProcessingIdentity Identidad => new(Ambito, "G", 1);
        public Mock<ICurrentUserService> Usuario { get; } = new(MockBehavior.Strict);
        public Mock<IStorageProcessingIdentityResolver> Identidades { get; } = new(MockBehavior.Strict);
        public Mock<IStorageProcessingPolicyRepository> Politicas { get; } = new(MockBehavior.Strict);
        public Mock<IStorageProcessingBackfillRepository> Repositorio { get; } = new(MockBehavior.Strict);
        public Mock<IStorageProcessingBackfillPreparation> Preparacion { get; } = new(MockBehavior.Strict);
        public StorageProcessingBackfillService Servicio { get; }
        public Contexto(string permiso)
        {
            Usuario.Setup(x => x.HasPermission(It.IsAny<string>())).Returns((string solicitado) => solicitado == permiso);
            Servicio = new(Usuario.Object, Identidades.Object, Options.Create(new StorageProcessingOptions { Enabled = true, BaseScopes = new() { ["da"] = "scope" } }),
                Options.Create(new StorageProcessingDispatchOptions { Enabled = true }), Politicas.Object, Repositorio.Object, Preparacion.Object,
                NullLogger<StorageProcessingBackfillService>.Instance);
        }
    }
}
