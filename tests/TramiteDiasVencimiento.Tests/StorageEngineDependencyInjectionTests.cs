using DocuArchi.Api.Infrastructure.DependencyInjection;
using DocuArchi.Api.Infrastructure.HostedServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageEngineDependencyInjectionTests
    {
        [Fact]
        public void AddStorageEngine_ShouldRegisterRequiredStorageDescriptors()
        {
            var services = BuildStorageEngineDescriptors();

            AssertScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.IAlmacenarDocumentoUseCase, MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.AlmacenarDocumentoUseCase>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.IDocumentStorageOrchestrator, MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.DocumentStorageOrchestrator>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction.IStorageTransactionCoordinator, MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Transaction.StorageTransactionCoordinator>(services);
            AssertScoped<MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute.IStorageRouteRepository, MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute.StorageRouteRepository>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical.IStoragePathResolver, MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical.StoragePathResolver>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical.IStorageFolderLegacyPolicy, MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Physical.StorageFolderLegacyPolicy>(services);
        }

        [Fact]
        public void AddStorageEngine_ShouldRegisterRequiredDeleteDescriptors()
        {
            var services = BuildStorageEngineDescriptors();

            AssertScoped<MiApp.Services.Service.GestorDocumental.EliminarDocumento.IEliminarDocumentoUseCase, MiApp.Services.Service.GestorDocumental.EliminarDocumento.EliminarDocumentoUseCase>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.IStorageDeleteRestrictionPipeline, MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.StorageDeleteRestrictionPipeline>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Orchestrator.IStorageDeleteOrchestrator, MiApp.Services.Service.GestorDocumental.EliminarDocumento.Orchestrator.StorageDeleteOrchestrator>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Transaction.IStorageDeleteTransactionCoordinator, MiApp.Services.Service.GestorDocumental.EliminarDocumento.Transaction.StorageDeleteTransactionCoordinator>(services);
            AssertScoped<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Physical.IStorageDeletePhysicalExecutor, MiApp.Services.Service.GestorDocumental.EliminarDocumento.Physical.StorageDeletePhysicalExecutor>(services);
        }

        [Fact]
        public void AddStorageEngine_ShouldRegisterDeleteRestrictionsInExpectedOrder()
        {
            var services = BuildStorageEngineDescriptors();
            var expectedOrder = new[]
            {
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteDocumentExistsRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteAlreadyRemovedRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteSharedDocumentRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteProductionRadicadoRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteOwnershipRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteDocuarchiGabinetePermissionRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteWorkflowStateRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteRadicadoInventarioRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteExpedienteStateRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteSignedDocumentRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteSignedVersionsRule),
                typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Rules.DeleteSnapshotConsistencyRule)
            };

            var actualOrder = services
                .Where(descriptor => descriptor.ServiceType == typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.IStorageDeleteRestriction))
                .Select(descriptor => descriptor.ImplementationType)
                .ToArray();

            Assert.Equal(expectedOrder, actualOrder);
            Assert.All(
                services.Where(descriptor => descriptor.ServiceType == typeof(MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.IStorageDeleteRestriction)),
                descriptor => Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime));
        }

        [Fact]
        public void AddStorageEngine_ShouldRegisterStorageValidatorsInExpectedOrder()
        {
            var services = BuildStorageEngineDescriptors();
            var expectedOrder = new[]
            {
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.RequestStructureValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.DocumentoValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.CamposValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.TipoAlmacenamientoValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.ReglasBasicasValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.PreindexValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.GabineteRequiredFieldsValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.StorageOptionsValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.TrdRulesValidator),
                typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.ExpedienteUnidadRulesValidator)
            };

            var actualOrder = services
                .Where(descriptor => descriptor.ServiceType == typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.IStorageValidator))
                .Select(descriptor => descriptor.ImplementationType)
                .ToArray();

            Assert.Equal(expectedOrder, actualOrder);
            Assert.All(
                services.Where(descriptor => descriptor.ServiceType == typeof(MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation.IStorageValidator)),
                descriptor => Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime));
        }

        [Fact]
        public void AddStorageEngine_ShouldRegisterStorageCleanupHostedServiceOnce()
        {
            var services = BuildStorageEngineDescriptors();

            var descriptors = services
                .Where(descriptor => descriptor.ServiceType == typeof(IHostedService)
                    && descriptor.ImplementationType == typeof(StorageUploadCleanupHostedService))
                .ToArray();

            var descriptor = Assert.Single(descriptors);
            Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
        }

        [Fact]
        public void Program_ShouldDelegateStorageEngineCompositionToAddStorageEngineOnly()
        {
            var program = File.ReadAllText(FindProgramPath());
            var forbiddenTokens = new[]
            {
                "MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental",
                "MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental",
                "MiApp.Services.Service.GestorDocumental.EliminarDocumento",
                "MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento",
                "StorageDelete",
                "TemporaryUpload",
                "CabinetIndex",
                "StorageUploadCleanupHostedService",
                "Configure<StoragePathOptions>",
                "Configure<StorageUploadOptions>",
                "Configure<StorageMetadataOptions>",
                "Configure<CabinetIndexProviderCatalogOptions>"
            };

            Assert.Contains("builder.Services.AddStorageEngine(builder.Configuration);", program);

            foreach (var forbiddenToken in forbiddenTokens)
            {
                Assert.DoesNotContain(forbiddenToken, program);
            }
        }

        private static ServiceCollection BuildStorageEngineDescriptors()
        {
            var configuration = new ConfigurationBuilder().Build();
            var services = new ServiceCollection();

            services.AddStorageEngine(configuration);

            return services;
        }

        private static void AssertScoped<TService, TImplementation>(IServiceCollection services)
        {
            var descriptor = Assert.Single(services, candidate =>
                candidate.ServiceType == typeof(TService)
                && candidate.ImplementationType == typeof(TImplementation));

            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        private static string FindProgramPath()
        {
            var current = new DirectoryInfo(Directory.GetCurrentDirectory());

            while (current != null)
            {
                var candidate = Path.GetFullPath(Path.Combine(current.FullName, "..", "DocuArchi.Api", "Program.cs"));

                if (File.Exists(candidate))
                {
                    return candidate;
                }

                current = current.Parent;
            }

            throw new FileNotFoundException("No se encontro DocuArchi.Api/Program.cs para validar la frontera DI.");
        }
    }
}
