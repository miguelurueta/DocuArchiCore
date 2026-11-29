## Context

SCRUM-453 — fase04 políticas/consulta autorizada. Prerrequisito SCRUM-452 entregado. Estado: diseño refinado; implementación pendiente. Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-453. PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/800.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
openspec/context/OPSXJ_BACKEND_RULES.md; openspec/context/multi-repo-context.md; Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08); Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08); Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).

Fuentes: Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/{00-contrato-comun,04-api-politicas-consulta-autorizada}.md y Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/Orden-Consolidado-Tickets-Jira-OCR-Contextos-Agente-Redactor.md. Código inspeccionado y brechas: refinement.md.

## Decisiones

### D-01 — Capas, contratos y rutas

API nueva aditiva: Controller → Service/UseCase → Repository. DTOs públicos en MiApp.DTOs; modelos internos en MiApp.Models; SQL solo en MiApp.Repository con IDapperCrudEngine/QueryOptions parametrizados. Interfaces junto a implementación; mapping según convención del módulo. DI en extensión modular DocumentProcessing, no registros dispersos en Program.cs. Rutas confirmadas por prompt/código: Controllers, DTOs, Models, Service y Repositorio, seguidos de DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud. No mover piezas históricas. Preservar jobs y almacenamiento; revisar consumidores React existentes sin implementar frontend. Núcleo sin dependencia de AgentContext/Solicitud.

### D-02 — Política y administración

Autenticación y gd.manager.configuracion en todas las rutas administrativas. Alias/scope y UsuarioIdInt se resuelven desde sesión/configuración de servidor. Gabinete opcional solo en política/pausa; ausente significa base. Reutilizar IStorageProcessingPolicyRepository.SaveAsync: revisión esperada y auditoría antes/después en una transacción; 409 no escribe una auditoría ficticia. Validar perfil/motor y límites mediante resolvedores existentes. Habilitación y pausa son independientes. Desactivar no borra texto ni revoca lectura; no reescribir snapshots históricos.

### D-03 — Operaciones durables

Reutilizar backfill, checkpoint, leases y dispatcher de SCRUM-452. Mantener 202 con operationId opaco, statusUrl y Location. Falta idempotencia durable uniforme de retry/resume: añadir registro administrativo de comandos, sin duplicar el worker ni el checkpoint del backfill. Clave por scope + gabinete + tipo + objetivo + idempotencyKey; comparar payload canónico. Replay equivalente devuelve operación original aun si avanzó la revisión; payload distinto da 409. Retry registra comando y transición de intención en una transacción; solo failed recuperable, versión/confirmación vigentes y sin lease activo. No reintentar completed/cancelled/obsolete ni crear jobs desde HTTP. La pausa conserva operación pausada. Sin Task.Run, cola en memoria ni worker nuevo.

### D-04 — Autorización documental vigente

Resolver lectura desde IdUsuarioDa; no confundirlo con actor administrativo UsuarioIdInt. Gabinete canónico desde metadatos de servidor. Referencia real: IAgentContextEvidenceRepository.CanReadAsync comprueba grupo con precedencia cuando hay fila, usuario cuando no hay fila de grupo, CONSULTA_IMAGEN=1 y documento existente; ambigüedad deniega. Extraer/reutilizar autorización común sin depender del módulo AgentContext; probar regresión del adaptador histórico. La política OCR y el índice no autorizan. Revalidar permisos persistidos por petición y antes de entregar contenido, sin cachear concesiones. Componer ACL más fina del origen consumidor antes de contar/ordenar/paginar cuando exista; no asumir que identidad técnica o existencia física prueban permiso. Contexto no acreditado se deniega. La consulta genérica no concede permisos de WF/RA/Solicitud.

### D-05 — Vigencia y consultas acotadas

