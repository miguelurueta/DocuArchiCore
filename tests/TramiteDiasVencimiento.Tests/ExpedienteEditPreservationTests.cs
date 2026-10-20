using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteEditPreservationTests
{
    private static readonly DateTime Version = new(2026, 10, 20);
    private static readonly ExpedienteEditRecord Stored = new(
        12, "  nombre historico  ", "  nombre historico  ", "  alias  ", 1, 0, 141, null,
        1, 1, 1, 4, 1, 1, 46, 1, 2, new DateTime(2026, 1, 15), new DateTime(2026, 2, 15),
        9, "  responsable  ", "  identidad  ", 3, null, null, Version,
        "tema\n\t", "asunto", "observacion", "  solicitante  ", "  documento  ");

    private static EditarExpedienteRequestDto Request(Dictionary<string, object?>? changes = null)
    {
        var values = new Dictionary<string, object?>
        {
            ["idTipoExpediente"] = 1, ["idTipoUnidadDocumental"] = 1,
            ["idInstrumento"] = 1, ["idCiclo"] = 4, ["idOrganigrama"] = 1,
            ["idArea"] = 46, ["idSerie"] = 1, ["fechaExtremaInicial"] = "2026-01-15",
            ["rowVersion"] = ExpedienteRowVersionCodec.Encode(Version)
        };
        foreach (var entry in changes ?? []) values[entry.Key] = entry.Value;
        return JsonSerializer.Deserialize<EditarExpedienteRequestDto>(JsonSerializer.Serialize(values))!;
    }

    [Fact]
    public async Task Omitidos_PreservanValoresIncluidosEspaciosHistoricos()
    {
        var (sut, repository) = Build();
        var result = await sut.ExecuteAsync(12, Request(), "127.0.0.1", "preserve");
        Assert.True(result.success);
        repository.Verify(x => x.UpdateAsync(It.Is<ExpedienteEditCommand>(c =>
            c.NombreExpediente == Stored.CodigoUnico && c.AliasExpediente == Stored.AliasExpediente &&
            c.ResponsibleName == Stored.NombreResponsable && c.ResponsibleIdentification == Stored.IdentificacionResponsable &&
            c.IdFondo == 1 && c.IdSubSerie == 2 && c.IdUnidadConservacion == 3 &&
            c.FechaExtremaFinal == Stored.FechaExtremaFinal && c.NumeroFolios == 9 &&
            c.Descriptions!.TemaExpediente == Stored.TemaExpediente &&
            c.Descriptions.AsuntoExpediente == Stored.AsuntoExpediente &&
            c.Descriptions.ObservacionExpediente == Stored.ObservacionExpediente &&
            c.Descriptions.NombreSolicitante == Stored.NombreSolicitante &&
            c.Descriptions.IdentificacionSolicitante == Stored.IdentificacionSolicitante),
            "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NullExplicito_LimpiaOpcionales_YNombreInformadoRenombra()
    {
        var (sut, repository) = Build();
        var request = Request(new()
        {
            ["nombreExpediente"] = "  nuevo  ", ["aliasExpediente"] = null,
            ["asuntoExpediente"] = null, ["observacionExpediente"] = null,
            ["nombreSolicitante"] = null, ["identificacionSolicitante"] = null,
            ["numeroFolios"] = null, ["fechaExtremaFinal"] = null,
            ["idFondo"] = null, ["idSubSerie"] = null, ["idUnidadConservacion"] = null
        });
        Assert.True((await sut.ExecuteAsync(12, request, "127.0.0.1", "clear")).success);
        repository.Verify(x => x.UpdateAsync(It.Is<ExpedienteEditCommand>(c =>
            c.NombreExpediente == "nuevo" && c.AliasExpediente == null && c.NumeroFolios == 0 &&
            c.IdFondo == null && c.IdSubSerie == null && c.IdUnidadConservacion == null &&
            c.FechaExtremaFinal == null && c.Descriptions!.AsuntoExpediente == null &&
            c.Descriptions.ObservacionExpediente == null && c.Descriptions.NombreSolicitante == null &&
            c.Descriptions.IdentificacionSolicitante == null && c.Descriptions.TemaExpediente == Stored.TemaExpediente),
            "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task NombreExplicitoInvalido_NoCargaNiEscribe(string? name)
    {
        var (sut, repository) = Build();
        var result = await sut.ExecuteAsync(12, Request(new() { ["nombreExpediente"] = name }), "", "invalid");
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_EDIT_NAME_INVALID", result.message);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task FechaFinalConservada_IncompatibleConNuevaInicial_NoEscribe()
    {
        var (sut, repository) = Build();
        var result = await sut.ExecuteAsync(12, Request(new() { ["fechaExtremaInicial"] = "2026-03-01" }), "", "dates");
        Assert.False(result.success);
        Assert.Equal("EXPEDIENTE_EDIT_DATES_INVALID", result.message);
        repository.Verify(x => x.UpdateAsync(It.IsAny<ExpedienteEditCommand>(), It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    private static (EditarExpedienteUseCase Sut, Mock<IExpedienteWriteRepository> Repository) Build()
    {
        var user = new Mock<ICurrentUserService>();
        user.Setup(x => x.ResolveUsuarioIdOrThrow()).Returns(141);
        user.Setup(x => x.ResolveAliasOrThrow()).Returns("DA");
        user.Setup(x => x.ResolveLoginOrThrow()).Returns("qa");
        user.Setup(x => x.GetClaimValue(It.IsAny<string>())).Returns("2");
        var scope = new Mock<IInstrumentoArchivisticoScopePolicy>();
        scope.Setup(x => x.ResolveAsync("DA")).ReturnsAsync(new InstrumentoArchivisticoScope(true, null, "GLOBAL"));
        var repository = new Mock<IExpedienteWriteRepository>(MockBehavior.Strict);
        repository.Setup(x => x.GetForEditAsync(12, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(Stored);
        repository.Setup(x => x.ResolveLookupAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<int?>(), It.IsAny<int?>(), 2, 141, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExpedienteCreateLookup("Tipo", 0, "Doc", null, "Org", "Area", null,
                "Ciclo", "Serie", null, 1, "unused", "qa", "entidad"));
        repository.Setup(x => x.UpdateAsync(It.IsAny<ExpedienteEditCommand>(), "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExpedienteEditCommand command, string _, CancellationToken _) =>
                new ExpedienteEditResult(12, command.NombreExpediente, true));
        var permissions = new Mock<IExpedientePermissionPolicy>();
        permissions.Setup(x => x.CanEdit()).Returns(true);
        permissions.Setup(x => x.CanManage()).Returns(true);
        var retention = new Mock<IExpedienteRetencionService>();
        retention.Setup(x => x.CalculateAsync(It.IsAny<EditarExpedienteRequestDto>(), "DA"))
            .ReturnsAsync(((DateTime?)null, (DateTime?)null, (string?)null));
        return (new EditarExpedienteUseCase(user.Object, scope.Object, repository.Object,
            new ExpedienteUpdateValidator(), permissions.Object, new ExpedienteEstadoPolicy(),
            new ExpedienteOwnershipPolicy(), new ExpedienteAutoRegistroPolicy(), retention.Object,
            NullLogger<EditarExpedienteUseCase>.Instance), repository);
    }
}
