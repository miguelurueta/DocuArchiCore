using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine
{
    public sealed class StorageModelContractTests
    {
        [Theory]
        [InlineData(typeof(StorageContext), "DefaultDbAlias", "Usuario", "UsuarioId", "RequestId", "NombreGabinete", "RutaTemporalId", "NombreDocumento", "ArchivosTemporales", "Command", "StorageEffectiveCamposIndexacion")]
        [InlineData(typeof(StoragePlanModel), "Identity", "Metadata", "RutaFinal")]
        [InlineData(typeof(StorageTransactionResult), "IdAlmacen", "IdentityReservation", "Success", "Estado", "RequestId", "FechaEjecucion", "DuracionMs")]
        [InlineData(typeof(StorageValidationResult), "IsValid", "Errors")]
        [InlineData(typeof(AlmacenarDocumentoCommand), "NombreGabinete", "RutaTemporalId", "NombreDocumento", "RequestId", "StorageDocumentos", "StorageCamposIndexacion", "StorageCabinetIndexSeed", "TipoAlmacenamiento")]
        [InlineData(typeof(AlmacenarDocumentoResult), "IdAlmacen", "IdRegistroProduccionDocumental", "NombreArchivoFinal", "RequestId", "Estado")]
        public void CriticalStorageModels_ShouldPreservePublicProperties(Type type, params string[] expectedProperties)
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var property in expectedProperties)
            {
                Assert.Contains(property, properties);
            }
        }

        [Fact]
        public void AlmacenarDocumentoCommand_ShouldRoundtripJsonShape()
        {
            var command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "RADICACION",
                RutaTemporalId = "usr_136",
                NombreDocumento = "respuesta.pdf",
                RequestId = "REQ-268",
                StorageDocumentos = new[]
                {
                    new StorageDocumentInputModel
                    {
                        IdDocumento = "doc-1",
                        ArchivoTemporalId = "af_1.pdf",
                        NombreOriginal = "respuesta.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 1
                    }
                },
                StorageCamposIndexacion = new[]
                {
                    new StorageIndexFieldInputModel { NombreCampo = "ID_TIPODOCUMENTO", Valor = "15", EsObligatorio = true }
                }
            };

            var json = JsonSerializer.Serialize(command);
            var result = JsonSerializer.Deserialize<AlmacenarDocumentoCommand>(json);

            Assert.NotNull(result);
            Assert.Equal(command.NombreGabinete, result!.NombreGabinete);
            Assert.Equal(command.RequestId, result.RequestId);
            Assert.Single(result.StorageDocumentos);
            Assert.Single(result.StorageCamposIndexacion);
        }

        [Fact]
        public void StorageTransactionResult_ShouldRoundtripJsonShape()
        {
            var result = new StorageTransactionResult
            {
                IdAlmacen = 10,
                IdentityReservation = new StorageIdentityReservationResult
                {
                    Identity = new StorageIdentityModel
                    {
                        IdAlmacen = 10,
                        Disco = 1,
                        Carpeta = 1,
                        NumeroPaginasCarpeta = 3
                    }
                },
                Success = true,
                Estado = StorageDocumentState.Reserved,
                RequestId = "REQ-268",
                FechaEjecucion = new DateTime(2026, 6, 11, 0, 0, 0, DateTimeKind.Utc),
                DuracionMs = 15,
                DiskUsageUpdated = true,
                WorkflowLogInserted = false
            };

            var json = JsonSerializer.Serialize(result);
            var roundtrip = JsonSerializer.Deserialize<StorageTransactionResult>(json);

            Assert.NotNull(roundtrip);
            Assert.Equal(result.IdAlmacen, roundtrip!.IdAlmacen);
            Assert.Equal(result.RequestId, roundtrip.RequestId);
            Assert.Equal(result.Estado, roundtrip.Estado);
            Assert.Equal(result.IdentityReservation.Identity.IdAlmacen, roundtrip.IdentityReservation.Identity.IdAlmacen);
        }

        [Fact]
        public void StoragePlanModel_ShouldRoundtripJsonShape()
        {
            var plan = new StoragePlanModel
            {
                Identity = new StorageIdentityModel
                {
                    IdAlmacen = 20,
                    Disco = 2,
                    Carpeta = 4,
                    NumeroPaginasCarpeta = 8
                },
                Metadata = new StorageMetadataModel
                {
                    Formato = ".pdf",
                    Tamano = "1024",
                    NumeroPaginas = 1,
                    NombreFinalDocumento = "respuesta.pdf"
                },
                RutaFinal = "C:\\storage\\respuesta.pdf"
            };

            var json = JsonSerializer.Serialize(plan);
            var roundtrip = JsonSerializer.Deserialize<StoragePlanModel>(json);

            Assert.NotNull(roundtrip);
            Assert.Equal(plan.RutaFinal, roundtrip!.RutaFinal);
            Assert.Equal(plan.Identity.IdAlmacen, roundtrip.Identity.IdAlmacen);
            Assert.Equal(plan.Metadata.NombreFinalDocumento, roundtrip.Metadata.NombreFinalDocumento);
        }
    }
}
