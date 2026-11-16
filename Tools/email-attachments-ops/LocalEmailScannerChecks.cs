using System.Text;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Options;
using MiApp.Services.Service.Email.Attachments;

internal static class LocalEmailScannerChecks
{
    public static async Task<bool> CheckAsync(EmailAttachmentOptions attachments, EmailAttachmentScannerOptions scanner)
    {
        if (scanner.Provider != "ClamD" || !scanner.IsValid()) return false;
        // In-memory synthetic content only; no cabinet document or physical path is sent.
        using var content = new MemoryStream(Encoding.ASCII.GetBytes("%PDF-1.4\n1 0 obj\n<< /Type /Catalog >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n"));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(scanner.TimeoutSeconds + 2));
        var adapter = new ClamAvEmailAttachmentScanner(Options.Create(scanner), Options.Create(attachments));
        return await adapter.IsSafeAsync(content, "application/pdf", deadline.Token);
    }

    public static async Task<bool> CheckDetectionAsync(EmailAttachmentScannerOptions scanner)
    {
        if (scanner.Provider != "ClamD" || !scanner.IsValid()) return false;
        // Standard harmless EICAR test bytes, held in memory only. No test file is written to disk.
        var test = Convert.FromBase64String("WDVPIVAlQEFQWzRcUFpYNTQoUF4pN0NDKTd9JEVJQ0FSLVNUQU5EQVJELUFOVElWSVJVUy1URVNULUZJTEUhJEgrSCo=");
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(scanner.TimeoutSeconds));
        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Parse(scanner.Address), scanner.Port, deadline.Token);
        await using var stream = client.GetStream();
        await stream.WriteAsync("zINSTREAM\0"u8.ToArray(), deadline.Token);
        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, test.Length);
        await stream.WriteAsync(header, deadline.Token);
        await stream.WriteAsync(test, deadline.Token);
        await stream.WriteAsync(new byte[4], deadline.Token);
        var reply = new byte[4096];
        var used = 0;
        while (used < reply.Length)
        {
            var count = await stream.ReadAsync(reply.AsMemory(used), deadline.Token);
            if (count == 0) break;
            used += count;
            var end = Array.IndexOf(reply, (byte)0, 0, used);
            if (end < 0) continue;
            var response = Encoding.ASCII.GetString(reply, 0, end);
            return response.StartsWith("stream: ", StringComparison.Ordinal)
                && response.Contains("Eicar", StringComparison.OrdinalIgnoreCase)
                && response.EndsWith(" FOUND", StringComparison.Ordinal);
        }
        return false;
    }
}
