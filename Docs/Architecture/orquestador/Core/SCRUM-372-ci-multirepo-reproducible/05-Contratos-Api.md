# Contratos API

No aplica API HTTP de negocio. El contrato público es CLI/JSON:

| Comando | Salida |
|---|---|
| `multirepo-manifest.ps1 -Command validate` | `status`, conteo y SHA del coordinador. |
| `orchestrate:publish -Resume -Output json` | `readOnly`, snapshot de PR/checks y siguiente acción. |
| `orchestrate:archive` | `archive_pr_pending`, `ci_pending`, `ready_to_merge`, `remote_verification_pending` o `completed`. |
