# Cambios Tecnicos

## `Tools/jira-open/opsxj.ps1`

### `Assert-PrCompositionStrategy`

Valida desde `publish` y `archive` que todo cambio no documental tenga un PR de integracion final con:

```text
PR Type = final_integration
Validation Mode = full_reconstruct
```

Antes esta regla quedaba principalmente para `archive`, lo que permitia publicar PRs que despues no podian cerrarse.

### `Ensure-ArchiveWorkingBranch`

Permite continuar desde la rama base cuando el cambio ya esta presente en `openspec/changes/<change>`.

Esto evita forzar el regreso a la rama SCRUM durante un cierre post-merge cuando el merge ya dejo el cambio disponible en `main`.

### `Assert-ChangeMergedInGit`

Mantiene la validacion historica por `git merge-base --is-ancestor`, pero agrega fallback por estado de PR:

1. intenta validar que la rama del cambio sea ancestro de la rama base;
2. si la rama no existe o no es ancestro, resuelve el PR desde `sync.md`;
3. consulta GitHub;
4. acepta el cierre si el PR esta mergeado.

Este comportamiento cubre squash merge y branches remotas eliminadas.

### `Invoke-OrchestrateArchive`

La limpieza previa de artefactos orquestados se ejecuta despues de validar los repos impactados.

Esto reduce riesgo de cambios parciales cuando falla el preflight.

## `Tools/jira-open/opsxj-tooling-guard.ps1`

El guard sigue aceptando evidencia historica por metadata, pero ahora tambien acepta:

```text
openspec/changes/<change>/tooling-governance.json
```

Campos requeridos:

```json
{
  "mode": "opsx:explore",
  "authorized": true,
  "authorizedBy": "Codex",
  "reason": "Motivo verificable del cambio de tooling"
}
```

## Pruebas nuevas o ajustadas

- `test-opsxj-pr-composition-strategy.ps1`
- `test-opsxj-tooling-governance-guard.ps1`
- `test-opsxj-orchestrated-suite.ps1`
- `package.json`
