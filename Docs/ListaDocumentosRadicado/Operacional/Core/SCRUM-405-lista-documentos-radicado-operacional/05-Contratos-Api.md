# Contratos API

## Operacional

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`

Autorización: Bearer JWT. Claims comunes: `usuarioid`, `defaulalias`, `login`; RADICACION requiere `IdUsuarioRadicador`; WORKFLOW utiliza `defaulaliaswf`.

Entrada: `ListaDocumentosRadicadosTreeQueryRequestDto`. `ResolutionSource` admite exactamente `RADICACION` o `WORKFLOW`. RADICACION admite `Tipo=entrante|saliente`; WORKFLOW exige `IdRutaWorkflow>0` e `IdTareaWorkflow>0`. El único scope implementado es `documentsOnly`. `WorkflowAccessMode` sólo aplica a WORKFLOW y admite `GESTION_RESPUESTA` o `WORKFLOW_INBOX`; si se omite se aplica `GESTION_RESPUESTA`. En RADICACION debe omitirse o ser `null`.

Ejemplo Radicación:

```json
{"Radicado":"2500496700021","ResolutionSource":"RADICACION","SourceModule":"RADICACION","DocumentRelationScope":"documentsOnly","Tipo":"entrante","Page":1,"PageSize":20,"IncludeConfig":true}
```

Ejemplo Workflow:

```json
{"Radicado":"2400466700011","ResolutionSource":"WORKFLOW","SourceModule":"WORKFLOW","DocumentRelationScope":"documentsOnly","IdRutaWorkflow":9,"IdTareaWorkflow":879,"WorkflowAccessMode":"GESTION_RESPUESTA","Page":1,"PageSize":20,"IncludeConfig":true}
```

Salida 200: `AppResponses<object>` cuyo `data` es `DynamicUiTableDto` si `IncludeConfig=true`, o `DynamicUiRowsOnlyDto` si es falso. Cada fila contiene `Values`, `Cells` y `Meta.CanDelete`. `agregar_item` no se anuncia en la ruta operacional porque no existe alta persistente probada.

En RADICACION, cada fila publica `Meta.SourceModule=RADICACION`. Este valor identifica
el origen funcional y se reenvía al DELETE; no selecciona una política de seguridad.
`DeleteSourceModuleCatalog.TryNormalize` lo traduce en backend a la política efectiva
`PRODUCCION` antes de ejecutar propiedad, inventario, estado y override. El alias legado
`GD_PRODUCCION`/`PRODUCCION` continúa aceptándose transitoriamente como entrada de una
consulta RADICACION, pero la respuesta queda normalizada a `RADICACION`.

| HTTP | Código |
|---:|---|
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` |

Los 400 cubren forma, paginación y combinación inválida; 403 cubre identidad/propiedad/asignación; 404 recurso ausente; 409 mismatch, ambigüedad o conflicto con gabinete/campo enviados; 422 scope reconocido pero no implementado; 500 excepción o configuración no exponible. Todos los errores conservan `requestId`, `Code` y `UserMessage` sanitizado.

Reglas de acceso Workflow: ambos modos exigen asignación directa vigente para consultar documentos. `GESTION_RESPUESTA` exige `DAT.estado_modulo_radicado=1`. `WORKFLOW_INBOX` exige `DAT.estado_modulo_radicado=0` en actividades ordinarias y no aplica ese filtro cuando `Tipo_Actividad=ENLASE`. Una tarea grupal puede ser visible en la bandeja legacy, pero debe asignarse antes del acceso documental. Ambos rechazan tareas ajenas, de otra actividad, finalizadas, seleccionadas o no operativas. La tabla histórica `wf_gestion_tarea_usuario` no forma parte de la autorización.

`NombreGabinete` y `CampoRadicado` son valores legacy opcionales. No conceden acceso: si se envían, deben coincidir con el contexto resuelto; el valor efectivo del campo es `ENLASE`. El alias de base de datos, usuario y login no pertenecen al body.

## CONSULTA

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`

El servicio reemplaza cualquier `SourceModule` por `CONSULTA` y cualquier scope por `documentsOnly` antes de resolver contexto o consultar datos. Todas las filas quedan con `CanDelete=false`.

Los contratos completos capturados durante la E2E se encuentran en `Tools/e2e-agent/reports/scrum-405-lista-documentos-radicado-operacional-live/summary.json`.

## Compatibilidad

La adición de la ruta operacional no cambia ruta ni DTO serializado de CONSULTA. `IncludeConfig=true` retorna `data` como `DynamicUiTableDto` directo; con `false`, `DynamicUiRowsOnlyDto`. La presencia de `Meta.CanDelete=true` es sólo preautorización visual y nunca reemplaza la autorización del DELETE.

`DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` acepta
`sourceModule=RADICACION`, lo normaliza internamente a `PRODUCCION` y vuelve a ejecutar
todo el pipeline. No existe una política permisiva independiente para RADICACION.
