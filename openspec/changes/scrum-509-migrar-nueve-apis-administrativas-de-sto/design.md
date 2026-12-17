## Context

SCRUM-509 adapta autorización de APIs existentes; ver proposal.md y specs/storage-processing-administration-rbac/spec.md. El prompt completo permanece versionado en Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/07-autorizacion-administrativa-rbac-storage.md y publicado en Jira.

StorageProcessingAdministrationService.AcreditarAdministrador exige hoy gd.manager.configuracion en nueve métodos. StorageProcessingBackfillService.Actor exige el mismo permiso antes de StartAsync/ResumeAsync y conserva SecurityException para denegaciones internas. RunPageAsync es invocado por OcrWorkerHostedService y OfficeWorkerHostedService sin sesión HTTP. Las consultas textuales usan IdUsuarioDa y autorización persistida.

AdministracionClaimsProvider ya emite valores ADM_* mediante perm desde las asignaciones activas. El runner SCRUM-453 usa API/MySQL/motores reales pero JWT fabricado y documentos sintéticos. El runner SCRUM-505 autentica en un host y gestiona RBAC en un fixture distinto: ninguno acredita por sí solo la nueva cadena completa.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->

- openspec/context/multi-repo-context.md regenerado para este refinamiento; las dependencias de proyecto existentes se conservan.
- openspec/context/OPSXJ_BACKEND_RULES.md: capas Controller -> Service -> Repository, interfaces propias, DI modular, AppResponses y pruebas pertinentes.
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08).
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08 y radiografia-v1).
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- Antecedentes: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/ y Docs/Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/ y SCRUM-505-gestion-perfiles-usuarios-rbac/.
- Las normas del coordinador no se heredan: cada traspaso a Services/API debe incluir enlaces explícitos, alcance, evidencia y commits revisados.

## Goals / Non-Goals

Goals: mínimo privilegio mediante tres capacidades independientes; mantener frontera, scopes y semántica durable; entregar SQL y pruebas diferenciando fixtures y datos existentes.

Non-Goals: trasladar DocumentProcessing a Administración; crear endpoints/DTOs/modelos/tablas de procesamiento; cambiar infraestructura RBAC/claims global; atribuir acceso documental a un administrador; implementar React o una revocación administrativa inmediata.

## Decisions

### D-01 — Propiedad funcional y alcance de repositorios

DocumentProcessing conserva servicios/workers. Services contiene las decisiones de autorización; API publica el contrato existente y sus permisos; Core coordina SQL/tests/docs. Repository/DTOs/Models/Abstractions son contexto sin diffs funcionales previstos. Cambiar esa previsión exige evidencia de necesidad, no una migración de capas vacías.

Fuentes: ../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/; ../DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/; ../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs.

### D-02 — Capacidades y guarda de servicio

Crear constantes en MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/PermisosAdministrativosProcesamientoAlmacenamiento.cs. Parametrizar AcreditarAdministrador con la capacidad requerida, reutilizando ICurrentUserService.HasPermission y la identidad administrativa actual. No añadir un servicio/DI/repositorio cuando las abstracciones existentes bastan.

Prefijo de permiso: ADM_PROCESAMIENTO_ALMACENAMIENTO_. Base HTTP: /api/document-processing/storage.

| ID | Verbo/ruta relativa | Sufijo de capacidad |
|---|---|---|
| A01 | GET /policy | CONSULTAR |
| A02 | PUT /policy | CONFIGURAR |
| A03 | PUT /pause | OPERAR |
| A04 | GET /intents | CONSULTAR |
| A05 | GET /intents/{intentId} | CONSULTAR |
| A06 | POST /intents/{intentId}/retry | OPERAR |
| A07 | POST /backfills | OPERAR |
| A08 | GET /operations/{operationId} | CONSULTAR |
| A09 | POST /operations/{operationId}/resume | OPERAR |
| D10 | GET /documents/{documentId}/text | ACL documental existente |
| D11 | GET /search | ACL documental existente |

