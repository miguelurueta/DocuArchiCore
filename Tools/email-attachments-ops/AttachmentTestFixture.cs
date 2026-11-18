using System.Globalization;
using System.Text;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.Services.Service.Email.Attachments;

// Test producer only. Never registered by the API and never opens cabinet/user-supplied paths.
internal static class AttachmentTestFixture
{
    internal const string SourceId = "SCRUM246_SYNTHETIC_PDF";
    internal const string FileName = "Prueba-Adjuntos-DocuArchi.pdf";

    internal static byte[] Pdf(int targetBytes = 0)
    {
        if (targetBytes == 0) return BuildPdf("");
        if (targetBytes != 4 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(targetBytes));
        var paddingLength = targetBytes - BuildPdf("").Length;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var padding = new StringBuilder(paddingLength);
            while (padding.Length < paddingLength)
            {
                var count = Math.Min(120, paddingLength - padding.Length);
                if (count == 1) padding.Append('\n');
                else padding.Append('%').Append('S', count - 2).Append('\n');
            }
            var pdf = BuildPdf(padding.ToString());
            if (pdf.Length == targetBytes) return pdf;
            paddingLength += targetBytes - pdf.Length;
        }
        throw new InvalidOperationException("SYNTHETIC_PDF_SIZE_NOT_EXACT");
    }

    private static byte[] BuildPdf(string padding)
    {
        var content = "BT /F1 18 Tf 72 730 Td (DocuArchi SCRUM-246) Tj /F1 12 Tf 0 -32 Td (Prueba real de correo con adjunto PDF.) Tj 0 -24 Td (Documento sintetico sin datos de negocio.) Tj ET\n" + padding;
        var objects = new[] {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Count 1 /Kids [3 0 R] >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            "<< /Length " + content.Length.ToString(CultureInfo.InvariantCulture) + " >>\nstream\n" + content + "endstream" };
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>();
        for (var i = 0; i < objects.Length; i++)
        {
            offsets.Add(pdf.Length);
            pdf.Append(i + 1).Append(" 0 obj\n").Append(objects[i]).Append("\nendobj\n");
        }
        var xref = pdf.Length;
        pdf.Append("xref\n0 6\n0000000000 65535 f \n");
        foreach (var offset in offsets) pdf.Append(offset.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
        pdf.Append("trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF\n");
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }

    internal sealed class Source(EmailAttachmentContext expected, byte[]? payload = null,
        string expectedFileName = FileName, string expectedSourceId = SourceId) : IEmailAttachmentSource
    {
        public Task<Stream> OpenAuthorizedAsync(EmailAttachmentSourceRequest request, EmailAttachmentContext context, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (context != expected || context.CompanyId != 2 || context.UserId != 9 || context.DatabaseAlias != "email_local"
                || context.ProcessCode != "TEST" || request.SourceId != expectedSourceId || request.FileName != expectedFileName
                || request.ContentType != "application/pdf" || request.Cabinet is not null || request.DocumentId is not null)
                throw new EmailAttachmentException("EMAIL_ATTACHMENT_ACCESS_DENIED", true);
            return Task.FromResult<Stream>(new MemoryStream(payload ?? Pdf(), writable: false));
        }
    }

    internal sealed class ContextAccessor(EmailAttachmentContext expected) : IEmailAttachmentContextAccessor
    {
        public EmailAttachmentContext Get(SolicitudEnvioCorreoDto request, string alias, int companyId)
        {
            if (companyId != expected.CompanyId || alias != expected.DatabaseAlias || request.CodigoProceso != expected.ProcessCode
                || request.EntidadNegocio != expected.BusinessEntity || request.IdEntidadNegocio != expected.BusinessId)
                throw new EmailAttachmentException("EMAIL_ATTACHMENT_ACCESS_DENIED", true);
            return expected;
        }
    }
}
