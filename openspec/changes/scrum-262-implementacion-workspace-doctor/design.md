## Context

- Jira issue key: SCRUM-262
- Jira summary: IMPLEMENTACION-WORKSPACE-DOCTOR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-262

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT 4 - IMPLEMENTAR workspace:bootstrap Y workspace:doctor SCRUM-XXX - Workspace Bootstrap & Doctor Enterprise Acotado - Multi-Repo Bootstrap + Workspace Diagnostics + Runtime Validation + Codespaces Ready Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Workspace Governance Prioridad Alta Dependencia Prompt 1/SCRUM-259 ( repo-catalog.json ), Prompt 2/SCRUM-260 ( workspace:guard ), Prompt 3/SCRUM-261 (guard gates CLI) Impacto Onboarding, desarrollo local, Codespaces, diagnostico previo a CI Prompt Actua como Arquitecto Senior de Plataforma Interna y Experiencia de Desarrollador, especialista en:

- Multi-Repo Governance
- Workspace Bootstrapping
- PowerShell Tooling
- Codespaces
- CI/CD
- Runtime Validation
- OpenSpec
- Developer Experience
- Repository Management
- Diagnostico de workspaces .NET

Necesito crear un cambio OpenSpec para implementar:

```text
opsxj:workspace:bootstrap
opsxj:workspace:doctor
```

El objetivo es que un workspace nuevo local Windows o Codespaces pueda reconstruirse y diagnosticarse sin conocimiento tribal, usando exclusivamente el catalogo multi-repo versionado como fuente de verdad.

---

# CONTEXTO

El ecosistema DocuArchi mantiene arquitectura:

```text
MULTI-REPO
```

La fuente de verdad oficial es:

```text
openspec/context/repo-catalog.json
```

El workspace backend usa repos hermanos.

El repo coordinador es:

```text
DocuArchiCore
```

La solucion principal esta en:

```text
DocuArchiCore/DocuArchiCore.sln
```

Los repos backend requeridos actualmente se declaran en `repo-catalog.json`.

`DocuArchiCore.Web` existe fisicamente, pero:

- no es requerido para build backend;
- no debe clonarse por defecto;
- no debe forzar dependencias backend;
- solo debe materializarse con impacto UI explicito.

Swagger debe levantarse desde:

```text
DocuArchi.Api
```

No desde:

```text
DocuArchiCore
```

---

# OBJETIVO

Implementar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

y:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

para:

- reconstruir workspace backend desde repos Git declarados;
- validar salud del workspace;
- soportar onboarding local;
- soportar Codespaces;
- soportar diagnostico en modo CI;
- consumir `repo-catalog.json`;
- detectar problemas temprano;
- generar reportes estructurados;
- no introducir reglas hardcodeadas duplicadas.

---

# PRINCIPIO ARQUITECTONICO OBLIGATORIO

Bootstrap y Doctor:

```text
NO conocen repos hardcodeados
```

Toda la informacion de repos, rutas, remotos, proyectos, ramas base y opcionalidad debe salir de:

```text
openspec/context/repo-catalog.json
```

PROHIBIDO:

- duplicar listas de repos;
- duplicar rutas;
- duplicar URLs remotas;
- duplicar reglas de dependencias;
- inferir `DocuArchiCore.Web` como requerido por convencion;
- modificar `.sln` o `.csproj` productivos como parte del bootstrap;
- usar clones reales de GitHub dentro de pruebas automatizadas.

---

# COMPATIBILIDAD CON PROMPTS PREVIOS Y FUTUROS

Este prompt debe respetar lo ya implementado:

- Prompt 1/SCRUM-259: catalogo multi-repo versionado.
- Prompt 2/SCRUM-260: `workspace:guard`.
- Prompt 3/SCRUM-261: gates CLI para `orchestrate:new`, `orchestrate:publish` y `orchestrate:archive`.

Este prompt NO debe implementar:

- secret scanner enterprise ni baseline avanzada de secretos: eso pertenece a Prompt 2C / Prompt 7;
- enforcement CI/Codespaces obligatorio: eso pertenece a Prompt 2D;
- `api:run` completo ni gestion avanzada de Swagger: eso pertenece a Prompt 5;
- limpieza/gobierno de clones historicos como accion destructiva: eso pertenece a Prompt 8;
- reconstruccion enterprise completa con materializacion avanzada: eso pertenece a Prompt 9.

Alcance permitido en este ticket:

