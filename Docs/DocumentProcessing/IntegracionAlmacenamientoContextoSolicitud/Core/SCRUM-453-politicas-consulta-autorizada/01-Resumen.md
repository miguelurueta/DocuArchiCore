# SCRUM-453 — Resumen

La fase 04 incorpora once rutas bajo `/api/document-processing/storage`: nueve administrativas y dos de lectura textual. Política, pausa, intenciones y operaciones usan `gd.manager.configuracion` y el actor administrativo de la sesión. Texto y búsqueda usan `IdUsuarioDa` y permisos persistidos de gabinete, con la precedencia histórica de grupo sobre usuario.

Se reutilizan almacenamiento, manifiestos, jobs, procesadores, backfill, checkpoint, leases y workers de [SCRUM-450](../SCRUM-450-politica-identidad-persistencia/README.md), [SCRUM-451](../SCRUM-451-intencion-durable-confirmacion-fisica/README.md) y [SCRUM-452](../SCRUM-452-worker-extraccion-compartida/README.md). La tabla nueva registra idempotencia administrativa; no constituye otra cola ni otro worker.

Las consultas comprueban el conjunto físico vigente incluso con OCR deshabilitado. No llaman a admisión, no publican enlaces, no crean copias `.docproc-input` y no marcan intenciones obsoletas durante GET. El resultado textual diferencia disponibilidad de cantidad de coincidencias y conserva diagnósticos conocidos de extracción.

Estado: implementación integrada, CI aprobado, OpenSpec archivado, entrega local verificada y Jira cerrado. 269 pruebas locales y once casos E2E aprobados. Evidencia final en Evidencias/cierre-verificado.json.

## Alcance técnico y trazabilidad

SCRUM:453. Módulo: DocumentProcessing / IntegracionAlmacenamientoContextoSolicitud. Objetivo: administrar política y recuperación durable y consultar texto autorizado de almacenamiento. Repos de producto: MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services y DocuArchi.Api; coordinador DocuArchiCore aloja SQL, pruebas, runner y documentación. Abstractions conserva código previo como dependencia. Rutas exactas de los26 archivos, responsabilidades, entradas/salidas y DI scoped en [03](03-Cambios-Tecnicos.md); firmas y fichas en [04](04-Funciones.md).

Contratos: nueve endpoints administrativos y dos textuales bajo /api/document-processing/storage, aditivos con AppResponses compatible. Funciones/servicios/repositorios: administración, autorización común, versión pura, consulta/candidatos/fragmentos y registro atómico de operaciones; reutilización de política/backfill/dispatch/resultados previos. Modelos/DTOs y validaciones completas en [05](05-Contratos-Api.md) y el diccionario. Nueva persistencia: admin_operation; política/auditoría y jobs/manifiestos conservan esquemas anteriores.

Flujo funcional: configurar → almacenar por flujo previo → confirmar físico → despachar/extractores existentes → consultar texto y búsqueda con permisos/versiones actuales. Recuperación: listar intención → retry/backfill/resume durable → consultar progreso;202 no significa extracción finalizada. Validaciones: sesión/scope/gabinete, permisos, CAS/idempotencia/lease, perfil/motor, conjunto físico y presupuestos.

Pruebas ejecutadas y resultados históricos en [07](07-Pruebas.md), con E2E sintético aislado y proveedores reales. No ejecutado: despliegue/activación de producción ni benchmark de capacidad productiva; no forman parte de esta entrega y requieren su propio entorno/evidencia. Riesgos residuales: ACL fina de cada módulo por componer, ventana de carrera sin transacción distribuida, timeout cooperativo y precisión64 bits del consumidor JS. [09](09-Riesgos-Y-Compatibilidad.md).

La [corrección documental posterior](Evidencias/Correccion-Documental.md) conserva el cierre anterior como histórico; su validación DOC local acredita estructura del alcance y su revisión de contenido, sin certificar de nuevo comportamiento runtime.
