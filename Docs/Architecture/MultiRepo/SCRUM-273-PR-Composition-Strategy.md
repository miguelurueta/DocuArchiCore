# SCRUM-273 - PR Composition Strategy OPSXJ

## Objetivo

SCRUM-273 agrega una regla de gobierno al flujo `opsxj:orchestrate:*`: todo cambio orquestado debe declarar su estrategia de composicion de PRs antes de publicar PRs satelite.

El objetivo no es acelerar GitHub Actions en esta fase. El objetivo es que OPSXJ haga explicita la estrategia que despues puede usar un workflow optimizado sin romper la garantia actual de reconstruccion completa.

## Problema

Los cambios multi-repo pueden requerir PRs compatibles, secuenciales o de limpieza. Si esa estrategia se descubre durante la implementacion, el equipo puede terminar con:

- PRs publicados sin orden de merge claro.
- Validaciones costosas ejecutadas en PRs que no son la integracion final.
- Dependencias implicitas entre branches satelite.
- Mayor riesgo de merge con main desalineado.

SCRUM-269 evidencio este problema: `MiApp.Models` y `MiApp.Services` debian avanzar en una secuencia compatible, pero esa secuencia no estaba declarada por OPSXJ antes de publicar.

## Regla Oficial

`opsxj:orchestrate:new` genera en `design.md`:

```markdown
## PR Composition Strategy

Strategy: pending

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |
```

`orchestrate:new` no bloquea por valores `pending`; su responsabilidad es crear el cambio coordinador.

`orchestrate:publish` si bloquea hasta que la estrategia este completa.

`orchestrate:archive` vuelve a validar la estrategia contra `sync.md` y exige evidencia de integracion final con `full_reconstruct`, salvo cambios `docs_only`.

## Valores Permitidos

### Strategy

- `docs_only`
- `single_repo`
- `multi_repo_independent`
- `multi_repo_compatible_sequence`
- `multi_repo_breaking_sequence`

### PR Type

- `coordinator`
- `bridge`
- `consumer`
- `cleanup`
- `implementation`
- `final_integration`
- `documentation`

### Validation Mode

- `docs_only`
- `fast_check`
- `repo_build`
- `architecture_guard`
- `full_reconstruct`

### Full Reconstruct Policy

- `not_required`
- `final_pr_only`
- `every_backend_pr`
- `manual_dispatch_only`

## Flujo Oficial

1. Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

2. Refinar `proposal.md`, `design.md`, `spec.md`, `tasks.md` y `sync.md`.

3. Completar `## PR Composition Strategy`.

4. Confirmar revision OpenSpec:

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
$env:OPSXJ_OPENSPEC_REVIEWED_BY='<nombre>'
```

5. Publicar PRs satelite:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
```

6. Mergear PRs segun `PR Plan`.

7. Archivar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XXX -NonInteractive
```

## Ejemplo SCRUM-269

```text
Strategy: multi_repo_compatible_sequence
Final integration PR: DocuArchiCore coordinator PR
Full reconstruct policy: final_pr_only
```

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | compiles against main |
| 2 | MiApp.Services | consumer | repo_build | MiApp.Models bridge merged | compiles against main |
| 3 | MiApp.Models | cleanup | architecture_guard | MiApp.Services consumer merged | 0 storage DTO references |
| 4 | DocuArchiCore | final_integration | full_reconstruct | all satellite PRs merged | multi-repo build success |

## Relacion Con GitHub Actions

SCRUM-273 no cambia los workflows de GitHub Actions.

La validacion actual de reconstruccion completa sigue siendo la opcion conservadora y por defecto. Esta regla solo deja listo el contrato de planeacion para una fase futura de optimizacion.

Contrato futuro sugerido:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Services",
  "prType": "consumer",
  "validationMode": "repo_build",
  "finalIntegration": false,
  "fullReconstructRequired": false
}
```

Regla de compatibilidad:

- Si `.opsxj/pr-validation.json` no existe, GitHub Actions debe conservar el comportamiento actual.
- Si existe y es invalido, una fase futura debe fallar explicitamente.
- Ningun PR debe depender de branches companion para compilar `main`.

## Pruebas

Prueba focal:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-pr-composition
```

Pruebas relacionadas:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive
```

## Criterios De Aceptacion

- `orchestrate:new` genera `PR Composition Strategy` en `design.md`.
- `orchestrate:new` no falla por `Strategy: pending`.
- `orchestrate:publish` falla si la estrategia sigue pendiente.
- `orchestrate:publish` falla con valores invalidos.
- `orchestrate:publish` permite continuar con una estrategia completa y `sync.md` coherente.
- `orchestrate:archive` valida coherencia entre `PR Plan` y `sync.md`.
- `orchestrate:archive` exige final integration con `Validation Mode = full_reconstruct`, salvo `docs_only`.
- No se modifica GitHub Actions en SCRUM-273.