- validar secretos de forma basica sin imprimir valores;
- ejecutar `workspace:guard` en modo advisory desde doctor;
- soportar `-Mode ci` como diagnostico, sin agregar workflows CI;
- soportar `-ValidateSwagger` como validacion opcional liviana, sin implementar API runner completo;
- detectar clones ambiguos y reportarlos, sin eliminarlos.

---

# COMANDOS OFICIALES

Agregar scripts npm en:

```text
Tools/jira-open/package.json
```

Comandos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
```

Opcionales:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -ValidateSwagger
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Output json
```

---

# WORKSPACE MODES

Soportar y reportar:

## FULL

Todos los repos requeridos por `repo-catalog.json` estan presentes en las rutas esperadas.

Permite:

- doctor completo;
- validacion de `.sln`;
- validacion de `.csproj`;
- restore minimo;
- validacion de ProjectReferences;
- validacion opcional Swagger.

## PARTIAL

Solo algunos repos requeridos estan presentes.

Permite:

- bootstrap incremental;
- doctor parcial;
- warnings controlados;
- deteccion de repos faltantes.

No debe intentar build completo si faltan repos requeridos.

## CATALOG_ONLY

Solo existe el repo coordinador y el catalogo, o no hay repos satelite materializados.

Permite:

- validar catalogo;
- validar prerequisitos de tooling;
- listar repos faltantes;
- preparar bootstrap.

No permite:

- build;
- restore completo;
- run;
- Swagger.

---

# RESPONSABILIDADES DE `workspace:bootstrap`

Debe:

1. Leer `openspec/context/repo-catalog.json`.
2. Validar schema minimo del catalogo.
3. Detectar `WorkspaceRoot`.
4. Permitir `-WorkspaceRoot`.
5. Validar Git disponible.
6. Validar dotnet disponible.
7. Validar Node disponible.
8. Validar npm disponible.
9. Resolver repos requeridos desde catalogo.
10. Resolver repos opcionales desde catalogo.
11. Clonar repos requeridos faltantes.
12. Clonar cada repo en la ruta relativa exacta esperada.
13. No pisar carpetas existentes.
14. No hacer pull automatico si hay cambios locales.
15. No modificar remotos automaticamente si no coinciden.
16. Validar ramas base permitidas.
17. Ejecutar restore minimo solo para repos presentes y requeridos.
18. No ejecutar restore en modo `CATALOG_ONLY`.
19. Generar reporte estructurado.
20. Mostrar resumen humano accionable.

---

# RECONSTRUCCION DESDE CERO ESPERADA

Flujo esperado:

