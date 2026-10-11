# OpenSpec Contexto Operativo

Este archivo se actualiza automaticamente al ejecutar `Tools/Generate-OpenSpecMultiRepoContext.ps1`.

- Updated: 2026-10-11 08:05:12 -05:00
- OpenSpec root: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\expediente-edit-integrity\core\openspec
- Context source: openspec/context/multi-repo-context.md
- Repositories found: 0

## Reglas Obligatorias

1. Antes de cambios cross-repo, regenerar el contexto multi-repo.
2. Proposals y design deben referenciar `openspec/context/multi-repo-context.md`.
3. Definir repos impactados en `sync.md` usando `openspec/context/REPO_IMPACT_TEMPLATE.md`.
4. Ejecutar `opsxj:new` solo en repos con `Impacta? = yes`.
5. Ejecutar `opsxj:archive` en cada repo solo despues del merge de su PR.

## Inventario de Repos


## Referencias

- Context completo: `openspec/context/multi-repo-context.md`
- Checklist: `openspec/context/CROSS_REPO_CHECKLIST.md`
- Plantilla de impacto: `openspec/context/REPO_IMPACT_TEMPLATE.md`
- Guia operativa: `Docs/Guia_Opsxj_MultiRepo.md`
