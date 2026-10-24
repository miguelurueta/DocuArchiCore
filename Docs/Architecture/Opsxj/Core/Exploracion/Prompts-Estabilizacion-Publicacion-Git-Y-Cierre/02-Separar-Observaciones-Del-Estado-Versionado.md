# Prompt 02 — Separar observaciones del estado versionado

Actúa como desarrollador senior de OPSXJ con foco en compatibilidad e idempotencia. Implementa E-02 del alcance aprobado. Lee el [README común](README.md), decisiones del [prompt 00](00-Alinear-Alcance-Y-Decisiones.md) y cambios/evidencia de 01. Origen: H-02, H-03, E-02; QA-04, QA-06 y QA-11.

## Objetivo concreto

Evitar que consultar el avance o reintentar sin cambios efectivos genere commits `reconcile resumable publish state`, cambie el head del PR y dispare nuevas validaciones solo por fechas o resultados observados.

## Implementación

1. Inspecciona `Invoke-OrchestratePublishResume`, `Invoke-OrchestratePublishResumeLegacyMutable`, `Save-OrchestrationResumeProjection`, guardado de estado/sync y los consumidores de estos archivos. La consulta `-Resume` ya es de solo lectura: conserva sus garantías y el rechazo de `-Resume -AutoMerge` vigente.
2. Aplica la decisión aprobada de almacenamiento. Distingue plan versionado, acciones autorizadas y observaciones remotas. Reutiliza el área operativa existente cuando sea adecuada; no escribas en un almacén nuevo sin esquema, ownership y recuperación definidos.
3. Separa la evaluación común de la ejecución de acciones. La consulta no crea PRs, mergea, reejecuta CI, cambia visibilidad ni escribe archivos versionados. El auto-merge conserva autorización y gates, pero no necesita crear commits para registrar cada lectura.
4. Persiste solo las transiciones operativas necesarias con escritura atómica e identidad de issue/change/repositorio. No trates un timestamp distinto como transición funcional. Define control ante dos ejecuciones concurrentes para no perder datos ni duplicar acciones.
5. Si falta la caché o el proceso se interrumpe, reconstruye hechos verificables desde GitHub y los contratos existentes; no adivines que una acción terminó. Conserva lectura de estados anteriores y define una migración mínima si cambia el esquema.
6. Genera la captura versionada consolidada en el punto aprobado de integración/archivo. Ajusta consumidores y documentación para que no dependan de una proyección local obsoleta. No edites archivos históricos de SCRUMs ajenos.

## Pruebas obligatorias

- Consulta repetida y reintento sin cambios: HEAD, archivos versionados, número de commits, pushes y ejecuciones CI permanecen iguales.
- El estado remoto cambia: la salida muestra el hecho nuevo; no aparece un commit solo por observarlo.
- Publicación/merge explícitos: ocurren una vez y se recupera su resultado después de interrumpir el guardado local.
- Caché ausente, escritura parcial, identidad ajena y dos procesos: recuperación o bloqueo descrito, sin mezclar tickets ni duplicar PRs.
- Estado anterior: lectura compatible y reanudación sin pérdida; permisos/paths operativos verificados.
- Worktree con archivos del usuario modificados: no cambia su contenido ni los incluye en commits.

Extiende `test-opsxj-orchestrate-publish-flow.ps1`, `test-opsxj-orchestration-state.ps1`, `test-opsxj-orchestrate-status.ps1` y pruebas de worktrees. Reutiliza sus fixtures antes de añadir otra infraestructura.

## Entrega

Documenta plan frente a observación, ubicación y esquema del estado, compatibilidad, estrategia de recuperación y comandos/resultados. Demuestra con snapshots Git que el reintento no genera commits. No declares completa esta etapa si publicación parece correcta pero archivo sigue leyendo una captura anterior sin forma de reconciliarla.
