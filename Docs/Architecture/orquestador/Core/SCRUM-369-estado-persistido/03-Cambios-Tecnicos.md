# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Orquestador | Estado JSON y proyección | Jira, PR Plan, `sync.md` | Estado validado | tooling |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Controller | no_aplica | no_aplica | no_aplica | sin API HTTP |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Service | no_aplica | no_aplica | no_aplica | sin service de negocio |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Repository | no_aplica | no_aplica | no_aplica | sin persistencia SQL |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | DTO | no_aplica | no_aplica | JSON interno | sin contrato público |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | DI | no_aplica | no_aplica | no_aplica | sin .NET DI |
| DocuArchiCore | `Tools/jira-open/test-opsxj-orchestration-state.ps1` | Pruebas | Validar idempotencia | Fixtures | PASS/FAIL | tooling |

No se crean controller, service, repository, DTO ni DI. Las piezas se declaran para evidenciar la separación de capas y evitar que el cambio se interprete como una API de negocio.
