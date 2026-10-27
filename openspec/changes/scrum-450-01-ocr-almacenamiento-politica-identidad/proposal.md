## Why

SCRUM-450 establece política, identidad y persistencia para integrar almacenamiento con DocumentProcessing/OCR. El resolver actual selecciona un archivo principal; las opciones técnicas no equivalen a política dinámica por gabinete ni intención durable autorizada.

## What Changes

- Modelos/repositorios internos de política/auditoría, intención, manifiesto completo y vínculos de extracción.
- Estados, herencia/pausa, deduplicación, retención y migraciones baseline MySQL 5.1.
- Contratos HTTP futuros documentados, sin endpoints ni activación de OCR.
- Procesamiento por gabinete sin filtro de usuario; aislamiento técnico mediante scope estable de base configurado en servidor. Contratos operativos futuros de retry/backfill/seguimiento incluidos.

## Capabilities

### New Capabilities
- jira-scrum-450: Política e identidad versionada de procesamiento documental de almacenamiento.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-450.
- DocuArchiCore: coordinación, SQL, documentación, pruebas y evidencias.
- MiApp.Models: modelos internos.
- MiApp.Repository: persistencia DapperCrudEngine/QueryOptions.
- MiApp.Services: política, estados y cálculos internos.
- DocuArchi.Api: DI modular prevista, ningún controller nuevo.
- MiApp.DTOs y DocuArchiCore.Abstractions: sin cambios previstos.
- Contexto regenerado: openspec/context/multi-repo-context.md.
- Reglas: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md.
- Documentación propia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/.
