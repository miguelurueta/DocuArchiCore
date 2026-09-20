# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-407`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-407`
- Summary: `FIX-LISTA-DOCUMENTOS-WORKFLOW`
- Coordinator change: `openspec/changes/scrum-407-fix-lista-documentos-workflow/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI y composición modular | rama local creada | no creado; cambios sin commit | no elegible | implementación local |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas, E2E, documentación y orquestación central | rama local creada | #625 abierto; requiere actualización final | no elegible | implementación local |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/169 | pending | merged (`c4c7c0ffe855ff67671494e5968c65ef2c289a53`) |
| MiApp.Services | yes | implementation_required | identidad canónica, políticas por modo y observabilidad | rama local creada | no creado; cambios sin commit | no elegible | implementación local |
| MiApp.Repository | yes | implementation_required | implementación publicada con puente aditivo temporal compatible con Services/main | done | https://github.com/miguelurueta/MiApp.Repository/pull/182 | pending | merged (`aa98f504ff2c8bdc24274ef97557bc0a9d5bb74a`) |
| MiApp.Models | no | no_code_change | no se requiere modificar modelos persistentes | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-407` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| MiApp.DTOs | contrato | PR `#169` | origin | `c4c7c0ffe855ff67671494e5968c65ef2c289a53` | https://github.com/miguelurueta/MiApp.DTOs/pull/169 | merged | Contrato base disponible en `main` |
| MiApp.Repository | persistencia | PR `#182` | origin | `aa98f504ff2c8bdc24274ef97557bc0a9d5bb74a` | https://github.com/miguelurueta/MiApp.Repository/pull/182 | merged | Contrato canónico y puente aditivo disponibles en `main` |
| MiApp.Services | aplicación | branch `scrum-407-fix-lista-documentos-workflow` | origin | base local `0837ec06acd2fb8d8d85e375c168fb51eb84d439`; cambio sin commit | no creado | local_uncommitted | Depende de DTOs y Repository |
| DocuArchi.Api | composición | branch `scrum-407-fix-lista-documentos-workflow` | origin | base local `93d0a9a033095e9fb0c55dcfb710f76322729f32`; cambio sin commit | no creado | local_uncommitted | Depende de Services y DTOs |
| DocuArchiCore | integración | branch `scrum-407-fix-lista-documentos-workflow` | origin | base local `0acec0c399c3a8a2c6a03711fec4c452e0388b56`; cambio sin commit | 625 | open_requires_refresh | Full reconstruct final después de publicar satélites |

## Secuencia de publicación y reconstrucción

1. Validar y confirmar los cambios locales de MiApp.DTOs y MiApp.Repository.
2. Validar y confirmar MiApp.Services contra esos dos contratos.
3. Validar y confirmar DocuArchi.Api contra DTOs y Services.
4. Crear los cuatro PR satélite y registrar sus SHA inmutables.
5. Actualizar el PR de integración DocuArchiCore #625 con documentación, pruebas y manifiesto.
6. Ejecutar `full_reconstruct` únicamente cuando los SHA satélite estén publicados.
7. Comparar `build-manifest.json`, SHA, `validationUnitId`, perfiles, comandos y `manifestDigest` entre evidencia local y CI.
8. No archivar mientras falten merges o el CI remoto no tenga evidencia aprobada. La única excepción E2E aceptada es `gestion-historial-no-concede-403`, conservada como `blocked/not-run` por decisión explícita del solicitante el 2026-09-20; no equivale a PASS.
