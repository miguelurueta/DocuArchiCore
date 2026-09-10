## Why

El contexto documental de SCRUM-392 confunde el campo índice configurable `CAMPO_RADICADO=1` con la columna que relaciona documentos y radicados. En datos reales, los índices `NUMERORADICA` y `RECIBOCAJA` causan `500 GD_DOCUMENT_CONTEXT_UNEXPECTED`; la prueba dirigida demostró que `CONTABIL.ENLASE=2500496700021` devuelve correctamente el documento 15381.

## What Changes

- Separar `resolutionSource`, `sourceModule` y campo de relación documental.
- Resolver dinámicamente radicado/tipo/gabinete, usar `campoRadicado=ENLASE` por política y validar su existencia física.
- Impedir que `CAMPO_RADICADO=1` gobierne el filtro del listado.
- Mantener `resolutionSource` y `sourceModule` como parámetros independientes del contrato API.
- Mantener CONSULTA fail-closed, actualizar pruebas/E2E/documentación viva sin reescribir SCRUM-392 archivado.

## Capabilities

### New Capabilities
- `jira-scrum-404`: corrección trazable del campo canónico de relación documental.

### Modified Capabilities
- `jira-scrum-392`: precisa que `campoRadicado` del contexto/listado es `ENLASE`, no el índice funcional.

## Impact

- Repos: DocuArchi.Api, MiApp.Models, MiApp.DTOs, MiApp.Services, MiApp.Repository y DocuArchiCore. El POST incorpora `ResolutionSource`, `Tipo`, `IdRutaWorkflow` e `IdTareaWorkflow`.
- No requiere tablas, migración ni actualización masiva de metadata legacy.
- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-404
- Reglas: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Prompt: `Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-CORRECCION-CAMPO-RELACION-DOCUMENTAL-ENLASE.md`.
