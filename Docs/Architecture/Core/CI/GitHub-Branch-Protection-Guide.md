# Guia de Configuracion GitHub para CI Multi-Repo

## Objetivo

Configurar GitHub para que ningun merge a `main` en repos backend pueda omitir el build integrado multi-repo.

## Repositorios

Aplicar la configuracion a:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

## Secret MULTIREPO_READ_TOKEN

Crear un token fine-grained con permisos minimos:

```text
Repository access: solo repos backend requeridos
Contents: Read
Metadata: Read
```

Luego crear el secret:

```text
MULTIREPO_READ_TOKEN
```

en cada repo que ejecute el caller:

```text
Settings
Secrets and variables
Actions
New repository secret
```

Alternativa por CLI, sin guardar el token en disco:

```powershell
.\Tools\github\set-multirepo-read-token.ps1
```

El script solicita el token como entrada segura y lo configura en todos los repos backend.

Reglas:

- no usar tokens personales con permisos amplios si existe alternativa fine-grained;
- no imprimir el token en logs;
- rotar el token si cambia el equipo responsable;
- validar que incluya todos los repos backend, incluido `DocuArchiCore.Abstractions`.

## Reusable Workflows Privados

`DocuArchiCore` usa un reusable workflow interno.

Los repos satelite deben usar la plantilla autocontenida:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

Motivo:

```text
GitHub puede bloquear reusable workflows privados entre repos segun plan/configuracion.
```

Sintoma:

```text
workflow was not found
```

Si en el futuro se habilita reusable workflow access entre repos privados, revisar:

```text
Settings
Actions
General
```

Validar:

```text
Actions permissions
Workflow permissions
Access to reusable workflows
```

La organizacion o repos deberian permitir que los repos satelite invoquen:

```text
miguelurueta/DocuArchiCore/.github/workflows/reusable-multirepo-backend-build.yml@main
```

Mientras eso no este disponible, no usar callers cross-repo.

## Instalacion en DocuArchiCore

`DocuArchiCore` debe contener:

```text
.github/workflows/reusable-multirepo-backend-build.yml
.github/workflows/multirepo-backend-build.yml
```

Validar con:

```text
Actions
Multi Repo Backend Build
Run workflow
```

## Instalacion en Repos Satelite

Copiar:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

como:

```text
.github/workflows/multirepo-backend-build.yml
```

en cada repo satelite.

Reemplazar:

```text
<REPO_NAME>
```

por el repo exacto.

Ejemplos:

```powershell
$changedRepo = "DocuArchi.Api"
```

```powershell
$changedRepo = "MiApp.Services"
```

## Branch Protection

Configurar en cada repo:

```text
Settings
Branches
Branch protection rules
Add branch protection rule
```

Branch name pattern:

```text
main
```

Activar:

```text
Require a pull request before merging
Require status checks to pass before merging
Require branches to be up to date before merging
Require conversation resolution before merging
```

Si el equipo usa administradores protegidos, evaluar:

```text
Do not allow bypassing the above settings
```

## Required Check

El check esperado normalmente se vera como una de estas variantes:

```text
Multi Repo Backend Build / multirepo-build
multirepo-build / Multi Repo Backend Build
```

Confirmar el nombre real despues del primer run en:

```text
Pull request
Checks
```

Luego agregar ese check como requerido en branch protection.

No escribir manualmente un nombre supuesto si GitHub muestra una variante. El nombre real de GitHub es la fuente de verdad.

## Pruebas Obligatorias de Configuracion

Antes de considerar cerrada la configuracion:

1. Ejecutar `workflow_dispatch` en `DocuArchiCore`.
2. Crear PR o draft PR inocuo en `DocuArchiCore`.
3. Copiar caller a un repo satelite critico, minimo `MiApp.Services`.
4. Crear PR o draft PR inocuo en el repo satelite.
5. Confirmar que el log usa el SHA del PR para `changed_repo`.
6. Confirmar que los repos hermanos quedan en `main`.
7. Crear una rama temporal con fallo controlado de restore/build, por ejemplo un `ProjectReference` inexistente.
8. Confirmar que el workflow falla; `MSB9008` debe tratarse como error.
9. Confirmar que branch protection bloquea el merge cuando el plan GitHub permita branch protection.
10. Eliminar la rama temporal de fallo controlado.

Si GitHub devuelve `403` indicando que branch protection no esta disponible para repos privados en el plan actual, registrar esa evidencia y aplicar esta guia cuando el repo sea publico o el plan soporte reglas de proteccion.

## Activacion de Pruebas .NET

El caller permite ejecutar pruebas reales con:

```yaml
run_tests: true
```

Recomendacion:

- mantener `run_tests: false` en PR hasta estabilizar dependencias de CI;
- ejecutar `workflow_dispatch` con `run_tests: true` para diagnostico;
- activar por repo solo cuando la suite no requiera datos o servicios externos no controlados.

## E2E

No activar `Tools/e2e-agent` en este workflow.

La validacion E2E debe quedar para una fase posterior con ambiente controlado, datos preparados y criterio propio de estabilidad.

## Rollback

Si el workflow bloquea merges por una falla de infraestructura:

1. desmarcar temporalmente el required check en branch protection;
2. mantener los workflows versionados;
3. corregir token, permisos o reconstruccion;
4. ejecutar un run exitoso;
5. reactivar required check.

No eliminar el workflow como primera reaccion, porque se pierde trazabilidad del gate.
