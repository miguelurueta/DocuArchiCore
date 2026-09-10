# SCRUM-404 — Resumen

## Objetivo

Corregir la separación entre índice funcional y campo físico de relación documental sin cambiar el contrato público.

## Ficha obligatoria del cambio

| Campo | Detalle |
|---|---|
| Tipo | Corrección backend multirrepositorio |
| Documento base | `SCRUM-392-lista-contexto-global-radicado` (histórico inmutable) |
| Endpoint contexto | `GET /api/gestor-documental/radicados/{radicado}/contexto-documental` |
| Endpoint listado | `POST /api/gestor-documental/SolicitaListaDocumentosRadicadosTree` |
| Incidente | El índice funcional se usaba erróneamente como campo físico de relación. |
| Regla corregida | `campoRadicado` es siempre `ENLASE`; el índice solo localiza el registro. |
| Resolución | `ResolutionSource=RADICACION|WORKFLOW`; `SourceModule=CONSULTA` |
| Consumo | `SourceModule=CONSULTA`, `DocumentRelationScope=documentsOnly` |
| Migración | No requerida; se valida `ENLASE` en la metadata del gabinete. |

SCRUM-404 sustituye únicamente las reglas de SCRUM-392 que equiparaban el índice marcado con `CAMPO_RADICADO=1` al campo de relación documental. Ruta, DTO, autenticación, autorización y semántica de errores permanecen vigentes.

Evidencia real: `2500496700021` retorna contexto HTTP 200 con `campoRadicado=ENLASE` y listado HTTP 200 con un documento. `2600496700085` retorna HTTP 404 `GD_DOCUMENT_CONTEXT_NOT_FOUND`, sin degradarse a 500.