Cada capacidad es independiente: OPERAR no implica CONSULTAR y aceptar un comando no exige permiso para leer luego su statusUrl. Conservar restricciones long en las rutas declaradas. Sin permiso aplicable, incluso con solo gd.manager.configuracion, rechazar antes de efectos de negocio. Se descarta un OR permanente con el permiso histórico porque evita el control efectivo del nuevo esquema de asignación.

### D-03 — Backfill y ejecución sin HttpContext

Adaptar la guarda privada Actor a OPERAR y nombrarla en español. Conservar identidad, validación de requestId y SecurityException vigente de StartAsync/ResumeAsync; los nueve métodos HTTP siguen usando StorageProcessingException y su catálogo actual. No cambiar errores internos por conveniencia del helper compartido.

RunPageAsync/heartbeat/leases continúan sin autorización dependiente de HttpContext; la admisión registra actor y ámbito y el worker consume el comando durable conforme al modelo existente. No reautorizar una ejecución admitida en un worker sin sesión ni agregar otro scheduler. Mantener interfaz pública existente; justificar individualmente nombres de compatibilidad conforme a LEG, sin dispensa de XML ni renombrado general.

### D-04 — Emisión, contexto y vigencia

Reutilizar AdministracionClaimsProvider, PermissionClaimsOrchestrator y el claim perm; no cambiar filtros ADM_, guardas de delegación ni capacidades reservadas ADM_RBAC_*. Asignaciones activas de adm_usuario_perfil/adm_perfil/adm_perfil_permiso/adm_permiso determinan los claims del nuevo login.

Conservar alias/base y actor de sesión. No tomar actor/tenant/alias del body como autoridad. IdUsuarioDa sigue separado de usuarioid/uid administrativos. El JWT ya emitido conserva claims hasta expiración; nuevo login refleja la revocación. La revocación documental se consulta en DB y debe actuar con el mismo token válido. No introducir revalidación global ni reutilizar RbacUnidadTrabajo, limitada a gestión del propio RBAC.

### D-05 — SQL y transición explícita

Carpeta propia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/.

Fuente SQL proporcionada por el usuario: D:\imagenesda\GestorDocumental\Programa gestion documental\Documentacion Casos de uso\gestor documental\base de datos\bsd-base-modulo-admon-2026-08-06/sql-administracion-organizado. La revisión y hashes quedan en Evidencias/Refinamiento/Referencia-SQL-Administracion.md y referencia-sql-administracion.json. Adoptar su separación por responsabilidad en un incremental propio; no modificar el paquete externo ni ejecutar su consolidado como prerrequisito indiscriminado.

Entregar Sql/00-prevalidacion.sql, Sql/seguridad/01-registrar-permisos.sql, Sql/perfiles/02-asignaciones-explicitas.sql, Sql/verificaciones/03-verificacion.sql y Sql/rollback/04-rollback.md. Añadir Sql/README.md, manifiesto.json e inventario.json con dependencias, propietario, tipo lectura/DML/rollback y SHA256. Mantener correspondencia con los cinco entregables del prompt original; cambia la ubicación, no el alcance.

Prevalidar versión/motores, charset/collation, columnas/tipos/índices/FK y datos reales. El esquema de referencia usa InnoDB/latin1, adm_permiso.codigo VARCHAR(120) único y relaciones INT(10) UNSIGNED hacia remit_dest_interno; contrastarlo con SHOW CREATE TABLE del destino. IF NOT EXISTS no migra ni acredita compatibilidad. Si falta una dependencia base, identificar el instalador original y su hash antes del DML, sin recrear la base completa ni afirmar que se aplicó.

Los tres permisos nuevos tendrán modulo PROCESAMIENTO_DOCUMENTAL. ADM_OCR_ALMACENAMIENTO_CONSULTA pertenece exclusivamente al menú existente y no habilita las APIs; tampoco se amplía el archivo de nueve capacidades reservadas ADM_RBAC_*. El archivo seguridad del incremental escribe solo adm_permiso; perfiles escribe solo concesiones en adm_perfil_permiso hacia perfiles existentes explícitos; no crear menús, perfiles ni membresías de usuarios por defecto.

