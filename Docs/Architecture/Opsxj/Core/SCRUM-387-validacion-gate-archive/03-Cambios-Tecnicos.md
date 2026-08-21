# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `.github/workflows/multirepo-backend-build.yml` | Workflow | Diferencia una PR activa de un archive real y resuelve el manifest activo. | Diff del evento, manifest y run remoto. | Plan y gate visibles. | CI OPSXJ. |
| DocuArchiCore | `Tools/jira-open/validation-gate.ps1` | Gate | Devuelve bloqueo o aprobación compatible con `pwsh`. | Plan, atestación y estado del run. | JSON con código y acción. | Tooling. |
| DocuArchiCore | `openspec/changes/scrum-387-validacion-gate-archive/build-manifest.json` | Manifest | Fija los siete heads de la unidad funcional. | SHA funcional y catálogo. | Digest verificable. | Integración multi-repo. |

## Capas no aplicables

- **Controller**: no aplica; no hay frontera HTTP.
- **Service**: no aplica; no se implementa caso de uso de aplicación.
- **Repository**: no aplica; no hay persistencia ni SQL.
- **DTO**: no aplica; no hay contrato público.
- **DI**: no aplica; no se registra ninguna dependencia de aplicación.
