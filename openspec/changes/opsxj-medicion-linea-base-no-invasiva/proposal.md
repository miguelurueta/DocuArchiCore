## Why

La exploración de estabilización de publicación OPSXJ identifica repeticiones, pero no dispone de una línea base completa y comparable. Se necesita un prompt de observación para acompañar el próximo flujo autorizado, conservar evidencia de tiempos y decisiones y distinguir trabajo del tooling, CI, colas y espera humana.

## What Changes

- Incorporar un prompt de medición pasiva y plantillas de sesión/eventos/resumen, enlazados desde la exploración y el paquete de prompts existentes.
- Definir lectura de logs/timings ya existentes, identidad de repositorio/PR/SHA/run/intento, datos ausentes, métricas y controles de conservación del flujo.
- Guardar las capturas de ejecución en una ruta ignorada y verificada antes de escribir, sin añadir commits ni workflows para medir.
- Validar los artefactos y su alcance documental; el ensayo real queda para el próximo SCRUM autorizado, sin inventar resultados de rendimiento.

## Capabilities

### New Capabilities

- `opsxj-passive-baseline-capture`: protocolo ejecutable por un agente para observar un flujo OPSXJ autorizado con evidencia atribuible y sin mutaciones de medición en el flujo.

### Modified Capabilities

Ninguna. No se cambia el comportamiento ejecutable de publicación, evaluación de checks, capacidad, archivo o cierre Jira.

## Impact

- Repositorio afectado: `DocuArchiCore`, exclusivamente OpenSpec y documentación bajo `Docs/Architecture/Opsxj/Core/Exploracion`.
- No code changes in executor repositories. Sin modificaciones de `Tools`, workflows, paquetes, APIs, React, SQL, configuración o protecciones.
- No se crea Jira, no se reabre SCRUM-416, no se ejecuta ni publica un flujo real en este cambio.
- Compatible con la estabilización propuesta y con `opsxj-validation-unit-hardening`: mide el estado actual y no decide sus alternativas de arquitectura/capacidad.
