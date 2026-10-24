# Prompt 05 — Consolidar archivo y cierre Jira

Actúa como desarrollador senior de OPSXJ. Implementa E-05 del alcance aprobado, usando la evaluación y estado de las etapas anteriores. Lee el [README común](README.md) y sus entregables. Origen: H-06, H-07, E-05; QA-08, QA-09 y QA-11.

## Objetivo concreto

Preparar el archivo con hechos remotos vigentes y cerrar Jira solo después de verificar el merge y la presencia del archivo en main. Evitar que la captura final conserve `ci_failed`, SHAs vacíos o un runId anterior cuando la implementación ya quedó mergeada y validada.

## Implementación

1. Inspecciona `Assert-OrchestratedReposReadyForArchive`, `New-OrchestratedArchiveWorktree`, `Invoke-OrchestrateArchive`, `Invoke-PreparedArchiveResume`, `Complete-OrchestratedArchiveAfterRemoteVerification`, snapshots y métricas existentes.
2. Mantén `origin/main` como base verificable del archivo y valida los PRs/dependencias del alcance. Antes de generar la captura, reconcilia sus hechos con el estado remoto usando la infraestructura aprobada en 02. No copies indiscriminadamente el worktree local ni datos de otro cambio.
3. Registra SHAs de merge, fuente de validación, runId/perfil y gate del head que correspondan a la unidad aprobada. Distingue evidencia de build, gate actual y CI documental de archivo. No uses el run más reciente por fecha sin comprobar su identidad.
4. Genera una captura consolidada que distinga preparado, pendiente de CI, mergeado, verificado y cerrado. Las métricas deben representar hechos disponibles; no inventes duraciones ni estados exitosos para completar campos.
5. Reutiliza el PR/worktree de archivo al reintentar. Preserva `.openspec.yaml`, sincronización de delta specs y revisión de tareas. Trata las tareas terminales sin circularidad ni `ForceIncompleteTasks`; no marques cierre real antes de observarlo.
6. Ejecuta el cierre Jira únicamente después de verificar el archivo en la base remota y la ausencia del cambio activo según el contrato. Si falla la actualización Jira después del merge, reanuda esa acción pendiente sin otro merge/PR. Si Jira ya está cerrado, no repitas una transición incompatible.
7. Consolida los documentos del SCRUM y referencias al catálogo/validaciones. Define cómo registrar la confirmación posterior al cierre sin reabrir el ciclo de CI con cada observación. No reescribas evidencia histórica para aparentar que siempre tuvo el estado final.
8. Conserva la reconciliación local segura: retirar solo worktrees/metadata gestionados, normalizar ramas cuando sea seguro y preservar cambios del usuario. En Windows verifica paths absolutos antes de mover o eliminar recursivamente.

## Pruebas obligatorias

- PR mergeado remotamente con estado local anterior: captura final usa los hechos verificados.
- Run anterior, unidad incompatible o validación ausente: no se archiva como PASS por coincidencia de nombre/fecha.
- Archivo preparado, CI pendiente/fallido o head concurrente: Jira permanece abierto.
- Merge de archivo completado pero aún no visible en main: espera/verificación pendiente, sin cierre prematuro.
- Archivo verificado y Jira falla: reintento completa solo Jira; no crea otro archivo/PR.
- Jira ya finalizado y archivo verificado: salida idempotente y limpieza segura.
- Cambios locales ajenos y reintento tras interrupción: se conservan; no se borra el cambio activo antes de la verificación requerida.

Extiende `test-opsxj-orchestrate-archive-flow.ps1`, `test-opsxj-orchestrate-worktree-flow.ps1`, suites de estado y dependencias. Añade fixtures del defecto reproducido de SCRUM-416 sin mutar su archivo histórico.

## Entrega

Incluye secuencia de archivo/cierre, campos y fuentes de captura, política de tareas terminales, pruebas y recuperación. El ensayo real se realiza en la etapa 06 con contexto autorizado; no cierres un ticket real para probar este prompt por sí solo.
