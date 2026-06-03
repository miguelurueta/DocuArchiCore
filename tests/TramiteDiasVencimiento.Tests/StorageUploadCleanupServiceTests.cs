using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.TemporaryUpload;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageUploadCleanupServiceTests
    {
        [Fact]
        public async Task CleanupExpiredAsync_ShouldRemoveOnlyUploadSessionsAndPreparedPdfs()
        {
            var root = Path.Combine(Path.GetTempPath(), "docuarchi-cleanup-tests", Guid.NewGuid().ToString("N"));
            try
            {
                var oldUpload = Path.Combine(root, "usr_141_old");
                var freshUpload = Path.Combine(root, "usr_141_fresh");
                var backup = Path.Combine(root, "replacement-versions", "Contabil", "16173", "20260603165900629", "request");
                var prepared = Path.Combine(root, "replacement-prepared", "Contabil", "16173", "0123456789abcdef0123456789abcdef");

                Directory.CreateDirectory(oldUpload);
                Directory.CreateDirectory(freshUpload);
                Directory.CreateDirectory(backup);
                Directory.CreateDirectory(prepared);

                var old = DateTime.UtcNow.AddHours(-2);
                Directory.SetLastWriteTimeUtc(oldUpload, old);
                Directory.SetLastWriteTimeUtc(backup, old);
                Directory.SetLastWriteTimeUtc(prepared, old);

                var service = new StorageUploadCleanupService(
                    new StorageUploadPathResolver(Options.Create(new StoragePathOptions { Temp = root })),
                    Options.Create(new StorageUploadOptions { TtlMinutes = 60 }),
                    NullLogger<StorageUploadCleanupService>.Instance);

                var removed = await service.CleanupExpiredAsync();

                Assert.Equal(2, removed);
                Assert.False(Directory.Exists(oldUpload));
                Assert.True(Directory.Exists(freshUpload));
                Assert.True(Directory.Exists(backup));
                Assert.False(Directory.Exists(prepared));
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }
    }
}