```powershell
cd D:\imagenesda\GestorDocumental
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Despues del bootstrap backend, el layout esperado es:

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

`DocuArchiCore.Web` no debe aparecer en ese layout por defecto.

---

# REGLA `DocuArchiCore.Web`

Usar el campo real del catalogo:

```json
{
  "requiredForBackendBuild": false,
  "optional": true,
  "materializeOnlyOnExplicitImpact": true
}
```

IMPORTANTE:

No usar:

```json
"materializeOnlyWhenImpacted"
```

Ese campo no existe actualmente en `repo-catalog.json`.

`DocuArchiCore.Web` solo puede clonarse si:

- el ticket tiene impacto UI legacy explicito;
- `OPSXJ_IMPACT_REPOS` lo incluye explicitamente;
- el catalogo declara `"materializeOnlyOnExplicitImpact": true`;
- el usuario solicita materializar opcionales con un parametro explicito.

El bootstrap backend por defecto debe omitirlo.

El doctor debe clasificarlo como opcional y no fallar por su ausencia.

---

# VALIDACION RUNTIME OBLIGATORIA

Validar y reportar de forma controlada:

- `repo-catalog.json` inexistente;
- `repo-catalog.json` invalido;
- `schemaVersion` invalida;
- `catalogVersion` ausente;
- nombre canonico duplicado;
- `relativePath` vacio;
- `relativePath` que escape del workspace;
- `remoteUrl` vacio;
- `remoteUrl` invalido;
- `allowedBaseBranches` vacio para repos requeridos;
- `WorkspaceRoot` invalido;
- Git inexistente;
- dotnet inexistente;
- Node inexistente;
- npm inexistente;
- repo duplicado;
- repo fuera del workspace;
- repo en ubicacion incorrecta;
- `.csproj` inexistente para repos presentes con `projectFile`;
- `.sln` inexistente en repo coordinador;
- SDK incompatible;
- ProjectReference invalido;
- referencia circular;
- clones ambiguos `*.scrum*`;
- folders que parecen repos pero no coinciden con el catalogo.

Si falla:

- error controlado;
- mensaje accionable;
- exit code distinto de cero solo para errores reales;
- warnings para deuda o incompletitud no bloqueante segun modo.

---

# VALIDACION DE REMOTOS

Para repos presentes:

- leer `git remote get-url origin`;
- comparar con `remoteUrl` del catalogo;
- normalizar diferencias triviales si aplica (`.git`, trailing slash);
- no cambiar remoto automaticamente.

Si no coincide:

- warning;
- no sobrescribir;
- reportar repo, remoto esperado y remoto detectado;
- no imprimir credenciales si el remote contiene token.

---

# VALIDACION DE CAMBIOS LOCALES

Si un repo tiene:

```text
git status --porcelain != empty
```

Bootstrap debe:

- no hacer pull;
- no sobrescribir;
- no modificar rama;
- emitir warning;
- reportar repo afectado.

---

# RESPONSABILIDADES DE `workspace:doctor`

Debe validar:

- repos requeridos;
- rutas fisicas;
- `.csproj`;
- `.sln`;
- SDK `net10.0` segun `.csproj`, `global.json` si existe y `dotnet --list-sdks`;
- restore minimo en repos presentes;
- configuracion requerida sin imprimir secretos;
- rutas de storage requeridas si estan configuradas;
- ausencia de dependencia backend a `DocuArchiCore.Web`;
- clones ambiguos `*.scrum*`;
- repos duplicados;
- remotos incorrectos;
- ramas base no permitidas;
- ProjectReferences reales contra `allowedProjectReferences`;
- ejecucion de `workspace:guard` en modo advisory.

Doctor no debe:

- clonar repos;
- modificar archivos;
- cambiar ramas;
- hacer pull;
- borrar clones ambiguos;
- imprimir secretos.

---

# INTEGRACION CON `workspace:guard`

Doctor debe ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Objetivo:

- mostrar deuda arquitectonica;
- no bloquear el diagnostico si el guard devuelve warnings;
- reportar errores si el guard no puede ejecutarse por precondiciones rotas.

No duplicar reglas del guard dentro del doctor.

Doctor consume resultados del guard y los agrega al reporte.

---

# VALIDACION API / SWAGGER

Doctor debe resolver `DocuArchi.Api` desde:

```text
repo-catalog.json
```

Soportar parametro opcional:

```powershell
-ValidateSwagger
```

Alcance de esta validacion:

- confirmar que existe `DocuArchi.Api.csproj`;
- confirmar que el proyecto puede resolverse desde catalogo;
- confirmar launch profile o configuracion basica si existe;
- opcionalmente ejecutar una comprobacion liviana si el proceso ya esta levantado.

NO implementar en este prompt:

- `opsxj:api:run`;
- arranque robusto de API;
- healthcheck enterprise;
- administracion de puertos;
- publicacion IIS.

Eso pertenece a Prompt 5 y otros flujos de publicacion.

---

# VALIDACION BASICA DE SECRETOS

Doctor debe validar de forma basica:

- `appsettings*.json`;
- `.env`;
- archivos de configuracion local conocidos;
- connection strings;
- claves con nombres sensibles.

Reglas:

- no imprimir valores;
- reportar solo archivo, clave/tipo y severidad;
- no implementar baseline avanzada;
- no implementar scanner enterprise;
- no bloquear por falsos positivos de bajo riesgo salvo configuracion claramente insegura segun criterio documentado.

Scanner enterprise y baseline avanzada quedan fuera de este prompt.

---

# DETECCION DE CLONES AMBIGUOS

Detectar y reportar:

```text
*.scrum*
```

Tambien:

- repos duplicados;
- repos con mismo remote en varias rutas;
- repos fuera del layout esperado;
- carpetas con nombres conflictivos.

No eliminar nada.

No mover nada.

Solo reportar y documentar accion recomendada.

---

# REPORTES OBLIGATORIOS

Los reportes no deben ensuciar la raiz del repo.

Ubicacion recomendada:

```text
Tools/jira-open/.opsxj/reports/
```

Crear si no existe.

## Bootstrap

Generar:

```text
Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json
```

Formato minimo:

```json
{
  "status": "PASS",
  "workspaceMode": "full",
  "catalogVersion": "2026.06.07",
  "workspaceRoot": "",
  "reposCloned": [],
  "reposSkipped": [],
  "reposMissing": [],
  "reposFailed": [],
  "warnings": [],
  "errors": []
}
```

## Doctor

Generar:

```text
Tools/jira-open/.opsxj/reports/workspace-doctor-report.json
```

Formato minimo:

```json
{
  "status": "WARN",
  "workspaceMode": "partial",
  "catalogVersion": "2026.06.07",
  "sdk": "",
  "repos": [],
  "guardViolations": [],
  "warnings": [],
  "errors": []
}
```

Soportar:

```powershell
-Output json
```

para salida consumible por automatizacion futura.

---

# OBSERVABILIDAD OBLIGATORIA

Crear contextos internos:

```text
BootstrapExecutionContext
DoctorExecutionContext
```

Campos minimos:

- bootstrapRunId;
- doctorRunId;
- workspaceMode;
- catalogVersion;
- workspaceRoot;
- reposDetected;
- reposCloned;
- reposSkipped;
- reposMissing;
- reposFailed;
- guardViolations;
- durationMs;
- status;
- warnings;
- errors.

---

# LOGGING

Information:

- catalogo cargado;
- workspace root detectado;
- repos encontrados;
- repos clonados;
- repos omitidos;
- doctor completado.

Warning:

- workspace parcial;
- repo faltante;
- remote mismatch;
- branch no permitida;
- cambios locales;
- guard violation advisory;
- clone ambiguo.

Error:

- catalogo invalido;
- clone fail;
- restore fail;
- SDK fail;
- ProjectReference invalido;
- repo fuera del workspace.

---

# PRUEBAS OBLIGATORIAS

Crear pruebas PowerShell dentro de:

```text
Tools/jira-open/
```

Scripts sugeridos:

```text
test-workspace-bootstrap.ps1
test-workspace-doctor.ps1
```

Agregar scripts npm:

```json
"opsxj:test-workspace-bootstrap": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-workspace-bootstrap.ps1",
"opsxj:test-workspace-doctor": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-workspace-doctor.ps1"
```

Casos minimos:

- bootstrap workspace vacio con repos Git temporales/local bare repos;
- bootstrap incremental;
- repo faltante;
- repo duplicado;
- remote invalido;
- cambios locales;
- workspace full;
- workspace partial;
- workspace catalog-only;
- bootstrap no clona `DocuArchiCore.Web` por defecto;
- doctor clasifica `DocuArchiCore.Web` como opcional;
- doctor ejecuta guard advisory;
- swagger validation opcional;
- secret validation sin imprimir valores;
- clone ambiguo;
- reportes JSON generados.

IMPORTANTE:

Las pruebas no deben clonar repos reales de GitHub.

Usar:

- carpetas temporales;
- repos bare locales;
- mocks de catalogo;
- fixtures controlados.

---

# PRUEBAS E2E DE TOOLING

## E2E-001

Workspace vacio con bare repos locales.

Resultado esperado:

```text
bootstrap OK
```

## E2E-002

Workspace parcial.

Resultado esperado:

```text
bootstrap incremental
```

## E2E-003

Workspace completo.

Resultado esperado:

```text
doctor PASS o WARN controlado
```

## E2E-004

Repo requerido faltante.

Resultado esperado:

```text
warning/error controlado segun modo
```

## E2E-005

Remote incorrecto.

Resultado esperado:

```text
warning sin sobrescribir
```

## E2E-006

`DocuArchiCore.Web` ausente.

Resultado esperado:

```text
PASS/WARN no bloqueante
```

## E2E-007

`workspace:guard` advisory con warnings.

Resultado esperado:

```text
warning visible, doctor continua
```

---

# OPENSPEC OBLIGATORIO

Crear cambio OpenSpec:

```text
openspec/changes/SCRUM-XXX-...
```

Entregables:

- `proposal.md`;
- `design.md`;
- `tasks.md`;
- `sync.md`;
- specs.

## proposal.md

Debe justificar:

- onboarding;
- reproducibilidad;
- Codespaces;
- gobernanza;
- reduccion de conocimiento tribal;
- relacion con catalogo y guard.

## design.md

Debe definir:

- algoritmo bootstrap;
- algoritmo doctor;
- workspace modes;
- reportes;
- observabilidad;
- `DocuArchiCore.Web` opcional;
- validacion Swagger opcional;
- limites contra prompts futuros.

## tasks.md

Debe incluir:

1. parser catalogo;
2. resolucion WorkspaceRoot;
3. bootstrap;
4. doctor;
5. guard integration advisory;
6. Swagger validation opcional;
7. reportes;
8. pruebas;
9. documentacion;
10. validaciones.

## sync.md

Impacto esperado:

| Repo | Impacto esperado |
| --- | --- |
| DocuArchiCore | implementation_required |
| DocuArchi.Api | validation_only |
| DocuArchiCore.Abstractions | validation_only |
| MiApp.DTOs | validation_only |
| MiApp.Models | validation_only |
| MiApp.Repository | validation_only |
| MiApp.Services | validation_only |
| DocuArchiCore.Web | optional_validation_only |
| CI | no_code_change |
| Codespaces | no_code_change |

No modificar repos satelite salvo que el descubrimiento demuestre una incompatibilidad real y se documente en sync.

---

# SPECS OBLIGATORIAS

Agregar escenarios:

- bootstrap reconstruye workspace backend desde solo repo coordinador;
- bootstrap clona repos requeridos en rutas hermanas exactas;
- bootstrap no clona `DocuArchiCore.Web` por defecto;
- bootstrap detecta repo faltante;
- bootstrap no pisa cambios locales;
- bootstrap no hace pull con working tree sucio;
- doctor detecta ProjectReference roto;
- doctor detecta clone ambiguo;
- doctor no imprime secretos;
- doctor clasifica `DocuArchiCore.Web` como opcional;
- doctor ejecuta `workspace:guard` advisory;
- doctor soporta `-Mode ci` sin agregar workflow CI;
- reportes JSON se generan en `Tools/jira-open/.opsxj/reports/`.

---

# DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Bootstrap-Doctor.md
```

