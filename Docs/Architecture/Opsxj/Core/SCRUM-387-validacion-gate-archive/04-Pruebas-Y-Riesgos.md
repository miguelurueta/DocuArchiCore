# Pruebas, observabilidad y riesgos

## Cobertura focal

| Prueba | Evidencia |
|---|---|
| Compatibilidad de plan y atestación | `test-ci-pr-validation.ps1` |
| Gate schema 2, ausencia, SHA/digest/perfil/heads, pending y `skipped` | `test-validation-gate.ps1` |
| Contratos multi-repo | `test-multirepo-contract-fixtures.ps1` |
| Worktree, único commit, retry y check requerido de archive | `test-opsxj-orchestrate-archive-flow.ps1` |

Los tres recorridos CI quedan declarados en `multirepo-backend-build.yml`:
`pull_request` de archive, sincronización de PR y `push` a `main`.

## Códigos operativos principales

| Código | Acción |
|---|---|
| `OPSXJ_GATE_ATTESTATION_MISSING` | Ejecutar o esperar validación inmutable y artefacto schema 2. |
| `OPSXJ_GATE_ATTESTATION_REMOTE_PENDING` | Esperar el run remoto; no reemplazarlo por documentación. |
| `OPSXJ_GATE_ATTESTATION_IDENTITY_MISMATCH` | Crear evidencia para SHA funcional y digest actuales. |
| `OPSXJ_GATE_ATTESTATION_PROFILE_MISMATCH` | Ejecutar los perfiles del plan actual. |
| `OPSXJ_GATE_REQUIRED_CHECK_NOT_SUCCESS` | Ejecutar con éxito el check requerido. |
| `OPSXJ_PLAN_ARCHIVE_ATTESTATION_MISSING` | Recuperar/crear la atestación funcional antes del archive. |

## Riesgos residuales

- Los cambios legacy schema 1 no se vuelven verdes artificialmente: requieren
  una validación actual o migración revisada.
- La disponibilidad o cuota de Actions puede dejar el gate bloqueado; es una
  condición operativa visible, no una excepción documental.
- La protección de rama no se ha cambiado con este ticket; hasta su autorización
  administrativa el gate informa la condición pero no puede imponerla por sí
  solo a nivel de GitHub.
