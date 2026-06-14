# SCRUM-274 - Optimizacion De Workflow GitHub

## Objetivo

Optimizar el CI multi-repo usando metadata declarada por OPSXJ sin debilitar la garantia principal:

```text
todo merge a main debe poder reconstruir el workspace multi-repo desde Git y compilar la solucion backend completa
```

## Fuente De Intencion

El workflow consume:

```text
.opsxj/pr-validation.json
```

Si el archivo no existe, el workflow conserva el comportamiento anterior: `full_reconstruct`.

## Regla Principal

```text
push main = full_reconstruct siempre
```

Tambien fuerzan `full_reconstruct`:

- `finalIntegration=true`
- `fullReconstructRequired=true`

## Modos

| validationMode | Uso |
|---|---|
| `docs_only` | Sin reconstruct, restore ni build |
| `fast_check` | Checks livianos |
| `repo_build` | Build focal del repo declarado |
| `architecture_guard` | Guards predefinidos allowlisted |
| `full_reconstruct` | Reconstruct + restore/build solucion completa |

## Seguridad

La metadata no ejecuta comandos arbitrarios.

Guards permitidos inicialmente:

- `models_no_storage_dtos`
- `program_no_storage_di`
- `no_project_reference_missing`

Un guard desconocido falla como metadata invalida.

## Ejemplo SCRUM-269

Cleanup intermedio:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Models",
  "prType": "cleanup",
  "validationMode": "architecture_guard",
  "finalIntegration": false,
  "fullReconstructRequired": false,
  "guards": ["models_no_storage_dtos"]
}
```

PR final:

```json
{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "DocuArchiCore",
  "prType": "final_integration",
  "validationMode": "full_reconstruct",
  "finalIntegration": true,
  "fullReconstructRequired": true
}
```

## Pruebas

Harness local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-ci-pr-validation
```

Casos cubiertos:

- metadata ausente conserva `full_reconstruct`;
- JSON invalido falla;
- `docs_only` no escala;
- `repo_build` selecciona build focal;
- `architecture_guard` solo acepta guards allowlisted;
- `finalIntegration=true` fuerza `full_reconstruct`;
- `push main` fuerza `full_reconstruct`.

## Fuera De Alcance

- No se modifica branch protection automaticamente.
- No se crean ni modifican secrets.
- No se agrega E2E.
- No se eliminan checks de reconstruct final.
