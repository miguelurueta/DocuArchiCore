# Cambios técnicos y dependencias — SCRUM-509

| Repo | Archivo cambiado | Efecto |
|---|---|---|
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/PermisosAdministrativosProcesamientoAlmacenamiento.cs | Tres constantes independientes del claim perm. |
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs | Nueve guardas parametrizadas por capacidad; se mantienen repositorios, CAS, replay y proyecciones. |
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs | AcreditarOperador en StartAsync/ResumeAsync, preservando SecurityException y actor/requestId. No cambia el recorrido del worker. |
| DocuArchi.Api | Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs | Remarks de las nueve acciones con su permiso exacto. |
| DocuArchi.Api | Infrastructure/Swagger/StorageProcessingPermissionsOperationFilter.cs | Publica capacidades en Swagger porque Program.cs no incorpora XML; D10/D11 no reciben metadato administrativo. |
| DocuArchi.Api | Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs | Registra el filtro Swagger en el módulo; conserva autenticación/filtro HTTP existentes. |

Los DTOs y repositorios de procesamiento permanecen como dependencias previas. El incremental solo registra adm_permiso y permite concesiones manuales en adm_perfil_permiso; no crea tablas, perfiles, usuarios, menús ni membresías. No se agrega dependencia a la política de visibilidad de menú.

Traspaso explícito de normas, revisión y compatibilidad: [Services/API](Implementacion/Traspaso-Services-Api.md). Commits locales de la candidata: [registro](Implementacion/commits-locales.json). El inventario completo distingue interfaz, constructor, función local, método, propiedad y campo; el [resumen](04-Funciones-Resumen.md) agrega rutas legibles.
