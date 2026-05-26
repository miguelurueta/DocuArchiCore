# SCRUM-220 - Metadata

## Identificacion
- Ticket: `SCRUM-220`
- Tema: Validacion delete por radicado/inventario (GD_PRODUCCION)
- Fecha: `2026-05-26`

## Repos impactados
- `DocuArchi.Api`
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore` (tests + openspec + docs)

## OpenSpec
- Change: `openspec/changes/scrum-220-implementacion-test-documentacion-alimin`
- Estado validacion strict: OK
- Publish orquestado: OK

## PRs satelite generados
- DocuArchi.Api: `https://github.com/miguelurueta/DocuArchi.Api/pull/118`
- MiApp.Services: `https://github.com/miguelurueta/MiApp.Services/pull/152`
- MiApp.Repository: `https://github.com/miguelurueta/MiApp.Repository/pull/84`
- MiApp.DTOs: sin diff
- MiApp.Models: sin diff

## Entregables funcionales
- Regla nueva: `DeleteRadicadoInventarioRule` (`Order=45`, `DELETE_RADICADO_INVENTORY_BLOCKED`).
- Extensiones provider/repository para master delete, inventario y radicado.
- Mapping de codigo en use case a `business`.
- Pruebas unitarias de regla y delegacion provider.
- Actualizacion documental de SCRUM-216.

## Riesgos residuales
- Datos legacy sin `ID_INVENTARIO_DOCUMENTAL` pueden permitir eliminacion (comportamiento esperado por regla).
- El cierre funcional total depende del merge de PRs satelite y posterior archive del change.
