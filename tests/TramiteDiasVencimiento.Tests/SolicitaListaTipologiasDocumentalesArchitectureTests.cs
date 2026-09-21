using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitaListaTipologiasDocumentalesArchitectureTests
{
    [Fact]
    public void AddGestorDocumental_RegistraServicioYRepositorioComoScoped()
    {
        var services = new ServiceCollection();
        services.AddGestorDocumental(new ConfigurationBuilder().Build());

        var serviceDescriptor = services.Single(s => s.ServiceType == typeof(IServiceSolicitaListaTipologiasDocumentales));
        var repositoryDescriptor = services.Single(s => s.ServiceType == typeof(ISolicitaListaTipologiasDocumentalesRepository));
        var resolverDescriptor = services.Single(s => s.ServiceType == typeof(IContextoTipologiaResolverService));
        var resolverRepositoryDescriptor = services.Single(s => s.ServiceType == typeof(IContextoTipologiaResolverRepository));
        var coordinatorDescriptor = services.Single(s => s.ServiceType == typeof(ITipologiasDocumentalesContextCoordinator));
        var strategyDescriptors = services.Where(s => s.ServiceType == typeof(ITipologiasDocumentalesContextStrategy)).ToArray();

        Assert.Equal(ServiceLifetime.Scoped, serviceDescriptor.Lifetime);
        Assert.Equal(typeof(ServiceSolicitaListaTipologiasDocumentales), serviceDescriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, repositoryDescriptor.Lifetime);
        Assert.Equal(typeof(SolicitaListaTipologiasDocumentalesRepository), repositoryDescriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, resolverDescriptor.Lifetime);
        Assert.Equal(typeof(ContextoTipologiaResolverService), resolverDescriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, resolverRepositoryDescriptor.Lifetime);
        Assert.Equal(typeof(SolicitaListaTipologiasDocumentalesRepository), resolverRepositoryDescriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, coordinatorDescriptor.Lifetime);
        Assert.Equal(typeof(TipologiasDocumentalesContextCoordinator), coordinatorDescriptor.ImplementationType);
        Assert.Equal(7, strategyDescriptors.Length);
        Assert.All(strategyDescriptors, descriptor => Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime));
    }

    [Fact]
    public void Program_UsaExtensionModularSinRegistrarTipologiasDirectamente()
    {
        var root = FindDocuArchiCoreRoot();
        var program = File.ReadAllText(Path.Combine(root.Parent!.FullName, "DocuArchi.Api", "Program.cs"));

        Assert.Contains("builder.Services.AddGestorDocumental(builder.Configuration);", program);
        Assert.DoesNotContain("AddScoped<IServiceSolicitaListaTipologiasDocumentales", program);
        Assert.DoesNotContain("AddScoped<ISolicitaListaTipologiasDocumentalesRepository", program);
        Assert.DoesNotContain("AddScoped<IContextoTipologiaResolverService", program);
    }

    [Fact]
    public void Dto_NoExponeIdLegacyDeListaChequeo()
    {
        var properties = typeof(SolicitaListaTipologiasDocumentalesRequest)
            .GetProperties()
            .Select(p => p.Name)
            .ToArray();

        Assert.DoesNotContain("ID_TIPO_DOCUMENTAL_CHEQUEO", properties);
        Assert.DoesNotContain("IdTipoDocumentalChequeo", properties);
        Assert.Contains("IdTareaWf", properties);
        Assert.Contains("IdRutaWf", properties);
        Assert.Contains("NombreRutaWorkflow", properties);
        Assert.Contains("RadicadoExterno", properties);
        Assert.Contains("Matricula", properties);
        Assert.Contains("NombreGabinete", properties);
    }

    [Fact]
    public void RepositorySql_UsaIdCanonicoYPrecedenciaTrd()
    {
        var root = FindDocuArchiCoreRoot();
        var repository = File.ReadAllText(Path.Combine(
            root.Parent!.FullName,
            "MiApp.Repository",
            "Repositorio",
            "GestorDocumental",
            "TipologiasDocumentales",
            "SolicitaListaTipologiasDocumentalesRepository.cs"));

        Assert.Contains("tds.Id_Tipo_Doc_Series AS Id", repository);
        Assert.Contains("tds.Descripcion_Documento AS Descripcion", repository);
        Assert.Contains("ON tds.Id_Tipo_Doc_Series = rdt.tipo_doc_series_Id_Tipo_Doc_Series", repository);
        Assert.Contains("IDapperCrudEngine", repository);
        Assert.Contains("QueryOptions", repository);
        Assert.Contains("DynamicTableQueryOptions", repository);
        Assert.Contains("rutas_workflow", repository);
        Assert.Contains("SolicitaNombreRutaWorkflowAsync", repository);
        Assert.Contains("dat_adic_tar", repository);
        Assert.DoesNotContain("ID_TIPO_DOCUMENTAL_CHEQUEO AS Id", repository);
        Assert.DoesNotContain("@\"SELECT", repository);
        Assert.DoesNotContain("QueryAsync<ResponseDropdownDto>", repository);
    }

    private static DirectoryInfo FindDocuArchiCoreRoot()
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "DocuArchiCore.csproj"))
                && Directory.Exists(Path.Combine(current.FullName, "Docs")))
            {
                return current;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("No se encontro la raiz DocuArchiCore.");
    }
}
