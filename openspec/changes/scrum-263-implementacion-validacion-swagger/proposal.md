## Why

El workspace DocuArchi mantiene dos hosts que se confunden durante onboarding y diagnostico:

- `DocuArchiCore`: repo coordinador/MVC legado.
- `DocuArchi.Api`: host ASP.NET Core que expone Swagger.

Cuando un desarrollador intenta levantar Swagger manualmente puede ejecutar el proyecto incorrecto, usar una ruta local equivocada o perder tiempo diagnosticando un puerto/proyecto que no corresponde. Despues de SCRUM-262 ya existe `workspace:bootstrap` y `workspace:doctor`; el siguiente paso es crear un comando operativo para descubrir, arrancar y validar la API correcta desde `repo-catalog.json`.

## What Changes

- Crear el comando oficial `opsxj:api:run`.
- Resolver `DocuArchi.Api` exclusivamente desde `openspec/context/repo-catalog.json`.
- Validar que `DocuArchiCore.csproj` no se use como startup project.
- Ejecutar preflight con `workspace:doctor` si esta disponible.
- Soportar `-ValidateOnly`, `-NoBrowser`, `-KeepRunning`, `-Port`, `-Urls`, `-TimeoutSeconds`, `-LaunchProfile` y `-Output json`.
- Arrancar temporalmente la API cuando aplique y validar `/swagger/v1/swagger.json`.
- Generar reporte JSON en `Tools/jira-open/.opsxj/reports/api-run-report.json`.
- Agregar pruebas de tooling sin depender de BD real ni de la API real.
- Crear documentacion tecnica y actualizar la auditoria multi-repo.

## Out Of Scope

- Modificar controllers, services, repositories, DTOs o modelos productivos.
- Modificar `.sln` o `.csproj` productivos.
- Implementar bootstrap/doctor completo, ya cubierto por SCRUM-262.
- Implementar secret scanner enterprise.
- Implementar enforcement CI/Codespaces.
- Publicacion IIS.

## Capabilities

### New Capabilities

- `jira-scrum-263`: comando `opsxj:api:run` para descubrimiento, arranque controlado y validacion Swagger de `DocuArchi.Api`.

### Modified Capabilities

- `multi-repo-context`: documenta el rol operativo de `api:run` como capa posterior a `workspace:bootstrap` y `workspace:doctor`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-263
- OpenSpec change path: `openspec/changes/scrum-263-implementacion-validacion-swagger/`
- Repo con implementacion: `DocuArchiCore`
- Repos satelite: validacion/catalogo solamente, sin PR ni cambios funcionales esperados.
