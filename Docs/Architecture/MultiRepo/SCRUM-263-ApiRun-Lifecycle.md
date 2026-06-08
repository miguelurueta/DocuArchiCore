# SCRUM-263 - Api Run Lifecycle

## Objetivo

SCRUM-263 implementa el comando oficial:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

El objetivo es eliminar la ambiguedad entre `DocuArchiCore` y `DocuArchi.Api` al levantar Swagger. El comando resuelve la API desde `openspec/context/repo-catalog.json`, valida el workspace, arranca el proyecto correcto y comprueba que `/swagger/v1/swagger.json` responda con un contrato OpenAPI valido.

## Alcance Implementado

| Artefacto | Tipo | Cambio | Mejora | Correccion |
|---|---|---|---|---|
| `Tools/jira-open/api-run.ps1` | Codigo tooling | Nuevo comando de lifecycle API | Arranque estandarizado de `DocuArchi.Api` | Evita iniciar `DocuArchiCore.csproj` por error |
| `Tools/jira-open/test-api-run.ps1` | Pruebas tooling | Fixtures temporales y servidor Swagger falso | Validacion repetible sin depender de BD ni API real | Cubre errores de catalogo, workspace y parametros |
| `Tools/jira-open/package.json` | NPM scripts | Agrega `opsxj:api:run` y `opsxj:test-api-run` | Unifica ejecucion por npm desde repo root | Evita invocar scripts PowerShell manualmente |
| `Tools/jira-open/.opsxj/reports/api-run-report.json` | Reporte runtime | Salida machine-readable | Soporte para CI/Codespaces/tooling futuro | Diagnostico reproducible de fallas |
| `Docs/Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md` | Documentacion | Documento tecnico del cambio | Manual para desarrollador/tester | Reduce conocimiento tribal |
| `Tools/jira-open/README.md` | Documentacion operativa | Uso rapido del comando | Descubrimiento del comando | Evita confundir `workspace:doctor` con `api:run` |
| `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` | Arquitectura | Actualizacion SCRUM-263 | Cierra recomendacion H5/H9 | Documenta alcance y limites |

## Flujo Normal

```text
repo-catalog.json
  -> resolver DocuArchi.Api
  -> validar workspace mode
  -> ejecutar workspace:doctor advisory
  -> validar ProjectReferences
  -> resolver puerto/URL
  -> dotnet run --project <DocuArchi.Api.csproj>
  -> esperar startup
  -> validar /swagger/v1/swagger.json
  -> generar api-run-report.json
```

El comando no busca la API por rutas hardcodeadas. La ubicacion del repo, el `.csproj` y el rol se toman del catalogo versionado.

## Comandos

Arranque normal:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

Validacion sin dejar proceso vivo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
```

Arranque sin navegador:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
```

Salida JSON:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -Output json
```

Codespaces o bind explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -Urls http://0.0.0.0:5022 -NoBrowser
```

## Parametros

| Parametro | Uso | Comportamiento |
|---|---|---|
| `-ValidateOnly` | CI, doctor avanzado, pruebas locales | Arranca, valida Swagger y detiene el proceso. |
| `-NoBrowser` | Codespaces/headless/local tecnico | No abre navegador. |
| `-KeepRunning` | Sesion interactiva | Mantiene proceso vivo. Es incompatible con `-ValidateOnly`. |
| `-Port <n>` | Puerto local preferido | Si el puerto default esta ocupado, se intenta 5023-5025 solo cuando no fue explicitado. |
| `-Urls <url>` | Bind completo | Permite `http://0.0.0.0:<port>` para Codespaces; valida por `localhost`. |
| `-TimeoutSeconds <n>` | Startup controlado | Falla con diagnostico si Swagger no responde dentro del timeout. |
| `-LaunchProfile <name>` | Perfil de `launchSettings.json` | Default `http`; se valida antes del arranque cuando no se usa `-Urls`. |
| `-Output json` | CI/tooling | Imprime JSON y genera reporte. |
| `-SkipDoctor` | Pruebas o diagnostico focal | Omite `workspace-doctor.ps1`; no debe ser el default operativo. |

## Workspace Modes

