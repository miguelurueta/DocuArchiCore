using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ExpedienteCreationDescriptionContractTests
{
    [Theory]
    [InlineData("paginasDigitalizadas")]
    [InlineData("documentosElectronicos")]
    [InlineData("campoDesconocido")]
    public void NoAceptaCamposIgnoradosEnCrearNiEditar(string field)
    {
        var json = $"{{\"{field}\":1}}";
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CrearExpedienteRequestDto>(json));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<EditarExpedienteRequestDto>(json));
    }

    [Fact]
    public void Editar_DistingueOmitidoDeNullInclusoParaFolios()
    {
        var omitted = JsonSerializer.Deserialize<EditarExpedienteRequestDto>("{}")!;
        var clear = JsonSerializer.Deserialize<EditarExpedienteRequestDto>(
            """{"nombreExpediente":null,"asuntoExpediente":null,"numeroFolios":null}""")!;
        foreach (var field in new[] { "NombreExpediente", "AsuntoExpediente", "NumeroFolios" })
        {
            Assert.False(omitted.IsProvided(field));
            Assert.True(clear.IsProvided(field));
        }
        Assert.Null(clear.AsuntoExpediente);
        Assert.Null(clear.NumeroFolios);
    }

    [Theory]
    [InlineData(70, true)]
    [InlineData(71, false)]
    public void Editar_NombreTieneMismoLimiteFisico(int length, bool expected)
    {
        var request = new EditarExpedienteRequestDto { NombreExpediente = new string('a', length) };
        Assert.Equal(expected, Validator.TryValidateProperty(request.NombreExpediente,
            new ValidationContext(request) { MemberName = nameof(request.NombreExpediente) },
            new List<ValidationResult>()));
    }

    [Theory]
    [InlineData(60, true)]
    [InlineData(61, false)]
    public void IdentificacionSolicitante_RespetaColumnaEnAmbosContratos(int length, bool expected)
    {
        object[] requests = [
            new CrearExpedienteRequestDto { IdentificacionSolicitante = new string('a', length) },
            new EditarExpedienteRequestDto { IdentificacionSolicitante = new string('a', length) }
        ];
        foreach (var request in requests)
            Assert.Equal(expected, Validator.TryValidateProperty(new string('a', length),
                new ValidationContext(request) { MemberName = "IdentificacionSolicitante" },
                new List<ValidationResult>()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NombreOpcional_NoProduceErrorDeValidacion(string? name)
    {
        var request = new CrearExpedienteRequestDto { NombreExpediente = name };
        var errors = new List<ValidationResult>();
        Assert.True(Validator.TryValidateProperty(request.NombreExpediente,
            new ValidationContext(request) { MemberName = nameof(request.NombreExpediente) }, errors));
    }

    [Theory]
    [InlineData(70, true)]
    [InlineData(71, false)]
    public void NombreRespetaLimiteFisico(int length, bool expected)
    {
        var request = new CrearExpedienteRequestDto { NombreExpediente = new string('a', length) };
        Assert.Equal(expected, Validator.TryValidateProperty(request.NombreExpediente,
            new ValidationContext(request) { MemberName = nameof(request.NombreExpediente) },
            new List<ValidationResult>()));
    }

    [Fact]
    public void JsonTransportaTresValoresIndependientes_YAdmiteNombreOmitido()
    {
        var request = JsonSerializer.Deserialize<CrearExpedienteRequestDto>(
            """{"nombreExpediente":"prueba2","temaExpediente":"Tema A","asuntoExpediente":"Asunto B"}""")!;
        Assert.Equal("prueba2", request.NombreExpediente);
        Assert.Equal("Tema A", request.TemaExpediente);
        Assert.Equal("Asunto B", request.AsuntoExpediente);
        var omitted = JsonSerializer.Deserialize<CrearExpedienteRequestDto>(
            """{"temaExpediente":"Tema A","asuntoExpediente":"Asunto B"}""")!;
        Assert.Null(omitted.NombreExpediente);
        Assert.Equal("Tema A", omitted.TemaExpediente);
        Assert.Equal("Asunto B", omitted.AsuntoExpediente);
    }
}
