using System.Text.Json;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingTextQueryServiceTests
{
    [Fact]
    public async Task Autorizacion_y_version_se_aplican_antes_de_total_y_pagina()
    {
        var fixture = new ContextoPrueba(4);
        fixture.Hidden.Add(2); fixture.Obsolete.Add(1);
        var first = await fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura", PageSize = 1 });
        Assert.Equal(2, first.Total);
        Assert.Equal(3, Assert.Single(first.Items).DocumentId);
        var second = await fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura", PageSize = 1, Page = 2 });
        Assert.Equal(2, second.Total);
        Assert.Equal(4, Assert.Single(second.Items).DocumentId);
        fixture.Intents.Verify(value => value.GetAsync(It.Is<StorageProcessingIdentity>(i => i.DocumentId == 2), It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.All(first.Items.Concat(second.Items), item => Assert.InRange(item.Snippet.Length, 0, 320));
    }

    [Fact]
    public async Task Gabinete_denegado_no_consulta_candidatos()
    {
        var fixture = new ContextoPrueba(1);
        fixture.Authorization.Setup(value => value.ConsultarGabineteVisibleAsync("da", 42, "G", It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura" }));
        Assert.Equal("STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE", error.Code);
        fixture.Queries.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Revocacion_durante_consulta_no_devuelve_pagina_o_total()
    {
        var fixture = new ContextoPrueba(1);
        fixture.Authorization.SetupSequence(value => value.ConsultarGabineteVisibleAsync("da", 42, "G", It.IsAny<CancellationToken>()))
            .ReturnsAsync("G").ReturnsAsync((string?)null);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura" }));
        Assert.Equal("STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE", error.Code);
    }

    [Fact]
    public async Task Presupuesto_documentos_se_rechaza_sin_recuperar_fragmentos()
    {
        var fixture = new ContextoPrueba(2, new() { MaxDocuments = 1 });
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura" }));
        Assert.Equal("STORAGE_PROCESSING_QUERY_BUDGET", error.Code);
        fixture.Intents.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Presupuesto_fragmentos_cuenta_antes_del_filtro_textual_y_no_devuelve_resultados_parciales()
    {
        var fixture = new ContextoPrueba(2, new() { MaxChunks = 1 });
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura" }));
        Assert.Equal("STORAGE_PROCESSING_QUERY_BUDGET", error.Code);
    }

    [Fact]
    public async Task Documento_visible_sin_extraccion_y_politica_ausente_queda_excluido_no_listo_vacio()
    {
        var fixture = new ContextoPrueba(0);
        var result = await fixture.Service.ConsultarTextoDocumentoAsync(7, new() { Gabinete = "G" });
        Assert.Equal("excluded", result.Availability);
        Assert.Empty(result.Fragments);
        Assert.Null(result.ContentVersion);
        fixture.Versions.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Documento_con_version_sustituida_no_devuelve_texto_y_get_no_crea_trabajo()
    {
        var fixture = new ContextoPrueba(1); fixture.Obsolete.Add(1);
        var result = await fixture.Service.ConsultarTextoDocumentoAsync(1, new() { Gabinete = "G" });
        Assert.Equal("obsolete", result.Availability);
        Assert.Empty(result.Fragments);
        fixture.Results.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Consulta_de_texto_rechaza_archivo_que_no_pertenece_al_manifiesto()
    {
        var fixture = new ContextoPrueba(1);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.ConsultarTextoDocumentoAsync(1, new() { Gabinete = "G", FileId = 999 }));
        Assert.Equal("STORAGE_PROCESSING_FILE_NOT_FOUND", error.Code);
    }

    [Fact]
    public async Task Limite_de_bytes_se_aplica_antes_de_verificacion_fisica()
    {
        var fixture = new ContextoPrueba(1, new() { MaxVerificationBytes = 1 });
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => fixture.Service.ConsultarTextoDocumentoAsync(1, new() { Gabinete = "G" }));
        Assert.Equal("STORAGE_PROCESSING_QUERY_BUDGET", error.Code);
        fixture.Versions.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("OCR_TIMEOUT", "OCR_TIMEOUT")]
    [InlineData("private-sentinel raw provider text", null)]
    public async Task Fallo_de_extraccion_conserva_causa_conocida_y_no_simula_cero_coincidencias(string cause, string? expectedCause)
    {
        var fixture = new ContextoPrueba(1);
        fixture.Results.Setup(value => value.InspectFileAsync(It.IsAny<StorageProcessingClaim>(), It.IsAny<StorageProcessingManifestFile>(), false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingFileResult(10, "7.pdf", "failed", 1, "OCR", null, null, null, "STORAGE_PROCESSING_EXTRACTION_FAILED") { ProcessorErrorCode = cause });
        var text = await fixture.Service.ConsultarTextoDocumentoAsync(1, new() { Gabinete = "G" });
        Assert.Equal("failed", text.Availability); Assert.Empty(text.Fragments);
        var direct = Assert.Single(text.Diagnostics); Assert.Equal(expectedCause, direct.TechnicalCode);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(direct));
        var search = await fixture.Service.BuscarTextoGabineteAsync(new() { Gabinete = "G", Query = "factura" });
        Assert.Equal(0, search.Total); Assert.Empty(search.Items);
        Assert.Equal(expectedCause, Assert.Single(search.Diagnostics).TechnicalCode);
        fixture.Queries.Verify(value => value.ContarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(1000, "partial")]
    [InlineData(null, "partial")]
    [InlineData(0, "ready")]
    public async Task Solo_un_artefacto_con_cero_texto_confirmado_puede_presentarse_como_listo_vacio(int? textLength, string expected)
    {
        var fixture = new ContextoPrueba(1);
        fixture.Results.Setup(value => value.InspectFileAsync(It.IsAny<StorageProcessingClaim>(), It.IsAny<StorageProcessingManifestFile>(), false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingFileResult(10, "7.pdf", "ready", 1, "OCR", 1, textLength, null, null));
        fixture.Queries.Setup(value => value.ContarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), 1, "OCR", It.IsAny<CancellationToken>())).ReturnsAsync(0);
        fixture.Queries.Setup(value => value.ConsultarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), 1, "OCR", null, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<StorageProcessingQueryChunk>());
        var result = await fixture.Service.ConsultarTextoDocumentoAsync(1, new() { Gabinete = "G" });
        Assert.Equal(expected, result.Availability);
        Assert.Empty(result.Fragments);
    }

    private sealed class ContextoPrueba
    {
        public readonly HashSet<long> Hidden = [];
        public readonly HashSet<long> Obsolete = [];
        public readonly Mock<IStorageProcessingReadAuthorizationRepository> Authorization = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingIntentRepository> Intents = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingTextQueryRepository> Queries = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingResultService> Results = new(MockBehavior.Strict);
        public readonly Mock<IStorageProcessingTextVersionService> Versions = new(MockBehavior.Strict);
        public StorageProcessingTextQueryService Service { get; }

        public ContextoPrueba(int count, StorageProcessingQueryOptions? options = null)
        {
            var scope = new StorageProcessingScope("da", "scope");
            var policy = new StorageProcessingEffectivePolicy(false, true, "p", "profile", null, null, 1, 1);
            var snapshot = JsonSerializer.Serialize(new StorageProcessingAdmissionSnapshot(2, policy, "G/1", "7.xml", [new(0, "7.pdf", new string('a', 64), 2)]));
            var candidates = Enumerable.Range(1, count).Select(id => new StorageProcessingQueryCandidate { IntentId = id, ScopeKey = "scope", Cabinet = "G", DocumentId = id }).ToArray();
            var current = new Mock<ICurrentUserService>(MockBehavior.Strict);
            current.Setup(value => value.ResolveAliasOrThrow()).Returns("da");
            current.Setup(value => value.GetClaimValue("IdUsuarioDa")).Returns("42");
            Authorization.Setup(value => value.ConsultarGabineteVisibleAsync("da", 42, "G", It.IsAny<CancellationToken>())).ReturnsAsync("G");
            Authorization.Setup(value => value.PuedeLeerDocumentoAsync(42, "G", It.IsAny<long>(), "da", It.IsAny<CancellationToken>()))
                .ReturnsAsync((long actor, string cabinet, long id, string alias, CancellationToken token) => !Hidden.Contains(id));
            var identities = new Mock<IStorageProcessingIdentityResolver>(MockBehavior.Strict);
            identities.Setup(value => value.ResolveAsync("da", "G", It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((string alias, string cabinet, long id, CancellationToken token) => new StorageProcessingIdentity(scope, cabinet, id));
            Queries.Setup(value => value.ConsultarCandidatosAsync(scope, "G", It.IsAny<long?>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingScope s, string cabinet, long? id, int limit, CancellationToken token) =>
                    (IReadOnlyList<StorageProcessingQueryCandidate>)candidates.Where(candidate => id is null || candidate.DocumentId == id).ToArray());
            Intents.Setup(value => value.GetAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingIdentity identity, long id, CancellationToken token) => new StorageProcessingIntent {
                    Id = id, ScopeKey = "scope", Cabinet = "G", DocumentId = identity.DocumentId, ManifestId = id,
                    ContentVersion = new string('a', 64), ProfileVersion = "profile", ExtractorVersion = "extractor", Status = "completed", PolicySnapshot = snapshot });
            Versions.Setup(value => value.VerificarVersionAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<StorageProcessingIntent>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingIdentity identity, StorageProcessingIntent row, CancellationToken token) => !Obsolete.Contains(identity.DocumentId));
            var dispatches = new Mock<IStorageProcessingDispatchRepository>(MockBehavior.Strict);
            dispatches.Setup(value => value.FilePageAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingIdentity identity, long intent, long after, int limit, CancellationToken token) =>
                    (IReadOnlyList<StorageProcessingManifestFile>)(after == 0 ? [new() { Id = intent * 10, ManifestId = intent, LogicalFileId = "7.pdf" }] : []));
            Results.Setup(value => value.InspectFileAsync(It.IsAny<StorageProcessingClaim>(), It.IsAny<StorageProcessingManifestFile>(), false, It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingClaim claim, StorageProcessingManifestFile file, bool publish, CancellationToken token) =>
                    new StorageProcessingFileResult(file.Id, file.LogicalFileId, "ready", 1, "OCR", 1, 1000, null, null));
            Queries.Setup(value => value.ContarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), 1, "OCR", It.IsAny<CancellationToken>())).ReturnsAsync(1);
            Queries.Setup(value => value.ConsultarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), 1, "OCR", It.IsAny<string?>(), 2, It.IsAny<CancellationToken>()))
                .ReturnsAsync((StorageProcessingIdentity identity, long intent, long file, long artifact, string processor, string? literal, int limit, CancellationToken token) =>
                    (IReadOnlyList<StorageProcessingQueryChunk>)[new() { IntentId = intent, ManifestFileId = file, ArtifactId = 1,
                        ChunkId = intent, ReferenceKey = new string('b', 64), LogicalFileId = "7.pdf", Text = "factura " + identity.DocumentId + new string('x', 500) }]);
            var policies = new Mock<IStorageProcessingPolicyRepository>(MockBehavior.Strict);
            policies.Setup(value => value.GetAsync(scope, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingPolicy?)null);
            Service = new(current.Object, Authorization.Object, identities.Object, Queries.Object, Intents.Object, policies.Object,
                dispatches.Object, Results.Object, Versions.Object, Options.Create(options ?? new()));
        }
    }
}
