## Why

Las nueve APIs administrativas de StorageProcessing exigen gd.manager.configuracion y quedan fuera de la delegación ADM del RBAC vigente. Un perfil administrativo no puede conceder por separado consulta, configuración y operación. SCRUM-509 integra esas capacidades manteniendo la lectura documental independiente.

## What Changes

- Exigir ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR, CONFIGURAR u OPERAR según la operación existente.
- Adaptar la guarda administrativa y la admisión interna de backfill sin cambiar workers, contratos JSON o persistencia de procesamiento.
- Registrar los tres permisos con SQL idempotente, asignaciones explícitas, verificación y rollback.
- Documentar la autorización en OpenAPI y ejecutar regresión, aceptación y E2E reutilizando SCRUM-453, login/RBAC y evidencia sobre datos existentes autorizados.
- Aplicar DOC-01..08/radiografia-v1, LEG-01..08 y ERR-01..08 en documentación propia de SCRUM-509.

## Capabilities

### New Capabilities

- storage-processing-administration-rbac: autorización granular y evidencia verificable de APIs de procesamiento ya implementadas. No añade endpoints.
- jira-scrum-509: entrada documental de trazabilidad requerida por el publicador opsxj; remite a la especificación funcional anterior y a RQ-24/D-12.

### Modified Capabilities

- None. Se conserva la especificación histórica jira-scrum-453 y se enlaza como antecedente.

## Impact

- MiApp.Services: constantes de capacidades y guardas existentes de administración/backfill.
- DocuArchi.Api: XML/OpenAPI de permisos de las nueve acciones, manteniendo la frontera HTTP.
- DocuArchiCore: SQL, tests, runners reutilizados, documentación e integración final.
- MiApp.DTOs, MiApp.Models, MiApp.Repository y Abstractions: dependencias existentes sin cambios productivos previstos; no abrir PR vacíos.
- Referencias: openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md.
- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-509. PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/815.
- Fuente autorizada: Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/07-autorizacion-administrativa-rbac-storage.md.
- Exclusiones: React, nuevas APIs, cambios de DTO/tablas de procesamiento, relajación global de RBAC, revocación global de JWT y escrituras operativas sin alcance autorizado.

## Aclaración de alcance del responsable

Aclaración del usuario: ampliar/acotar el contrato de backfill no forma parte de SCRUM-509. La propuesta de exigir una tarea Jira de backfill acotado como dependencia de este ticket queda retirada. Se valida la migración de permisos con el contrato existente; las limitaciones del entorno y los casos no aptos se registran con su resultado real, sin convertirlos en funcionalidades nuevas ni declararlos aprobados.
