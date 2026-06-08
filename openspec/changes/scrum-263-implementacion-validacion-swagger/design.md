## Context

- Jira issue key: SCRUM-263
- Jira summary: IMPLEMENTACION-VALIDACION-SWAGGER
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-263

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 5 - IMPLEMENTAR opsxj:api:run Y VALIDACION SWAGGER SCRUM-XXX - API Bootstrap & Validation Enterprise Acotado - API Startup + Swagger Validation + Workspace Governance + Runtime Validation Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Tooling / Developer Experience Prioridad Alta Dependencia Prompt 1/SCRUM-259 ( repo-catalog.json ), Prompt 4 ( workspace:doctor ) recomendado con fallback Impacto Onboarding, workspace local, Codespaces, diagnostico API Prompt Actua como Arquitecto Senior Backend ASP.NET Core y responsable de Tooling para el ecosistema DocuArchi.

Especialidades:

- ASP.NET Core
- Swagger/OpenAPI
- Developer Experience
- Workspace Governance
- Multi-Repo
- PowerShell Tooling
- Runtime Validation
- Codespaces
- Observabilidad
- Diagnostico de startup

Necesito crear un cambio OpenSpec para implementar:

```text
opsxj:api:run
```

como comando oficial para descubrir, arrancar y validar la API correcta del workspace.

---

# CONTEXTO

Actualmente existe confusion entre:

```text
DocuArchiCore
```

host MVC/coordinador legado, y:

```text
DocuArchi.Api
```

host API ASP.NET Core que expone Swagger.

Esta confusion provoca:

- arranques incorrectos;
- Swagger inexistente;
- perdida de tiempo en onboarding;
- diagnosticos incorrectos;
- pruebas manuales contra el host equivocado.

Swagger esta configurado en `DocuArchi.Api`.

El `launchSettings.json` actual de `DocuArchi.Api` incluye:

```text
profile: http
applicationUrl: http://localhost:5022
launchUrl: swagger
```

El endpoint Swagger principal esperado es:

```text
/swagger/v1/swagger.json
```

Tambien existen otros documentos Swagger por dominio, pero este prompt valida como minimo `v1`.

---

# OBJETIVO

Crear:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

como comando oficial para:

- localizar `DocuArchi.Api` desde `repo-catalog.json`;
- validar dependencias minimas;
- impedir que se arranque `DocuArchiCore.csproj` por error;
- arrancar la API;
- validar Swagger/OpenAPI;
- reportar errores accionables;
- soportar local Windows;
- soportar Codespaces mediante URLs configurables;
- soportar salida JSON para automatizacion futura.

---

# PRINCIPIO ARQUITECTONICO

`opsxj:api:run`:

```text
NO debe conocer rutas hardcodeadas
```

Debe consumir:

```text
openspec/context/repo-catalog.json
```

como fuente de verdad.

PROHIBIDO:

- usar `..\\DocuArchi.Api\\DocuArchi.Api.csproj` hardcodeado;
- inferir el proyecto por nombre de carpeta sin validar catalogo;
- arrancar `DocuArchiCore.csproj`;
- modificar `.sln` o `.csproj`;
- implementar bootstrap completo de repos;
- implementar doctor completo;
- implementar enforcement CI;
- implementar publicacion IIS.

---

# COMPATIBILIDAD CON PROMPTS PREVIOS Y FUTUROS

Este prompt debe respetar:

- Prompt 1/SCRUM-259: catalogo multi-repo versionado.
- Prompt 2/SCRUM-260: `workspace:guard`.
- Prompt 3/SCRUM-261: gates CLI.
- Prompt 4: `workspace:bootstrap` y `workspace:doctor`.

Dependencia operativa:

- Si `opsxj:workspace:doctor` existe, `api:run` debe ejecutarlo en modo rapido/advisory antes de arrancar.
- Si `opsxj:workspace:doctor` aun no existe, `api:run` debe ejecutar un preflight local minimo y reportar warning claro, sin fallar solo por ausencia del doctor.

Este prompt NO debe implementar:

