## Why

Los flujos documentales registran y comparan nombres de modulo con valores dispersos: `DA_CONSULTA_LIBRE`, `GD_PRODUCCION`, `Produccion`, `Workflow`, `WORKFLOW`, `RADICACION` y otros aliases. Esto contamina `logdocuarchi.MODULO_REGISTRO`, dificulta reportes e indices, y puede romper reglas de eliminacion si se renombran modulos sin conservar la semantica legacy.

SCRUM-243 consolida una fuente unica para nombres de modulo, manteniendo compatibilidad hacia atras y evitando cambios de contratos HTTP, AppResponses, codigos de error o datos historicos.

## What Changes

- Crear `AuditModuleCatalog` como autoridad unica de normalizacion.
- Definir modulos oficiales: `DOCUARCHI`, `WORKFLOW`, `PRODUCCION`, `RADICACION`.
- Aceptar aliases legacy y persistir siempre el modulo oficial.
- Actualizar Delete para que `DOCUARCHI` conserve la semantica actual de `DA_CONSULTA_LIBRE` y `PRODUCCION` conserve la semantica actual de `GD_PRODUCCION`.
- Proteger la persistencia central de `logdocuarchi` normalizando `MODULO_REGISTRO` antes del insert.
- Eliminar texto libre efectivo en reemplazo PDF y normalizar radicacion.
- Actualizar pruebas y documentacion tecnica del catalogo, matrices y riesgos.

## Non-Goals

- No migrar datos historicos de `logdocuarchi`.
- No cambiar endpoints, query params, AppResponses ni codigos de error.
- No relajar permisos ni redisenar reglas de SCRUM-238.
- No introducir SQL manual ni cambios de estructura de tabla.

## Capabilities

### New Capabilities
- `jira-scrum-243`: Catalogo centralizado de modulos de auditoria y source module.

### Modified Capabilities
- Delete StorageEngineV2 source-module normalization.
- `logdocuarchi` audit module persistence.
- Workflow storage audit log.
- Reemplazo PDF audit module handling.
- Radicacion module logging normalization.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-243
- OpenSpec change path: `openspec/changes/scrum-243-implementa-catalogo-centraliado-modulos/`
- Impacted repos: `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, `DocuArchi.Api`, `DocuArchiCore`.
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
