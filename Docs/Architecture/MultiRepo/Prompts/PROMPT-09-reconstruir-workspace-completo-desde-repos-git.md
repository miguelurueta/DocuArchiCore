# Prompt 9 - Reconstruir workspace completo desde repos Git

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior de DevEx, Git y automatizacion multi-repo.

Necesito crear un cambio OpenSpec especifico para que cualquier desarrollador, tester o responsable IIS pueda reconstruir el workspace backend completo desde Git con un flujo repetible.

Problema:

Hoy un usuario puede clonar `DocuArchiCore`, pero el proyecto no queda funcional porque la solucion espera repos hermanos. Esto provoca errores de referencias, builds incompletos y Swagger no inicia. Necesitamos un comando formal que reconstruya el layout completo desde remotos Git, sin conocimiento tribal.

Objetivo:

Implementar un flujo de reconstruccion desde Git partiendo de un equipo limpio o workspace vacio.

Flujo objetivo para Windows local:

```powershell
cd D:\imagenesda\GestorDocumental
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore -Materialization required
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
```

Layout esperado despues del comando:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\
  DocuArchiCore\
  DocuArchi.Api\
  DocuArchiCore.Abstractions\
  MiApp.DTOs\
  MiApp.Models\
  MiApp.Repository\
  MiApp.Services\
```

`DocuArchiCore.Web` no debe clonarse por defecto. Debe quedar fuera del backend bootstrap salvo que el usuario especifique:

```powershell
-IncludeOptionalRepos DocuArchiCore.Web
```

o que el ticket tenga impacto UI explicito.

Requisitos funcionales:

1. El comando debe leer `openspec/context/repo-catalog.json`.
2. Cada repo debe tener `remoteUrl`, `path`, `defaultBranch`, `requiredForBackendBuild`.
3. El comando debe calcular rutas absolutas desde `-WorkspaceRoot`.
4. Si falta un repo requerido, debe ejecutar `git clone`.
5. Si existe la carpeta y no es repo Git, debe fallar con mensaje claro.
6. Si existe repo Git con origin distinto al catalogo, debe fallar o pedir confirmacion en modo interactivo.
7. Si existe repo con cambios locales, no debe hacer pull.
8. Si existe repo limpio, debe hacer fetch/pull solo si el modo lo permite.
9. Debe validar que `DocuArchiCore.sln` resuelve todos los proyectos.
10. Debe ejecutar `dotnet restore DocuArchiCore.sln`.
11. Debe ejecutar `workspace:guard --Mode advisory`.
12. Debe ejecutar build minimo.
13. Debe mostrar resumen final por repo: missing, cloned, existing, dirty, synced, failed.

Modos:

```powershell
-DryRun
-Materialization required|on_demand
-IncludeOptionalRepos <repo1,repo2>
-SkipPull
-SkipRestore
-SkipBuild
-NonInteractive
```

Salida esperada:

```text
Workspace Bootstrap
Root: D:\imagenesda\GestorDocumental\DocuArchiCore

Repos:
- DocuArchiCore: existing, clean
- DocuArchi.Api: cloned
- DocuArchiCore.Abstractions: cloned
- MiApp.DTOs: cloned
- MiApp.Models: cloned
- MiApp.Repository: cloned
- MiApp.Services: cloned
- DocuArchiCore.Web: skipped optional

Restore: passed
Guard: advisory warnings found
Build: passed
Swagger validation: passed
```

Requisitos no funcionales:

- No guardar secretos.
- No borrar carpetas.
- No pisar cambios locales.
- No hacer checkout forzado.
- No usar rutas absolutas quemadas excepto en ejemplos.
- Debe funcionar en Windows local y ser adaptable a Codespaces.

Entregables OpenSpec:

- `proposal.md`: reconstruccion desde Git para workspace multi-repo.
- `design.md`: algoritmo completo, modos, errores, catalogo, seguridad.
- `tasks.md`: implementacion por pasos.
- `sync.md`: impacto por repo.
- specs:
  - reconstruye workspace desde solo repo coordinador;
  - clona repos requeridos faltantes;
  - omite `DocuArchiCore.Web` por defecto;
  - detecta origin incorrecto;
  - no pisa cambios locales;
  - valida solucion y build;
  - reporta Swagger si `api:run -ValidateOnly` se ejecuta.

Validacion final:

Crear una prueba automatizada con repos Git temporales/fakes para simular:

1. workspace vacio;
2. repo requerido faltante;
3. repo existente limpio;
4. repo existente dirty;
5. origin incorrecto;
6. repo opcional omitido.
````

