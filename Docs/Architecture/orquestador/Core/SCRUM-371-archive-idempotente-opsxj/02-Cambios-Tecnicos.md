# Cambios técnicos

| Repo | Ubicación | Pieza | Responsabilidad | Entrada | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Evidencia | Prioriza el JSON versionado y replica caché | Issue, check, SHA | JSON trazable | tooling |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Archive resume | Reutiliza worktree/PR y compuertas remotas | change, `-Resume`, `-AutoMerge` | estado de archive | tooling |
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Métricas/status | Persiste y expone fases archivadas | archive local | JSON status | tooling |
| DocuArchiCore | `.github/workflows/multirepo-backend-build.yml` | Concurrencia | Aísla cancelación por repo/PR y resume CI | evento Actions | summary | CI |

No hay controllers, DTOs, servicios, repositorios, SQL, DI ni contratos HTTP
afectados. La compatibilidad se mantiene porque la caché
`Tools/jira-open/.opsxj/reports/validation-evidence.json` se sigue escribiendo
y leyendo cuando no existe el archivo versionado.