- bootstrap de repos: Prompt 4 / Prompt 9;
- doctor completo: Prompt 4;
- secret scanner enterprise: Prompt 2C / Prompt 7;
- enforcement CI/Codespaces obligatorio: Prompt 2D;
- limpieza de clones ambiguos: Prompt 8;
- publicacion IIS: tooling `opsxdeploy`.

---

# COMANDOS OFICIALES

Agregar script npm en:

```text
Tools/jira-open/package.json
```

Comandos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -Output json
```

Parametros minimos:

```powershell
-Port 5022
-Urls http://localhost:5022
-TimeoutSeconds 60
-LaunchProfile http
-NoBrowser
-ValidateOnly
-KeepRunning
-Output json
```

Para Codespaces:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -Urls http://0.0.0.0:5022 -NoBrowser
```

---

# WORKSPACE MODES

Soportar y reportar:

## FULL

Todos los repos requeridos estan presentes.

Permite:

- build/preflight;
- run;
- Swagger;
- validacion completa.

## PARTIAL

Algunos repos estan presentes.

Regla:

`PARTIAL` solo permite run/Swagger si `DocuArchi.Api` y todos sus ProjectReference requeridos para compilar estan presentes.

Si faltan referencias requeridas:

- FAIL controlado;
- mensaje accionable indicando repo faltante;
- no intentar `dotnet run`.

## CATALOG_ONLY

Solo existe catalogo o no esta materializado el repo API.

Permite:

- `-ValidateOnly` de catalogo;
- resolucion logica de `DocuArchi.Api`;
- reporte de repos faltantes.

No permite:

- build;
- startup;
- Swagger real.

Resultado esperado para `CATALOG_ONLY + -ValidateOnly`:

```text
PASS/WARN catalog validation only
```

No debe afirmar que API o Swagger reales fueron validados.

---

# SOURCE OF TRUTH

Resolver `DocuArchi.Api` desde:

```text
repo-catalog.json
```

Usar como minimo:

- `name` o `canonicalName`;
- `role`;
- `relativePath`;
- `projectFile`;
- `validationCommands`;
- `requiredForBackendBuild`;
- `allowedProjectReferences`.

Validar que el repo con rol API sea:

```text
DocuArchi.Api
```

y que el proyecto sea:

```text
DocuArchi.Api.csproj
```

Confirmar explicitamente que:

```text
DocuArchiCore.csproj
```

no se usa como proyecto de startup.

---

# RESPONSABILIDADES

1. Cargar y validar `repo-catalog.json`.
2. Detectar workspace mode.
3. Ejecutar `workspace:doctor` rapido/advisory si existe.
4. Si no existe doctor, ejecutar preflight minimo local.
5. Resolver `DocuArchi.Api` desde catalogo.
6. Validar que el proyecto API existe.
7. Validar que el workspace tiene ProjectReferences requeridos.
8. Validar puerto/URL.
9. Validar launch profile si se usa.
10. Ejecutar `dotnet run` con proyecto resuelto.
11. Esperar startup hasta `-TimeoutSeconds`.
12. Validar Swagger.
13. Aplicar fallback health solo si existe.
14. Reportar resultado humano y JSON.
15. Limpiar proceso en `-ValidateOnly`.

---

# VALIDACION RUNTIME OBLIGATORIA

Validar:

- `repo-catalog.json` inexistente;
- `repo-catalog.json` invalido;
- `DocuArchi.Api` no declarado;
- rol API ausente o ambiguo;
- `relativePath` fuera del workspace;
- `projectFile` vacio;
- `.csproj` inexistente;
- `DocuArchiCore.csproj` seleccionado por error;
- launch profile inexistente cuando se especifica;
- Swagger endpoint vacio;
- timeout invalido;
- puerto invalido;
- URL invalida;
- puerto ocupado;
- proceso previo escuchando;
- workspace inconsistente;
- workspace `CATALOG_ONLY` en modo run;
- ProjectReference faltante;
- `dotnet` inexistente;
- SDK incompatible.

Si falla:

