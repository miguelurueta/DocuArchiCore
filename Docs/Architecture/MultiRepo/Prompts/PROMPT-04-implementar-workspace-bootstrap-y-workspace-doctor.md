# Prompt 4 - Implementar `workspace:bootstrap` y `workspace:doctor`

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior de plataforma interna y experiencia de desarrollador.

Necesito crear un cambio OpenSpec para implementar `workspace:bootstrap` y `workspace:doctor`, con el objetivo de que un workspace nuevo local o Codespaces pueda quedar funcional sin conocimiento tribal.

Contexto:

- Se conserva multi-repo.
- El workspace principal usa repos hermanos.
- El catalogo versionado debe indicar rutas, remotos y proyectos.
- `DocuArchiCore.Web` no es requerido para build backend.
- Swagger debe levantarse desde `DocuArchi.Api`, no desde `DocuArchiCore`.

Comandos esperados:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
```

`workspace:bootstrap` debe:

1. leer `repo-catalog.json`;
2. identificar workspace root;
3. verificar Git, dotnet SDK, Node/npm;
4. reconstruir el layout multi-repo desde Git cuando el workspace esta vacio o incompleto;
5. clonar repos requeridos faltantes desde los remotos declarados en `repo-catalog.json`;
6. clonar cada repo en la ruta relativa exacta esperada por la solucion;
7. no pisar carpetas existentes;
8. no hacer pull si hay cambios locales;
9. validar remotos;
10. validar ramas base;
11. ejecutar restore minimo;
12. dejar resumen de estado por repo.

Reconstruccion desde cero esperada:

```powershell
cd D:\imagenesda\GestorDocumental
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Despues del bootstrap, el layout debe quedar asi:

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

`DocuArchiCore.Web` no debe clonarse por defecto para backend. Solo debe clonarse si:

- el ticket impacta UI legacy;
- `OPSXJ_IMPACT_REPOS` lo incluye explicitamente;
- el catalogo lo marca como `materializeOnlyWhenImpacted = true`.

`workspace:doctor` debe validar repos requeridos, `.sln`, `.csproj`, SDK `net10.0`, configuracion requerida sin imprimir secretos, rutas de storage, build de `DocuArchi.Api`, ausencia de dependencia backend a `DocuArchiCore.Web` y clones ambiguos `*.scrum*`.

Entregables OpenSpec:

- `proposal.md`: reproducibilidad de workspace multi-repo.
- `design.md`: algoritmo de bootstrap, doctor, modos local/ci/codespaces.
- `tasks.md`: implementacion y pruebas.
- `sync.md`: impacto por repo.
- specs:
  - bootstrap reconstruye un workspace backend desde solo el repo coordinador;
  - bootstrap clona repos requeridos en rutas hermanas exactas;
  - bootstrap no clona `DocuArchiCore.Web` para backend por defecto;
  - bootstrap detecta repo faltante;
  - bootstrap no pisa cambios locales;
  - doctor detecta ProjectReference roto;
  - doctor detecta clone ambiguo;
  - doctor no imprime secretos;
  - doctor clasifica `DocuArchiCore.Web` como opcional.
````