Cabecera parametrizada compatible con la referencia: @admon_base_esperada='REEMPLAZAR_BASE', @admon_actor_id=NULL, fecha UTC y perfil/confirmación de concesiones sin destinatario predeterminado. Validar actor activo, coincidencia BINARY/collisiones de metadatos y estado de vínculos; insertar solo si no existe y abortar ante incompatibilidad/inactivos. No asignar las tres capacidades automáticamente a ADMINISTRADOR por su concesión previa de visibilidad OCR.

DML de aplicación con START TRANSACTION y COMMIT final explícito; ensayo mediante copia identificada que termina en ROLLBACK y aplicación COMMIT probada desde otra conexión. Cliente dedicado que detenga al primer error, sin --force; ante error ejecutar ROLLBACK. No prometer atomicidad global al combinar archivos o DDL, que puede confirmar implícitamente.

El manifiesto propio debe declarar las dependencias externas base-rbac/perfil seleccionado, registrar las nuevas capacidades y excluir cualquier operación manual de membresía del plan general. Validar dependencias/inventario/hashes e idempotencia sin duplicar los 21 SQL de base. El validador del paquete completo presupone definiciones de perfiles y tablas dentro de su manifiesto: un incremental debe resolver dependencias externas explícitas, sin copiar DDL/perfiles para satisfacer sus conteos.

Registrar únicamente los tres códigos, con metadatos/actor y sin IDs fijos, duplicados ni reactivaciones silenciosas. Asignaciones por perfil explícito, preferentemente mediante APIs RBAC existentes y auditoría. El archivo de asignaciones debe separar el plan aprobado de cualquier ejecución; sin permisos amplios ni bootstrap ADM_RBAC. Reejecución no duplica ni altera filas incompatibles.

Orden de corte: inventario de consumidores/perfiles -> catálogo -> asignaciones verificadas -> login nuevo -> cambio de guardas -> comprobación. No conceder automáticamente acceso a titulares de gd.manager.configuracion. Rollback coordinado de aplicación/asignaciones propias, con comprobación del estado actual, sin borrar auditoría o pisar concurrencia; revertir a aplicación antigua restablece conscientemente el criterio histórico y se documenta.

### D-06 — Contrato HTTP y diagnóstico

Conservar [Authorize] actual y StorageProcessingHttpBoundaryAttribute; no añadir políticas de middleware que cambien el 403 previo a MVC. Actualizar XML/remarks de las nueve acciones con el permiso exacto, sin atributos de autorización nuevos. Program.cs no incorpora XML a Swagger: publicar las capacidades mediante StorageProcessingPermissionsOperationFilter, limitado a este controlador y registrado con ConfigureSwaggerGen dentro del módulo existente. Esta configuración solo publica metadatos OpenAPI; no registra políticas, handlers ni otro servicio de autorización. D10/D11 conservan su descripción y autorización documental.

Mantener URLs, DTOs, casing, headers, Location/statusUrl, 401 existente, 403 STORAGE_PROCESSING_ADMIN_REQUIRED y 404 anti-enumeración documental. Comparar status/message/Code/UserMessage/meta.RequestId, no solo tipos C#.

Aplicar ERR-01..08: publicar Stage/Operation/TechnicalCode/TechnicalDetail disponibles y sanitizados; preservar causa/cadena y resultados fallidos sin excepción; distinguir compensación/rollback secundario. Sanitizar antes de truncar; nunca ex.Message/ex.ToString crudos, SQL, secretos, rutas, stack traces o datos privados. Reutilizar catálogo/fábrica y correlacionar HTTP/logs por requestId con stage, operation, errorCode, metaStatus, durationMs y usuario resuelto. Diagnóstico seguro en Production sin Development/stdout. Probar causas conocidas/desconocidas, fallos sin excepción y fallos secundarios cuando existan; registrar evidencia vigente por ERR en architecture-review.json.apiErrorReview, scope existing_api_errors. No certificar runtime mediante prompt-review.

### D-07 — Regresión funcional

