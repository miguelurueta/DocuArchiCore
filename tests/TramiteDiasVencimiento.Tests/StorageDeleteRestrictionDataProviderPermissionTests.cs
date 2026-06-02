using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Docuarchi.Grupo;
using MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Docuarchi.Grupo;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf;
using MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteRestrictionDataProviderPermissionTests
    {
        [Fact]
        public void HasMasterSignatureDeletePermission_ShouldReturnTrue_WhenUserHasFIRMasterEliminaDocumento()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO))
                .Returns(true);

            var provider = BuildProvider(currentUser.Object);
            var result = provider.HasMasterSignatureDeletePermission();

            Assert.True(result);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO), Times.Once);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO), Times.Never);
        }

        [Fact]
        public void HasMasterSignatureDeletePermission_ShouldReturnFalse_WhenUserHasOnlyFIRMasterEliminaRegistro()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO))
                .Returns(false);
            currentUser.Setup(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO))
                .Returns(true);

            var provider = BuildProvider(currentUser.Object);
            var result = provider.HasMasterSignatureDeletePermission();

            Assert.False(result);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_DOCUMENTO), Times.Once);
            currentUser.Verify(x => x.HasPermission(DocuArchiPermissionsGD.FIR_MASTER_ELIMINA_REGISTRO), Times.Never);
        }

        [Fact]
        public async Task HasMasterDeleteByGabineteAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA"))
                .ReturnsAsync(true);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA");

            Assert.True(result);
            lookup.Verify(x => x.HasMasterDeleteByGabineteAsync(5, "GAB1", "DA"), Times.Once);
        }

        [Fact]
        public async Task GetInventarioIdByDocumentAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetInventarioIdByDocumentAsync("GAB1", 44, "DA"))
                .ReturnsAsync(778);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetInventarioIdByDocumentAsync("GAB1", 44, "DA");

            Assert.Equal(778, result);
            lookup.Verify(x => x.GetInventarioIdByDocumentAsync("GAB1", 44, "DA"), Times.Once);
        }

        [Fact]
        public async Task GetRadicadoByInventarioIdAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetRadicadoByInventarioIdAsync(778, "DA"))
                .ReturnsAsync("RAD-01");

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetRadicadoByInventarioIdAsync(778, "DA");

            Assert.Equal("RAD-01", result);
            lookup.Verify(x => x.GetRadicadoByInventarioIdAsync(778, "DA"), Times.Once);
        }

        [Fact]
        public async Task GetGabineteOwnerByIdAsync_ShouldDelegateToLookupRepository()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetGabineteOwnerByIdAsync("GAB1", 44, "DA"))
                .ReturnsAsync("USUARIO_OWNER");

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var result = await provider.GetGabineteOwnerByIdAsync("GAB1", 44, "DA");

            Assert.Equal("USUARIO_OWNER", result);
            lookup.Verify(x => x.GetGabineteOwnerByIdAsync("GAB1", 44, "DA"), Times.Once);
        }

        [Fact]
        public async Task ResolveSharedDocumentStateAsync_ShouldReturnEmpty_WhenGabineteIsInvalid()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>(MockBehavior.Strict);
            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var state = await provider.ResolveSharedDocumentStateAsync(10, "GAB-INV", "DA");

            Assert.False(state.HasRelation);
            Assert.Equal(0, state.SharedRecordId);
            Assert.False(state.IsActiveSharedRecord);
            lookup.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ResolveSharedDocumentStateAsync_ShouldResolveRelationAndPrincipalState()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetSharedDocumentRecordIdByImageAndGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync(55);
            lookup.Setup(x => x.ExistsSharedDocumentRecordAsync(55, "DA"))
                .ReturnsAsync(true);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var state = await provider.ResolveSharedDocumentStateAsync(10, "GAB1", "DA");

            Assert.True(state.HasRelation);
            Assert.Equal(55, state.SharedRecordId);
            Assert.True(state.IsActiveSharedRecord);
            lookup.Verify(x => x.GetSharedDocumentRecordIdByImageAndGabineteAsync(10, "GAB1", "DA"), Times.Once);
            lookup.Verify(x => x.ExistsSharedDocumentRecordAsync(55, "DA"), Times.Once);
        }

        [Fact]
        public async Task ResolveProductionRadicadoStateAsync_ShouldReturnEmpty_WhenGabineteIsInvalid()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>(MockBehavior.Strict);
            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var state = await provider.ResolveProductionRadicadoStateAsync(10, "GAB-INV", "DA");

            Assert.False(state.HasProduccionRecord);
            Assert.Equal(0, state.ProduccionRecordId);
            Assert.False(state.HasRadicadoRelacion);
            Assert.Null(state.RadicadoRelacionado);
            lookup.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ResolveProductionRadicadoStateAsync_ShouldReturnEmpty_WhenNoProduccionRecord()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetProduccionRecordIdByDocumentoGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync((long?)null);

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var state = await provider.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA");

            Assert.False(state.HasProduccionRecord);
            Assert.Equal(0, state.ProduccionRecordId);
            Assert.False(state.HasRadicadoRelacion);
            Assert.Null(state.RadicadoRelacionado);
            lookup.Verify(x => x.GetProduccionRecordIdByDocumentoGabineteAsync(10, "GAB1", "DA"), Times.Once);
            lookup.Verify(x => x.GetRadicadoByProduccionRecordIdAsync(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ResolveProductionRadicadoStateAsync_ShouldResolveProduccionAndRadicadoState()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetProduccionRecordIdByDocumentoGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync(44);
            lookup.Setup(x => x.GetRadicadoByProduccionRecordIdAsync(44, "DA"))
                .ReturnsAsync(" RAD-77 ");

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var state = await provider.ResolveProductionRadicadoStateAsync(10, "GAB1", "DA");

            Assert.True(state.HasProduccionRecord);
            Assert.Equal(44, state.ProduccionRecordId);
            Assert.True(state.HasRadicadoRelacion);
            Assert.Equal("RAD-77", state.RadicadoRelacionado);
            lookup.Verify(x => x.GetProduccionRecordIdByDocumentoGabineteAsync(10, "GAB1", "DA"), Times.Once);
            lookup.Verify(x => x.GetRadicadoByProduccionRecordIdAsync(44, "DA"), Times.Once);
        }

        [Fact]
        public async Task ResolveSnapshotAsync_ShouldUseExpedienteStateResolverByDocument()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.ExistsGabineteInSystem1Async("GAB1", "DA"))
                .ReturnsAsync(true);
            lookup.Setup(x => x.GetLatestLogByIdAndGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync((StorageDeleteLookupModel?)null);
            lookup.Setup(x => x.GetLatestWorkflowLogByIdAndGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync((StorageDeleteLookupModel?)null);
            lookup.Setup(x => x.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new StorageDeleteExpedienteRestrictionState
                {
                    HasProduccionRecord = true,
                    ProduccionRecordId = 900,
                    HasExpedienteLink = true,
                    IdExpediente = 575,
                    EstadoExpediente = 2,
                    IsExpedienteClosed = true
                });
            lookup.Setup(x => x.CountSignedVersionsAsync(10, "GAB1", "DA"))
                .ReturnsAsync(0);

            var location = new Mock<IReemplazoPdfDocumentLocationRepository>();
            location.Setup(x => x.GetLocationByIdAsync("GAB1", 10, "DA"))
                .ReturnsAsync(new StorageDocumentLocationModel
                {
                    IdAlmacen = 10,
                    Disco = 1,
                    Carpeta = 2,
                    Paginas = 3,
                    TipoDocumentoEstado = -2,
                    TipoDocumento = "RESOLUCION TRD"
                });

            var firma = new Mock<IFirmaElectronicaDocumentoService>();
            firma.Setup(x => x.GetFirmaElectronicaDocumentoAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new AppResponses<FirmaElectronicaDocumentoResponseDto>
                {
                    success = true,
                    message = "OK",
                    data = new FirmaElectronicaDocumentoResponseDto
                    {
                        IdArchivo = 10,
                        NombreGabinete = "GAB1",
                        FirmadoElectronico = false
                    }
                });

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object,
                locationRepository: location.Object,
                firmaService: firma.Object);

            var snapshot = await provider.ResolveSnapshotAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                SourceModule = DeleteSourceModuleCatalog.Workflow,
                RequestId = "req-1"
            });

            Assert.NotNull(snapshot);
            Assert.Equal("RESOLUCION TRD", snapshot!.TipoDocumento);
            Assert.Equal(-2, snapshot.TipoDocumentoEstado);
            Assert.True(snapshot.HasExpedienteLink);
            Assert.True(snapshot.IsExpedienteClosed);
            lookup.Verify(x => x.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA"), Times.Once);
            lookup.Verify(x => x.HasExpedienteLinkAsync(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            lookup.Verify(x => x.IsAnyLinkedExpedienteClosedAsync(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ResolveSnapshotAsync_ShouldUseLatestWorkflowLog_WhenLatestLogHasNoWorkflowTask()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.ExistsGabineteInSystem1Async("GAB1", "DA"))
                .ReturnsAsync(true);
            lookup.Setup(x => x.GetLatestLogByIdAndGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new StorageDeleteLookupModel
                {
                    UsuarioPropietario = "OWNER_LATEST",
                    IdTareaWorkflow = 0,
                    IdRutaWorkflow = 0,
                    LastOperation = "VISUALIZA"
                });
            lookup.Setup(x => x.GetLatestWorkflowLogByIdAndGabineteAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new StorageDeleteLookupModel
                {
                    UsuarioPropietario = "OWNER_WORKFLOW",
                    IdTareaWorkflow = 77,
                    IdRutaWorkflow = 2,
                    LastOperation = "ALMACENA_WORKFLOW"
                });
            lookup.Setup(x => x.ResolveExpedienteStateByDocumentAsync(10, "GAB1", "DA"))
                .ReturnsAsync(StorageDeleteExpedienteRestrictionState.Empty());
            lookup.Setup(x => x.CountSignedVersionsAsync(10, "GAB1", "DA"))
                .ReturnsAsync(0);

            var location = new Mock<IReemplazoPdfDocumentLocationRepository>();
            location.Setup(x => x.GetLocationByIdAsync("GAB1", 10, "DA"))
                .ReturnsAsync(new StorageDocumentLocationModel
                {
                    IdAlmacen = 10,
                    Disco = 1,
                    Carpeta = 2,
                    Paginas = 3,
                    TipoDocumentoEstado = -2,
                    TipoDocumento = "RESOLUCION TRD"
                });

            var firma = new Mock<IFirmaElectronicaDocumentoService>();
            firma.Setup(x => x.GetFirmaElectronicaDocumentoAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new AppResponses<FirmaElectronicaDocumentoResponseDto>
                {
                    success = true,
                    message = "OK",
                    data = new FirmaElectronicaDocumentoResponseDto
                    {
                        IdArchivo = 10,
                        NombreGabinete = "GAB1",
                        FirmadoElectronico = false
                    }
                });

            StorageDeleteLookupModel? workflowLookupUsed = null;
            var workflowResolver = new Mock<IWorkflowDeleteRelationResolver>();
            workflowResolver
                .Setup(x => x.ResolveAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLookupModel?>(),
                    It.IsAny<CancellationToken>()))
                .Callback<StorageDeleteRestrictionContext, StorageDeleteLookupModel?, CancellationToken>((_, log, _) => workflowLookupUsed = log)
                .ReturnsAsync(WorkflowDeleteRelationState.NoTask());

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object,
                locationRepository: location.Object,
                firmaService: firma.Object,
                workflowResolver: workflowResolver.Object);

            var snapshot = await provider.ResolveSnapshotAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                DefaultDbAlias = "DA",
                UsuarioId = 99,
                SourceModule = DeleteSourceModuleCatalog.GdProduccion,
                RequestId = "req-1"
            });

            Assert.NotNull(snapshot);
            Assert.Equal("OWNER_LATEST", snapshot!.UsuarioPropietario);
            Assert.Equal(77, snapshot.IdTareaWorkflow);
            Assert.Equal(2, snapshot.IdRutaWorkflow);
            Assert.NotNull(workflowLookupUsed);
            Assert.Equal(77, workflowLookupUsed!.IdTareaWorkflow);
            lookup.Verify(x => x.GetLatestWorkflowLogByIdAndGabineteAsync(10, "GAB1", "DA"), Times.Once);
        }

        [Fact]
        public void GetCurrentLogin_ShouldReturnLoginClaim()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.GetClaimValue("login"))
                .Returns("usr1");

            var provider = BuildProvider(currentUser.Object);
            var login = provider.GetCurrentLogin();

            Assert.Equal("usr1", login);
            currentUser.Verify(x => x.GetClaimValue("login"), Times.Once);
        }

        [Fact]
        public void TryGetIdUsuarioDa_ShouldReturnTrue_WhenClaimIsValid()
        {
            var currentUser = new Mock<ICurrentUserService>();
            currentUser.Setup(x => x.GetClaimValue("IdUsuarioDa"))
                .Returns("123");

            var provider = BuildProvider(currentUser.Object);
            var success = provider.TryGetIdUsuarioDa(out var idUsuarioDa);

            Assert.True(success);
            Assert.Equal(123, idUsuarioDa);
        }

        [Fact]
        public async Task ResolveDocuarchiGroupIdAsync_ShouldReturnGroupId_WhenRelationExists()
        {
            var relacionRepo = new Mock<IRelacionUsuGrupR>();
            relacionRepo.Setup(x => x.SolicitaRelacionUsuarioGrupo(123, "DA"))
                .ReturnsAsync(new AppResponse<RelacionUsuGrup>
                {
                    Success = true,
                    Message = "YES",
                    Data = new RelacionUsuGrup
                    {
                        USUARIOS_DA_Clave_Usuario = 123,
                        GRUPOS_DA_Clave_Grupo = 55
                    }
                });

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                relacionUsuGrupR: relacionRepo.Object);

            var groupId = await provider.ResolveDocuarchiGroupIdAsync(123, "DA");

            Assert.Equal(55, groupId);
        }

        [Fact]
        public async Task ResolveDocuarchiGabineteDeletePermissionAsync_ShouldUseGroupPermission_WhenGroupRowExists()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetGroupGabineteDeletePermissionAsync(10, "GAB1", "DA"))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = true,
                    MasterEliminarRegistro = true,
                    EliminarRegistro = false,
                    Source = "GROUP"
                });

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var permission = await provider.ResolveDocuarchiGabineteDeletePermissionAsync(123, 10, "GAB1", "DA");

            Assert.True(permission.HasRow);
            Assert.True(permission.MasterEliminarRegistro);
            Assert.Equal("GROUP", permission.Source);
            lookup.Verify(x => x.GetUserGabineteDeletePermissionAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ResolveDocuarchiGabineteDeletePermissionAsync_ShouldFallbackToUser_WhenNoGroupRow()
        {
            var lookup = new Mock<IStorageDeleteLookupRepository>();
            lookup.Setup(x => x.GetGroupGabineteDeletePermissionAsync(10, "GAB1", "DA"))
                .ReturnsAsync((StorageGabineteDeletePermission?)null);
            lookup.Setup(x => x.GetUserGabineteDeletePermissionAsync(123, "GAB1", "DA"))
                .ReturnsAsync(new StorageGabineteDeletePermission
                {
                    HasRow = true,
                    EliminarRegistro = true,
                    Source = "USER"
                });

            var provider = BuildProvider(
                currentUserService: Mock.Of<ICurrentUserService>(),
                lookupRepository: lookup.Object);

            var permission = await provider.ResolveDocuarchiGabineteDeletePermissionAsync(123, 10, "GAB1", "DA");

            Assert.True(permission.HasRow);
            Assert.True(permission.EliminarRegistro);
            Assert.Equal("USER", permission.Source);
            lookup.Verify(x => x.GetUserGabineteDeletePermissionAsync(123, "GAB1", "DA"), Times.Once);
        }

        private static StorageDeleteRestrictionDataProvider BuildProvider(
            ICurrentUserService currentUserService,
            IStorageDeleteLookupRepository? lookupRepository = null,
            IRelacionUsuGrupR? relacionUsuGrupR = null,
            IReemplazoPdfDocumentLocationRepository? locationRepository = null,
            IFirmaElectronicaDocumentoService? firmaService = null,
            IWorkflowDeleteRelationResolver? workflowResolver = null)
        {
            var defaultWorkflowResolver = new Mock<IWorkflowDeleteRelationResolver>();
            defaultWorkflowResolver
                .Setup(x => x.ResolveAsync(
                    It.IsAny<StorageDeleteRestrictionContext>(),
                    It.IsAny<StorageDeleteLookupModel?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(WorkflowDeleteRelationState.NoTask());

            return new StorageDeleteRestrictionDataProvider(
                lookupRepository ?? Mock.Of<IStorageDeleteLookupRepository>(),
                relacionUsuGrupR ?? Mock.Of<IRelacionUsuGrupR>(),
                locationRepository ?? Mock.Of<IReemplazoPdfDocumentLocationRepository>(),
                firmaService ?? Mock.Of<IFirmaElectronicaDocumentoService>(),
                workflowResolver ?? defaultWorkflowResolver.Object,
                currentUserService,
                Mock.Of<ILogger<StorageDeleteRestrictionDataProvider>>());
        }
    }
}