Debe incluir:

- lifecycle;
- comandos;
- troubleshooting;
- workspace modes;
- reportes;
- integracion con guard;
- validacion Swagger opcional;
- limites frente a Prompt 2C/2D/5/7/8/9;
- comportamiento con `DocuArchiCore.Web`;
- local Windows;
- Codespaces;
- diagnostico para CI.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar:

- bootstrap;
- doctor;
- guard integration;
- workspace modes;
- reproducibilidad;
- deuda remanente.

---

# ENTREGABLES

Codigo:

- `workspace-bootstrap.ps1`;
- `workspace-doctor.ps1`;
- scripts npm;
- reportes JSON;
- observabilidad;
- validaciones;
- pruebas.

OpenSpec:

- proposal;
- design;
- tasks;
- sync;
- specs.

Documentacion:

- manual tecnico del cambio;
- auditoria actualizada;
- troubleshooting.

Reporte final:

- archivos modificados;
- pruebas ejecutadas;
- builds/restores ejecutados;
- warnings;
- riesgos residuales;
- deuda fuera de alcance.

---

# BUILD / VALIDACION

Ejecutar como minimo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WhatIf
```

si se implementa `-WhatIf`.

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-bootstrap
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

```powershell
openspec.cmd validate <change-name> --strict
```

Build .NET completo solo aplica si el doctor o bootstrap modifican condiciones de build. Si solo se toca tooling y documentacion, documentar que no aplica.

---

# CRITERIOS DE ACEPTACION

- `opsxj:workspace:bootstrap` existe.
- `opsxj:workspace:doctor` existe.
- Ambos consumen `repo-catalog.json`.
- No hay lista hardcodeada de repos.
- Bootstrap reconstruye workspace backend requerido.
- Bootstrap no pisa cambios locales.
- Bootstrap no clona `DocuArchiCore.Web` por defecto.
- Doctor valida workspace.
- Doctor ejecuta `workspace:guard` advisory.
- Doctor valida SDK de forma compatible con `.csproj`, `global.json` y `dotnet --list-sdks`.
- Doctor valida secretos sin imprimir valores.
- Reportes JSON se generan en ruta controlada.
- Soporta FULL/PARTIAL/CATALOG_ONLY.
- Soporta local Windows.
- Soporta Codespaces.
- `-Mode ci` existe sin crear enforcement CI.
- Documentacion tecnica actualizada.
- OpenSpec completo y valido.
- Pruebas sin clones reales de GitHub.

---

# INSTRUCCION FINAL

Implementar `workspace:bootstrap` y `workspace:doctor` utilizando exclusivamente `repo-catalog.json` como fuente de verdad, soportando reconstruccion reproducible del workspace, diagnostico automatizado, integracion advisory con `workspace:guard`, validacion Swagger opcional, reportes estructurados y compatibilidad con Local Windows, Codespaces y diagnostico CI, sin introducir regresiones sobre SCRUM-259, SCRUM-260 ni SCRUM-261 y sin invadir el alcance de Prompt 2C, 2D, 5, 7, 8 o 9.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-262-implementacion-workspace-doctor.