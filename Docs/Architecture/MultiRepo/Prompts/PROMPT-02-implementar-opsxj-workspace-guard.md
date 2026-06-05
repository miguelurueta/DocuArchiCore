# Prompt 2 - Implementar `opsxj:workspace:guard`

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior y desarrollador de tooling PowerShell para `opsxj`.

Necesito crear un cambio OpenSpec para implementar el comando `opsxj:workspace:guard`, orientado a evitar que la deuda tecnica multi-repo siga creciendo.

Contexto:

- Se conserva multi-repo.
- Existe o se creara `openspec/context/repo-catalog.json`.
- El guard debe leer el catalogo y validar reglas arquitectonicas.
- Debe integrarse como script npm en `Tools/jira-open/package.json`.
- El comando debe ser seguro para ejecutarse local, CI y Codespaces.

Comando esperado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Reglas que debe validar:

1. No permitir `ProjectReference` fuera de la matriz declarada en `repo-catalog.json`.
2. No permitir `Compile Include="..\OtroRepo\..."`.
3. No permitir `None Include="..\OtroRepo\..."` salvo allowlist explicita.
4. No permitir `Content Include="..\OtroRepo\..."` salvo allowlist explicita.
5. No permitir `Link="..."` que traiga archivos desde otro repo sin allowlist.
6. No permitir referencias desde backend activo hacia `DocuArchiCore.Web`.
7. No permitir `.sln` con proyectos inexistentes.
8. No permitir proyectos requeridos ausentes.
9. No permitir secretos versionados en `appsettings*.json`, `.env`, `.config` o tooling.
10. No permitir nuevas copias de `Tools/jira-open` en repos satelite si `DocuArchiCore` es la fuente de verdad.

Modo `advisory`:

- Reporta violaciones.
- No bloquea deuda historica.
- Debe devolver resumen legible.

Modo `strict`:

- Falla con exit code distinto de cero ante violaciones no aceptadas.
- Debe soportar baseline.

Baseline:

- Crear `openspec/context/workspace-guard-baseline.json`.
- Debe listar deuda historica aceptada temporalmente.
- Toda violacion nueva fuera del baseline falla.
- El baseline debe tener `rule`, `file`, `reason`, `owner` y `acceptedUntil`.

Salida requerida:

```text
FAIL workspace:guard
Rule: no-cross-repo-compile-include
File: ..\MiApp.Repository\MiApp.Repository.csproj
Line: 25
Problem: MiApp.Repository compiles source from MiApp.Services.
Expected: move file to Repository, Services, or approved shared project.
```

Entregables OpenSpec:

- `proposal.md`: proteger multi-repo con guardrails automaticos.
- `design.md`: arquitectura del comando, parsing de `.csproj`, baseline, modos y salida.
- `tasks.md`: implementacion incremental con pruebas.
- `sync.md`: impacto en `DocuArchiCore` y trazabilidad de repos satelite.
- specs:
  - guard detecta ProjectReference prohibido;
  - guard detecta Compile Include cruzado;
  - guard permite deuda historica si esta en baseline y modo advisory;
  - guard falla deuda nueva en strict;
  - guard detecta referencia a `DocuArchiCore.Web` desde backend activo;
  - guard no imprime secretos.

Validaciones:

- pruebas PowerShell del comando;
- ejecutar `opsxj:workspace:guard -- -Mode advisory`;
- ejecutar `opsxj:workspace:guard -- -Mode strict -ChangedOnly` sobre un cambio de prueba.
````

