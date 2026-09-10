# Contratos API

## Resolver contexto

`GET /api/gestor-documental/radicados/{radicado}/contexto-documental?Tipo=entrante&ResolutionSource=RADICACION&SourceModule=CONSULTA`

Requiere autenticación y autorización existentes. `ResolutionSource` admite `RADICACION` o `WORKFLOW`; `SourceModule` identifica al consumidor y debe ser `CONSULTA`. La respuesta 200 conserva el DTO vigente y garantiza `campoRadicado: "ENLASE"`.

## Consultar documentos

`POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`

Requiere los mismos claims/permisos del contrato vigente. El servicio exige `ResolutionSource=RADICACION|WORKFLOW`, `SourceModule=CONSULTA` y `DocumentRelationScope=documentsOnly`. Para Workflow requiere `IdRutaWorkflow`, `IdTareaWorkflow` y el claim `defaulaliaswf`. Resuelve internamente `NombreGabinete` y `CampoRadicado=ENLASE`.

## Request y Response

Request requerido relevante: `Radicado`, `ResolutionSource`, `SourceModule` y `DocumentRelationScope`. `Tipo` aplica a Radicación; `IdRutaWorkflow` e `IdTareaWorkflow` aplican a Workflow. `NombreGabinete` y `CampoRadicado` son legacy opcionales: el servidor los ignora y sobrescribe. Response: árbol/lista vigente; cada elemento retorna `CanDelete=false` en CONSULTA.

Ejemplo mínimo efectivo para Workflow:

```json
{
  "Radicado": "2400466700011",
  "ResolutionSource": "WORKFLOW",
  "IdRutaWorkflow": 9,
  "IdTareaWorkflow": 879,
  "SourceModule": "CONSULTA",
  "DocumentRelationScope": "documentsOnly"
}
```

El alias Workflow se obtiene exclusivamente del claim autenticado `defaulaliaswf`. La ruta, tarea y radicado se validan conjuntamente. Los errores implementados incluyen `GD_DOCUMENT_CONTEXT_NOT_FOUND` (404) y `GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH` (409); una fuente o combinación incompatible retorna 400.

## Codigos HTTP y Codigos Funcionales

| HTTP | Código/causa |
|---|---|
| 200 | Contexto o lista resueltos. |
| 400 | Request, fuente, scope o campo inválidos. |
| 401/403 | Autenticación o autorización. |
| 404 | `GD_DOCUMENT_CONTEXT_NOT_FOUND`. |
| 409 | Contexto ambiguo/inconsistente. |
| 500 | `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`. |

## Compatibilidad y Sanitizacion

El POST incorpora una adición contractual para seleccionar explícitamente el resolver. Se corrige además la semántica interna de `campoRadicado`. Los errores públicos no exponen SQL, tablas, rutas ni excepciones; conservan `requestId`.
