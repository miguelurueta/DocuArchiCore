using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
namespace TramiteDiasVencimiento.Tests.StorageEngine.Parity;

public sealed class StorageEngineTestDataSeeder
{
    public StorageContext BuildSimpleContext(
        string requestId,
        string gabinete = "gab",
        bool includeWorkflow = true)
    {
        return new StorageContext
        {
            DefaultDbAlias = "db",
            Usuario = "qa.user",
            UsuarioId = 99,
            RequestId = requestId,
            NombreGabinete = gabinete,
            RutaTemporalId = "tmp-batch-01",
            NombreDocumento = "DIG00000011.pdf",
            ArchivosTemporales = ["tmp-001.pdf"],
            IpTrans = "10.10.10.10",
            Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = gabinete,
                RutaTemporalId = "tmp-batch-01",
                NombreDocumento = "DIG00000011.pdf",
                RequestId = requestId,
                NumeroPaginasDeclaradas = 3,
                StorageCamposIndexacion =
                [
                    new StorageIndexFieldInputModel { NombreCampo = "CAMPO_A", Valor = "VALOR_A" },
                    new StorageIndexFieldInputModel { NombreCampo = "CAMPO_B", Valor = "VALOR_B" }
                ],
                StorageTrd = new StorageTrdInputModel
                {
                    IdArea = 10,
                    IdSerie = 20,
                    IdSubSerie = 30,
                    IdTipoDocumento = 40,
                    NombreTipoDocumento = "TIPO-40"
                },
                StorageExpediente = new StorageExpedienteInputModel
                {
                    IdExpediente = 55,
                    IdClaseDocumento = 7,
                    ClaseDocumento = "ACTA"
                },
                StorageWorkflow = includeWorkflow
                    ? new StorageWorkflowInputModel
                    {
                        IdTareaWorkflow = 3001,
                        IdRutaWorkflow = 11
                    }
                    : null,
                StorageInventario = new StorageInventoryInputModel
                {
                    IdUsuarioGestion = 99,
                    IdEmpresa = 1,
                    Radicado = "RAD-001",
                    SegundoNombreDocumento = "DOC-ALTERNO.pdf"
                },
                StorageDocumentos =
                [
                    new StorageDocumentInputModel
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "tmp-001.pdf",
                        NumeroPaginas = 3,
                        Extension = ".pdf"
                    }
                ]
            }
        };
    }
}
