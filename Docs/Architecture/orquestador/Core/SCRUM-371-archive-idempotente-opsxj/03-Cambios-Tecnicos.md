# Cambios técnicos enterprise

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | evidencia | versionar y validar checks | issue, SHA, check | JSON | tooling |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | archive | reanudar y proteger merge | PR, checks, estado | retry state | tooling |
| DocuArchiCore | workflow | CI | concurrencia y resumen | evento/PR | summary | CI |

Controller: `no_aplica`. Service: `no_aplica`. Repository: `no_aplica`.
DTO: `no_aplica`. DI: `no_aplica`. No existe cambio de capa de negocio ni de
contrato HTTP.
