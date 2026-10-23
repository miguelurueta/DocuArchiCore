# Cierre de opsxj-jira-batch

Fecha: 2026-10-23. Las 14 tareas están completas. Esquema: spec-driven.

- Implementación integrada en [PR #728](https://github.com/miguelurueta/DocuArchiCore/pull/728).
- Commit implementado: `3c044daebb4329753a73c6b362ba0703ffc15ddf`.
- Merge en main: `72f845f601cee485b62a78297da8781802edcd1d`.
- Suite completa local de opsxj aprobada, incluidas 37 pruebas batch.
- Adopción real de SCRUM-456 aplicada y verificada; introducción, contrato OCR y demás campos consultados conservados. Ver [evidencia](live-plan-verification.md).
- Actions no ejecutó los trabajos del PR por facturación/límite de gasto de la cuenta. No hay PASS remoto; las anotaciones de las ejecuciones 39971677947 y 39971677978 y el PR documentan esa limitación.
- Especificación sincronizada en [jira-prompt-batch](../../../specs/jira-prompt-batch/spec.md), con validación estricta satisfactoria.

El cierre mueve documentación, corrige enlaces y publica la especificación principal. No modifica runtime ni otros tickets Jira. Se conserva la revisión original con sus hashes de checkout; las rutas de documentos trasladados se actualizan sin reemplazar hashes históricos. La evidencia histórica se refiere al estado revisado antes del archivo.

Limitaciones vigentes: un único workspace publicador, ausencia de compare-and-swap remoto y creación masiva aún no probada en producción. Conservar `.opsxj/jira-batch` para el mapping y recuperación de publicaciones; esos archivos locales no se incluyen en Git.
