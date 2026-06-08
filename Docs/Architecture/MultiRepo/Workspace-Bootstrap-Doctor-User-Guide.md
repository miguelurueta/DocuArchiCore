# Workspace Bootstrap & Doctor - Guia De Usuario

## Para Que Sirve

Estos comandos preparan y diagnostican el workspace backend multi-repo.

Use `bootstrap` cuando falten repos hermanos.

Use `doctor` cuando necesite saber por que el workspace no compila, no esta completo o puede fallar antes de iniciar desarrollo.

## Prerrequisitos

- Git en PATH.
- .NET SDK instalado.
- Node y npm en PATH.
- Repo `DocuArchiCore` clonado.
- Acceso Git a los repos declarados en `openspec/context/repo-catalog.json`.

## Layout Esperado

```text
DocuArchiCore/
  DocuArchiCore/
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
```

`DocuArchiCore.Web` no se clona por defecto. Solo se materializa si el ticket tiene impacto UI explicito.

## Reconstruir Desde Un Equipo Nuevo

Ejemplo Windows:

```powershell
cd D:\imagenesda\GestorDocumental
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Si quiere ver el plan sin clonar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -DryRun
```

Si el workspace padre no es el calculado por defecto:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
```

## Comandos De Uso Diario

Bootstrap normal:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

Bootstrap sin restore:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -SkipRestore
```

Doctor local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Doctor modo CI:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
```

Salida JSON:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Output json
```

Validacion Swagger liviana:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -ValidateSwagger
```

Incluir un repo opcional explicitamente:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -Materialization on_demand -IncludeOptionalRepos DocuArchiCore.Web
```

## Interpretacion De Resultados

| Estado | Significado | Accion |
|---|---|---|
| `PASS` | No se encontraron problemas bloqueantes ni advertencias. | Puede continuar. |
| `WARN` | Hay hallazgos que requieren atencion, pero el comando no bloqueo. | Revise el reporte antes de compilar/publicar. |
| `FAIL` | Hay error bloqueante. | Corrija el problema antes de continuar. |

## Ubicacion De Reportes

```text
Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json
Tools/jira-open/.opsxj/reports/workspace-doctor-report.json
```

Estos archivos son la evidencia recomendada para PR o Jira.

## Casos Frecuentes

### Falta Un Repo

Ejecute:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

Luego:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

### Remote Incorrecto

Doctor o bootstrap reportan `remote_mismatch`.

El comando no corrige el origin automaticamente. Revise manualmente:

```powershell
git -C ..\DocuArchi.Api remote get-url origin
```

### Cambios Locales

Bootstrap reporta `dirty_repo` y no toca ese repo.

Revise:

```powershell
git -C ..\DocuArchi.Api status --short
```

### `DocuArchiCore.Web` No Existe

Es normal para backend. Doctor no debe fallar solo por ausencia de `DocuArchiCore.Web`.

### Uso En Codespaces

El flujo esperado es el mismo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -SkipRestore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

La diferencia es que las credenciales Git y secretos deben venir del entorno Codespaces, no de archivos versionados.

