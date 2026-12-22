using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrationServiceTests
{
    [Fact]
    public async Task Perfil_inexistente_no_guarda_politica_ni_auditoria()
    {
        var fixture = new ContextoPrueba();
        fixture.Reads.Setup(x => x.ConsultarPerfilConfiguradoAsync(fixture.Scope, "absent", It.IsAny<CancellationToken>()))
            .ReturnsAsync((MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?)null);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.ActualizarPoliticaAsync(
            new() { Mode = "enabled", ProfileKey = "absent", ExpectedRevision = 0 }, "invalid-profile"));
        Assert.Equal("STORAGE_PROCESSING_PROFILE_INVALID", error.Code);
        fixture.Policies.Verify(x => x.SaveAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<StorageProcessingPolicy>(), It.IsAny<long>(),
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Revision_vencida_se_rechaza_antes_de_validar_perfil_y_escribir()
    {
        var fixture = new ContextoPrueba();
        fixture.Policies.Setup(x => x.GetAsync(fixture.Scope, "", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingPolicy { ScopeKey = "scope", Cabinet = "", Mode = "disabled", Revision = 4 });
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.ActualizarPoliticaAsync(
            new() { Mode = "enabled", ProfileKey = "absent", ExpectedRevision = 3 }, "stale"));
        Assert.Equal("STORAGE_PROCESSING_REVISION_CONFLICT", error.Code);
        fixture.Reads.VerifyNoOtherCalls();
        fixture.Policies.Verify(x => x.SaveAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<StorageProcessingPolicy>(), It.IsAny<long>(),
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Pausa_puede_detener_perfil_roto_y_conserva_actor_y_configuracion()
    {
        var fixture = new ContextoPrueba();
        fixture.Policies.Setup(x => x.GetAsync(fixture.Scope, "", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingPolicy { ScopeKey = "scope", Cabinet = "", Mode = "enabled", ProfileKey = "broken", Revision = 4 });
        fixture.Policies.Setup(x => x.SaveAsync(fixture.Scope,
            It.Is<StorageProcessingPolicy>(p => p.Mode == "enabled" && p.ProfileKey == "broken" && p.Paused), 4, 77, "pause", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingPolicy { Paused = true, Revision = 5 });
        var response = await fixture.Service.ActualizarPausaAsync(new() { Paused = true, ExpectedRevision = 4 }, "pause");
        Assert.True(response.Paused); Assert.True(response.EffectivePaused); Assert.Equal(5, response.Revision);
        fixture.Reads.VerifyNoOtherCalls();
        fixture.Versions.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Retry_aceptado_se_repite_sin_rechazar_cambio_fisico_posterior()
    {
        var fixture = new ContextoPrueba();
        fixture.Reads.Setup(x => x.ConsultarIntencionAsync(fixture.Scope, 9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingIntent { Id = 9, Cabinet = "G", DocumentId = 1, Status = "obsolete", Revision = 90 });
        fixture.Operations.Setup(x => x.ConsultarComandoEquivalenteAsync(fixture.Scope, "G", "retry", 9, 4, "same", "retry", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingAdministrativeOperation { OperationId = new string('a', 32), Status = "accepted" });
        var response = await fixture.Service.SolicitarReintentoIntencionAsync(9, new() { ExpectedRevision = 4, IdempotencyKey = "same" }, "replay");
        Assert.Equal(new string('a', 32), response.OperationId);
        Assert.EndsWith(response.OperationId, response.StatusUrl);
        fixture.Versions.VerifyNoOtherCalls();
        fixture.Operations.Verify(x => x.RegistrarReintentoAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Resume_replay_conserva_id_publico_original_y_no_verifica_version_posterior()
    {
        var fixture = new ContextoPrueba(); var originalId = new string('a', 32);
        fixture.Operations.Setup(x => x.ConsultarComandoAsync(fixture.Scope, originalId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingAdministrativeOperation { Id = 12, OperationId = originalId, ScopeKey = "scope", Cabinet = "G", Kind = "retry", TargetId = 9 });
        fixture.Operations.Setup(x => x.ConsultarComandoEquivalenteAsync(fixture.Scope, "G", "resume", 12, 4, "same", "resume", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingAdministrativeOperation { OperationId = new string('b', 32), Status = "paused" });
        var response = await fixture.Service.ReanudarOperacionAsync(originalId, new() { ExpectedRevision = 4, IdempotencyKey = "same" }, "replay");
        Assert.Equal(originalId, response.OperationId); Assert.Equal("paused", response.Status);
        fixture.Reads.VerifyNoOtherCalls(); fixture.Versions.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Falta_permiso_no_resuelve_base_ni_consulta_datos()
    {
        var fixture = new ContextoPrueba();
        fixture.Current.Setup(x => x.HasPermission(PermisosAdministrativosProcesamientoAlmacenamiento.Consultar)).Returns(false);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.ConsultarPoliticaAsync(new()));
        Assert.Equal("STORAGE_PROCESSING_ADMIN_REQUIRED", error.Code);
        fixture.Connections.VerifyNoOtherCalls(); fixture.Policies.VerifyNoOtherCalls();
    }

    public static IEnumerable<object[]> MatrizCapacidades()
    {
        for (var operacion = 0; operacion < 9; operacion++)
        {
            for (var capacidades = 0; capacidades < 8; capacidades++)
                yield return [operacion, capacidades, false];
            yield return [operacion, 0, true];
        }
    }

    [Theory]
    [MemberData(nameof(MatrizCapacidades))]
    public async Task Guarda_exige_solo_capacidad_de_la_operacion_y_rechaza_historico(int operacion, int capacidades, bool historico)
    {
        string[] catalogo = [PermisosAdministrativosProcesamientoAlmacenamiento.Consultar,
            PermisosAdministrativosProcesamientoAlmacenamiento.Configurar, PermisosAdministrativosProcesamientoAlmacenamiento.Operar];
        var permisos = catalogo.Where((_, indice) => (capacidades & (1 << indice)) != 0).ToList();
        if (historico) permisos.Add("gd.manager.configuracion");
        var fixture = new ContextoPrueba(permisos);
        fixture.Connections.Setup(x => x.GetAvailableAliases()).Throws(new InvalidOperationException("AUTHORIZED_SCOPE_PROBE"));
        int[] necesarios = [1, 2, 4, 1, 1, 4, 4, 1, 4];
        Task Invocar() => operacion switch
        {
            0 => fixture.Service.ConsultarPoliticaAsync(new()),
            1 => fixture.Service.ActualizarPoliticaAsync(new() { Mode = "disabled", ExpectedRevision = 0 }, "matrix"),
            2 => fixture.Service.ActualizarPausaAsync(new() { Paused = true, ExpectedRevision = 0 }, "matrix"),
            3 => fixture.Service.ConsultarIntencionesAsync(new() { Gabinete = "G" }),
            4 => fixture.Service.ConsultarIntencionAsync(9),
            5 => fixture.Service.SolicitarReintentoIntencionAsync(9, new() { ExpectedRevision = 1, IdempotencyKey = "matrix" }, "matrix"),
            6 => fixture.Service.IniciarBackfillAsync(new() { Gabinete = "G", BatchSize = 25, IdempotencyKey = "matrix" }, "matrix"),
            7 => fixture.Service.ConsultarOperacionAsync(new string('a', 32)),
            8 => fixture.Service.ReanudarOperacionAsync(new string('a', 32), new() { ExpectedRevision = 1, IdempotencyKey = "matrix" }, "matrix"),
            _ => throw new ArgumentOutOfRangeException(nameof(operacion))
        };
        if ((capacidades & necesarios[operacion]) != 0)
        {
            var error = await Assert.ThrowsAsync<InvalidOperationException>(Invocar);
            Assert.Equal("AUTHORIZED_SCOPE_PROBE", error.Message);
        }
        else
        {
            var error = await Assert.ThrowsAsync<StorageProcessingException>(Invocar);
            Assert.Equal("STORAGE_PROCESSING_ADMIN_REQUIRED", error.Code);
            fixture.Connections.VerifyNoOtherCalls();
        }
        fixture.Policies.VerifyNoOtherCalls(); fixture.Reads.VerifyNoOtherCalls();
        fixture.Operations.VerifyNoOtherCalls(); fixture.Versions.VerifyNoOtherCalls();
    }

    private sealed class ContextoPrueba
    {
        public readonly StorageProcessingScope Scope = new("da", "scope");
        public readonly Mock<ICurrentUserService> Current = new(MockBehavior.Strict);
        public readonly Mock<IDbConnectionFactory> Connections = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingPolicyRepository> Policies = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingAdministrativeReadRepository> Reads = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingAdministrativeOperationRepository> Operations = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingTextVersionService> Versions = new(MockBehavior.Strict);
        public StorageProcessingAdministrationService Service { get; }
        public ContextoPrueba(IEnumerable<string>? permisos = null)
        {
            var disponibles = (permisos ?? [PermisosAdministrativosProcesamientoAlmacenamiento.Consultar,
                PermisosAdministrativosProcesamientoAlmacenamiento.Configurar, PermisosAdministrativosProcesamientoAlmacenamiento.Operar]).ToArray();
            Current.Setup(x => x.HasPermission(It.IsAny<string>())).Returns((string permiso) => disponibles.Contains(permiso, StringComparer.OrdinalIgnoreCase));
            Current.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(77);
            Current.Setup(x => x.ResolveAliasOrThrow()).Returns("DA");
            Connections.Setup(x => x.GetAvailableAliases()).Returns(["da"]);
            Policies.Setup(x => x.GetAsync(Scope, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingPolicy?)null);
            Reads.Setup(x => x.ConsultarPerfilOfficeConfiguradoAsync(Scope, It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((MiApp.Models.Models.DocumentProcessing.Office.OfficeProfileConfig?)null);
            var identities = new Mock<IStorageProcessingIdentityResolver>(MockBehavior.Strict);
            identities.Setup(x => x.ResolveAsync("da", "G", 1, It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingIdentity(Scope, "G", 1));
            Service = new(Current.Object, Connections.Object, Options.Create(new StorageProcessingOptions { BaseScopes = new() { ["da"] = "scope" } }),
                Options.Create(new StorageProcessingDispatchOptions()), identities.Object, Policies.Object, new StorageProcessingPolicyResolver(),
                Reads.Object, Operations.Object, new Mock<IStorageProcessingBackfillRepository>(MockBehavior.Strict).Object, Versions.Object);
        }
    }
}
