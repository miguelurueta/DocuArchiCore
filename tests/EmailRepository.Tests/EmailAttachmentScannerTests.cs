using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;
using MiApp.Services.Service.Email.Attachments;
using Xunit;

public sealed class EmailAttachmentScannerTests
{
    [Theory]
    [InlineData("stream: OK\0", true)]
    [InlineData("stream: Eicar-Test-Signature FOUND\0", false)]
    public async Task StreamsExactContentAndRequiresCleanResponse(string reply, bool expected)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var payload = Encoding.ASCII.GetBytes("%PDF-synthetic-scanner-protocol-test");
        var received = new MemoryStream();
        var daemon = Task.Run(async () =>
        {
            using var connection = await listener.AcceptTcpClientAsync(timeout.Token);
            await using var network = connection.GetStream();
            var command = new byte[10]; await network.ReadExactlyAsync(command, timeout.Token);
            Assert.Equal("zINSTREAM\0", Encoding.ASCII.GetString(command));
            var size = new byte[4];
            while (true)
            {
                await network.ReadExactlyAsync(size, timeout.Token);
                var length = BinaryPrimitives.ReadInt32BigEndian(size);
                if (length == 0) break;
                Assert.InRange(length, 1, 81920);
                var bytes = new byte[length]; await network.ReadExactlyAsync(bytes, timeout.Token);
                await received.WriteAsync(bytes, timeout.Token);
            }
            await network.WriteAsync(Encoding.ASCII.GetBytes(reply), timeout.Token);
        }, timeout.Token);
        var scanner = new ClamAvEmailAttachmentScanner(Options.Create(new EmailAttachmentScannerOptions { Provider = "ClamD", Port = port }),
            Options.Create(new EmailAttachmentOptions()));
        Assert.Equal(expected, await scanner.IsSafeAsync(new MemoryStream(payload), "application/pdf", timeout.Token));
        await daemon;
        Assert.Equal(payload, received.ToArray());
    }

    [Fact]
    public async Task PdfMimeWithAnotherContentIsRejectedBeforeConnecting()
    {
        var scanner = new ClamAvEmailAttachmentScanner(Options.Create(new EmailAttachmentScannerOptions { Provider = "ClamD" }),
            Options.Create(new EmailAttachmentOptions()));
        Assert.False(await scanner.IsSafeAsync(new MemoryStream("NOT-A-PDF"u8.ToArray()), "application/pdf", default));
    }

    [Theory]
    [InlineData("192.0.2.1")]
    [InlineData("clamd.untrusted.example")]
    public async Task UnauthenticatedRemoteDaemonCannotBeConfigured(string address)
    {
        var scanner = new ClamAvEmailAttachmentScanner(Options.Create(new EmailAttachmentScannerOptions { Provider = "ClamD", Address = address }),
            Options.Create(new EmailAttachmentOptions()));
        var error = await Assert.ThrowsAsync<EmailAttachmentException>(() => scanner.IsSafeAsync(new MemoryStream("%PDF-test"u8.ToArray()), "application/pdf", default));
        Assert.Equal("EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE", error.Code);
        Assert.False(error.Permanent);
    }
}