- error controlado;
- mensaje accionable;
- exit code apropiado;
- reporte JSON con `status = FAIL`.

---

# VALIDACION DE PUERTO Y URLS

Puerto default:

```text
5022
```

Validar:

- puerto disponible;
- puerto escuchando despues de startup;
- proceso existente;
- URL valida.

Si el puerto esta ocupado:

- si el usuario paso `-Port` o `-Urls`, fallar con mensaje accionable;
- si usa defaults, puede intentar `5023`, `5024`, `5025` o siguiente puerto libre;
- reportar puerto seleccionado y motivo del cambio.

Para Codespaces:

- permitir `-Urls <http://0.0.0.0:<port>>`;
- no asumir que `localhost` es la unica URL operativa;
- construir Swagger URL de validacion con endpoint local equivalente cuando sea necesario.

---

# EJECUCION

Comando base:

```powershell
dotnet run --project <ApiProject> --launch-profile <LaunchProfile>
```

`<ApiProject>` debe venir del catalogo.

`<LaunchProfile>` default:

```text
http
```

Si se usa `-Urls`, debe preferirse:

```powershell
dotnet run --project <ApiProject> --urls <Urls>
```

o variable:

```text
ASPNETCORE_URLS
```

segun la opcion mas compatible con el proyecto.

Documentar la estrategia elegida.

---

# VALIDACION SWAGGER OBLIGATORIA

Validar:

```text
/swagger/v1/swagger.json
```

Debe comprobar:

- HTTP 200;
- JSON valido;
- propiedad `openapi` existe;
- `info.version` existe;
- `paths` existe;
- `paths` no esta vacio;
- `components.schemas` existe o se reporta si falta.

No exigir que todos los documentos por dominio pasen en este ticket.

Eso puede ampliarse despues.

---

# FALLBACK HEALTH

Si Swagger falla, intentar:

```text
/health
```

solo si:

- el endpoint existe;
- el proyecto lo declara;
- o el usuario lo solicita con parametro futuro.

Si `/health` no existe:

- reportar `health endpoint not configured`;
- no convertirlo en error adicional.

Resultado posible:

- Swagger FAIL + health PASS;
- Swagger FAIL + health not configured;
- startup FAIL.

---

# LIFECYCLE DE MODOS

## Modo normal

`opsxj:api:run`:

- ejecuta preflight;
- arranca API;
- valida Swagger;
- deja el proceso vivo por defecto para uso del desarrollador;
- abre navegador solo si no se usa `-NoBrowser` y el entorno lo permite.

## `-NoBrowser`

- ejecuta preflight;
- arranca API;
- valida Swagger;
- no abre navegador.

## `-ValidateOnly`

Debe tener semantica clara:

- valida catalogo;
- valida proyecto;
- valida workspace minimo;
- puede ejecutar build/preflight;
- si valida Swagger real, debe arrancar temporalmente;
- debe detener el proceso al finalizar;
- no abre navegador;
- no deja proceso vivo.

## `-KeepRunning`

Si se combina con `-ValidateOnly`, debe ser invalido o ignorado con error claro.

Recomendacion:

```text
-ValidateOnly y -KeepRunning son mutuamente excluyentes.
```

---

# OBSERVABILIDAD OBLIGATORIA

Crear:

```text
ApiRunExecutionContext
```

Campos minimos:

- runId;
- workspaceMode;
- repoCatalogVersion;
- apiRepo;
- apiProject;
- launchProfile;
- urls;
- selectedPort;
- swaggerUrl;
- startupDurationMs;
- swaggerDurationMs;
- validationResult;
- processId;
- keepRunning;
- warnings;
- errors.

---

# LOGGING

Information:

- catalogo cargado;
- API encontrada;
- doctor/preflight ejecutado;
- puerto seleccionado;
- API iniciada;
- Swagger validado.

Warning:

- workspace parcial;
- `workspace:doctor` no disponible;
- puerto ocupado;
- puerto alternativo usado;
- fallback aplicado;
- health no configurado.

Error:

