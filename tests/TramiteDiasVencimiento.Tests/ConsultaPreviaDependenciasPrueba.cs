using System.Data;
using Microsoft.Extensions.DependencyInjection;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Query;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ResolucionDocumental;
using Moq;

namespace TramiteDiasVencimiento.Tests;

// Dobles de interfaces para regresiones unitarias. No son evidencia E2E ni sustituyen MySQL/API real.
internal static class ConsultaPreviaDependenciasPrueba
{
    internal const string Tabla = "doc_plantilla_492";
    internal static Resolucion CrearResolucion() => new();
    internal static IFuenteDocumentalConsultaPreviaRepository CrearFuente() => new Fuente();
    internal static void Registrar(IServiceCollection services)
    {
        services.AddSingleton<IResolucionDocumentoRadicacionService>(CrearResolucion());
        services.AddSingleton(CrearFuente());
        services.AddSingleton(Mock.Of<IResolucionDocumentoRadicacionRepository>());
        services.AddSingleton(Mock.Of<IDbConnectionFactory>());
    }

    internal sealed class Resolucion : IResolucionDocumentoRadicacionService
    {
        internal DireccionPlantillaRadicacion Direccion { get; set; } = DireccionPlantillaRadicacion.Entrante;
        internal int PlantillaIdentidad { get; set; } = 10;
        internal bool Activa { get; set; } = true;
        internal int TablasConsultadas { get; private set; }
        internal int IdentidadesConsultadas { get; private set; }
        internal Action<DatabaseOperationDiagnostics?>? AntesDeResolver { get; set; }
        public Task<AppResponses<PlantillaDocumentalRadicacion?>> ResolverTablaPlantillaRadicacionAsync(int idPlantilla,
            string aliasDa, int usuarioId, string? requestId, IDbConnection? conexion = null, IDbTransaction? transaccion = null,
            bool bloquear = false, CancellationToken cancellationToken = default, DatabaseOperationDiagnostics? diagnostico = null)
        {
            TablasConsultadas++;
            AntesDeResolver?.Invoke(diagnostico);
            return Task.FromResult(new AppResponses<PlantillaDocumentalRadicacion?>
            {
                success = true, message = "OK", data = new PlantillaDocumentalRadicacion
                { IdPlantilla = idPlantilla, Tabla = Tabla, Direccion = Direccion, Activa = Activa },
                errors = [], meta = new AppMeta { RequestId = requestId }
            });
        }

        public Task<AppResponses<IdentidadDocumentalRadicacion?>> ResolverIdentidadDocumentoRadicacionAsync(string consecutivo,
            string aliasDa, int usuarioId, string? requestId, int? idPlantilla = null, long? idDocumento = null,
            IDbConnection? conexion = null, IDbTransaction? transaccion = null, bool bloquear = false,
            CancellationToken cancellationToken = default, DatabaseOperationDiagnostics? diagnostico = null)
        {
            IdentidadesConsultadas++;
            AntesDeResolver?.Invoke(diagnostico);
            return Task.FromResult(new AppResponses<IdentidadDocumentalRadicacion?>
            {
                success = true, message = "OK", data = new IdentidadDocumentalRadicacion
                { IdPlantilla = idPlantilla ?? PlantillaIdentidad, IdDocumento = idDocumento ?? 77, Tabla = Tabla, Consecutivo = consecutivo,
                    Direccion = Direccion }, errors = [], meta = new AppMeta { RequestId = requestId }
            });
        }

        public Task<AppResponses<SystemPlantillaRadicado?>> ResolverPlantillaOperativaRadicacionAsync(string aliasDa,
            DireccionPlantillaRadicacion direccion, int usuarioId, string? requestId, int? idPlantillaEsperada = null,
            IDbConnection? conexion = null, IDbTransaction? transaccion = null, CancellationToken cancellationToken = default,
            DatabaseOperationDiagnostics? diagnostico = null) => throw new NotSupportedException("Consulta Previa no selecciona plantilla operativa.");
    }

    private sealed class Fuente : IFuenteDocumentalConsultaPreviaRepository
    {
        public Task<PlantillaDocumentalRadicacion> AcreditarPlantillaConsultaPreviaAsync(long idPlantilla, string tipo, string alias,
            PlantillaDocumentalRadicacion? plantilla, string? aliasResuelto, DatabaseOperationDiagnostics diagnostico, CancellationToken cancellationToken)
            => Task.FromResult(plantilla ?? new PlantillaDocumentalRadicacion { IdPlantilla = (int)idPlantilla, Tabla = Tabla,
                Direccion = tipo == "saliente" ? DireccionPlantillaRadicacion.Saliente : DireccionPlantillaRadicacion.Entrante });

        public Task<IdentidadDocumentalRadicacion> AcreditarIdentidadConsultaPreviaAsync(ConsultaPreviaRadicadoDetalleQuery query,
            string alias, DatabaseOperationDiagnostics diagnostico, CancellationToken cancellationToken)
            => Task.FromResult(query.IdentidadResuelta ?? new IdentidadDocumentalRadicacion { IdPlantilla = (int)query.IdPlantilla,
                IdDocumento = 77, Tabla = Tabla, Consecutivo = query.Radicado, Direccion = DireccionPlantillaRadicacion.Entrante });

        public Task ValidarColumnasConsultaPreviaAsync(string tabla, IEnumerable<string> columnas, string alias,
            DatabaseOperationDiagnostics diagnostico, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
