| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | Tools/jira-open/opsxj.ps1 | CLI tooling | Resolucion active/archive para status | RepoRoot, ChangeName, IssueKey | lifecycle, archivePath | Corrige status post-archive |
| DocuArchiCore | Tools/jira-open/opsxj.ps1 | CLI tooling | Cleanup active change despues de archive | ChangeName | archive conservado, active removido | Evita duplicado active + archive |
| DocuArchiCore | Tools/jira-open/opsxj.ps1 | Observabilidad | Timing summary publish/archive | fases del flujo | consola y log timing_summary | Diagnostico de tiempos |
| DocuArchiCore | Tools/jira-open/test-opsxj-orchestrate-status.ps1 | Test | Fixture archived status | change movido a archive | PASS | Regresion cubierta |
| DocuArchiCore | Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1 | Test | Fixture archive crea carpeta archive | fake openspec archive | PASS | Regresion cubierta |

# Cambios Tecnicos

## Controller

No aplica. No se crean ni modifican controllers.

## Service

No aplica como service de negocio. La logica modificada pertenece al CLI PowerShell `opsxj`.

## Repository

No aplica. No hay persistencia ni SQL.

## DTO

No aplica. No cambian contratos externos.

## DI

No aplica. No hay composicion ni inyeccion de dependencias.
