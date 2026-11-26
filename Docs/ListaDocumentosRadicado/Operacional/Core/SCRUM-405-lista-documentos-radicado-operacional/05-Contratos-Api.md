# Contratos API — estado vigente con SCRUM-503

Actualizado el 2026-11-26 contra las fuentes y evidencias de SCRUM-503. Esta página localiza el contrato vigente del componente SCRUM-405. Los cambios y las evidencias de la ampliación pertenecen a [SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/01-Resumen.md); se conserva [la versión anterior íntegra](../SCRUM-503-listado-documental-permisos-acciones/Refinamiento-Historico/2026-11-26-antes-actualizar-documentacion-405/manifest.json).

## Fronteras HTTP conservadas

| Fachada | Método y ruta | Comportamiento |
|---|---|---|
| Operacional | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` | Listado y descriptores; cada módulo ejecuta y valida su operación. |
| Consulta | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query` | Lectura, `CONSULTA/documentsOnly`, `CanDelete=false`; en menú v2 ofrece solo versiones. |

Bearer JWT obligatorio. La identidad y los aliases se obtienen del JWT, no del body. La fachada operacional requiere `usuarioid`, `defaulalias` y `login`; Radicación requiere además `IdUsuarioRadicador`, y Workflow utiliza `defaulaliaswf` y su identidad derivada. Los nuevos resolutores no añaden claims de capacidades.

## Selección del origen

| `ResolutionSource` | Referencia de entrada | Integración |
|---|---|---|
| `RADICACION` | `Radicado`, `Tipo` opcional `entrante/saliente` | Origen público RADICACION; propiedad por identidad radicadora. |
| `WORKFLOW` | Radicado, ruta, tarea y modo Workflow | Origen público WORKFLOW; identidad, tarea, actividad y estados vigentes. |
| `PRODUCCION` | `IdRegistroProduccionDocumental` string decimal unsigned | Gabinete/documento/expediente redundantes admitidos se contrastan. Producción parte de su contexto con expediente. |
| `DOCUARCHI` | `NombreGabinete`, `IdDocumento` | Documento persistido. |
| `MIGRACION` | `IdRegistroMigracion` string decimal unsigned | Gabinete/documento redundantes admitidos se contrastan. |

Los nuevos orígenes no envían radicado ficticio, tipo o campos Workflow. `IdDocumentoResuelto` y `CamposGabineteResueltos` son internos/JsonIgnore. Referencias y combinaciones exactas: [contrato 18](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md).

El alias histórico `SourceModule=PRODUCCION` con `ResolutionSource=RADICACION` sigue siendo Radicación. El resolutor propio de Producción utiliza `ResolutionSource=PRODUCCION`. `GESTION_RESPUESTA` es un modo de Workflow, no un origen independiente `GESTION_CORRESPONDENCIA`.

Workflow operacional conserva `GESTION_RESPUESTA` (estado de módulo 1) y `WORKFLOW_INBOX` (estado 0 o actividad ENLASE), además de asignación directa/actividad/estados vigentes. Consulta conserva su resolución Workflow previa de bandeja; no asumir que reenviar el modo operacional hace equivalentes ambas fachadas.

## Ejemplo Radicación, menú ampliado

Datos de la E2E real SCRUM-503; son mutables y no conceden acceso a otras identidades:

```json
{
  "ResolutionSource": "RADICACION",
  "SourceModule": "RADICACION",
  "Radicado": "2600576700127",
  "Tipo": "entrante",
  "DocumentActionsVersion": 2,
  "DocumentRelationScope": "documentsOnly",
  "IncludeConfig": true,
  "ViewMode": "flatDocuments",
  "Page": 1,
  "PageSize": 25,
  "StructuredFilters": []
}
```

Se observaron HTTP 200, CONTABIL, documentos 16217/16218 y total 2: [listado](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-listado-real-pass.json) y [descriptores/contextos](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/029-descriptores-reales-pass.json).

## Salida y negociación

Se conserva `AppResponses`: `success/message/data/meta/errors`, con PascalCase de Dynamic UI. `IncludeConfig=true` entrega la tabla directamente en `data`; false entrega filas/paginación. No existe `data.Config`.

`DocumentActionsVersion` ausente/1 conserva el menú anterior; 2 incorpora el ampliado, con `meta.ResponseVersion="2.0"` y `meta.Metadata.DocumentActionsVersion=2`. Una versión no soportada se rechaza antes de consultar. `agregar_item` no se anuncia como alta persistida.

| Menú operacional v2, en orden | `ActionId` |
|---|---|
| Eliminar documento | `eliminar_item` |
| Cambiar tipología | `cambiar_tipologia` |
| Firma digital | `firmar_documento` |
| Versiones del documento | `ver_versiones` |
| Reemplazar documento | `reemplazar_documento` |

`CellActions` contiene `documento_menu`; `BehaviorConfig.menuItems` referencia esos IDs. Consulta v2 ofrece solo `ver_versiones`. Apertura permanece fuera del menú; restaurar/eliminar versiones pertenece al módulo de versiones.

Las filas conservan `Id/RowId`, `Values/Cells`, ID, gabinete y origen aunque `CanDelete=false`. En v2 incorporan `Meta.DocumentContext`. Eliminar mantiene `ID_ALMACEN/IdAlmacen`, gabinete y origen; otras entradas usan `ID/IdDocumento` y gabinete. No se envía una matriz `DocumentActions`. Cada módulo revalida su operación.

## Errores compatibles y diagnóstico seguro

| HTTP operacional | Código / fuente |
|---:|---|
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` |
| 401 | Middleware de autenticación |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` |

Conservar `errors[].Code`, `errors[].UserMessage`, significado de `message` y `meta.RequestId`. Fallos de lectura/contexto/frontera del listado añaden diagnóstico disponible en `meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail`; puede ser null si no se conoce la causa. No publicar SQL, secretos, excepciones crudas o trazas. Consulta conserva su catálogo/HTTP propios.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Production y proveedor MySQL controlado se verificaron en [025](../SCRUM-503-listado-documental-permisos-acciones/Evidencias/025-resolutores-referencias-pruebas.json), sin inducir errores en la base compartida.

## Ejecutores y referencias completas

DELETE conserva su pipeline y normalización interna RA hacia su política histórica. PATCH de tipología WF/RA no se amplía a PR/DA/MIG por disponer de resolutores. Firma/versiones/reemplazo validan en sus módulos. No se modifican almacenamiento o escritores SQL/XML para mostrar el menú.

[Contrato completo de la ampliación](../SCRUM-503-listado-documental-permisos-acciones/05-Contratos-Api.md), [guía frontend vigente](06-Documento-Tecnico-Frontend.md) y [resultados reales](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md). Esas E2E no certifican navegador, ejecución de opciones, publicación o merge.
