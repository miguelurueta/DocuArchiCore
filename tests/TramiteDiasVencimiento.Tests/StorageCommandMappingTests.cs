using System.Text.Json;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Services.Service.Mapping.GestorDocumental.AlmacenamientoDocumental;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageCommandMappingTests
    {
        [Fact]
        public void MapToCommand_ShouldMapRequestAndInternalInputModels()
        {
            var request = new AlmacenarDocumentoRequest
            {
                NombreGabinete = "GAB",
                RutaTemporalId = "tmp",
                NombreDocumento = "doc.pdf",
                RequestId = "raw-request",
                NumeroPaginasDeclaradas = 3,
                Documentos =
                [
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "tmp-1",
                        NombreOriginal = "doc.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 3
                    }
                ],
                CamposIndexacion =
                [
                    new CampoIndexacionDto { NombreCampo = "CAMPO", Valor = "VALOR", EsObligatorio = true }
                ],
                Inventario = new InventarioDocumentalDto { IdUsuarioGestion = 10, IdEmpresa = 20, Radicado = "RAD-1" },
                Trd = new TrdStorageDto { IdArea = 1, IdSerie = 2, IdSubSerie = 3, IdTipoDocumento = 4 },
                Expediente = new ExpedienteStorageDto { IdExpediente = 5, IdUnidadConservacion = 6, IdClaseDocumento = 7 },
                Workflow = new WorkflowStorageDto { IdTareaWorkflow = 8, IdRutaWorkflow = 9 },
                AnexoRespuesta = new AnexoRespuestaStorageDto { IdRespuestaRadicado = 11, NombreArchivo = "doc.pdf" },
                CabinetIndexSeed = new CabinetIndexSeedEnvelope
                {
                    ProviderKey = "provider",
                    SourceModule = "test",
                    Version = "1.0.0",
                    Payload = JsonDocument.Parse("""{"id":1}""").RootElement
                }
            };

            var command = StorageCommandManualMapper.MapToCommand(request, "normalized-request");

            Assert.Equal("normalized-request", command.RequestId);
            Assert.Single(command.StorageDocumentos);
            Assert.Equal("tmp-1", command.StorageDocumentos[0].ArchivoTemporalId);
            Assert.Single(command.StorageCamposIndexacion);
            Assert.True(command.StorageCamposIndexacion[0].EsObligatorio);
            Assert.Equal(10, command.StorageInventario!.IdUsuarioGestion);
            Assert.Equal(4, command.StorageTrd!.IdTipoDocumento);
            Assert.Equal(7, command.StorageExpediente!.IdClaseDocumento);
            Assert.Equal(8, command.StorageWorkflow!.IdTareaWorkflow);
            Assert.Equal(11, command.StorageAnexoRespuesta!.IdRespuestaRadicado);
            Assert.Equal("provider", command.StorageCabinetIndexSeed!.ProviderKey);
        }
    }
}
