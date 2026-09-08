# SCRUM-384 — Reconstrucción integrada desde manifiesto

SCRUM-384 convierte el `build-manifest` v1 de SCRUM-382 en la única fuente de
una reconstrucción backend integrada. El manifiesto contiene exactamente los
siete repositorios requeridos por `openspec/context/repo-catalog.json`, con su
remote autorizado y un SHA inmutable por repositorio. `DocuArchiCore.Web` sigue
siendo opcional y no entra en el manifiesto final.

## Fuente final admisible

Genere el manifiesto desde una base ya fusionada (`main` o `master` según el
catálogo), o desde una rama de integración que se haya declarado explícitamente:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/multirepo-manifest.ps1 `
  -Command generate `
  -ManifestPath openspec/changes/scrum-384-reconstruccion-integrada-manifiesto/build-manifest.json `
  -SourceKind merged_base `
  -Output json
```

El generador rechaza una rama local no autorizada, remotes distintos al catálogo,
SHA no alcanzable o un candidato que ya exista. El digest se deriva de la
representación JSON normalizada: el orden incidental, rutas locales, secretos y
metadatos volátiles no alteran la identidad.

## Reconstrucción segura

Primero inspeccione el plan, que no crea directorios, marcador, reporte en disco
ni hace operaciones Git:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -RepoRoot D:\dev\DocuArchiCore `
  -WorkspaceRoot D:\integrations\scrum-384 `
  -ManifestPath openspec/changes/scrum-384-reconstruccion-integrada-manifiesto/build-manifest.json `
  -DryRun -Output json
```

Después materialice usando una carpeta de integración vacía, externa al workspace
de desarrollo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -RepoRoot D:\dev\DocuArchiCore `
  -WorkspaceRoot D:\integrations\scrum-384 `
  -ManifestPath openspec/changes/scrum-384-reconstruccion-integrada-manifiesto/build-manifest.json `
  -ValidationPlanPath ruta\al\validation-plan.json `
  -NonInteractive -Output json
```

El comando crea `.opsxj-integration-workspace.json` sólo durante la
materialización. Rechaza un destino que se solape con desarrollo, contenga
archivos no administrados, tenga un marcador inválido o repositorios sucios. No
ejecuta `sync`, bootstrap, higiene, doctor ni API sobre el checkout de desarrollo.
Cada repositorio se clona o reutiliza únicamente bajo el destino administrado y
queda detached en el SHA del manifiesto.

## Perfil y reporte

`Tools/jira-open/integration-validation-profile.json` fija el SDK desde
`global.json`, `dotnet restore DocuArchiCore.sln` y `dotnet build
DocuArchiCore.sln --configuration Release --no-restore`. El reporte guarda el
digest, las siete cabezas materializadas, la versión SDK y el perfil, sin rutas
locales ni secretos.

El `validation-plan` recibido se valida y se reporta, pero sus pruebas no se
duplican ni ejecutan aquí: Prompt 13 lo convierte en ejecución local/CI; Prompts
14 y 15 consumen la atestación remota y la evidencia. Esta entrega no sustituye
la reconstrucción histórica del Prompt 9: preserva su modo legado cuando no se
proporciona `-ManifestPath`.

## Verificación local

Las pruebas usan sólo repositorios bare temporales, sin GitHub ni secretos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-contracts
npm.cmd --prefix Tools/jira-open run opsxj:test-multirepo-manifest
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct-manifest
```
