# Documento técnico para frontend

## Objetivo

Guiar la integración del listado documental con el contrato corregido por SCRUM-404. El cliente debe resolver primero el contexto del radicado y construir después el request del listado con los valores canónicos. No debe calcular el gabinete, escoger un índice funcional ni convertir `NUMERORADICA` o `RECIBOCAJA` en campo de relación.

Esta guía complementa el documento de SCRUM-392 y sustituye únicamente su regla sobre `CampoRadicado`: para consultar documentos relacionados el valor vigente es `ENLASE`.

## Seguridad

- Enviar el mecanismo de autenticación vigente en ambas solicitudes.
- No considerar los valores recibidos por el GET como autorización: el backend vuelve a validar radicado, gabinete, campo, scope y permisos en el POST.
- No habilitar agregar, editar, firmar, reemplazar o eliminar documentos dentro del flujo `CONSULTA`.
- Respetar `CanDelete=false` en todas las filas; nunca inferir permisos a partir del rol visible, `SourceModule` o propiedades de presentación.
- No mostrar detalles internos del error. Conservar `requestId` para soporte.
- Descartar el contexto almacenado al cambiar el radicado, el tipo o la fuente de resolución.

## Tabla De Flujo

| Paso | Acción | Request/valor | Resultado conservado | Estado UI |
|---|---|---|---|---|
| 1 | Validar radicado | valor no vacío | radicado activo | `idle` |
| 2 | Resolver contexto | GET con `ResolutionSource` explícito, `SourceModule=CONSULTA` y parámetros de la fuente | existencia del contexto | `resolving-context` |
| 3 | Validar respuesta | confirmar resolución exitosa | radicado habilitado | `context-ready` |
| 4 | Preparar listado | copiar contexto y establecer `SourceModule=CONSULTA` | request de consulta | `loading-documents` |
| 5 | Ejecutar listado | POST del request preparado | filas y paginación | `ready` o `empty` |
| 6 | Cambiar radicado/tipo | cancelar o ignorar respuestas anteriores | ningún contexto previo | `idle` |

Importante: `ResolutionSource` selecciona el resolver (`RADICACION` o `WORKFLOW`). `SourceModule` identifica al consumidor de solo lectura y debe ser `CONSULTA` tanto en GET como en POST.

## Opciones de resolución

### `ResolutionSource=RADICACION`

Usar cuando el radicado pertenece al expediente principal de Radicación y puede localizarse en la fuente documental de radicación.

- GET: enviar `Radicado`, `ResolutionSource=RADICACION`, `SourceModule=CONSULTA` y, si se conoce el tipo, `Tipo=entrante` o `Tipo=saliente`.
- POST: repetir `Radicado`, `ResolutionSource=RADICACION`, `Tipo`, `SourceModule=CONSULTA` y `DocumentRelationScope=documentsOnly`.
- No enviar `IdRutaWorkflow` ni `IdTareaWorkflow`.
- El backend consulta `ra_rad_estados_modulo_radicacion`, obtiene el gabinete asociado al tipo documental y valida su metadata.
- Si existe más de un contexto distinto, el backend no elige arbitrariamente: devuelve conflicto.

### `ResolutionSource=WORKFLOW`

Usar cuando el radicado se origina o se identifica por una tarea de Workflow y no debe resolverse desde Radicación.

- GET: enviar `Radicado`, `ResolutionSource=WORKFLOW`, `IdRutaWorkflow`, `IdTareaWorkflow` y `SourceModule=CONSULTA`.
- POST: repetir esos identificadores y agregar `DocumentRelationScope=documentsOnly`.
- No enviar `Tipo`.
- No enviar alias de base de datos: el backend obtiene `defaulaliaswf` del JWT autenticado.
- El backend consulta la ruta, la tabla dinámica de tareas, el gabinete configurado y la metadata física del campo relacional.
- La tarea debe pertenecer al radicado recibido; de lo contrario devuelve `409 GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH`.

### Reglas comunes

`SourceModule=CONSULTA` describe el consumidor de solo lectura; no selecciona el resolver. `ResolutionSource` debe conservarse igual en GET y POST. El frontend no debe intentar cambiar de `RADICACION` a `WORKFLOW` ante un 404 o 409, porque ambos representan contextos funcionalmente distintos. El gabinete, `CampoRadicado` y `ENLASE` son resultados del backend, no opciones calculadas por la pantalla.

## Request

### 1. Resolución del contexto

```http
GET /api/gestor-documental/radicados/2500496700021/contexto-documental?Tipo=entrante&ResolutionSource=RADICACION&SourceModule=CONSULTA
Authorization: Bearer <token>
```

No usar `SourceModule` para seleccionar el resolver. La selección es siempre explícita mediante `ResolutionSource`.

### 2. Listado de documentos

Construir el body usando el contexto retornado, sin derivar valores desde la pantalla:

```json
{
  "Radicado": "2500496700021",
  "ResolutionSource": "RADICACION",
  "Tipo": "entrante",
  "DocumentRelationScope": "documentsOnly",
  "SourceModule": "CONSULTA"
}
```

`NombreGabinete` y `CampoRadicado` no son requeridos. El backend usa `ResolutionSource` para resolver el gabinete y aplica internamente `ENLASE`. Para Workflow se envían `ResolutionSource=WORKFLOW`, `IdRutaWorkflow` e `IdTareaWorkflow`, sin `Tipo`.

Ejemplo Workflow dirigido:

```http
GET /api/gestor-documental/radicados/2400466700011/contexto-documental?ResolutionSource=WORKFLOW&IdRutaWorkflow=9&IdTareaWorkflow=879&SourceModule=CONSULTA
```

