# Cambios Tecnicos

## `orchestrate:status`

Se agrega resolucion de ubicacion OpenSpec:

```text
active:   openspec/changes/<change>
archived: openspec/changes/archive/<date>-<change>
missing:  no existe active ni archive
```

Cuando el issue se consulta por clave Jira y no existe change activo, el comando busca en archive usando el slug del issue. Esto evita el fallo observado en SCRUM-343, donde `status` buscaba `tasks.md` solo en la carpeta activa.

## `orchestrate:archive`

Despues de ejecutar `openspec archive`, el comando elimina `openspec/changes/<change>` si la carpeta activa aun existe. La copia archive se conserva como fuente de consulta posterior.

El cleanup final mantiene la responsabilidad de remover:

- worktrees gestionados
- metadata `.opsxj`
- logs del issue
- locks del issue

## `orchestrate:publish`

El comportamiento existente de no crear PR para repos sin diff se mantiene y se hace observable con timing. Los repos `traceability_only` o `no_code_change` se reportan como tracked sin PR.

## Timing summary

Se agrega una medicion por fase mediante helpers internos:

```text
New-OpsxjTimingContext
Add-OpsxjTimingPhase
Complete-OpsxjTiming
```

Fases iniciales:

```text
preflightMs
impactDetectionMs
publicPrivateOpenMs
publishMs
publicPrivateCloseMs
mergeMs
cleanupPreMs
archiveMs
finalizeMs
totalMs
```

El objetivo es identificar rapidamente si la demora esta en validacion local, GitHub, visibilidad temporal, merge o archive.
