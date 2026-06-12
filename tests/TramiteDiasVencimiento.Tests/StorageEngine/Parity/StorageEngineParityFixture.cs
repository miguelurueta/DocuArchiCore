using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Threading.Tasks;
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
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using Xunit;

namespace TramiteDiasVencimiento.Tests.StorageEngine.Parity;

public sealed class StorageEngineParityFixture : IAsyncLifetime
{
    public StorageEngineTestDataSeeder Seeder { get; } = new();
    public StorageEngineLegacyExpectedBuilder LegacyExpectedBuilder { get; } = new();
    public StorageEngineActualResultReader ActualResultReader { get; } = new();
    public StorageEngineFileSystemFixture FileSystem { get; private set; } = new();

    public Task InitializeAsync()
    {
        FileSystem = new StorageEngineFileSystemFixture();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        FileSystem.Dispose();
        return Task.CompletedTask;
    }

    public static StorageDocumentPhysicalMetadata BuildPhysical(string formato = ".PDF")
    {
        return new StorageDocumentPhysicalMetadata
        {
            TotalBytes = 123456,
            TamanoLegacy = "120.56 Kb",
            Formato = formato,
            NumeroPaginas = 3,
            PaginasCalculadasDesdeArchivo = true
        };
    }

    public static StorageNamingResult BuildNaming(long idAlmacen, string extension = ".pdf")
    {
        var suffix = idAlmacen.ToString().PadLeft(8, '0');
        return new StorageNamingResult
        {
            NombreArchivoPrincipal = $"DIG{suffix}{extension}",
            NombreXml = $"FXL{suffix}.xml",
            SegundoNombre = $"DIG{suffix}{extension}"
        };
    }
}
