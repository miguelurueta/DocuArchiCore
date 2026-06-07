using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.Policy;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class DeleteOverridePolicyTests
    {
        [Fact]
        public async Task CanOverrideAsync_ShouldAllowRadicadoInventory_WhenProduccionAndMasterDeleteByGabinete()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            long idUsuarioDa = 4;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa))
                .Returns(true);
            provider.Setup(x => x.HasMasterDeleteByGabineteAsync(4, "GAB1", "DA", default))
                .ReturnsAsync(true);

            var policy = BuildPolicy(provider);
            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.RadicadoInventoryBlocked,
                BuildContext(sourceModule: "GD_PRODUCCION"));

            Assert.True(result.Allowed);
            Assert.Equal(DeleteSourceModuleCatalog.Produccion, result.SourceModule);
            Assert.Equal(DeletePermissionCode.MasterEliminarRegistro, result.PermissionCode);
            provider.Verify(x => x.TryGetIdUsuarioDa(out idUsuarioDa), Times.Once);
            provider.Verify(x => x.HasMasterDeleteByGabineteAsync(4, "GAB1", "DA", default), Times.Once);
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldDenyRadicadoInventory_WhenIdUsuarioDaClaimIsMissing()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            long idUsuarioDa = 0;
            provider.Setup(x => x.TryGetIdUsuarioDa(out idUsuarioDa))
                .Returns(false);

            var policy = BuildPolicy(provider);
            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.RadicadoInventoryBlocked,
                BuildContext(sourceModule: "GD_PRODUCCION"));

            Assert.False(result.Allowed);
            Assert.Equal("id_usuario_da_required", result.Reason);
            provider.Verify(x => x.TryGetIdUsuarioDa(out idUsuarioDa), Times.Once);
            provider.Verify(x => x.HasMasterDeleteByGabineteAsync(
                    It.IsAny<long>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    default),
                Times.Never);
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldDenyRadicadoInventory_WhenSourceModuleIsNotProduccion()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var policy = BuildPolicy(provider);

            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.RadicadoInventoryBlocked,
                BuildContext(sourceModule: DeleteSourceModuleCatalog.Workflow));

            Assert.False(result.Allowed);
            Assert.Equal("radicado_inventory_requires_produccion", result.Reason);
            provider.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldAllowSignedDocument_WhenSignatureMasterPermissionExists()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasPermission(DeletePermissionCode.FirmaMasterEliminaDocumento))
                .Returns(true);

            var policy = BuildPolicy(provider);
            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.SignedDocumentBlocked,
                BuildContext(sourceModule: "DA_CONSULTA_LIBRE"));

            Assert.True(result.Allowed);
            Assert.Equal(DeleteSourceModuleCatalog.Docuarchi, result.SourceModule);
            Assert.Equal(DeletePermissionCode.FirmaMasterEliminaDocumento, result.PermissionCode);
            provider.Verify(x => x.HasPermission(DeletePermissionCode.FirmaMasterEliminaDocumento), Times.Once);
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldDenySignedVersions_WhenPermissionIsMissing()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>();
            provider.Setup(x => x.HasPermission(DeletePermissionCode.FirmaMasterEliminaDocumento))
                .Returns(false);

            var policy = BuildPolicy(provider);
            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.SignedVersionsBlocked,
                BuildContext(sourceModule: DeleteSourceModuleCatalog.Docuarchi));

            Assert.False(result.Allowed);
            Assert.Equal("permission_missing", result.Reason);
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldNeverOverrideWorkflowBlocked()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var policy = BuildPolicy(provider);

            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.WorkflowBlocked,
                BuildContext(sourceModule: DeleteSourceModuleCatalog.Workflow));

            Assert.False(result.Allowed);
            Assert.Equal("never_override", result.Reason);
            provider.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldDeny_WhenRequestIdIsMissing()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var policy = BuildPolicy(provider);

            var result = await policy.CanOverrideAsync(
                DeleteRestrictionCode.SignedDocumentBlocked,
                BuildContext(sourceModule: DeleteSourceModuleCatalog.Docuarchi, requestId: string.Empty));

            Assert.False(result.Allowed);
            Assert.Equal("request_id_required", result.Reason);
            provider.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CanOverrideAsync_ShouldDeny_WhenRuleIsUnknown()
        {
            var provider = new Mock<IStorageDeleteRestrictionDataProvider>(MockBehavior.Strict);
            var policy = BuildPolicy(provider);

            var result = await policy.CanOverrideAsync(
                "DELETE_CUSTOM_UNKNOWN",
                BuildContext(sourceModule: DeleteSourceModuleCatalog.Docuarchi));

            Assert.False(result.Allowed);
            Assert.Equal("rule_code_unknown", result.Reason);
            provider.VerifyNoOtherCalls();
        }

        [Fact]
        public void PolicyBoundary_ShouldNotExposeHttpMvcOrAppResponsesContracts()
        {
            var type = typeof(DeleteOverridePolicy);
            var publicMembers = type.GetMembers()
                .Where(member => member.DeclaringType == type)
                .ToArray();

            Assert.DoesNotContain(publicMembers, member => UsesAspNetType(member));
            Assert.DoesNotContain(publicMembers, member => UsesType(member, typeof(AppResponses<>)));
        }

        private static DeleteOverridePolicy BuildPolicy(Mock<IStorageDeleteRestrictionDataProvider> provider)
        {
            return new DeleteOverridePolicy(
                provider.Object,
                NullLogger<DeleteOverridePolicy>.Instance);
        }

        private static StorageDeleteRestrictionContext BuildContext(
            string sourceModule,
            string requestId = "req-policy-1")
        {
            return new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = sourceModule,
                UsuarioId = 25,
                DefaultDbAlias = "DA",
                WorkflowDbAlias = "WF",
                RequestId = requestId,
                Snapshot = new StorageDeleteSnapshot
                {
                    IdAlmacen = 10,
                    NombreGabinete = "GAB1",
                    Disco = 1,
                    Carpeta = 2,
                    Paginas = 3
                }
            };
        }

        private static bool UsesAspNetType(System.Reflection.MemberInfo member)
        {
            return GetMemberTypes(member)
                .Any(type => type.FullName?.StartsWith("Microsoft.AspNetCore.", StringComparison.Ordinal) == true);
        }

        private static bool UsesType(System.Reflection.MemberInfo member, Type openGenericType)
        {
            return GetMemberTypes(member)
                .Any(type => IsOrContainsOpenGeneric(type, openGenericType));
        }

        private static IEnumerable<Type> GetMemberTypes(System.Reflection.MemberInfo member)
        {
            if (member is System.Reflection.MethodInfo method)
            {
                yield return method.ReturnType;

                foreach (var parameter in method.GetParameters())
                {
                    yield return parameter.ParameterType;
                }
            }
            else if (member is System.Reflection.ConstructorInfo constructor)
            {
                foreach (var parameter in constructor.GetParameters())
                {
                    yield return parameter.ParameterType;
                }
            }
            else if (member is System.Reflection.PropertyInfo property)
            {
                yield return property.PropertyType;
            }
            else if (member is System.Reflection.FieldInfo field)
            {
                yield return field.FieldType;
            }
        }

        private static bool IsOrContainsOpenGeneric(Type type, Type openGenericType)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == openGenericType)
            {
                return true;
            }

            return type.IsGenericType
                && type.GetGenericArguments().Any(argument => IsOrContainsOpenGeneric(argument, openGenericType));
        }
    }
}