GET usa versión del conjunto confirmado y enlaces exactos. No confiar solo en IsCurrentAsync: actualmente permite lectura cuando integración está apagada y puede escribir obsolete. Usar validación pura del manifiesto, existente documento y conjunto; lectura no crea jobs ni modifica intenciones. Verificar vigencia incluso con OCR deshabilitado. Búsqueda literal en fragmentos OCR/Office con SQL parametrizado MySQL 5.1, sin FULLTEXT/vectores; escapar %, _ y carácter de escape. Gabinete obligatorio, query 3..200 caracteres, page >=1, pageSize 1..100 (default25), snippet <=320. Presupuesto inicial configurable: 200 documentos candidatos y 10000 fragmentos. Exceso: 400 controlado sin resultados ni conteos parciales; no truncar silenciosamente universo. La selección de candidatos no es una página pública: autorización y vigencia sobre el conjunto completo dentro del presupuesto, después total/orden/página. Orden estable documento/archivo/fragmento. Validar duración y límites con DB/archivos reales antes de publicar; estas cifras son restricciones de diseño, no resultados medidos.

### D-06 — Errores y observabilidad

Usar [ApiController], [Authorize], AppResponses<T>, OpenAPI y catálogo/factory existente. ERR-01..08 aplican a nuevas APIs y productores internos: errors[].Code/UserMessage, meta.RequestId y diagnóstico aditivo Stage/Operation/TechnicalCode/TechnicalDetail. Reutilizar StorageErrorResponseFactory.KnownCause y Sanitizacion. Preservar causas Dapper incluso sin excepción; separar rollback secundario del fallo principal. Sanitizar antes de truncar. Prohibido publicar/registrar ex.Message crudo, ex.ToString, SQL, secretos, paths o contenido documental. Logs correlacionados: requestId/stage/operation/errorCode/metaStatus/durationMs y actor cuando resuelto. Production conserva diagnóstico seguro. Probar serializador/status y regresión de consumidores; no imponer envelope nuevo global al middleware de autenticación.

### D-07 — Verificación y documentación

Pruebas focales, HTTP serializado en Production, integración MySQL5.1/archivos reales y E2E guardar → worker OCR/Office → consulta autorizada. Ampliar runner vivo452 con proveedores reales, documentos de prueba y base aislada eliminada al finalizar. Probar revocación, aislamiento, cambio de versión y lectura con OCR apagado. No declarar certificada consulta453 por el baseline452. Documentación propia 01..09 y cuatro diagramas canónicos bajo Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/. Aplicar DOC-01..08 localmente, sin añadir CI. LEG-01..08: nombres descriptivos en español con Async, XML útil sobre métodos/interfaces/constructores, parámetros reales/retorno y revisión semántica por miembro/hash; justificar compatibilidad, sin renombrado histórico general. Registrar evidencia ejecutada ERR/LEG/DOC y commits en architecture-review.json antes de publicar.

### D-08 — Entrega y visibilidad

Trabajar en checkouts principales sin worktree nuevo. Mantener privados los siete repos hasta ventana pública de CI/merge final autorizada por el usuario; usar comando existente y restaurar/verificar privacidad al acabar. Actions usa github.token; no subir credencial local de gh. Entrega local obligatoria, merge manual, sin activar OCR productivo automáticamente. PR800 en borrador hasta completar implementación y revisiones.

### D-09 — Cobertura E2E por endpoint aprobada

Cada uno de los 11 endpoints tendrá caso E2E trazable, agrupado en tres flujos que comparten fixtures: política/herencia/pausa (3), intenciones/recuperación/backfill/operaciones (6) y almacenamiento → extracción OCR/Office → texto/búsqueda autorizados (2). Matriz canónica: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Pruebas/Matriz-E2E.md, casos E2E-01..11. API Production, MySQL, almacenamiento, autenticación y proveedores reales; fixtures aislados y cleanup. Cada caso conserva resultado y evidencia propios. Los tres flujos y los 11 casos deben ejecutarse y aprobarse antes del cierre; skipped o sin evidencia no cuenta como cobertura. Aprobación del usuario de la estrategia, no de pruebas aún pendientes. Mantener pruebas focales de errores/seguridad además del E2E, sin agregar jobs de CI.

## Contratos HTTP

