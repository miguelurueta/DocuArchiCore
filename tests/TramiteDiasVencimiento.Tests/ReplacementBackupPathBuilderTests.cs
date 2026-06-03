using MiApp.Services.Service.GestorDocumental.Documentos.ReemplazoPdf;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class ReplacementBackupPathBuilderTests
    {
        [Fact]
        public void Build_ShouldUseRequestIdToAvoidSameSecondCollisions()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "docuarchi-scrum249-backup-tests");
            var utcNow = new DateTime(2026, 6, 3, 16, 40, 6, 123, DateTimeKind.Utc);

            var first = ReplacementBackupPathBuilder.Build(
                tempRoot,
                "Contabil",
                16173,
                "DIG00016173.PDF",
                "3bb35e04b91d436b829b1634d2eb4dfc",
                utcNow);

            var second = ReplacementBackupPathBuilder.Build(
                tempRoot,
                "Contabil",
                16173,
                "DIG00016173.PDF",
                "138c9223e027420293215218cce88eb2",
                utcNow);

            Assert.NotEqual(first, second);
            Assert.Contains("20260603164006123", first);
            Assert.Contains("3bb35e04b91d436b829b1634d2eb4dfc", first);
            Assert.Contains("138c9223e027420293215218cce88eb2", second);
            Assert.StartsWith(Path.GetFullPath(tempRoot), first, StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith(Path.GetFullPath(tempRoot), second, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Build_ShouldRejectTraversalOutsideTempRoot()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), "docuarchi-scrum249-backup-tests");

            var ex = Assert.Throws<InvalidOperationException>(() => ReplacementBackupPathBuilder.Build(
                tempRoot,
                "Contabil",
                16173,
                Path.Combine(Path.GetPathRoot(tempRoot)!, "outside.pdf"),
                "3bb35e04b91d436b829b1634d2eb4dfc",
                DateTime.UtcNow));

            Assert.Contains("Path traversal", ex.Message);
        }
    }
}
