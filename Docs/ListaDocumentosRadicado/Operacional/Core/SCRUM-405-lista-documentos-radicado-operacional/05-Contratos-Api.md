# Contratos API

## Operacional

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`

Autorización: Bearer JWT. Claims comunes: `usuarioid`, `defaulalias`, `login`; RADICACION requiere `IdUsuarioRadicador`; WORKFLOW utiliza `defaulaliaswf`.

Entrada: `ListaDocumentosRadicadosTreeQueryRequestDto`. `ResolutionSource` admite exactamente `RADICACION` o `WORKFLOW`. RADICACION admite `Tipo=entrante|saliente`; WORKFLOW exige `IdRutaWorkflow>0` e `IdTareaWorkflow>0`. El único scope implementado es `documentsOnly`.

Ejemplo Radicación:

```json
{"Radicado":"2500496700021","ResolutionSource":"RADICACION","SourceModule":"GD_PRODUCCION","DocumentRelationScope":"documentsOnly","Tipo":"entrante","Page":1,"PageSize":20,"IncludeConfig":true}
```

Ejemplo Workflow:

```json
{"Radicado":"2400466700011","ResolutionSource":"WORKFLOW","SourceModule":"WORKFLOW","DocumentRelationScope":"documentsOnly","IdRutaWorkflow":9,"IdTareaWorkflow":879,"Page":1,"PageSize":20,"IncludeConfig":true}
```

Salida 200: `AppResponses<object>` cuyo `data` es `DynamicUiTableDto` si `IncludeConfig=true`, o `DynamicUiRowsOnlyDto` si es falso. Cada fila contiene `Values`, `Cells` y `Meta.CanDelete`. `agregar_item` no se anuncia en la ruta operacional porque no existe alta persistente probada.

| HTTP | Código |
|---:|---|
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` |

Los 400 cubren forma, paginación y combinación inválida; 403 cubre identidad/propiedad/asignación; 404 recurso ausente; 409 mismatch, ambigüedad o conflicto con gabinete/campo enviados; 422 scope reconocido pero no implementado; 500 excepción o configuración no exponible. Todos los errores conservan `requestId`, `Code` y `UserMessage` sanitizado.

`NombreGabinete` y `CampoRadicado` son valores legacy opcionales. No conceden acceso: si se envían, deben coincidir con el contexto resuelto; el valor efectivo del campo es `ENLASE`. El alias de base de datos, usuario y login no pertenecen al body.

## CONSULTA

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`

El servicio reemplaza cualquier `SourceModule` por `CONSULTA` y cualquier scope por `documentsOnly` antes de resolver contexto o consultar datos. Todas las filas quedan con `CanDelete=false`.

Los contratos completos capturados durante la E2E se encuentran en `Tools/e2e-agent/reports/scrum-405-lista-documentos-radicado-operacional-live/summary.json`.

## Compatibilidad

La adición de la ruta operacional no cambia ruta ni DTO serializado de CONSULTA. `IncludeConfig=true` retorna `data` como `DynamicUiTableDto` directo; con `false`, `DynamicUiRowsOnlyDto`. La presencia de `Meta.CanDelete=true` es sólo preautorización visual y nunca reemplaza la autorización del DELETE.
