using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System;
using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Builders;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageEngineContractsTests
    {
        [Fact]
        public void DtoAndCommandContracts_ShouldBeInstantiable()
        {
            var request = new AlmacenarDocumentoRequest
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp-1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "d1",
                        ArchivoTemporalId = "file-1",
                        NumeroPaginas = 1
                    }
                },
                CamposIndexacion = new List<CampoIndexacionDto>
                {
                    new CampoIndexacionDto { NombreCampo = "campoA", Valor = "valorA" }
                }
            };

            var command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = request.NombreGabinete,
                RutaTemporalId = request.RutaTemporalId,
                NombreDocumento = request.NombreDocumento,
                RequestId = request.RequestId,
                StorageDocumentos = new List<StorageDocumentInputModel>
                {
                    new StorageDocumentInputModel
                    {
                        IdDocumento = request.Documentos[0].IdDocumento,
                        ArchivoTemporalId = request.Documentos[0].ArchivoTemporalId,
                        NumeroPaginas = request.Documentos[0].NumeroPaginas
                    }
                },
                StorageCamposIndexacion = new List<StorageIndexFieldInputModel>
                {
                    new StorageIndexFieldInputModel
                    {
                        NombreCampo = request.CamposIndexacion[0].NombreCampo,
                        Valor = request.CamposIndexacion[0].Valor
                    }
                }
            };

            Assert.Equal("file-1", request.Documentos[0].ArchivoTemporalId);
            Assert.Equal("req-1", command.RequestId);
            Assert.Equal(TipoAlmacenamientoEnum.Manual, command.TipoAlmacenamiento);
            Assert.False(command.EvaluarCamposObligatorios);
        }

        [Fact]
        public void ResponseAndResult_ShouldIncludeDocumentoMetaAndEstado()
        {
            var response = new AlmacenarDocumentoResponse
            {
                Documento = new AlmacenarDocumentoInfo
                {
                    IdAlmacen = 10,
                    NombreArchivoFinal = "DIG00000010.pdf"
                }
            };

            var result = new AlmacenarDocumentoResult
            {
                IdAlmacen = 10,
                RequestId = "req-2",
                Estado = StorageDocumentState.PhysicalFailed
            };

            Assert.Equal(10, response.Documento.IdAlmacen);
            Assert.Equal("DIG00000010.pdf", response.Documento.NombreArchivoFinal);
            Assert.Equal("req-2", result.RequestId);
            Assert.Equal(StorageDocumentState.PhysicalFailed, result.Estado);
        }

        [Fact]
        public void ExceptionsAndValidationContracts_ShouldPreserveErrors()
        {
            var errors = new List<StorageError>
            {
                new StorageError { Code = "VAL001", Message = "invalid", Phase = StoragePhase.Validation }
            };

            var ex = new StorageValidationException(errors);
            var physicalEx = new StoragePhysicalException("fs failed");
            var txEx = new StorageTransactionException("tx failed", new InvalidOperationException("inner"));

            Assert.Single(ex.Errors);
            Assert.IsType<StoragePhysicalException>(physicalEx);
            Assert.IsType<StorageTransactionException>(txEx);
        }

        [Fact]
        public void RequiredDomainContracts_ShouldCompileAndHoldShape()
        {
            var idem = new StorageIdempotencyModel
            {
                RequestId = "req-3",
                UsuarioId = 99,
                Estado = StorageDocumentState.Pending,
                FechaCreacion = DateTime.UtcNow
            };

            var physical = new StoragePhysicalStatusModel
            {
                RequestId = "req-3",
                IdAlmacen = 22,
                Estado = StorageDocumentState.PhysicalFailed,
                FechaActualizacion = DateTime.UtcNow
            };

            var transaction = new StorageTransactionResult
            {
                IdentityReservation = new StorageIdentityReservationResult
                {
                    Identity = new StorageIdentityModel
                    {
                        IdAlmacen = 22,
                        Disco = 1,
                        Carpeta = 1,
                        NumeroPaginasCarpeta = 1
                    }
                },
                Success = true,
                Estado = StorageDocumentState.Reserved,
                RequestId = "req-3",
                FechaEjecucion = DateTime.UtcNow,
                DuracionMs = 12,
                DiskUsageUpdated = true,
                WorkflowLogInserted = false
            };

            Assert.Equal(StorageDocumentState.Pending, idem.Estado);
            Assert.Equal(StorageDocumentState.PhysicalFailed, physical.Estado);
            Assert.True(transaction.Success);
            Assert.Equal(StorageDocumentState.Reserved, transaction.Estado);
        }

        [Fact]
        public void Prompt4Models_ShouldCompileAndHoldShape()
        {
            var preindex = new StoragePreindexResult
            {
                Found = true,
                SourceFile = "tmp/file.txt",
                Values = new[] { "v1", "v2" }
            };

            var field = new GabineteFieldMetadata
            {
                FieldName = "CampoA",
                IsRequired = true,
                Orden = 1
            };

            var options = new StorageResolvedOptionsModel
            {
                NombreGabinete = "gabinete",
                AplicaInventarioDocumental = true,
                AplicaTrd = true,
                AplicaUnidadConservacion = true
            };

            var systemOptions = new StorageSystemOptionsModel
            {
                NombreGabinete = "gabinete",
                AplicaInventarioDocumental = 1,
                AplicaTablaRetencion = 1,
                AplicaUnidadConservacion = 1
            };

            Assert.True(preindex.Found);
            Assert.Equal("CampoA", field.FieldName);
            Assert.True(options.AplicaInventarioDocumental);
            Assert.Equal(1, systemOptions.AplicaInventarioDocumental);
        }

        [Fact]
        public void BuilderContracts_ShouldCompile()
        {
            Assert.True(typeof(IStoragePlanBuilder).IsInterface);
            Assert.True(typeof(IStorageXmlBuilder).IsInterface);
            Assert.True(typeof(IStoragePhysicalPathService).IsInterface);
            Assert.True(typeof(IStorageFolderLegacyPolicy).IsInterface);
        }
    }
}
