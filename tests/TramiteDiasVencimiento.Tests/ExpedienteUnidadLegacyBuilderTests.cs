using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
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
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Expediente;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class ExpedienteUnidadLegacyBuilderTests
    {
        private readonly ExpedienteUnidadLegacyBuilder _builder = new();

        [Fact]
        public void Build_ShouldReturnNoExecution_WhenOptionDisabled()
        {
            var context = BuildContext(false, new StorageExpedienteInputModel { IdExpediente = 10, IdClaseDocumento = 20 });

            var plan = _builder.Build(context);

            Assert.False(plan.TieneExpediente);
            Assert.False(plan.TieneUnidadConservacion);
            Assert.Equal(0, plan.NumeroFolios);
        }

        [Fact]
        public void Build_ShouldReturnPlan_WhenExpedienteAndUnidadProvided()
        {
            var context = BuildContext(true, new StorageExpedienteInputModel { IdExpediente = 10, IdUnidadConservacion = 20, IdClaseDocumento = 30 });

            var plan = _builder.Build(context);

            Assert.True(plan.TieneExpediente);
            Assert.True(plan.TieneUnidadConservacion);
            Assert.Equal(10, plan.IdExpediente);
            Assert.Equal(20, plan.IdUnidadConservacion);
            Assert.Equal(2, plan.IdTipoUnidadDocumental);
            Assert.Equal(5, plan.NumeroFolios);
        }

        [Fact]
        public void Build_ShouldReturnNoExecution_WhenExpedienteIsNullOrEmpty()
        {
            var nullPlan = _builder.Build(BuildContext(true, null));
            var emptyPlan = _builder.Build(BuildContext(true, new StorageExpedienteInputModel()));

            Assert.False(nullPlan.TieneExpediente);
            Assert.False(nullPlan.TieneUnidadConservacion);
            Assert.Equal(0, nullPlan.NumeroFolios);
            Assert.False(emptyPlan.TieneExpediente);
            Assert.False(emptyPlan.TieneUnidadConservacion);
            Assert.Equal(0, emptyPlan.NumeroFolios);
        }

        [Fact]
        public void Build_ShouldReturnExpedientePlan_WhenOnlyExpedienteProvided()
        {
            var context = BuildContext(true, new StorageExpedienteInputModel { IdExpediente = 10, IdClaseDocumento = 30 });

            var plan = _builder.Build(context);

            Assert.True(plan.TieneExpediente);
            Assert.False(plan.TieneUnidadConservacion);
            Assert.Equal(2, plan.IdTipoUnidadDocumental);
            Assert.Equal(5, plan.NumeroFolios);
        }

        [Fact]
        public void Build_ShouldReturnUnidadPlan_WhenOnlyUnidadProvided()
        {
            var context = BuildContext(true, new StorageExpedienteInputModel { IdUnidadConservacion = 20, IdClaseDocumento = 30 });

            var plan = _builder.Build(context);

            Assert.False(plan.TieneExpediente);
            Assert.True(plan.TieneUnidadConservacion);
            Assert.Equal(1, plan.IdTipoUnidadDocumental);
            Assert.Equal(5, plan.NumeroFolios);
        }

        private static StorageContext BuildContext(bool aplicaUnidad, StorageExpedienteInputModel? expediente)
        {
            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "u",
                UsuarioId = 1,
                RequestId = "req",
                NombreGabinete = "gab",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc",
                ArchivosTemporales = new[] { "tmp-1" },
                ResolvedOptions = new StorageResolvedOptionsModel
                {
                    NombreGabinete = "gab",
                    AplicaUnidadConservacion = aplicaUnidad
                },
                PhysicalMetadata = new StorageDocumentPhysicalMetadata
                {
                    TotalBytes = 100,
                    TamanoLegacy = "0.1 Kb",
                    Formato = ".PDF",
                    NumeroPaginas = 5,
                    PaginasCalculadasDesdeArchivo = true
                },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "gab",
                    RutaTemporalId = "tmp",
                    NombreDocumento = "doc",
                    RequestId = "req",
                    StorageDocumentos = new[] { new StorageDocumentInputModel { IdDocumento = "1", ArchivoTemporalId = "tmp-1", NumeroPaginas = 5 } },
                    StorageExpediente = expediente
                }
            };
        }
    }
}
