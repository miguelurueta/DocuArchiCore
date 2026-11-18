# Plan de impacto — SCRUM-495

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-495
- Change: `scrum-495-prompt-be-05-api-nueva-de-autocomplete-c`.
- PR Composition Strategy: `multi_repo_compatible_sequence`.
- Topology Template: `none` (seis repos con implementación y dependencias reales de proyecto).
- Orden: MiApp.DTOs → MiApp.Models → MiApp.Repository → MiApp.Services → DocuArchi.Api → DocuArchiCore.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint autenticado, binding local, DI modular y OpenAPI | pending | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | especificación, pruebas, evidencia, documentación y coordinación | done | https://github.com/miguelurueta/DocuArchiCore/pull/785 | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambio de contrato compartido | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | UI fuera de implementación autorizada | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | request/data/item nuevos con JSON camelCase explícito | pending | n/a | pending | todo |
| MiApp.Services | yes | implementation_required | caso de uso y errores propios de autocomplete | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | consulta propia por plantilla y proyección documental acreditada | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | criterios y resultados internos de búsqueda documental | pending | n/a | pending | todo |

## Operating Rule

Sólo implementation_required abre branch/commit/PR con diff funcional. Los PR satélite siguen planned; este refinamiento no los ha creado ni modificado sus checkouts. Core conserva PR #785 ya abierto. Abstractions/Web sin PR vacío. Local delivery development/final y validación runtime siguen pending.

## Dependency Resolution

BE-01/SCRUM-491 y BE-06/SCRUM-496 son capacidades ya integradas en los HEAD inspeccionados. No hay dependencia de PR abierto ni cambio de esa entrega; conservar dependencyResolution.entries vacío hasta una selección remota efectiva del flujo, sin inventar SHA de dependencia. La captura actual está en `Docs/Architecture/Radicacion/Core/SCRUM-495-autocomplete-radicados/Evidencias/inspeccion-fuentes-planificacion.json`. El grafo de `dependsOn` describe los seis nuevos PR del ticket según ProjectReference actual; no confundir ambas clases de dependencia.

## Traspasos y evidencia

Incluir expresamente en cada traspaso a repos hermanos `AGENTS.md`, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08) y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08), con enlace al coordinador, alcance, rutas de evidencia y commits revisados. No se heredan automáticamente. Leer `Docs/Architecture/Radicacion/Core/SCRUM-495-autocomplete-radicados/Traspaso-Implementacion.md` para las obligaciones completas de código y pruebas, revisión por miembro/hash y revisión manual de tipos.

MySQL local sin Docker; React fuera de implementación y sólo prompt/contrato de integración separado. Sin escrituras/fixtures nuevos no autorizados. DOC local no añade CI ni certifica fidelidad de comportamiento. CI funcional requerido continúa aplicando: ventana PUBLIC autorizada durante publicación/merge y restaurar PRIVATE al concluir, sin eludir gates ni afirmar aprobado por límite de cuota.

## Avance local

Código de cinco repositorios implementado en checkouts aislados; 67 pruebas focales y 225 regresiones registradas. PR satélite, CI, merges, entrega final y cierre pendientes. La E2E real se registra por separado; no se certifica mediante esas pruebas controladas.
