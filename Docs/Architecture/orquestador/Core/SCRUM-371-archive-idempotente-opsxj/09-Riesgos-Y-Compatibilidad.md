# Riesgos y compatibilidad

| Riesgo | Mitigación |
|---|---|
| Worktree fuera de control | solo se persisten rutas bajo `.tmp/opsxj-archive` |
| Reintento duplica PR/branch | primero se descubre archive preparado y PR existente |
| Merge sin CI | `Invoke-ArchivePullRequestMerge` exige checks exitosos |
| Jira se cierra antes de tiempo | se invoca solo tras verificar archive remoto y ausencia activa |
| Runner antiguo usa caché | la caché se conserva como fallback compatible |
| Métricas remotas posteriores requieren nuevo commit | status combina métricas persistidas con snapshot remoto de solo lectura |

El cambio es compatible hacia atrás para consumidores de la caché. No modifica
la historia de `main` directamente ni ejecuta operaciones destructivas sobre el
checkout original.

Rollback: no se hace rollback automático de un merge remoto. Si una revisión
posterior es necesaria, se crea un PR correctivo; el archive y la evidencia
original se conservan como trazabilidad.
