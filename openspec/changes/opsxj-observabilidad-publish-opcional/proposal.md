## Why

La captura por prompt exige activación y trabajo manual del agente. El usuario requiere una opción del comando publish para obtener automáticamente evidencia que permita decidir las mejoras de estabilización.

## What Changes

- Añadir `-MeasurePublish` a `orchestrate:publish`, desactivada por defecto, incluyendo los modos normal, Resume y AutoMerge.
- Capturar fases y hechos remotos ya observados, decisiones del gate y resultado de la invocación, con tiempo monotónico, identidad y cobertura.
- Generar JSON y Markdown locales ignorados; sin nuevas consultas remotas, reejecuciones, commits ni cambios de visibilidad por medir.
- Aislar errores del observador y conservar las salidas y decisiones originales, especialmente Output json.
- Añadir pruebas de compatibilidad y documentación técnica propia por change, pendiente de asignación de SCRUM. No se crea Jira por inferencia.

## Capabilities

### New Capabilities

- `opsxj-publish-observability`: medición opcional integrada a publish para diagnosticar tiempos y bloqueos con evidencia disponible.

### Modified Capabilities

Ninguna: no se cambian los criterios de checks, gates, dependencias, merge ni capacidad.

## Impact

- Repositorio afectado: DocuArchiCore (`Tools/jira-open`, pruebas y documentación).
- No cambios en repositorios satélite, APIs, React, SQL, branch protection o workflows de GitHub.
- Evolución aditiva del paquete documental `opsxj-medicion-linea-base-no-invasiva`; se conserva como observador manual alternativo, sin reescribir su evidencia histórica.