Prefijo /api/document-processing/storage. Todas las operaciones administrativas usan el permiso D-02; consultas textuales usan D-04. No aceptar alias, SQL, tabla, path ni tenant arbitrarios.

| Verbo/ruta relativa | Request | Resultado |
|---|---|---|
| GET /policy | gabinete opcional | 200 política efectiva, revisión y límites |
| PUT /policy | gabinete opcional, mode/profileKey/límites/expectedRevision | 200 política y revisión nueva |
| PUT /pause | gabinete opcional, paused/expectedRevision | 200 pausa y revisión |
| GET /intents | gabinete, documentId/status opcionales, page/pageSize | 200 items/page/pageSize/total |
| GET /intents/{intentId} | ámbito autenticado | 200 intención segura, sin snapshots/paths |
| POST /intents/{intentId}/retry | expectedRevision/idempotencyKey | 202 operación/Location |
| POST /backfills | gabinete/idempotencyKey/batchSize1..100 | 202 operación/Location |
| GET /operations/{operationId} | ID opaco y ámbito autenticado | 200 kind/status/gabinete/contadores/checkpoint opaco/revisión/fechas |
| POST /operations/{operationId}/resume | expectedRevision/idempotencyKey | 202; solo recuperable |
| GET /documents/{documentId}/text | gabinete, page/pageSize, fileId opcional | 200 disponibilidad/versión/fragmentos seguros |
| GET /search | gabinete/query/page/pageSize/documentId opcional | 200 total exacto e items autorizados vigentes |

Las nueve rutas administrativas provienen del contrato de fase450; las dos de lectura se concretan aquí dentro del alcance fase04. No solapan jobs. pageSize default25/max100. HTTP nuevo: 400 validación/presupuesto; 401 autenticación; 403 permiso administrativo; 404 recurso no visible; 409 revisión/estado/idempotencia; 500 fallo sanitizado. Middleware de autenticación conserva contrato vigente, a comprobar en pruebas. Texto: identidad pública, gabinete autorizado, versión, referencia de fragmento/archivo lógico/página conocida y extracto limitado; sin ruta ni URL interna. Abrir original mediante visualización autorizada existente.

Disponibilidad: pending, excluded, processing, ready, partial, failed, unsupported, obsolete. Documento invisible:404; documento visible sin extracción:pending/excluded justificado, nunca cero coincidencias procesadas. Un trabajo fallido no cambia retroactivamente éxito del guardado.

## Persistencia administrativa adicional

Propuesta D-03 antes de crear modelos: ra_docproc_storage_admin_operation, InnoDB/MySQL5.1. Campos: id BIGINT UNSIGNED PK; operation_id CHAR(32) ASCII UNIQUE; operation_key CHAR(64) ASCII UNIQUE; canonical_request LONGTEXT; scope_key VARCHAR(120); cabinet VARCHAR(80); kind VARCHAR(20) ASCII; target_id/backfill_id BIGINT UNSIGNED NULL; expected_revision BIGINT UNSIGNED; status VARCHAR(20) ASCII; actor_id INT; request_id VARCHAR(120); created_at DATETIME; updated_at DATETIME NULL. Índice scope/cabinet/id. No duplicar checkpoint del backfill. Migración aditiva con preflight/verificación/rollback de aplicación conservador; si se encuentra estructura equivalente, documentar reutilización antes de sustituir decisión. No desplegar sobre base productiva durante pruebas.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore #800

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | modelos aditivos y regresión |
| 2 | MiApp.DTOs | implementation | repo_build | none | contrato HTTP/JSON aditivo |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | SQL MySQL5.1/idempotencia |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.DTOs, MiApp.Repository | permisos/vigencia antes de paginar |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | HTTP Production/ERR y DI |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | reconstrucción/E2E real/ERR-LEG-DOC/entrega local |

Productores antes de consumidores; contratos aditivos. Reconstrucción final con commits reales de los cinco satélites más coordinador; sin referencias flotantes como evidencia. No confundir repo_build con full_reconstruct.
