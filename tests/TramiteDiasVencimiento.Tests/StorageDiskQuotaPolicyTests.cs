using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Identity;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDiskQuotaPolicyTests
    {
        private readonly StorageDiskQuotaPolicy _policy = new();

        [Fact]
        public void ValidateDiskAvailable_ShouldThrow_WhenStatusNull()
        {
            Assert.Throws<StorageTransactionException>(() => _policy.ValidateDiskAvailable(null, 572523149));
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldThrow_WhenNumeroImagenesIsNull()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenesIsNull = true
            };

            var ex = Assert.Throws<StorageTransactionException>(() => _policy.ValidateDiskAvailable(status, 572523149));
            Assert.Contains("estado null", ex.Message);
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldThrow_WhenNumeroImagenesIsZero()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenes = 0
            };

            var ex = Assert.Throws<StorageTransactionException>(() => _policy.ValidateDiskAvailable(status, 572523149));
            Assert.Contains("no esta sincronizado para alamcenar", ex.Message);
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldThrow_WhenLargeDiskExceedsThreshold()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenes = 80001
            };

            var ex = Assert.Throws<StorageTransactionException>(() => _policy.ValidateDiskAvailable(status, 572523150));
            Assert.Contains("Sobrepaso el limite de capacidad", ex.Message);
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldThrow_WhenSmallDiskExceedsThreshold()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenes = 7501
            };

            var ex = Assert.Throws<StorageTransactionException>(() => _policy.ValidateDiskAvailable(status, 572523148));
            Assert.Contains("Sobrepaso el limite de capacidad", ex.Message);
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldPass_WhenTamDiscEqualsBoundary()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenes = 90000
            };

            _policy.ValidateDiskAvailable(status, 572523149);
        }

        [Fact]
        public void ValidateDiskAvailable_ShouldPass_WhenWithinThreshold()
        {
            var status = new DiskQuotaStatusModel
            {
                Disco = 7,
                NumeroImagenes = 100
            };

            _policy.ValidateDiskAvailable(status, 572523150);
        }
    }
}
