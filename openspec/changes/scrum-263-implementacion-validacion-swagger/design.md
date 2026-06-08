## Context

- Jira issue key: `SCRUM-263`
- Jira summary: `IMPLEMENTACION-VALIDACION-SWAGGER`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-263
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-05-implementar-opsxj-api-run-y-validacion-swagger.md`
- Catalogo base: `openspec/context/repo-catalog.json`
- Doctor base: `Tools/jira-open/workspace-doctor.ps1`

## Problem Statement

El workspace backend puede reconstruirse y diagnosticarse con SCRUM-262, pero aun falta un comando oficial para levantar la API correcta y validar Swagger.

El error operativo actual es arrancar `DocuArchiCore.csproj` o una ruta hardcodeada en vez de `DocuArchi.Api`. Eso genera fallas falsas de Swagger, diagnosticos incorrectos y onboarding lento.

## Scope

### In Scope

- `Tools/jira-open/api-run.ps1`.
- Scripts npm:
  - `opsxj:api:run`
  - `opsxj:test-api-run`
- Reporte:
  - `Tools/jira-open/.opsxj/reports/api-run-report.json`
- Resolucion de `DocuArchi.Api` desde `repo-catalog.json`.
- Preflight via `workspace:doctor` cuando exista.
- Fallback de preflight minimo si doctor no existe.
- Validacion de workspace modes `FULL`, `PARTIAL`, `CATALOG_ONLY`.
- Validacion de puerto, URL, launch profile, startup y Swagger.
- Salida humana y JSON.
- Pruebas con fixtures temporales, sin BD real.
- Documentacion tecnica.

### Out Of Scope

- Cambios en `DocuArchi.Api` salvo incompatibilidad real documentada y aprobada.
- Cambios productivos de controllers, services, repositories, DTOs o modelos.
- Bootstrap de repos.
- Secret scanner enterprise.
- Enforcement CI/Codespaces.
- Publicacion IIS.

## Source Of Truth

`api-run.ps1` debe leer:

```text
openspec/context/repo-catalog.json
```

Campos requeridos:

- `catalogVersion`
- `repos[].name`
- `repos[].canonicalName`
- `repos[].role`
- `repos[].relativePath`
- `repos[].projectFile`
- `repos[].requiredForBackendBuild`
- `allowedProjectReferences`

Reglas:

- resolver el repo API por `name = DocuArchi.Api` o `role = api-boundary`;
- exigir `projectFile = DocuArchi.Api.csproj`;
- rechazar `DocuArchiCore.csproj` como startup project;
- no usar rutas hardcodeadas como `..\DocuArchi.Api\...`;
- no depender de `DocuArchiCore.Web`.

## Command Contract

Comandos oficiales:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -Output json
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -Urls http://0.0.0.0:5022 -NoBrowser
```

Parametros:

| Parametro | Default | Descripcion |
|---|---:|---|
| `-RepoRoot` | repo actual | Repo coordinador `DocuArchiCore`. |
| `-WorkspaceRoot` | padre de `RepoRoot` | Carpeta de repos hermanos. |
| `-Port` | `5022` | Puerto preferido. |
| `-Urls` | `http://localhost:5022` | URL usada para arrancar la API. |
| `-TimeoutSeconds` | `60` | Tiempo maximo para startup/Swagger. |
| `-LaunchProfile` | `http` | Perfil de launchSettings. |
| `-NoBrowser` | false | No abrir navegador. |
| `-ValidateOnly` | false | Validar y detener proceso temporal. |
| `-KeepRunning` | true en modo normal | Dejar proceso vivo. |
| `-Output` | `human` | `human` o `json`. |

`-ValidateOnly` y `-KeepRunning` son mutuamente excluyentes.

## Lifecycle

### Modo Normal

1. Cargar catalogo.
2. Resolver API.
3. Ejecutar doctor/preflight.
4. Validar proyecto y referencias.
5. Validar puerto/URL.
6. Arrancar `dotnet run`.
7. Esperar startup.
8. Validar Swagger.
9. Abrir navegador salvo `-NoBrowser`.
10. Dejar proceso vivo por defecto.

### `-ValidateOnly`

1. Ejecutar las mismas validaciones.
2. Si el workspace permite startup, arrancar temporalmente.
3. Validar Swagger.
4. Detener proceso.
5. No abrir navegador.

### `CATALOG_ONLY`

`-ValidateOnly` puede validar catalogo y resolver la API logicamente, pero no debe afirmar que Swagger real paso.

Run normal en `CATALOG_ONLY` debe fallar con mensaje accionable.

## Workspace Modes

| Modo | Regla |
|---|---|
| `FULL` | Todos los repos requeridos existen; permite startup y Swagger. |
| `PARTIAL` | Solo permite run si `DocuArchi.Api` y sus ProjectReferences requeridas existen. |
| `CATALOG_ONLY` | Solo permite validacion de catalogo en `-ValidateOnly`; no run real. |

## Startup Strategy

El comando base sera:

```powershell
dotnet run --project <ApiProject> --launch-profile <LaunchProfile>
```

Si se especifica `-Urls`, se usara:

```powershell
dotnet run --project <ApiProject> --urls <Urls>
```

`<ApiProject>` siempre sale del catalogo.

## Swagger Validation

Endpoint minimo:

```text
/swagger/v1/swagger.json
```

Validaciones:

- HTTP 200;
- JSON valido;
- propiedad `openapi`;
- `info.version`;
- `paths`;
- `paths` no vacio;
- `components.schemas` si existe.

Otros documentos Swagger por dominio quedan fuera de este ticket.

## Health Fallback

Si Swagger falla, el comando puede intentar `/health` de forma no bloqueante:

- si `/health` existe y responde, reportar `swagger fail + health pass`;
- si no existe, reportar `health not configured`;
- no convertir ausencia de `/health` en error adicional.

## Output

Salida humana debe incluir:

- status;
- API resuelta;
- proyecto;
- URL/puerto;
- Swagger;
- duracion startup;
- ruta del reporte.

Salida JSON debe incluir:

- `status`;
- `workspaceMode`;
- `apiRepo`;
- `apiProject`;
- `port`;
- `urls`;
- `swaggerValidated`;
- `keepRunning`;
- `warnings`;
- `errors`.

## Reports

El reporte se escribe en:

```text
Tools/jira-open/.opsxj/reports/api-run-report.json
```

## Testing Strategy

Las pruebas no deben depender de BD real ni de `DocuArchi.Api` real.

Usar:

- catalogos temporales;
- proyectos API minimos de prueba;
- servidor HTTP falso para Swagger cuando aplique;
- procesos controlados;
- puertos temporales.

## Documentation Strategy

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md
```

Debe documentar:

- lifecycle;
- catalogo;
- preflight/doctor;
- startup;
- Swagger;
- health fallback;
- Codespaces;
- parametros;
- troubleshooting;
- limites frente a SCRUM-262, Prompt 7, CI y publicacion IIS.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
Tools/jira-open/README.md
```

## Risks

| Riesgo | Mitigacion |
|---|---|
| Comando arranca proyecto incorrecto | Validar catalogo y rechazar `DocuArchiCore.csproj`. |
| Proceso queda colgado en `-ValidateOnly` | Detener proceso en finally. |
| Tests dependen de BD real | Usar fixture API minima o servidor falso. |
| Puerto ocupado | Fallar si el usuario lo fijo; buscar alternativo solo para defaults. |
| Codespaces usa `0.0.0.0` | Separar URL de bind y URL local de validacion. |

