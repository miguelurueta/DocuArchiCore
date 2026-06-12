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
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Expediente;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class IndiceElectronicoCalculatorTests
    {
        [Fact]
        public void Calculate_ShouldReturnExpectedValues()
        {
            var calculator = new IndiceElectronicoCalculator();
            var expediente = new ExpedienteInfoModel
            {
                IdExpediente = 10,
                IdUnidadConservacion = 20,
                EstadoExpediente = 1,
                EstadoExpedienteElectronico = 1,
                NumeroFoliosContenidos = 100,
                OrdenIndice = 7,
                UltimaPaginaIndice = 23,
                CodigoUnico = "EXP-1"
            };

            var result = calculator.Calculate(expediente, 5);

            Assert.Equal(8, result.NuevoOrden);
            Assert.Equal(24, result.PaginaInicial);
            Assert.Equal(28, result.PaginaFinal);
            Assert.Equal(5, result.NumeroFolios);
        }

        [Fact]
        public void Calculate_ShouldThrow_WhenNumeroFoliosIsInvalid()
        {
            var calculator = new IndiceElectronicoCalculator();
            var expediente = new ExpedienteInfoModel
            {
                IdExpediente = 10,
                IdUnidadConservacion = 20,
                EstadoExpediente = 1,
                EstadoExpedienteElectronico = 1,
                NumeroFoliosContenidos = 100,
                OrdenIndice = 7,
                UltimaPaginaIndice = 23,
                CodigoUnico = "EXP-1"
            };

            Assert.Throws<StorageTransactionException>(() => calculator.Calculate(expediente, 0));
        }
    }
}
