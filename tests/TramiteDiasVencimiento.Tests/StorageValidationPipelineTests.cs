using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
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
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.GabineteMetadata;
using System.Data;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageValidationPipelineTests
    {
        [Fact]
        public async Task PreindexValidator_ShouldSkip_WhenTipoIsNotBatchPreindex()
        {
            var resolver = new Mock<IStoragePreindexResolver>(MockBehavior.Strict);
            var reader = new Mock<IStoragePreindexReader>(MockBehavior.Strict);
            var integrator = new Mock<IStoragePreindexIntegrator>(MockBehavior.Strict);
            var logger = new Mock<ILogger<PreindexValidator>>();
            var validator = new PreindexValidator(resolver.Object, reader.Object, integrator.Object, logger.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(BuildContext(TipoAlmacenamientoEnum.Manual), errors);

            Assert.Empty(errors);
            resolver.Verify(x => x.Resolve(It.IsAny<StorageContext>()), Times.Never);
        }

        [Fact]
        public async Task PreindexValidator_ShouldReturnNotFound_WhenBatchAndNoFile()
        {
            var resolver = new Mock<IStoragePreindexResolver>();
            resolver.Setup(x => x.Resolve(It.IsAny<StorageContext>()))
                .Returns(new StoragePreindexFile { Found = false });

            var reader = new Mock<IStoragePreindexReader>();
            var integrator = new Mock<IStoragePreindexIntegrator>(MockBehavior.Strict);
            var validator = new PreindexValidator(
                resolver.Object,
                reader.Object,
                integrator.Object,
                new Mock<ILogger<PreindexValidator>>().Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(BuildContext(TipoAlmacenamientoEnum.BatchPreindex), errors);

            Assert.Contains(errors, e => e.Code == "PREINDEX_NOT_FOUND");
        }

        [Fact]
        public async Task PreindexValidator_ShouldReadValues_WhenBatchAndTxtValid()
        {
            var resolver = new Mock<IStoragePreindexResolver>();
            resolver.Setup(x => x.Resolve(It.IsAny<StorageContext>()))
                .Returns(new StoragePreindexFile { Found = true, SourceFile = "a.txt" });

            var reader = new Mock<IStoragePreindexReader>();
            reader.Setup(x => x.ReadAsync(It.IsAny<StoragePreindexFile>()))
                .ReturnsAsync(new StoragePreindexResult
                {
                    Found = true,
                    SourceFile = "a.txt",
                    Values = new[] { "a", "b" }
                });

            var integrator = new StoragePreindexIntegrator();
            var context = BuildContext(TipoAlmacenamientoEnum.BatchPreindex, campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "" },
                new() { NombreCampo = "campo2", Valor = "" }
            });
            var validator = new PreindexValidator(
                resolver.Object,
                reader.Object,
                integrator,
                new Mock<ILogger<PreindexValidator>>().Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Empty(errors);
            Assert.Equal(2, context.PreindexValues.Count);
            Assert.Equal("a", context.StorageEffectiveCamposIndexacion[0].Valor);
            Assert.Equal("b", context.StorageEffectiveCamposIndexacion[1].Valor);
        }

        [Fact]
        public async Task TechnicalExtensionValidator_ShouldReturnRequired_WhenExtensionIsMissing()
        {
            var resolver = new Mock<IStorageExtensionResolver>(MockBehavior.Strict);
            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc",
                RequestId = "req-1",
                StorageDocumentos = new List<StorageDocumentInputModel>
                {
                    new StorageDocumentInputModel
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "file1",
                        Extension = null,
                        NumeroPaginas = 1
                    }
                }
            };

            var validator = new TechnicalExtensionValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Contains(errors, e => e.Code == "DOC_EXTENSION_REQUIRED");
        }

        [Fact]
        public async Task TechnicalExtensionValidator_ShouldReturnMappingError_WhenLookupFails()
        {
            var resolver = new Mock<IStorageExtensionResolver>();
            resolver.Setup(x => x.ResolveByExtensionAsync("pdf", "db"))
                .ThrowsAsync(new InvalidOperationException("No existe mapeo DA_EXTENSION para la extensión 'PDF'"));

            var validator = new TechnicalExtensionValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(BuildContext(), errors);

            Assert.Contains(errors, e => e.Code == "EXTENSION_MAPPING_NOT_FOUND");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnNotFound_WhenMetadataQueryFails()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("No existe metadata para gabinete"));

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(BuildContext(), errors);

            Assert.Contains(errors, e => e.Code == "GAB_FIELDS_NOT_FOUND");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnUnknown_WhenFieldIsNotInMetadata()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new() { FieldName = "campo1", IsRequired = true, Orden = 1 }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);
            var errors = new List<StorageError>();
            var context = BuildContext(campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campoX", Valor = "v1" }
            });

            await validator.ValidateAsync(context, errors);

            Assert.Contains(errors, e => e.Code == "GAB_FIELD_UNKNOWN");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnRequiredEmpty_WhenRequiredIsBlank()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new() { FieldName = "campo1", IsRequired = true, Orden = 1 }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);

            var errors = new List<StorageError>();
            await validator.ValidateAsync(BuildContext(evaluaObligatorios: true, campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "" }
            }), errors);

            Assert.Contains(errors, e => e.Code == "GAB_REQUIRED_EMPTY");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnTypeInvalid_WhenIntValueIsText()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new() { FieldName = "campo1", IsRequired = false, Orden = 1, DeclaredType = "INT", NormalizedType = "INT" }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);

            var errors = new List<StorageError>();
            await validator.ValidateAsync(BuildContext(campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "abc" }
            }), errors);

            Assert.Contains(errors, e => e.Code == "GAB_FIELD_TYPE_INVALID");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnLengthInvalid_WhenVarcharExceedsLimit()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new() { FieldName = "campo1", IsRequired = false, Orden = 1, DeclaredType = "VARCHAR(20)", NormalizedType = "VARCHAR", MaxLength = 20 }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);

            var errors = new List<StorageError>();
            await validator.ValidateAsync(BuildContext(campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "012345678901234567890" }
            }), errors);

            Assert.Contains(errors, e => e.Code == "GAB_FIELD_LENGTH_INVALID");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnTypeUnsupported_WhenTypeIsUnknown()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new() { FieldName = "campo1", IsRequired = false, Orden = 1, DeclaredType = "DECIMAL(10,2)", NormalizedType = "DECIMAL(10,2)" }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);

            var errors = new List<StorageError>();
            await validator.ValidateAsync(BuildContext(campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "100.20" }
            }), errors);

            Assert.Contains(errors, e => e.Code == "GAB_TYPE_UNSUPPORTED");
        }

        [Fact]
        public async Task GabineteRequiredFieldsValidator_ShouldReturnSchemaMismatch_WhenFieldMissingInPhysicalTable()
        {
            var provider = new Mock<IStorageGabineteMetadataProvider>();
            provider.Setup(x => x.GetFieldsAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<GabineteFieldMetadata>
                {
                    new()
                    {
                        FieldName = "campo1",
                        IsRequired = false,
                        Orden = 1,
                        DeclaredType = "VARCHAR(20)",
                        NormalizedType = "VARCHAR",
                        MaxLength = 20,
                        IsPhysicalColumnPresent = false
                    }
                });

            var validator = new GabineteRequiredFieldsValidator(
                provider.Object,
                new Mock<ILogger<GabineteRequiredFieldsValidator>>().Object);

            var errors = new List<StorageError>();
            await validator.ValidateAsync(BuildContext(campos: new List<StorageIndexFieldInputModel>
            {
                new() { NombreCampo = "campo1", Valor = "valor" }
            }), errors);

            Assert.Contains(errors, e => e.Code == "GAB_SCHEMA_MISMATCH");
        }

        [Fact]
        public async Task StorageGabineteMetadataRepository_ShouldNotFilterByVisible_WhenResolvingValidationMetadata()
        {
            var engine = new CapturingDapperCrudEngine();
            var repository = new StorageGabineteMetadataRepository(engine);

            await repository.GetIndexableFieldsAsync("RADICACION", "db");

            Assert.NotNull(engine.MetadataQuery);
            Assert.Equal("DETALLE_GABIENETE", engine.MetadataQuery!.TableName);
            Assert.True(engine.MetadataQuery.Filters.ContainsKey("GABINETE"));
            Assert.False(engine.MetadataQuery.Filters.ContainsKey("VISIBLE"));
        }

        [Fact]
        public async Task StorageGabineteMetadataRepository_ShouldFilterByVisible_WhenResolvingUiMetadata()
        {
            var engine = new CapturingDapperCrudEngine();
            var repository = new StorageGabineteMetadataRepository(engine);

            await repository.GetVisibleFieldsAsync("RADICACION", "db");

            Assert.NotNull(engine.MetadataQuery);
            Assert.Equal("DETALLE_GABIENETE", engine.MetadataQuery!.TableName);
            Assert.True(engine.MetadataQuery.Filters.ContainsKey("GABINETE"));
            Assert.True(engine.MetadataQuery.Filters.ContainsKey("VISIBLE"));
            Assert.Equal(1, engine.MetadataQuery.Filters["VISIBLE"]);
        }

        [Fact]
        public async Task StorageOptionsValidator_ShouldRequireInventario_WhenOptionApplies()
        {
            var resolver = new Mock<IStorageOptionsResolver>();
            resolver.Setup(x => x.ResolveAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageResolvedOptionsModel { AplicaInventarioDocumental = true });

            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageInventario = null
            };

            var validator = new StorageOptionsValidator(resolver.Object, new Mock<ILogger<StorageOptionsValidator>>().Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Contains(errors, e => e.Code == "INV_REQUIRED");
        }

        [Fact]
        public async Task TrdRulesValidator_ShouldValidateNegativeIds_WhenTrdApplies()
        {
            var resolver = new Mock<IStorageOptionsResolver>();
            resolver.Setup(x => x.ResolveAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageResolvedOptionsModel { AplicaTrd = true });

            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageTrd = new StorageTrdInputModel { IdArea = -1, IdSerie = -1, IdSubSerie = -1, IdTipoDocumento = -1 }
            };

            var validator = new TrdRulesValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Contains(errors, e => e.Code == "TRD_INVALID_AREA");
            Assert.Contains(errors, e => e.Code == "TRD_INVALID_SERIE");
            Assert.Contains(errors, e => e.Code == "TRD_INVALID_SUBSERIE");
            Assert.Contains(errors, e => e.Code == "TRD_INVALID_TIPO_DOCUMENTO");
        }

        [Fact]
        public async Task TrdRulesValidator_ShouldAllowNullTrd_WhenTrdApplies()
        {
            var resolver = new Mock<IStorageOptionsResolver>();
            resolver.Setup(x => x.ResolveAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageResolvedOptionsModel { AplicaTrd = true });

            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageTrd = null
            };

            var validator = new TrdRulesValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Empty(errors);
        }

        [Fact]
        public async Task ExpedienteUnidadRulesValidator_ShouldRequireClase_WhenExpedienteAndUnidadAreProvided()
        {
            var resolver = new Mock<IStorageOptionsResolver>();
            resolver.Setup(x => x.ResolveAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageResolvedOptionsModel { AplicaUnidadConservacion = true });

            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageExpediente = new StorageExpedienteInputModel { IdExpediente = 10, IdUnidadConservacion = 20, IdClaseDocumento = null }
            };

            var validator = new ExpedienteUnidadRulesValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Contains(errors, e => e.Code == "EXP_CLASE_REQUIRED");
            Assert.Contains(errors, e => e.Code == "UNI_CLASE_REQUIRED");
            Assert.DoesNotContain(errors, e => e.Code == "EXP_UNI_AMBIGUO");
        }

        [Fact]
        public async Task ExpedienteUnidadRulesValidator_ShouldAllowNullOrEmptyExpediente_WhenOptionApplies()
        {
            var resolver = new Mock<IStorageOptionsResolver>();
            resolver.Setup(x => x.ResolveAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new StorageResolvedOptionsModel { AplicaUnidadConservacion = true });

            var context = BuildContext();
            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageExpediente = null
            };

            var validator = new ExpedienteUnidadRulesValidator(resolver.Object);
            var errors = new List<StorageError>();

            await validator.ValidateAsync(context, errors);

            Assert.Empty(errors);

            context.Command = new AlmacenarDocumentoCommand
            {
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                RequestId = "req-1",
                StorageDocumentos = context.Command!.StorageDocumentos,
                StorageExpediente = new StorageExpedienteInputModel()
            };

            await validator.ValidateAsync(context, errors);

            Assert.Empty(errors);
        }

        private static StorageContext BuildContext(
            TipoAlmacenamientoEnum tipo = TipoAlmacenamientoEnum.Manual,
            bool evaluaObligatorios = false,
            IReadOnlyList<StorageIndexFieldInputModel>? campos = null)
        {
            return new StorageContext
            {
                DefaultDbAlias = "db",
                Usuario = "usr",
                UsuarioId = 1,
                RequestId = "req-1",
                NombreGabinete = "gabinete",
                RutaTemporalId = "tmp1",
                NombreDocumento = "doc.pdf",
                ArchivosTemporales = new List<string> { "file1" },
                Command = new AlmacenarDocumentoCommand
                {
                    NombreGabinete = "gabinete",
                    RutaTemporalId = "tmp1",
                    NombreDocumento = "doc.pdf",
                    RequestId = "req-1",
                    TipoAlmacenamiento = tipo,
                    EvaluarCamposObligatorios = evaluaObligatorios,
                    StorageDocumentos = new List<StorageDocumentInputModel>
                    {
                        new StorageDocumentInputModel
                        {
                            IdDocumento = "1",
                            ArchivoTemporalId = "file1",
                            Extension = "pdf",
                            NumeroPaginas = 1
                        }
                    },
                    StorageCamposIndexacion = campos ?? new List<StorageIndexFieldInputModel>
                    {
                        new StorageIndexFieldInputModel { NombreCampo = "campo1", Valor = "valor1" }
                    }
                }
            };
        }

        private sealed class CapturingDapperCrudEngine : IDapperCrudEngine
        {
            public QueryOptions? MetadataQuery { get; private set; }

            public Task<QueryResult<T>> GetAllAsync<T>(QueryOptions option) where T : class
            {
                if (option.TableName == "DETALLE_GABIENETE")
                {
                    MetadataQuery = option;
                }

                return Task.FromResult(new QueryResult<T>
                {
                    Success = true,
                    ErrorMessage = "YES",
                    Message = "YES",
                    Data = new List<T>()
                });
            }

            public QueryOptions CreateQuery() => new();
            public Task<QueryResult<int>> InsertBeginTrandAsync<T>(QueryOptions option, T entity, string usuario, IDbConnection conn, IDbTransaction trans, bool returnKey = true, string keyName = "") => throw new NotSupportedException();
            public Task<QueryResult<T>> GetAllBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans, bool optionForUpdate) => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateBeginTransAsync(QueryOptions option, IDbConnection conn, IDbTransaction trans, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<int>> InsertAsync<T>(QueryOptions option, T entity, string usuario, bool returnKey = true) => throw new NotSupportedException();
            public Task<QueryResult<int>> InsertDynamicWithValidationAsync(QueryOptions option, string usuario, bool returnKey = false, string keyName = "") => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateAsync<T>(QueryOptions option, T entity, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<bool>> UpdateDynamicWithValidationAsync(QueryOptions option, string usuario) => throw new NotSupportedException();
            public Task<QueryResult<bool>> DeleteBeginTransAsync<T>(QueryOptions option, IDbConnection conn, IDbTransaction trans) => throw new NotSupportedException();
            public Task<QueryResult<bool>> DeleteAsync<T>(QueryOptions option) => throw new NotSupportedException();
        }
    }
}

