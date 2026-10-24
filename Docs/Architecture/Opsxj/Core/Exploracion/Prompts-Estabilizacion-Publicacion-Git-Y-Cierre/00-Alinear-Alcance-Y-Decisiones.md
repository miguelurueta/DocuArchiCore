# Prompt 00 — Alinear alcance y decisiones

Actúa como arquitecto de tooling OPSXJ. Prepara la implementación acotada de estabilización de publicación Git y cierre para el SCRUM indicado por el usuario. Lee primero el [README común](README.md) y la [exploración](../EXPLORACION-ESTABILIZACION-PUBLICACION-GIT-Y-CIERRE-OPSXJ.md).

## Trabajo requerido

1. Identifica el ticket/cambio autorizado. Si no está identificado, entrega el análisis y solicita únicamente esa identificación antes de cambiar artefactos de otro SCRUM. No reabras SCRUM-416 ni crees un ticket por inferencia.
2. Registra baseline local, ramas, HEADs, cambios ajenos y funciones vigentes: `Get-OrchestrationCheckSummary`, consulta `Invoke-OrchestratePublishResume`, recorrido `Invoke-OrchestratePublishResumeLegacyMutable`, `Invoke-OrchestratePublish`, preparación/ejecución de archivo y restauración de visibilidad. No escribas ni limpies checkouts ajenos.
3. Contrasta el cambio activo `openspec/changes/opsxj-validation-unit-hardening/` con el código real. Clasifica cada solapamiento como ya implementado, parcial, pendiente o incompatible. Las casillas sin marcar no prueban ausencia de código. Compara además los contratos vigentes de plan, attestation y estado.
4. Reproduce con fixtures existentes el rechazo de jobs opcionales omitidos; captura entrada, plan, salida esperada y salida actual. Identifica qué camino pasa `ValidationMode` y los checks obligatorios, y cuál omite esa información.
5. Propón decisiones identificadas D-XX y requisitos RQ-XX para el alcance elegido, trazables a H-01..H-07, E-01..E-05 y QA-01..QA-11. Separa el arreglo focal de checks del cambio de almacenamiento, capacidad y cierre.
6. Resuelve o registra como pendiente la estrategia de capacidad: mantener la opción temporal autorizable o adoptar la alternativa privada del hardening previo. No retires flags, introduzcas waiver ni contrates/configures capacidad por inferencia.
7. Define antes de implementar E-02 dónde viven las observaciones, cómo se recuperan sin caché y cómo se leen estados anteriores. Antes de E-04, define recuperación de visibilidad tras cierre abrupto y ejecución concurrente.
8. Formaliza propuesta, diseño, especificaciones y tareas atómicas del SCRUM seleccionado según el flujo vigente. Cada tarea debe indicar área/archivo, origen D/RQ, complejidad y verificación observable. Mantén separadas tareas terminales que solo pueden completarse después del merge/archivo real.

## Archivos a inspeccionar

- `Tools/jira-open/opsxj.ps1`, `ci-validation-plan.ps1`, `validation-gate.ps1`, `multirepo-contracts.ps1`, `repo-visibility.ps1`.
- `.github/workflows/multirepo-backend-build.yml` y `reusable-multirepo-backend-build.yml`.
- Suites existentes de publicación, estado, archivo, visibilidad y contratos; evidencia de cierre de SCRUM-416.

## Entrega y aceptación

Entrega una matriz de decisiones con evidencia de código, alcance por etapa, contratos que se preservan, alternativas pendientes y tareas ejecutables. Indica exactamente qué se puede implementar sin esperar las decisiones de otras etapas. La mejora focal de checks no debe quedar bloqueada por una discusión independiente de runners.

Esta etapa es de alineación y diseño: no modifica el flujo ejecutable, no publica y no declara aprobado un diseño pendiente de los gates aplicables. Si existe autorización previa suficiente para continuar con una etapa concreta, úsala sin pedir una confirmación redundante.
