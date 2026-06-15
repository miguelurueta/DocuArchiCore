# Contrato Tooling Governance

## Ruta

```text
openspec/changes/<change>/tooling-governance.json
```

## Esquema minimo

```json
{
  "mode": "opsx:explore",
  "authorized": true,
  "authorizedBy": "Codex",
  "reason": "Descripcion verificable"
}
```

## Reglas

- `mode` debe ser `opsx:explore`.
- `authorized` debe ser `true`.
- `authorizedBy` no puede estar vacio.
- `reason` no puede estar vacio.

## Uso

Se usa cuando el PR modifica:

```text
Tools/jira-open/
```

El guard mantiene compatibilidad con evidencia en PR o commits, pero el archivo versionado es la ruta recomendada para cambios enterprise.

## Funcion responsable

```text
Tools/jira-open/opsxj-tooling-guard.ps1
Get-ToolingGovernanceEvidence
```
