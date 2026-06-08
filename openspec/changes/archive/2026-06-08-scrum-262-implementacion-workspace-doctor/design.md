## Context

- Jira issue key: `SCRUM-262`
- Jira summary: `IMPLEMENTACION-WORKSPACE-DOCTOR`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-262
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-04-implementar-workspace-bootstrap-y-workspace-doctor.md`
- Catalogo base: `openspec/context/repo-catalog.json`
- Guard base: `Tools/jira-open/workspace-guard.ps1`

## Problem Statement

El workspace backend de DocuArchi conserva un layout multi-repo con repos hermanos. Clonar solo `DocuArchiCore` no basta para compilar o diagnosticar todo el backend. La solucion necesita un bootstrap reproducible y un doctor que explique el estado real del workspace antes de intentar build, Swagger o desarrollo local.

Los comandos deben ayudar sin esconder riesgos:

- bootstrap puede materializar repos faltantes, pero nunca debe pisar carpetas o cambios locales.
- doctor debe diagnosticar y reportar, pero no debe modificar repos.
- ambos deben consumir `repo-catalog.json`; no deben duplicar listas de repos ni rutas.

## Scope

### In Scope

- `Tools/jira-open/workspace-bootstrap.ps1`.
- `Tools/jira-open/workspace-doctor.ps1`.
- Scripts npm:
  - `opsxj:workspace:bootstrap`
  - `opsxj:workspace:doctor`
  - `opsxj:test-workspace-bootstrap`
  - `opsxj:test-workspace-doctor`
- Reportes:
  - `Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json`
  - `Tools/jira-open/.opsxj/reports/workspace-doctor-report.json`
- Validacion de catalogo, rutas, remotos, prerequisitos, repos, proyectos, solucion, SDK, referencias y secretos basicos sin imprimir valores.
- Integracion advisory con `opsxj:workspace:guard`.
- Validacion Swagger opcional y liviana desde doctor, limitada a resolver `DocuArchi.Api` y comprobar configuracion basica o proceso ya levantado.
- Documentacion tecnica y auditoria.

### Out of Scope

- Arranque robusto de API, puertos, lifecycle de proceso y Swagger completo (`opsxj:api:run`).
- Secret scanner enterprise con baseline avanzada.
- CI/Codespaces enforcement.
- Limpieza destructiva de clones/worktrees.
- Workspace reconstruction final/orquestador.
- Cambios funcionales en repos satelite.

## Source Of Truth

Los comandos deben leer:

```text
openspec/context/repo-catalog.json
```

Campos requeridos por repo:

- `name`
- `canonicalName`
- `role`
- `relativePath`
- `remoteUrl`
- `projectFile`
- `requiredForBackendBuild`
- `optional`
- `materializeOnlyOnExplicitImpact`
- `allowedBaseBranches`
- `validationCommands`

Reglas:

- no usar `materializeOnlyWhenImpacted`;
- no inventar `defaultBranch`;
- usar `workspace.defaultBaseBranch` y `allowedBaseBranches`;
- `DocuArchiCore.Web` se omite por defecto porque es `optional = true` y `requiredForBackendBuild = false`.

## Workspace Modes

### FULL

Todos los repos requeridos existen en las rutas esperadas.

Permite:

- doctor completo;
- validacion de `.sln`;
- validacion de `.csproj`;
- restore minimo;
- validacion de ProjectReferences;
- guard advisory;
- Swagger opcional si aplica.

### PARTIAL

Faltan algunos repos requeridos.

Permite:

- bootstrap incremental;
- doctor parcial;
- warnings accionables;
- listar repos faltantes.

No debe ejecutar build completo si faltan repos requeridos.

### CATALOG_ONLY

Solo existe el repo coordinador/catalogo o no hay satelites materializados.

Permite:

- validar catalogo;
- validar prerequisitos;
- generar plan de bootstrap;
- listar faltantes.

No permite:

- restore completo;
- build;
- run;
- Swagger real.

## Bootstrap Design

`workspace-bootstrap.ps1` debe:

1. Resolver `RepoRoot` y `WorkspaceRoot`.
2. Leer y validar `repo-catalog.json`.
3. Validar Git, dotnet, Node y npm disponibles.
4. Determinar repos requeridos y opcionales.
5. Omitir opcionales por defecto.
6. Clonar solo repos requeridos faltantes en su `relativePath`.
7. No clonar encima de carpetas existentes.
8. Si una carpeta existe y no es repo Git, fallar con mensaje accionable.
9. Si un repo existe con `origin` distinto, reportar warning/fail segun modo, pero no modificar remote.
10. Si un repo tiene working tree sucio, no hacer pull ni checkout.
11. Ejecutar restore minimo solo cuando el modo y parametros lo permitan.
12. Generar reporte JSON.

Parametros minimos:

- `-RepoRoot`
- `-WorkspaceRoot`
- `-DryRun`
- `-Materialization required|on_demand`
- `-IncludeOptionalRepos`
- `-SkipRestore`
- `-Output json`

No se implementa `pull` avanzado en este ticket. Si se detecta necesidad, debe quedar para Prompt 9.

## Doctor Design

`workspace-doctor.ps1` debe:

1. Leer y validar `repo-catalog.json`.
2. Detectar workspace mode.
3. Validar prerequisitos: Git, dotnet, Node, npm.
4. Validar presencia de repos requeridos.
5. Validar rutas esperadas.
6. Validar `projectFile` de repos presentes.
7. Validar `DocuArchiCore.sln` en el repo coordinador.
8. Validar SDK de forma compatible con `.csproj`, `global.json` si existe y `dotnet --list-sdks`.
9. Validar ProjectReferences reales contra `allowedProjectReferences`.
10. Validar que backend no dependa de `DocuArchiCore.Web`.
11. Detectar remotos incorrectos sin modificarlos.
12. Detectar clones ambiguos de forma basica (`*.scrum*`, `*.clean*`, `*.local*`) y reportarlos sin eliminarlos.
13. Detectar secretos basicos sin imprimir valores.
14. Ejecutar `opsxj:workspace:guard -- -Mode advisory` y agregar resumen al reporte.
15. Soportar `-Mode ci` como diagnostico headless, sin crear workflows CI.
16. Soportar `-ValidateSwagger` de forma liviana y opcional.
17. Generar reporte JSON.

Doctor no debe:

- clonar repos;
- modificar archivos;
- hacer pull;
- cambiar ramas;
- borrar carpetas;
- imprimir secretos.

## Reports

Los reportes se escriben bajo:

```text
Tools/jira-open/.opsxj/reports/
```

Formato base:

```json
{
  "status": "WARN",
  "workspaceMode": "partial",
  "catalogVersion": "2026.06.07",
  "workspaceRoot": "",
  "repos": [],
  "warnings": [],
  "errors": []
}
```

`-Output json` debe emitir una salida estable consumible por automatizacion.

## Documentation Strategy

Este cambio introduce dos comandos nuevos, por lo que la documentacion no puede limitarse a una nota de arquitectura. Deben quedar tres niveles documentales.

### Documento tecnico de implementacion

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md
```