Ampliar tests StorageProcessingAdministrationService/AdministrativeRead/Retry/Backfill, DispatchService, AdministrationHttp/Contract, ReadAuthorization, TextQuery/Version, Migration/MySql/Recovery y AdministracionClaimsProvider/RbacPermissionService existentes. Host HTTP focal con dobles no equivale a E2E.

Mantener CAS, replay sin duplicados, conflictos de clave/payload/revisión, pausa/herencia, snapshots, checkpoint/reinicio, jobs originales, archivos intactos y GET sin mutaciones. Build/DI prueban composición; no prueban autorización ni SQL real. Tests DB con flags ausentes se reportan skipped y no satisfacen integración.

### D-08 — Aceptación parametrizada

Por A01..A09 usar solicitudes válidas y seis sesiones: sin permisos, solo histórico, solo CONSULTAR, solo CONFIGURAR, solo OPERAR y las tres capacidades. Afirmar autorización antes de efectos; un 400 por binding no acredita un 403.

Cruzar D10/D11 con ADM presente/ausente y ACL permitida/denegada, prioridad de grupo, versiones y bases/gabinetes distintos. Cubrir AC01..AC10 del prompt y vincular cada caso a RQ y evidencia, incluidos emisión/estados activos, revocación, idempotencia SQL y auditoría.

### D-09 — Reutilización E2E-R y E2E-A

Reutilizar run-scrum453-live.cjs: once casos E2E-01..11 y F-01 política/pausa, F-02 recuperación, F-03 almacenar/extraer/consultar. Extraer solo helpers necesarios y parametrizar autenticación/salida; no copiar el runner ni sobrescribir evidencia histórica. Tokens fabricados se conservan solo como modo focal identificado.

Para emisión real reutilizar src/auth.js/config.js/httpClient.js y scrum362RbacClaims.live.e2e.test.js; para asignación/revocación, helpers de run-scrum505-rbac-http.cjs/mysql.ps1. Cadena exigida: asignar mediante API RBAC -> login real -> llamada StorageProcessing -> persistencia/auditoría -> revocar -> nuevo login -> rechazo, en el mismo ámbito/fuente autorizativa. Un login externo y un fixture distinto no acreditan esta cadena.

Program.cs/HTTP/DB/proveedores reales, sin mocks/DI sustituida ni invocación manual de workers. Seguir 202 hasta estado durable con timeout; reiniciar solo host propio. Un orquestador SCRUM-509 puede componer helpers existentes para cubrir el gap inventariado.

### D-10 — E2E-D y evidencia con datos existentes

Aclaración del usuario: ampliar/acotar el contrato de backfill no forma parte de SCRUM-509. La propuesta de exigir una tarea Jira de backfill acotado como dependencia de este ticket queda retirada. Se valida la migración de permisos con el contrato existente; las limitaciones del entorno y los casos no aptos se registran con su resultado real, sin convertirlos en funcionalidades nuevas ni declararlos aprobados.

Reutilizar patrones de saneamiento/snapshots de run-scrum508-existing-data.cjs sin copiar cuentas, IDs, tabla ni permisos de Sidebar. Identificar cuentas/gabinete/documentos existentes mediante consultas reales y login normal; clones y fixtures no sustituyen esta evidencia.

Antes de comandos compartidos, entregar un plan revisable de ámbito, filas, límites y restauración y comprobar autorización concreta. Seleccionar casos existentes aptos para pausa/política/retry/backfill/resume; no fabricar estados de jobs ni disparar backfill masivo. Si no hay dato/credencial/permiso apto, bloquear ese caso y el cierre, conservando avances independientes.

Guardar por ejecución comando real, entradas/salidas HTTP efectivas saneadas (GET sin cuerpo), correlación, actor/ámbito, expected/observed, tiempos, commits/hashes, consultas y filas antes/después. Tablas: adm_permiso/perfil/usuario_perfil/perfil_permiso y auditoría RBAC; ra_docproc_storage_policy/policy_audit/admin_operation/intent/dispatch/backfill y jobs reales; ACL/cabinete. Confirmar nombres exactos contra esquema. JWT/password solo en memoria o redactados; no guardar texto privado. Capturar antes de limpiar; restaurar solo cambios propios y preservar auditoría.