| Modo | Definicion | Comportamiento |
|---|---|---|
| `FULL` | Repos backend requeridos materializados | Permite startup y validacion Swagger. |
| `PARTIAL` | Algunos repos requeridos materializados | Permite continuar solo si `DocuArchi.Api` y sus referencias requeridas existen. |
| `CATALOG_ONLY` | Solo catalogo y repo coordinador | `-ValidateOnly` valida catalogo y advierte que Swagger no fue probado; run normal falla. |

`DocuArchiCore.Web` no participa en el modo backend. Permanece opcional y no se exige para Swagger.

## Contratos Arquitectonicos

| Contrato | Validacion |
|---|---|
| API correcta | El proyecto resuelto debe ser `DocuArchi.Api.csproj`. |
| MVC no valido | `DocuArchiCore.csproj` se rechaza explicitamente como startup de API. |
| Catalogo obligatorio | Sin `openspec/context/repo-catalog.json` valido, el comando falla. |
| Sin rutas hardcodeadas | Repo y proyecto salen del catalogo. |
| Referencias requeridas | Se inspeccionan `ProjectReference` de `DocuArchi.Api`. |
| Swagger real | `/swagger/v1/swagger.json` debe devolver HTTP 200, JSON valido, `openapi`, `info.version` y `paths` no vacio. |
| ValidateOnly limpio | El proceso se detiene siempre al terminar la validacion. |

## Reporte

Ruta:

```text
Tools/jira-open/.opsxj/reports/api-run-report.json
```

Campos principales:

| Campo | Descripcion |
|---|---|
| `status` | `PASS`, `WARN` o `FAIL`. |
| `workspaceMode` | `FULL`, `PARTIAL`, `CATALOG_ONLY` o `UNKNOWN`. |
| `catalogVersion` | Version leida del catalogo. |
| `apiRepo` | Repo resuelto, esperado `DocuArchi.Api`. |
| `apiProject` | Proyecto usado para startup. |
| `port` / `urls` | Puerto y URL seleccionados. |
| `swaggerUrl` | Endpoint validado. |
| `swaggerValidated` | Booleano de validacion Swagger real. |
| `doctor` | Resultado de preflight `workspace:doctor`. |
| `warnings` / `errors` | Hallazgos accionables. |
| `durationMs` | Duracion total. |

## Troubleshooting

| Sintoma | Causa probable | Accion |
|---|---|---|
| `DocuArchi.Api is not declared` | Catalogo incompleto o corrupto | Revisar `openspec/context/repo-catalog.json`. |
| `Resolved API project must be DocuArchi.Api.csproj` | Catalogo apunta a proyecto equivocado | Corregir `projectFile` del repo API. |
| `DocuArchi.Api repo is missing` | Workspace no materializado | Ejecutar `opsxj:workspace:bootstrap`. |
| `missing_project_reference` | Falta repo hermano o csproj referenciado | Ejecutar bootstrap o corregir layout. |
| `launch_profile_missing` | Falta perfil en `launchSettings.json` | Usar `-Urls` o corregir profile `http`. |
| `Requested port is already occupied` | Puerto explicitado en uso | Cambiar `-Port` o liberar proceso. |
| `swagger_unreachable` | Startup fallo, timeout, puerto incorrecto o API no expone Swagger | Revisar reporte y ejecutar build/API manual si aplica. |
| `CATALOG_ONLY` con run normal | No hay API materializada | Usar bootstrap antes de run real. |

## Pruebas Implementadas

El script `Tools/jira-open/test-api-run.ps1` cubre:

- `CATALOG_ONLY + -ValidateOnly`;
- `CATALOG_ONLY + run` fallando;
- rechazo de `DocuArchiCore.csproj`;
- workspace parcial con referencia faltante;
- `-ValidateOnly` con Swagger OK y limpieza de proceso;
- bind `http://0.0.0.0:<port>` para Codespaces;
- conflicto `-ValidateOnly` + `-KeepRunning`.

El servidor Swagger falso usa `TcpListener` para evitar dependencia de `HttpListener`, que no esta disponible en todos los hosts PowerShell.

## Limites Del Cambio

SCRUM-263 no implementa:

- sincronizacion Git de repos;
- bootstrap de workspace;
- secret scanner enterprise;
- enforcement CI obligatorio;
- cambios en controllers, services, DTOs, repositories o `.csproj` productivos;
- arranque con MySQL real ni datos funcionales de negocio.

Esos alcances pertenecen a SCRUM-260, SCRUM-261, SCRUM-262 y prompts posteriores.