Debe explicar:

- arquitectura interna de `workspace-bootstrap.ps1`;
- arquitectura interna de `workspace-doctor.ps1`;
- funciones principales y responsabilidades;
- lectura de `repo-catalog.json`;
- deteccion de `WorkspaceRoot`;
- resolucion de rutas seguras;
- algoritmo de materializacion de repos;
- algoritmo de diagnostico;
- workspace modes;
- integracion con `workspace:guard`;
- formato de reportes JSON;
- criterios de exit code;
- limites del ticket frente a Prompt 5, 7, 8 y 9;
- riesgos residuales.

### Manual de usuario final

Crear o actualizar:

```text
Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md
```

Debe estar escrito para desarrolladores, testers y responsables de IIS que necesitan preparar o diagnosticar un workspace.

Debe incluir:

- pre-requisitos;
- comandos de uso diario;
- reconstruccion desde solo `DocuArchiCore`;
- diagnostico de workspace existente;
- uso en local Windows;
- uso esperado en Codespaces;
- ejemplos con `-DryRun`, `-WorkspaceRoot`, `-Materialization`, `-IncludeOptionalRepos`, `-Mode ci`, `-ValidateSwagger` y `-Output json`;
- interpretacion de `PASS`, `WARN` y `FAIL`;
- ubicacion de reportes;
- que hacer si falta un repo;
- que hacer si hay remoto incorrecto;
- que hacer si hay cambios locales;
- que hacer si `DocuArchiCore.Web` no existe.

### Runbook y troubleshooting

Crear o incluir seccion dedicada:

```text
Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md
```

Debe cubrir:

- errores frecuentes;
- decision tree por tipo de fallo;
- recuperacion segura sin borrar carpetas;
- como validar manualmente un repo;
- como revisar `origin`;
- como revisar working tree sucio;
- como revisar SDK;
- como revisar ProjectReferences;
- como interpretar guard advisory;
- como adjuntar evidencia a PR/Jira.

Si se decide consolidar user guide y runbook dentro de un solo archivo, debe quedar justificado en `SCRUM-262-Workspace-Bootstrap-Doctor.md` y mantener encabezados equivalentes.

## Guard Integration

Doctor debe invocar el guard en advisory:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Reglas:

- warnings del guard no bloquean doctor;
- errores de precondicion del guard se reportan;
- doctor no duplica reglas arquitectonicas del guard.

## Swagger Optional Validation

`-ValidateSwagger` no implementa `api:run`.

Alcance permitido:

- resolver `DocuArchi.Api` desde catalogo;
- confirmar existencia de `DocuArchi.Api.csproj`;
- confirmar launch profile/configuracion basica si existe;
- si ya hay proceso escuchando y URL conocida, hacer comprobacion liviana;
- si no hay proceso, reportar `not_running` o `skipped`, no arrancar API.

## Testing Strategy

Las pruebas deben usar fixtures temporales:

- repos Git locales;
- bare repos locales;
- catalogos temporales;
- carpetas falsas para clones ambiguos;
- scripts con marcadores de secretos dummy.

No se deben clonar repos reales de GitHub en pruebas.

## Risks

| Riesgo | Mitigacion |
| --- | --- |
| Bootstrap pisa cambios locales | Validar carpeta/repo/dirty antes de cualquier accion |
| Reglas duplicadas contra guard | Doctor solo consume resumen advisory |
| `DocuArchiCore.Web` vuelve a ser requerido | Catalogo lo mantiene opcional y doctor no falla por ausencia |
| Tests lentos o dependientes de red | Usar repos locales/bare y fixtures |
| Secret validation imprime valores | Reportar clave/tipo/ruta, nunca valor |

## Validation

- `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-bootstrap`
- `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor`
- `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor`
- `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci`
- `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory`
- `openspec.cmd validate scrum-262-implementacion-workspace-doctor --strict`

Build .NET completo no aplica si solo se toca tooling/documentacion. Si el doctor ejecuta restore/build minimo como validacion local, debe reportarlo explicitamente.
