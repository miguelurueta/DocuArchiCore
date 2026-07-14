# Funciones

## StorageFolderPolicyOptions.Validate

- Ruta: `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Options/StorageFolderPolicyOptions.cs`
- Responsabilidad: validar que la politica configurada sea operativamente segura.
- Parametros: ninguno.
- Retorno: `void`.
- Errores: `InvalidOperationException` si `MaxPaginasPorCarpeta < 230`, `MaxNumeroCarpeta <= 0`, `WarnNumeroCarpetaDesde <= 0` o `WarnNumeroCarpetaDesde >= MaxNumeroCarpeta`.
- Compatibilidad: impide configurar un umbral inferior al legacy 230 sin decision explicita futura.

## StorageIdentityPolicy.Calculate

- Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityPolicy.cs`
- Responsabilidad: calcular `IdAlmacen`, carpeta fisica y paginas acumuladas por carpeta.
- Parametros:
  - `SystemStorageRow current`: estado bloqueado de `system1`.
  - `int numeroPaginasDocumento`: paginas reales del documento a reservar.
- Retorno: `StorageIdentityReservationResult` con identidad, valores anteriores/nuevos y politica efectiva.
- Errores: `StorageTransactionException` por datos invalidos de `system1`, paginas invalidas, `TamDisc` no permitido o intento de superar `MaxNumeroCarpeta`.
- Compatibilidad: conserva control por paginas y operador legacy `>`.

## StorageIdentityAllocator.ReserveAsync

- Ruta: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Identity/StorageIdentityAllocator.cs`
- Responsabilidad: bloquear `system1`, calcular reserva, bloquear disco, actualizar contadores y retornar identidad.
- Parametros:
  - `StorageContext context`: contexto operacional del almacenamiento.
  - `IDbConnection connection`: conexion abierta.
  - `IDbTransaction transaction`: transaccion activa.
- Retorno: `Task<StorageIdentityReservationResult>`.
- Errores: `ArgumentNullException` por argumentos nulos; `StorageTransactionException` por conexion cerrada, configuracion ausente, conflicto de concurrencia o errores de policy.
- Observabilidad: emite warning si `NewFolder >= WarnNumeroCarpetaDesde`.

## AddStorageEngine

- Ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`
- Responsabilidad: registrar servicios, repositorios, hosted services y options del StorageEngine.
- Parametros:
  - `IServiceCollection services`.
  - `IConfiguration configuration`.
- Retorno: `IServiceCollection`.
- Cambio SCRUM-331: registra `StorageFolderPolicyOptions` desde `StorageEngine:FolderPolicy`.
