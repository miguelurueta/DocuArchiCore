# Prompt 5 - Implementar `opsxj:api:run` y validacion Swagger

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior backend ASP.NET Core.

Necesito crear un cambio OpenSpec para implementar el comando `opsxj:api:run`, que arranque siempre la API correcta y valide Swagger.

Contexto:

- El usuario puede confundirse y ejecutar `DocuArchiCore` MVC en lugar de `DocuArchi.Api`.
- Swagger esta configurado en `DocuArchi.Api`.
- Launch profile HTTP usa `http://localhost:5022` y `launchUrl=swagger`.
- Un workspace nuevo puede fallar antes de Swagger por build, referencias, config, puerto o BD.

Comando esperado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -NoBrowser
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly
```

Responsabilidades:

1. ejecutar `workspace:doctor` en modo rapido;
2. confirmar que el proyecto API existe;
3. confirmar que no se esta arrancando `DocuArchiCore.csproj`;
4. validar puerto 5022 disponible o sugerir alternativo;
5. ejecutar `dotnet run --project ..\DocuArchi.Api\DocuArchi.Api.csproj --launch-profile http`;
6. esperar a que la API escuche;
7. consultar `http://localhost:5022/swagger/v1/swagger.json`;
8. reportar exito o causa concreta.

Errores accionables:

- falta repo;
- falla build;
- falta config;
- puerto ocupado;
- API arranco pero Swagger devuelve error;
- API no arranco dentro del timeout.

Entregables OpenSpec:

- `proposal.md`: evitar errores de arranque local/API.
- `design.md`: lifecycle del proceso, timeout, validacion Swagger y logs.
- `tasks.md`: implementacion, README, pruebas.
- `sync.md`: impacto por repo.
- specs:
  - `api:run` usa `DocuArchi.Api`;
  - `api:run` valida Swagger;
  - `api:run` no depende de `DocuArchiCore.Web`;
  - `api:run` muestra error claro si el puerto esta ocupado;
  - `ValidateOnly` no deja proceso colgado.
````

