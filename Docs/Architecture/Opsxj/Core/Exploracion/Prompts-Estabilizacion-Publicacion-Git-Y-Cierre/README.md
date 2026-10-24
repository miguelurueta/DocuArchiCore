# Prompts de implementación: publicación Git y cierre OPSXJ

Fecha: 2026-10-24. Estado: prompts preparados; implementación pendiente. SCRUM de ejecución: por determinar.

Base: [exploración registrada](../EXPLORACION-ESTABILIZACION-PUBLICACION-GIT-Y-CIERRE-OPSXJ.md). Este paquete no modifica el diseño ni las tareas de un cambio OpenSpec existente, ni crea un ticket. La mejora pertenece al tooling OPSXJ; SCRUM-416 es evidencia histórica y permanece cerrado.

Antes de introducir las mejoras, puede acompañarse el próximo flujo actual con el [prompt de captura de línea base](../Medicion-Linea-Base-OPSXJ/PROMPT-CAPTURA-LINEA-BASE-OPSXJ.md). Es observación documental implementada por un cambio OpenSpec separado; no ejecuta estas etapas ni demuestra ahorro por sí sola.

## Orden y dependencias

| Prompt | Entregable principal | Dependencia |
|---|---|---|
| [00-Alinear-Alcance-Y-Decisiones](00-Alinear-Alcance-Y-Decisiones.md) | Baseline, solapamientos, decisiones y trazabilidad al SCRUM elegido | Inicio |
| [01-Corregir-Evaluacion-De-Checks](01-Corregir-Evaluacion-De-Checks.md) | Evaluación coherente de checks obligatorios y omisiones justificadas | 00; puede ser el primer corte independiente |
| [02-Separar-Observaciones-Del-Estado-Versionado](02-Separar-Observaciones-Del-Estado-Versionado.md) | Consulta y reintentos sin commits operativos repetidos | 00 y evaluación de 01 |
| [03-Reutilizar-Validacion-Por-Identidad](03-Reutilizar-Validacion-Por-Identidad.md) | Reutilización compatible con la unidad inmutable existente | 00–02 |
| [04-Coordinar-Capacidad-Y-Ventana-Temporal](04-Coordinar-Capacidad-Y-Ventana-Temporal.md) | Ejecución y recuperación según estrategia de capacidad aprobada | Decisión específica de 00; no bloquea por sí sola 01 |
| [05-Consolidar-Archivo-Y-Cierre-Jira](05-Consolidar-Archivo-Y-Cierre-Jira.md) | Captura final de hechos y cierre idempotente | 01–03; integrar 04 si está en el alcance aprobado |
| [06-Validar-Flujo-Completo-Y-Documentar](06-Validar-Flujo-Completo-Y-Documentar.md) | Regresión, ensayo real autorizado, evidencia y documentación propia | Etapas incluidas en el alcance aprobado |

No ejecutar los prompts como cambios independientes concurrentes sobre `opsxj.ps1`. Cada etapa debe recibir los commits, decisiones y evidencia de la anterior. No asumir que una etapa está terminada por existir su prompt.

## Instrucciones comunes para el agente ejecutor

1. Leer este README, la exploración, `AGENTS.md` y los artefactos vigentes del SCRUM indicado por el usuario. Inspeccionar el estado de Git y conservar los cambios ajenos. Verificar rutas y funciones contra el código actual.
2. Usar los mecanismos actuales de plan, manifest, attestation, evaluación y suites de pruebas. No construir un segundo orquestador, clasificador o almacén sin justificar que lo existente no cubre la necesidad.
3. El diseño y las especificaciones de esta mejora aún deben formalizarse. Con el SCRUM identificado, preparar/refinar los artefactos del alcance autorizado antes de aplicar código, siguiendo los gates vigentes. No inventar aprobaciones ni marcar tareas implementadas por crear documentos.
4. Conciliar `opsxj-validation-unit-hardening` con este alcance. No ejecutar sus 27 tareas completas por asociación. Conservar contratos/flags vigentes salvo cambio explícitamente aprobado.
5. Si falta una decisión que afecta una etapa, describir sus alternativas y dejar pendiente esa parte; continuar el trabajo independiente autorizado. No solicitar de nuevo decisiones o permisos ya resueltos en la sesión.
6. Estos archivos son instrucciones para una implementación futura. Su creación no autoriza comandos remotos, cambios de visibilidad, merge, ejecución de workflows ni cierre Jira. Durante su ejecución, usar la autorización efectiva de la sesión y los gates del flujo; no inferir una autorización futura del caso histórico SCRUM-416.
7. No modificar APIs, React, SQL, código de producto, runners, branch protection ni migrar a monorepo dentro de este alcance. ERR-01..08 de APIs no se declaran cumplidos por modificar este tooling; si apareciera una necesidad de cambiar una API, tratarla como ampliación separada.
8. Conservar el diagnóstico de los fallos del tooling con operación, repositorio, PR, SHA, runId, código y acción disponibles. Diferenciar capacidad, red, validación, identidad y merge. No exponer tokens, cabeceras ni configuración privada, ni convertir fallos en PASS.
9. Documentar la implementación en `Docs/Architecture/Opsxj/Core/<SCRUM>-estabilizacion-publicacion-git-y-cierre/`, reemplazando `<SCRUM>` por el ticket real. Enlazar esta exploración; no acumular la implementación nueva dentro de SCRUM-416.
10. Entregar por etapa: archivos y contratos cambiados, decisiones, pruebas ejecutadas con resultados reales, riesgos, tareas pendientes y commits cuando corresponda. No usar inventario de pruebas, build o mocks como evidencia de ensayo remoto.

## Trazabilidad mínima

| Exploración | Prompts | Verificación |
|---|---|---|
| H-01 / E-01 | 01 | QA-01, QA-02, QA-03, QA-10 |
| H-02, H-03 / E-02 | 02 | QA-04, QA-06, QA-11 |
| H-04 / E-03 | 03 | QA-02, QA-05, QA-10 |
| H-05 / E-04 | 04 | QA-06, QA-07 |
| H-06, H-07 / E-05 | 05 | QA-08, QA-09, QA-11 |
| Todos los requisitos aprobados | 06 | QA-01..QA-11 según aplicabilidad explícita |

Los rangos de esfuerzo y ahorro de la exploración son estimaciones no medidas; no son criterios de PASS ni compromisos de duración.