- catalogo invalido;
- proyecto inexistente;
- build fail;
- startup fail;
- Swagger fail;
- workspace incompatible.

---

# SALIDA HUMANA

Formato PASS:

```text
PASS api:run

API:
DocuArchi.Api

Project:
D:\...\DocuArchi.Api\DocuArchi.Api.csproj

Port:
5022

Swagger:
OK

Startup:
4.3s
```

Formato FAIL:

```text
FAIL api:run

Project:
DocuArchi.Api

Problem:
Swagger endpoint not reachable.

Expected:
API should expose /swagger/v1/swagger.json
```

---

# SALIDA JSON

Soportar:

```powershell
-Output json
```

Formato minimo:

```json
{
  "status": "PASS",
  "workspaceMode": "full",
  "apiRepo": "DocuArchi.Api",
  "apiProject": "DocuArchi.Api.csproj",
  "port": 5022,
  "urls": "http://localhost:5022",
  "swaggerValidated": true,
  "keepRunning": true,
  "warnings": [],
  "errors": []
}
```

---

# PRUEBAS OBLIGATORIAS

Crear pruebas PowerShell dentro de:

```text
Tools/jira-open/
```

Script sugerido:

```text
test-api-run.ps1
```

Agregar script npm:

```json
"opsxj:test-api-run": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-api-run.ps1"
```

Casos minimos:

- repo-catalog valido;
- repo-catalog invalido;
- proyecto API ausente;
- `.csproj` ausente;
- launch profile ausente;
- `DocuArchiCore.csproj` rechazado;
- puerto ocupado;
- puerto alternativo;
- startup OK con servidor HTTP falso o proceso controlado;
- startup timeout;
- Swagger OK;
- Swagger invalido;
- health fallback opcional;
- `CATALOG_ONLY + -ValidateOnly`;
- `CATALOG_ONLY + run` falla;
- `PARTIAL` sin referencias falla;
- `PARTIAL` con API y referencias requeridas permite run;
- `-ValidateOnly` no deja proceso colgado;
- `-NoBrowser`;
- `-Output json`;
- `-Urls <http://0.0.0.0:<port>>` para Codespaces.

IMPORTANTE:

Las pruebas no deben depender de levantar la API real contra BD real.

Usar:

- fixtures temporales;
- proyecto API minimo de prueba si aplica;
- servidor HTTP falso para Swagger;
- mocks de catalogo;
- procesos controlados.

---

# PRUEBAS E2E DE TOOLING

## E2E-001

Workspace completo.

Resultado esperado:

```text
PASS
```

## E2E-002

Workspace parcial con API y referencias presentes.

Resultado esperado:

```text
PASS + warning
```

## E2E-003

Workspace parcial sin referencia requerida.

Resultado esperado:

```text
FAIL accionable
```

## E2E-004

`CATALOG_ONLY + -ValidateOnly`.

Resultado esperado:

```text
PASS/WARN catalog validation only
```

## E2E-005

`CATALOG_ONLY + run`.

Resultado esperado:

```text
FAIL
```

## E2E-006

Swagger inexistente.

Resultado esperado:

```text
FAIL
```

## E2E-007

Puerto default ocupado.

Resultado esperado:

```text
puerto alternativo o FAIL accionable segun parametros
```

---

# OPENSPEC OBLIGATORIO

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

## proposal.md

Justificar:

- onboarding;
- Developer Experience;
- validacion automatica;
- reduccion de errores locales;
- diferencia entre `DocuArchiCore` y `DocuArchi.Api`.

## design.md

Definir:

- lifecycle;
- startup;
- timeout;
- validacion Swagger;
- workspace modes;
- output;
- observabilidad;
- Codespaces;
- fallback si `workspace:doctor` no existe.

## tasks.md

Debe incluir:

1. resolver catalogo;
2. detectar workspace mode;
3. preflight/doctor;
4. validar puerto/URLs;
5. arrancar API;
6. validar Swagger;
7. fallback health opcional;
8. output humano/JSON;
9. pruebas;
10. documentacion.

## sync.md

