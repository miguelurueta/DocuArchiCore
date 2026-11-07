## Why

SCRUM-490 corrige la confusión entre clasificación tipo_tramite y clave concreta del trámite en el contexto documental de Radicación. La toma omite además la dirección persistida y el alta documental no publica un contexto tipado autoritativo.

## What Changes

- Corregir ContextoDocumental.IdTipoTramite en estado-activo y toma con la FK concreta persistida.
- Completar dirección persistida en toma y contexto tipado confirmado en el alta documental de modalidades backend 2/3.
- Compartir el mapeo de las tres entradas y preservar rutas, autenticación, casing, clasificación e identidades de otros dominios.
- Preservar Workflow directo (modalidad 1) y su manejo existente de fallo parcial mediante regresión. No exigir contexto RADICACION ni agregar recuperación nueva en ese recorrido.
- Documentar contrato, consumidores y pruebas en carpeta propia SCRUM-490; React se revisa sin cambios y su adecuación pertenece a FE-01.
- Completar focalmente Code/UserMessage, diagnóstico y correlación del rechazo de flujo sin actividad inicial descubierto en la matriz operativa, conservando HTTP 400 y message.

## Capabilities

### New Capabilities
- jira-scrum-490: Contrato documental coherente de alta documental, toma y recuperación autorizada.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-490
- Implementación: MiApp.DTOs, MiApp.Repository, MiApp.Services y catch focal del alta en DocuArchi.Api; pruebas y documentación en DocuArchiCore.
- Contexto: MiApp.Models, DocuArchiCore.Abstractions y React. No se requieren nuevas tablas, Controllers ni registros DI.
- Fuentes: openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md.
- Normas: AGENTS.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).
- Validación: backend-architecture-review, HTTP Production, regresión, MySQL sintético y E2E operativa sólo con fixture autorizado. No hay nuevas tareas CI ni aceptación UI inferida.
