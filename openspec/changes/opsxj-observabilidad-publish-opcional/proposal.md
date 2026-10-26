## Why

La captura por prompt exige activación y trabajo manual del agente. El usuario requiere una opción del comando publish para obtener automáticamente evidencia que permita decidir las mejoras de estabilización.

## What Changes

- Añadir `-MeasurePublish` a `orchestrate:publish`, desactivada por defecto, incluyendo los modos normal, Resume y AutoMerge.
- Capturar fases y hechos remotos ya observados, decisiones del gate y resultado de la invocación, con tiempo monotónico, identidad y cobertura.
- Generar JSON y Markdown locales ignorados; sin nuevas consultas remotas, reejecuciones, commits ni cambios de visibilidad por medir.
- Aislar errores del observador y conservar las salidas y decisiones originales, especialmente Output json.
- Añadir pruebas de compatibilidad y documentación técnica propia por change, pendiente de asignación de SCRUM. No se crea Jira por inferencia.

Ampliación solicitada el 2026-10-26: consolidar las sesiones por SCRUM y añadir `-MeasurePublishCi` (implica medición) para consultar en lectura el historial de CI, incluidos intentos anteriores y runs de commits previos de los PR. La garantía de cero consultas adicionales se conserva para `-MeasurePublish`; la opción CI declara número de consultas, cobertura parcial y límites. Documentación separada en `Docs/Architecture/Opsxj/Core/SCRUM-PENDIENTE-Consolidacion-Publish-CI/`, enlazada a la implementación previa. ERR-01..08 no aplica: no se construyen ni modifican APIs de producto ni su manejo de errores.

## Capabilities

### New Capabilities

- `opsxj-publish-observability`: medición opcional integrada a publish para diagnosticar tiempos y bloqueos con evidencia disponible.

### Modified Capabilities

Ninguna: no se cambian los criterios de checks, gates, dependencias, merge ni capacidad.

## Impact

- Repositorio afectado: DocuArchiCore (`Tools/jira-open`, pruebas y documentación).
- No cambios en repositorios satélite, APIs, React, SQL, branch protection o workflows de GitHub.
- Evolución aditiva del paquete documental `opsxj-medicion-linea-base-no-invasiva`; se conserva como observador manual alternativo, sin reescribir su evidencia histórica.
