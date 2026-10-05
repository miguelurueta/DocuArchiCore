using MiApp.DTOs.DTOs.Errors;
using MiApp.Services.Service.GestorDocumental.Editor;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EditorImageContentErrorTests
{
    [Fact]
    public void Catalog_HasUniqueCompleteDescriptors()
    {
        var descriptors = EditorImageContentErrorDescriptors.All;
        Assert.Equal(descriptors.Count, descriptors.Select(x => x.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.All(descriptors, descriptor =>
        {
            Assert.False(string.IsNullOrWhiteSpace(descriptor.Code));
            Assert.False(string.IsNullOrWhiteSpace(descriptor.UserMessage));
            Assert.InRange(descriptor.HttpStatus, 400, 599);
            Assert.False(string.IsNullOrWhiteSpace(descriptor.MetaStatus));
        });
    }

    [Fact]
    public void Factory_BuildsStableSafeEnvelope()
    {
        var response = EditorImageContentErrorResponseFactory.Build<object?>(
            EditorImageContentErrorCatalog.ReadFailed,
            "req-411");

        Assert.False(response.success);
        Assert.Equal("req-411", response.meta!.RequestId);
        Assert.Equal("read_failed", response.meta.Status);
        var error = Assert.IsType<AppError>(response.errors![0]);
        Assert.Equal(EditorImageContentErrorCatalog.ReadFailed, error.Code);
        Assert.Equal(error.UserMessage, error.Message);
        Assert.DoesNotContain("Exception", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("SELECT * FROM users")]
    [InlineData("Bearer abc.secret")]
    [InlineData("password=secret")]
    [InlineData("C:\\private\\file.cs")]
    [InlineData("Connection String=Server=private")]
    public void Sanitizer_RedactsSensitiveTechnicalDetails(string detail)
    {
        Assert.Equal("[redacted]", EditorImageContentErrorResponseFactory.Sanitize(detail));
    }
}
