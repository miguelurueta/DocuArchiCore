# Pruebas

## Focal

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
```

Resultado:

```text
PASS: opsxj:prompt-review validates prompts and exit codes.
```

## Validacion Con Prompt Real

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- Docs/Architecture/Core/Prompts/PROMPT-Opsxj-Prompt-Review-Before-Jira.md -NonInteractive
```

Resultado:

```text
PASS prompt-review
Findings: 0 blockers, 0 major, 0 minor, 1 info
```

## Casos Cubiertos

- Prompt enterprise valido.
- Prompt sin ROL/OBJETIVO.
- API nueva sin Swagger.
- Repository sin `DapperCrudEngine + QueryOptions`.
- DI directo en `Program.cs`.
- FIX sin actualizacion de documentacion existente.
- Implementacion grande sin E2E.
- Ruta inexistente.
- Archivo vacio.

## E2E

No aplica. El cambio es tooling local OPSXJ y no modifica runtime funcional de API.
