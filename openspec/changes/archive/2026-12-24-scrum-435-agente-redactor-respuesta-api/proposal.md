## Why

SCRUM-431 expuso metadata de solicitud y SCRUM-434 implementó un lector interno preparado. El POST existente aún responde PREPARED_CONTEXT_NOT_INTEGRATED y no entrega ese texto a la tool.

## What Changes

Completar el mismo endpoint con un orquestador que consume el lector preparado sin ciclo DI. Extender aditivamente DTOs con versión propia de solicitud, controles de salida y cobertura exclusiva autorizada. Reutilizar frontera y catálogo de errores con evidencia HTTP/Production por ERR-01..08. Sin extracción online ni cambios de esquema.

## Capabilities

### New Capabilities
- jira-scrum-435: Integración HTTP del contexto documental preparado de solicitud.

## Impact

Código en MiApp.DTOs, MiApp.Services, DocuArchi.Api y pruebas/runner/docs en DocuArchiCore. Repository/Models solo contexto histórico. Reutilizar E2E431/433/434 y datos reales. CI propio en cada repo con código y reconstrucción final de Core. Documentación propia en Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-435-api-contexto-documental-preparado, enlazada a431..434.

Contexto multirepo regenerado: openspec/context/multi-repo-context.md. Rutas de traspaso y commits en la documentacion propia.
