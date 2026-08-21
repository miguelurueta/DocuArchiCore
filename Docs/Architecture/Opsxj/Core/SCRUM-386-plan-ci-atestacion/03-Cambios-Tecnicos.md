# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open` | `ci-validation-plan.ps1` | Genera plan determinista y bloquea ambigüedades. | SHA, manifest y paths. | JSON sanitizado. | OPSXJ. |
| DocuArchiCore | `.github/workflows` | `multirepo-backend-build.yml` | Pasa SHA explícitos, plan y gate visible. | Evento GitHub. | Resumen/gate. | Workflow. |
| DocuArchiCore | `.github/workflows` | `reusable-multirepo-backend-build.yml` | Ejecuta perfiles y publica atestación. | Plan base64. | Artifact remoto. | Workflow. |
| DocuArchiCore | `Tools/jira-open` | `multirepo-contracts.ps1` | Admite unión mínima válida de perfiles. | Plan. | Contrato validado. | Contrato. |
| DocuArchiCore | No aplica | Controller | No hay API ni Controller. | N/A. | N/A. | Excluido. |
| DocuArchiCore | No aplica | Service | No hay caso de uso de negocio. | N/A. | N/A. | Excluido. |
| DocuArchiCore | No aplica | Repository | No hay persistencia ni SQL. | N/A. | N/A. | Excluido. |
| DocuArchiCore | No aplica | DTO | No hay contrato HTTP/DTO. | N/A. | N/A. | Excluido. |
| DocuArchiCore | No aplica | DI | No hay composición de servicios. | N/A. | N/A. | Excluido. |

Los artefactos no incluyen tokens, rutas locales, secretos, stack traces ni
connection strings.
