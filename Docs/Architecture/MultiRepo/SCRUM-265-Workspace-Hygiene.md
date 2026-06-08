# SCRUM-265 - Workspace Hygiene

## Proposito

SCRUM-265 implementa una auditoria no destructiva del workspace multi-repo para detectar clones historicos, worktrees ambiguos, repos duplicados y ubicaciones fuera de la politica oficial.

El objetivo no es limpiar automaticamente. El objetivo es dar visibilidad confiable para que el owner del workspace decida que archivar, mover o conservar manualmente.

## Comandos

Auditoria humana:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
```

Auditoria JSON:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
```

Workspace root explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
```

Doctor con resumen de hygiene:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -CheckAmbiguousClones
```

Pruebas:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
```

## Fuentes De Verdad

| Archivo | Responsabilidad |
|---|---|
| `openspec/context/repo-catalog.json` | Repos oficiales, rutas esperadas, remotos y roles. |
| `openspec/context/workspace-layout-policy.json` | Carpetas auxiliares permitidas, raices de worktrees gestionados y patrones ambiguos. |

`workspace-layout-policy.json` no reemplaza ni duplica el catalogo. Si una carpeta corresponde a un repo oficial, debe venir de `repo-catalog.json`.

## Layout Permitido

La policy inicial permite:

| Tipo | Ruta |
|---|---|
| Temporal opsxj | `.tmp/opsxj` |
| Worktrees gestionados | `.opsxj/worktrees` |
| Reportes tooling | `Tools/jira-open/.opsxj` |

Patrones ambiguos detectados:

```text
*.scrum*
*.clean*
*.local*
```

## Tipos De Hallazgo

| Tipo | Significado | Severidad |
|---|---|---|
| `ambiguous-clone` | Carpeta historica o duplicada que parece clone de repo oficial. | warning |
| `duplicate-origin` | Dos o mas carpetas Git apuntan al mismo origin normalizado. | warning |
| `unknown-repository` | Repo Git no declarado en catalogo ni permitido por policy. | warning |
| `missing-repository` | Repo requerido del catalogo ausente. | warning |
| `managed-worktree` | Worktree bajo raiz gestionada. | info |
| `unmanaged-worktree` | Worktree valido fuera de raiz gestionada. | warning |
| `orphan-worktree` | Worktree listado por Git pero con ruta no resoluble. | warning |
| `invalid-policy` | Policy invalida o insegura. | error |
| `runtime-error` | Error que impide analizar el workspace. | error |

## Regla No Destructiva

El comando productivo no elimina, mueve, renombra, resetea, limpia ni sincroniza repos. Solo:

- lee catalogo y policy;
- inspecciona metadata local de Git;
- clasifica hallazgos;
- escribe `workspace-hygiene-report.json`.

Acciones que quedan fuera del comando:

- borrar carpetas historicas;
- mover clones a archivo;
- podar worktrees;
- cambiar remotos;
- sincronizar branches;
- corregir repos corruptos.

## Reporte

El reporte se genera en:

```text
Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json
```

Incluye:

- `runId`;
- `timestamp`;
- `workspaceRoot`;
- `catalogVersion`;
- `policyVersion`;
- repos detectados;
- repos catalogados;
- clones ambiguos;
- origins duplicados;
- worktrees gestionados/no gestionados/huerfanos;
- warnings;
- errors;
- `durationMs`.

No se generan reportes en la raiz del repo.

## Salida JSON

Contrato minimo:

```json
{
  "status": "WARN",
  "workspaceMode": "full",
  "catalogVersion": "2026.06.07",
  "policyVersion": "2026.06.08",
  "reposDetected": [],
  "reposCatalogued": [],
  "ambiguousClones": [],
  "duplicateOrigins": [],
  "orphanWorktrees": [],
  "unknownRepositories": [],
  "warnings": [],
  "errors": [],
  "durationMs": 0
}
```

## Interpretacion De Estado

| Status | Significado |
|---|---|
| `PASS` | No hay warnings ni errors. |
| `WARN` | Hay deuda historica o hallazgos no bloqueantes. |
| `FAIL` | Catalogo/policy/runtime invalido impide auditoria confiable. |

Warnings no retornan exit code de error. Errors si.

## Limpieza Manual Segura

Antes de limpiar una carpeta historica:

1. Confirmar que no es la ruta oficial en `repo-catalog.json`.
2. Confirmar que no tiene cambios locales relevantes.
3. Confirmar con el owner del repo si debe conservarse.
4. Mover o archivar fuera del workspace activo manualmente.
5. Reejecutar `workspace:hygiene`.

El comando nunca toma esa decision por el usuario.

## Integracion Con Doctor

`workspace:doctor -- -CheckAmbiguousClones` invoca `workspace:hygiene` y agrega un resumen en el reporte del doctor:

- `status`;
- cantidad de warnings/errors;
- clones ambiguos;
- origins duplicados;
- repos desconocidos;
- ruta del reporte hygiene.

Doctor no falla por warnings de hygiene.

## Red

Por defecto no se requiere red. El comando no hace fetch, pull ni llamadas a GitHub. `-CheckOnlineRemotes` queda como flag explicito y advisory.

## Validaciones Ejecutadas

Comandos esperados para SCRUM-265:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-hygiene
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
openspec.cmd validate scrum-265-auditar-gobernar-wortrre-historico --strict
```

Build .NET completo no aplica porque el cambio se limita a tooling PowerShell, OpenSpec, docs y context JSON.