Impacto esperado:

| Repo | Impacto esperado |
| --- | --- |
| DocuArchiCore | implementation_required |
| DocuArchi.Api | validation_only |
| MiApp.Services | validation_only |
| MiApp.Repository | validation_only |
| CI | no_code_change |
| Codespaces | no_code_change |

No modificar `DocuArchi.Api` salvo que el descubrimiento demuestre una incompatibilidad real de launch/Swagger y se documente con PR separado o sync explicito.

---

# SPECS OBLIGATORIAS

Agregar escenarios:

- `api:run` usa `DocuArchi.Api` desde catalogo;
- `api:run` rechaza `DocuArchiCore.csproj`;
- `api:run` valida Swagger;
- `api:run` no depende de `DocuArchiCore.Web`;
- `api:run` muestra error claro si el puerto esta ocupado;
- `api:run` soporta puerto alternativo;
- `api:run` soporta `-Urls` para Codespaces;
- `ValidateOnly` no deja proceso colgado;
- `CATALOG_ONLY + ValidateOnly` no afirma Swagger real;
- `PARTIAL` solo corre si API y referencias requeridas existen;
- salida JSON es estable.

---

# DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-ApiRun-Lifecycle.md
```

Debe incluir:

- lifecycle;
- catalogo;
- doctor/preflight;
- startup;
- Swagger;
- health fallback opcional;
- troubleshooting;
- workspace modes;
- Codespaces;
- parametros;
- limites frente a Prompt 4, 2C, 2D y publicacion IIS.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

- `api:run`;
- onboarding;
- Swagger validation;
- workspace modes;
- diferencia `DocuArchiCore` vs `DocuArchi.Api`.

---

# BUILD / VALIDACION

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-api-run
```

```powershell
openspec.cmd validate <change-name> --strict
```

Si se ejecuta API real, reportar:

- puerto;
- URL Swagger;
- resultado;
- si el proceso queda vivo o fue limpiado.

Build .NET completo solo aplica si se modifica codigo productivo. Si solo se toca tooling y documentacion, documentar que no aplica.

---

# ENTREGABLES

Codigo:

- `api-run.ps1` o integracion equivalente en `opsxj.ps1`;
- script npm `opsxj:api:run`;
- integracion catalogo;
- validacion Swagger;
- fallback health opcional;
- observabilidad;
- tests.

OpenSpec:

- proposal;
- design;
- tasks;
- sync;
- specs.

Documentacion:

- lifecycle;
- troubleshooting;
- onboarding;
- Codespaces.

Reporte:

- archivos modificados;
- validaciones;
- riesgos residuales;
- deuda fuera de alcance.

---

# CRITERIOS DE ACEPTACION

- Usa `repo-catalog.json`.
- No usa rutas hardcodeadas.
- Resuelve `DocuArchi.Api`.
- Rechaza `DocuArchiCore.csproj`.
- Valida workspace minimo.
- Valida Swagger.
- Soporta `-ValidateOnly`.
- Soporta `-NoBrowser`.
- Soporta `-Output json`.
- Soporta `-Port`, `-Urls`, `-TimeoutSeconds` y `-LaunchProfile`.
- Soporta workspace modes.
- Soporta Codespaces con `0.0.0.0`.
- Puerto alternativo documentado.
- Health fallback es opcional y no genera falso error si no existe.
- Observabilidad completa.
- Documentacion actualizada.
- Pruebas no dependen de BD real.
- OpenSpec completo y valido.

---

# INSTRUCCION FINAL

Implementar `opsxj:api:run` como comando oficial para descubrimiento, arranque y validacion de `DocuArchi.Api`, utilizando exclusivamente `repo-catalog.json`, soportando workspaces completos/parciales/catalog-only con semantica correcta, validacion Swagger/OpenAPI, fallback health opcional, parametros para local Windows y Codespaces, observabilidad y experiencia de onboarding consistente, sin invadir el alcance de Prompt 4, Prompt 2C, Prompt 2D ni publicacion IIS.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-263-implementacion-validacion-swagger.