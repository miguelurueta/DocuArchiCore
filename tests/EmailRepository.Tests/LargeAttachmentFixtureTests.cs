using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using Xunit;

public sealed class LargeAttachmentFixtureTests
{
    [Fact]
    public void FourMiBFileIsValidPdfAndOriginalFixtureIsUnchanged()
    {
        var bytes = AttachmentTestFixture.Pdf(4 * 1024 * 1024);
        Assert.Equal(4 * 1024 * 1024, bytes.Length);
        using var reader = new PdfReader(new MemoryStream(bytes));
        using var document = new PdfDocument(reader);
        Assert.Equal(1, document.GetNumberOfPages());
        Assert.Contains("DocuArchi SCRUM-246", PdfTextExtractor.GetTextFromPage(document.GetPage(1)));
        Assert.Equal(714, AttachmentTestFixture.Pdf().Length);
    }
}
