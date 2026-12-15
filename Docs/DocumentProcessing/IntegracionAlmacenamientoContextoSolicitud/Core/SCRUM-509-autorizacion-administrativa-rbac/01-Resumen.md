# Resumen técnico — SCRUM-509

La implementación cambia la autorización de nueve APIs de procesamiento de almacenamiento a tres capacidades independientes del RBAC existente. Las dos lecturas documentales conservan IdUsuarioDa y ACL persistida. Se mantienen rutas, DTOs, errores, revisiones, idempotencia y procesamiento durable.

- CONSULTAR: política, intenciones y operaciones.
- CONFIGURAR: actualización de política.
- OPERAR: pausa, retry, backfill y reanudación.

Las tres constantes están en `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/PermisosAdministrativosProcesamientoAlmacenamiento.cs`. Las guardas están en `StorageProcessingAdministrationService.cs` y en la admisión de `StorageProcessingBackfillService.cs` del mismo directorio. Las rutas de todas las funciones y sus responsabilidades están en [04-Funciones-Resumen.md](04-Funciones-Resumen.md); el [inventario completo](04-Funciones.md) conserva firmas, atributos, propiedades, constructores y funciones locales.

El filtro OpenAPI de `DocuArchi.Api/Infrastructure/Swagger/StorageProcessingPermissionsOperationFilter.cs` publica permisos y no participa en la autorización runtime. La frontera real de validación/errores sigue siendo `DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingHttpBoundaryAttribute.cs`.

Estado comprobado: 439 pruebas .NET aprobadas, sin fallos ni omisiones; 19 casos SQL aprobados sobre MySQL local aislado. Los [intercambios HTTP](Evidencias/Regresion/intercambios-http.json) son reales y contienen entrada y salida de las denegaciones; sus dependencias de datos son dobles. Los [snapshots SQL](Evidencias/Sql/README.md) muestran tablas de la base de ensayo, con filas sintéticas. Ninguno acredita E2E sobre datos existentes. [Detalle de pruebas](07-Pruebas.md).

El SQL está [aquí](Sql/README.md): prevalidación, registro de capacidades, asignaciones explícitas a un perfil existente, verificación y reversión condicionada. Las concesiones permanecen parametrizadas y sin aplicar en la base compartida. No se crea una tabla faltante en este cambio.

Antecedentes separados: [SCRUM-453, procesamiento y APIs](../SCRUM-453-politicas-consulta-autorizada/README.md); SCRUM-362, proveedor de claims existente y su prueba `Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js`; SCRUM-505, asignación RBAC mediante `Tools/e2e-agent/run-scrum505-rbac-http.cjs`. Sus resultados históricos no se mezclan con los de SCRUM-509. [Inventario de E2E reutilizados](Pruebas/Inventario-E2E.md).

Pendiente: entrega local development bloqueada por DLL abiertas en Visual Studio, E2E reutilizado, emisión/revocación mediante login normal, datos existentes autorizados, diagramas/exportaciones y revisiones finales DOC/LEG/ERR. No hay aprobación de publicación ni cierre del SCRUM por este resumen.