```json
{
  "Radicado": "2400466700011",
  "ResolutionSource": "WORKFLOW",
  "IdRutaWorkflow": 9,
  "IdTareaWorkflow": 879,
  "DocumentRelationScope": "documentsOnly",
  "SourceModule": "CONSULTA",
  "Page": 1,
  "PageSize": 25,
  "EnablePagination": true,
  "ViewMode": "flatDocuments",
  "TableId": "InboxListaDocumentosRadicado"
}
```

El frontend debe omitir el POST si el GET no devuelve `success=true`. No debe intentar resolver el gabinete consultando bases, tablas de Workflow ni metadata de gabinetes.

## Response

El GET 200 conserva el envelope vigente y entrega el contexto canónico. Para esta integración deben utilizarse, como mínimo:

- `Radicado`.
- `DocumentRelationScope`, cuyo valor esperado es `documentsOnly`.

`NombreGabinete`, `CampoRadicado`, `IdTareaWorkflow` y `BusinessKey` pueden mostrarse sólo para diagnóstico o trazabilidad; no deben convertirse en valores de entrada del POST ni usarse para elegir el resolver.

El POST 200 conserva la estructura de filas/árbol y paginación ya utilizada. Las filas consumidas desde `CONSULTA` deben tratarse como solo lectura y retornar `CanDelete=false`.

No acoplar la integración al orden de las propiedades JSON ni a la capitalización usada para mostrarlas. Sí conservar los nombres contractuales que consume el endpoint.

## Valores Que Frontend Debe Conservar

Durante una consulta activa se conservan juntos:

| Valor | Origen | Regla |
|---|---|---|
| `Radicado` | selección activa/contexto | Debe coincidir con la consulta vigente. |
| `DocumentRelationScope` | GET/política | Debe ser `documentsOnly`. |
| `ResolutionSource` | flujo activo | `RADICACION` o `WORKFLOW`, explícita en GET y POST. |
| `Tipo` | resolución RADICACION | `entrante` o `saliente`; no enviar en WORKFLOW. |
| `IdRutaWorkflow` | resolución WORKFLOW | Positivo y obligatorio; no enviar en RADICACION. |
| `IdTareaWorkflow` | resolución WORKFLOW | Positivo y obligatorio; no enviar en RADICACION. |
| `SourceModule` del listado | política del POST | Debe ser `CONSULTA`. |
| Página y tamaño | estado de consulta | Reiniciar página al cambiar contexto. |

El contexto debe manejarse como una unidad. No mezclar el gabinete de una respuesta con el radicado o campo de otra.

## Estados UI

| Estado | Uso |
|---|---|
| `idle` | Sin radicado listo o después de invalidar el contexto. |
| `resolving-context` | GET en curso; listado todavía deshabilitado. |
| `context-ready` | Contexto validado, antes del POST. |
| `loading-documents` | POST en curso. |
| `ready` | Una o más filas disponibles. |
| `empty` | Consulta válida sin documentos. |
| `unauthorized` / `forbidden` | HTTP 401/403. |
| `not-found` | HTTP 404. |
| `conflict` | HTTP 409; requiere corrección del contexto, no fallback automático. |
| `configuration-error` | Error funcional `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`; requiere soporte. |
| `error` | Falla no clasificada. |

Las respuestas tardías deben ignorarse si ya no corresponden al radicado activo. Evitar que una respuesta anterior reemplace el contexto de una selección más reciente.

## Manejo De Errores

| HTTP | Comportamiento recomendado |
|---|---|
| 400 | Mostrar solicitud inválida y registrar el código funcional. No cambiar automáticamente la fuente. |
| 401 | Iniciar el flujo vigente de renovación o autenticación. |
| 403 | Mostrar acceso denegado sin revelar información documental. |
| 404 | Mostrar que no existe contexto documental para el radicado. |
| 409 | Mostrar inconsistencia/ambigüedad y detener el listado. |
| 500 configuración | Mostrar mensaje de soporte y conservar `requestId`. No probar campos alternativos. |
| 500 inesperado | Mostrar error genérico y conservar `requestId`. |

Usar conjuntamente el HTTP y el primer código funcional del envelope. No presentar stack traces, SQL, servidor, gabinete interno ni mensajes técnicos sin sanitizar.

## Ejemplo validado

Para `2500496700021`, la prueba real obtuvo GET 200 con `CampoRadicado=ENLASE` y POST 200 con una fila. Para `2600496700085`, el resultado real fue GET 404 `GD_DOCUMENT_CONTEXT_NOT_FOUND`; en ese caso el cliente no debe ejecutar el POST.

Para el fixture Workflow `2400466700011`, con ruta `9` y tarea `879`, el GET y POST reales devolvieron HTTP 200; el backend resolvió `CONTABIL` y `ENLASE`, y el listado devolvió tres documentos. Estos valores son evidencia, no parámetros que el frontend deba calcular.

## Checklist

- [ ] GET y POST usan `ResolutionSource` explícito.
- [ ] GET y POST usan `SourceModule=CONSULTA`.
- [ ] No se envían `NombreGabinete` ni `CampoRadicado`; el backend los resuelve internamente.
- [ ] `DocumentRelationScope=documentsOnly`.
- [ ] Se invalida el contexto al cambiar radicado, tipo o fuente.
- [ ] Se controla concurrencia de respuestas tardías.
- [ ] No se habilitan mutaciones y se respeta `CanDelete=false`.
- [ ] Se manejan 400, 401, 403, 404, 409 y 500.
- [ ] Se conserva `requestId` para soporte.