### D-11 — Documentación y legibilidad

Aplicar DOC-01..08/radiografia-v1 en la carpeta SCRUM-509 de D-05. Entregar estructura ampliada 01..09, 04-Funciones-Resumen.md con rutas, inventario completo y cuatro diagramas canónicos. Clases con miembros/operaciones reales y once secuencias principales, una por verbo/ruta, incluyendo filtro/helpers/callbacks y ramas reales; visor con zoom y SVG/PNG inspeccionados.

Generar documentation-local.json (qualityPolicy radiografia-v1), diagram-contract.json y local-documentation.json; hashes/revisión semántica/visual vigentes. Documentar contratos JSON, errores, SQL y trazabilidad; enlazar antecedentes sin mezclar evidencias. Declarar E2E live solo con commands/inputs/outputs/database-before/database-after reales. Sin tareas documentales nuevas en CI.

LEG-01..08 en miembros productivos afectados: español con verbo/objeto, Async, XML sobre métodos públicos/privados/interfaces/constructores, summary/param/returns reales. Excepciones framework/dependencia/compatibilidad por miembro con evidencia; revisar consumidores antes de renombrar. Exigir codeReadabilityReview semántico por sourceHash vigente, sin renombrar histórico intacto.

### D-12 — Integración y entrega

Services cambia la guarda; API actualiza metadatos sobre ese contrato; Core integra SQL/tests/docs y los commits funcionales finales. Dependencias de proyecto intactas se fijan en el manifiesto final; DTOs/Models/Repository/Abstractions no requieren PR si no tienen diff.

Antes de probar APIs gestionadas: local-delivery development. Antes del cierre: local-delivery final, PR satélite fusionados y reconstrucción de siete SHA finales con full_reconstruct. La unidad de planificación no acredita backend implementado. Conservar aprobación OpenSpec y revisión arquitectónica explícitas del flujo; no exportar flags ni emitir aprobaciones por el usuario.

## Risks / Trade-offs

- [Titulares del permiso histórico pierden acceso] -> asignación explícita/corte coordinado; no OR permanente.
- [Token previo conserva capacidad revocada] -> vigencia documentada y prueba de nuevo login; sin promesa de revocación inmediata.
- [Cambiar el 403 o el lector documental] -> guarda en servicio y regresión HTTP/ACL.
- [Backfill interno/worker con reglas distintas] -> probar admisión, tipo de excepción vigente y worker sin HttpContext.
- [Falso E2E por JWT fabricado o fuentes distintas] -> probar cadena A completa y clasificar R/A/D por procedencia.
- [Datos existentes no aptos/autorizados] -> plan concreto, bloqueo explícito del caso y avance aislado independiente.
- [Norma estructural confundida con ejecución] -> evidencia de runtime separada de OpenSpec/DOC/LEG textuales.

## Migration Plan

1. Ejecutar preflight e inventario de consumidores/perfiles/datos; resolver faltantes antes del corte.
2. Preparar registro/asignaciones y rollback; verificar repetición en MySQL real de prueba.
3. Implementar Services y documentación API, manteniendo contratos e interfaces compatibles.
4. Entregar desarrollo local y ejecutar regresión, aceptación, E2E-R/A y E2E-D autorizado.
5. Publicar satélites con evidencia; fijar commits integrados y full_reconstruct de Core.
6. Entregar final local, integrar Core conforme al flujo y cerrar con evidencia vigente. Reversión coordinada según D-05.

## Operational Preconditions

Las cuentas, esquema/motores/versiones y filas aptas de datos existentes se verifican en ejecución; no son supuestos de aprobación. Este refinamiento no ejecuta SQL, cambios de permisos o procesamiento real. Esas precondiciones no cambian las capacidades ni los contratos decididos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/815

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | guardas granulares y pruebas focales aprobadas |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | metadatos y contrato HTTP Production compatibles |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | satélites integrados, siete SHA, E2E-R/A/D y ERR/LEG/DOC vigentes |
