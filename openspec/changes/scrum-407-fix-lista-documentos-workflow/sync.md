# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-407`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-407`
- Summary: `FIX-LISTA-DOCUMENTOS-WORKFLOW`
- Coordinator change: `openspec/changes/scrum-407-fix-lista-documentos-workflow/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI y contrato operacional | done | https://github.com/miguelurueta/DocuArchi.Api/pull/226 | pending | merged `726a0c88f574a0e7e36de89fd7eccab6699d9000` |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas, E2E, documentación y orquestación central | done | https://github.com/miguelurueta/DocuArchiCore/pull/625 | pending | merged `e3cad4434415897fb21dc4cf0029e8896f649fac` |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato público WorkflowAccessMode | done | https://github.com/miguelurueta/MiApp.DTOs/pull/169 | pending | merged `c4c7c0ffe855ff67671494e5968c65ef2c289a53` |
| MiApp.Services | yes | implementation_required | identidad, políticas y observabilidad | done | https://github.com/miguelurueta/MiApp.Services/pull/286 | pending | merged `463bfea39c64006ce6ce386f2cdadaeff8e2a5ad` |
| MiApp.Repository | yes | implementation_required | consulta canónica y retiro del puente temporal | done | https://github.com/miguelurueta/MiApp.Repository/pull/182 + limpieza https://github.com/miguelurueta/MiApp.Repository/pull/186 | pending | merged final `8b86446f15f7f87a2f8bba238169055c55107c5c` |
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
| MiApp.DTOs | contrato público | merged | origin | `c4c7c0ffe855ff67671494e5968c65ef2c289a53` | 169 | merged | contrato publicado |
| MiApp.Repository | persistencia canónica | merged | origin | `8b86446f15f7f87a2f8bba238169055c55107c5c` | 182 + 186 | merged | implementación y limpieza validadas; CI `35545856628` |
| MiApp.Services | política de aplicación | merged | origin | `463bfea39c64006ce6ce386f2cdadaeff8e2a5ad` | 286 | merged | CI `35540027256` |
| DocuArchi.Api | composición/DI | merged | origin | `726a0c88f574a0e7e36de89fd7eccab6699d9000` | 226 | merged | CI `35541666405` |
| DocuArchiCore | integración | branch `scrum-407-fix-lista-documentos-workflow` | origin | snapshot funcional `f4794f59a12a1ad56e21b62dc9abfbd4ddaf72ca` | 625 | ci_pass | Full reconstruct `35547862827`: plan, unidad inmutable, gate y resumen PASS |

## Secuencia de publicación y reconstrucción

1. Validar y confirmar los cambios locales de MiApp.DTOs y MiApp.Repository.
2. Validar y confirmar MiApp.Services contra esos dos contratos.
3. Validar y confirmar DocuArchi.Api contra DTOs y Services.
4. Crear los cuatro PR satélite y registrar sus SHA inmutables.
5. Actualizar el PR de integración DocuArchiCore #625 con documentación, pruebas y manifiesto.
6. Ejecutar `full_reconstruct` únicamente cuando los SHA satélite estén publicados.
7. Comparar `build-manifest.json`, SHA, `validationUnitId`, perfiles, comandos y `manifestDigest` entre evidencia local y CI.
8. No archivar mientras falten merges o el CI remoto no tenga evidencia aprobada. La única excepción E2E aceptada es `gestion-historial-no-concede-403`, conservada como `blocked/not-run` por decisión explícita del solicitante el 2026-09-20; no equivale a PASS.
