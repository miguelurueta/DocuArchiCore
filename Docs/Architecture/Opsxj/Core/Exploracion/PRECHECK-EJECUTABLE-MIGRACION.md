# Precheck ejecutable de la migración

Fecha de inspección inicial: 2026-09-16

## 1. Propósito

Este documento define el gate que debe aprobarse antes de crear tags, importar historiales o modificar OPSXJ. La migración no comienza mientras exista un resultado `BLOCKED`.

## 2. Estado inicial observado

| Control | Resultado | Estado |
|---|---|---|
| Git | `2.51.0.windows.2` | PASS |
| .NET SDK | `10.0.302` | PASS |
| SDK exigido por `global.json` | `10.0.302` | PASS |
| Node local | `24.12.0` | REVIEW: CI actual usa Node 22 |
| npm | `11.6.2` | PASS |
| OpenSpec | `1.7.0` | PASS |
| GitHub CLI | `2.87.3` | PASS binario |
| Autenticación `gh` | Token inválido para `miguelurueta` | BLOCKED |
| Git LFS | `3.7.0` | PASS binario |
| `.gitattributes`/LFS versionado | No encontrado en los siete repositorios | PASS con revisión histórica pendiente |
| `git subtree` | El comando informa instalación rota | BLOCKED |
| `git filter-repo` | No instalado | INFO |
| Git anidado en Abstractions | Presente | BLOCKED antes de importación |

## 3. Verificación de herramientas

```powershell
git --version
dotnet --version
node --version
npm.cmd --version
openspec.cmd --version
gh --version
gh auth status
git lfs version
git subtree
```

Resultado requerido:

- versiones resolubles;
- `dotnet --version` coincide con `global.json`;
- `gh auth status` válido;
- `git subtree` muestra uso normal, no instalación rota.

No reparar Git, instalar `git filter-repo` ni renovar credenciales sin autorización.

## 4. Repositorios y línea base

Por cada repositorio ejecutar, sin modificarlo:

```powershell
git status --short --branch
git remote -v
git remote show origin
git fetch origin main --tags
git rev-parse HEAD
git rev-parse origin/main
git log --oneline --left-right origin/main...HEAD
git tag --list
git fsck --full
git count-objects -vH
```

Registrar en una tabla generada:

| Repositorio | Rama | HEAD | origin/main | Ahead | Behind | Limpio | fsck | Tamaño Git | Tag de corte |
|---|---|---|---|---:|---:|---|---|---|---|

Los SHA observados durante la exploración no sustituyen esta captura de corte.

## 5. GitHub remoto

Después de reparar la autenticación y con permiso de solo lectura:

```powershell
gh auth status
gh repo view miguelurueta/DocuArchiCore --json nameWithOwner,defaultBranchRef,visibility,isArchived
gh pr list --repo miguelurueta/DocuArchiCore --state open
gh workflow list --repo miguelurueta/DocuArchiCore
```

Repetir inventario para los siete repositorios y registrar:

- rama predeterminada;
- visibilidad;
- PR abiertos;
- rulesets/branch protection;
- checks obligatorios;
- workflows activos;
- releases y tags;
- SCRUM activos.

Las consultas que exijan permisos adicionales deben quedar como `UNVERIFIED`, no como `PASS`.

## 6. Integridad y respaldo

Antes del corte, `git fsck --full` debe pasar en los siete repositorios.

Crear respaldos recuperables solo después de autorización:

```powershell
git bundle create <ruta-segura>\<repositorio>-baseline.bundle --all
git bundle verify <ruta-segura>\<repositorio>-baseline.bundle
```

La ruta debe estar fuera de los siete worktrees y tener espacio verificado. No usar el workspace como único respaldo.

Verificar restauración en un directorio temporal:

```powershell
git clone <ruta-segura>\<repositorio>-baseline.bundle <directorio-temporal>
git -C <directorio-temporal> fsck --full
```

El rollback no se considera ensayado si el bundle nunca fue clonado.

## 7. Tamaño y artefactos generados

Observación inicial:

| Repositorio | Tamaño del worktree observado | Tamaño Git relevante observado |
|---|---:|---:|
| Core | 5.624,50 MB | pack 186,50 MB |
| API | 378,11 MB | objetos sueltos 73,78 MB |
| Abstractions | 0,50 MB | 21,76 KiB |
| DTOs | 4,64 MB | ~671 KiB |
| Models | 6,90 MB | ~668 KiB |
| Repository | 18,02 MB | ~1,71 MB |
| Services | 58,15 MB | ~3,56 MB |

La diferencia indica presencia importante de `bin`, `obj`, resultados, temporales o material no versionado. La importación debe operar sobre commits/tags, nunca copiando worktrees completos.

Verificar espacio libre con un comando que produzca un valor real. La consulta inicial a `Get-PSDrive D` no devolvió capacidad fiable, por lo cual este control permanece `UNVERIFIED`.

## 8. LFS, submódulos y repositorios anidados

```powershell
git ls-files .gitattributes .gitmodules
git lfs ls-files
Get-ChildItem <repo> -Directory -Force -Recurse -Filter .git
```

Resultado inicial:

- no se encontró `.gitattributes` versionado;
- no se encontró `.gitmodules` en los repositorios backend inspeccionados;
- existe un Git anidado en `DocuArchiCore.Abstractions/DocuArchiCore.Abstractions`.

Antes de importación debe decidirse si el Git anidado es respaldo, error o historia que debe conservarse. No borrarlo sin respaldo y autorización.

## 9. Colisiones de rutas

Generar un inventario normalizado, insensible a mayúsculas, para detectar:

- rutas idénticas;
- diferencias solo de casing;
- archivos reservados de Windows;
- rutas superiores al límite operativo;
- colisiones con `src`, `tests`, `Tools`, `Docs`, `openspec` y `.github`.

Cada importación usa un prefijo separado, pero Core debe reubicarse y puede colisionar con el nuevo `src`. Este análisis debe completarse antes del primer movimiento.

## 10. Secretos e información sensible

Ejecutar el scanner aprobado por la organización sobre historia y árbol actual. Si no existe herramienta aprobada, registrar el bloqueo y acordar `gitleaks`, GitHub secret scanning u otra opción.

Como mínimo revisar:

```text
appsettings*.json
web.config
*.pfx
*.pem
*.key
ConnectionStrings
Jwt__Key
password
token
secret
```

No imprimir valores sensibles en logs ni documentos. Un hallazgo histórico debe tratarse antes de combinar historias.

## 11. Línea base .NET

Desde una combinación aprobada de `origin/main`:

```powershell
dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config
dotnet build DocuArchiCore.sln --configuration Release --no-restore
dotnet test DocuArchiCore.sln --configuration Release --no-build
```

Registrar comando, fecha, SHA, resultado y fallos preexistentes. No actualizar lock files para obtener artificialmente un PASS.

## 12. Criterio de aprobación

El precheck pasa únicamente si:

- los siete repositorios tienen línea base inequívoca;
- PR activos están clasificados;
- GitHub CLI está autenticado;
- la herramienta de importación funciona;
- integridad Git pasa;
- bundles fueron creados, verificados y restaurados;
- no hay colisiones sin decisión;
- LFS, submódulos y Git anidado están resueltos;
- secretos fueron revisados;
- existe espacio suficiente verificado;
- build y tests base están registrados;
- responsables y ventana de freeze están confirmados.

Estado actual: `BLOCKED` para ejecución de migración; apto para continuar diseño OpenSpec.
