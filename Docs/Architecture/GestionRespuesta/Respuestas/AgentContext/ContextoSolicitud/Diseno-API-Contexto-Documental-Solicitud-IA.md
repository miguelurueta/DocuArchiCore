# Diseno API de contexto documental de solicitud para IA

## Proposito

Disenar una API que entregue el contexto documental de una solicitud actual para consumo por tool-calling. Esta API no genera respuestas, no ejecuta acciones transaccionales y no modifica documentos ni estados del tramite. Su responsabilidad es exponer evidencia documental estructurada, segura y trazable para que un agente generador pueda formular una respuesta con contexto suficiente.

Esta API complementa al componente de contexto historico de respuestas:

- Contexto documental de solicitud: evidencia de la solicitud actual.
- Contexto historico de respuestas: patrones, respuestas previas y documentos historicos.

## Problema

El agente de IA necesita leer y comprender los documentos relacionados a una solicitud antes de proponer una respuesta. Ya existen funciones en el repositorio que listan documentos relacionados; por tanto, no se debe duplicar la consulta documental.

La nueva API debe envolver esas funciones existentes y convertir su salida en un contrato estable, deterministico y seguro para tool-calling.

## Fuente reutilizable principal

Funcion existente a reutilizar:

```text
ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
```

Ruta esperada:

```text
MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/
```

Uso esperado:

- Consultar documentos relacionados a la solicitud/radicado.
- Respetar validaciones existentes de gabinete/campos.
- Evitar duplicar SQL o reglas documentales.

Correccion arquitectonica:

La API de contexto no puede invocar esta funcion solamente con `idTareaWf` o `idSolicitud`, porque el repositorio real requiere:

- `NombreGabinete`.
- `CampoRadicado`.
- `Radicado`.
- paginacion.
- filtros estructurados.

Por tanto, antes de llamar `SolicitaDocumentosRelacionadosAsync(...)` debe existir un adaptador de dominio que resuelva esos valores desde el identificador funcional recibido.

Flujo obligatorio de resolucion:

```text
radicado / idTareaWf / idSolicitud
  -> resolver gabinete documental aplicable
  -> resolver CampoRadicado: RADICADO o ENLASE
  -> resolver radicado efectivo
  -> construir ListaDocumentosRadicadosTreeQueryRequestDto
  -> llamar ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
  -> mapear salida legacy a contrato AgentContext
```

Si la API recibe `idTareaWf` o `idSolicitud` y no puede resolver gabinete/campo/radicado, debe retornar `contextStatus=failed` o error de validacion segun corresponda. No debe inferir gabinete por convencion fija sin una fuente funcional confirmada.

## Relacion con contexto historico

Se recomienda reutilizar piezas del componente de contexto historico cuando existan:

- servicio de extraccion documental controlada.
- fragmentacion y resumen.
- calculo de hash.
- reglas de seguridad documental.
- estados `ready`, `partial`, `empty`, `failed`.
- observabilidad: `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`.
- pruebas E2E en `Tools/e2e-agent`.

No se debe mezclar la responsabilidad:

```text
SolicitudDocumentalContext
  -> documentos de la solicitud actual

RespuestaHistoricalContext
  -> respuestas/documentos historicos
```

## Nombre propuesto

Componente:

```text
SolicitudDocumentalContext
```

Tool-calling name:

```text
get_solicitud_document_context
```

Endpoint:

```http
POST api/GestionCorrespondencia/solicitudes/contexto-documental
```

## Integracion transversal AgentContext

Este componente debe cumplir la guia transversal:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md
```

Reglas obligatorias:

- Incluir `schemaVersion` en la respuesta.
- Usar estados normalizados: `ready`, `partial`, `empty`, `stale`, `failed`.
- Exponer fuentes con `stableSourceId` y `fragmentId` compatibles con el `SourceRef` comun.
- Incluir `defaultDbAlias` o `tenantKey` en identidades persistidas cuando el despliegue opere sobre multiples aliases o bases.
- Mantener la responsabilidad limitada a evidencia documental de la solicitud actual; no redacta ni decide.

## Estructura propuesta

Controller:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs
```

Service:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextService.cs
MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs
```

DTOs:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRequestDto.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextResponseDto.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextDto.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentFragmentDto.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextLimitsDto.cs
```

Repository adapter, solo si hace falta desacoplar la funcion existente:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextRepository.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs
```

Si `ListaDocumentosRadicadosRepository` ya cubre el caso completo, el adapter debe limitarse a traducir parametros y normalizar salida. No debe duplicar la consulta.

## Flujo oficial

```text
SolicitudDocumentalContextController
  -> valida [Authorize]
  -> valida claims: defaulalias, usuarioid
  -> valida request
  -> SolicitudDocumentalContextService
     -> resuelve gabinete/campo/radicado efectivo mediante adapter de dominio
     -> llama ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
     -> normaliza metadata documental
     -> aplica limites
     -> consulta contexto preparado si existe
     -> llama extractor documental solo en proceso offline o bajo demanda controlada
     -> arma resumen/fragmentos seguros
     -> calcula contextStatus
     -> retorna AppResponses<SolicitudDocumentalContextResponseDto>
```

## Contrato request

```json
{
  "radicado": "string",
  "idTareaWf": 0,
  "idSolicitud": 0,
  "maxDocumentos": 20,
  "maxFragmentosPorDocumento": 5,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false
}
```

Reglas:

- Debe existir al menos un identificador: `radicado`, `idTareaWf` o `idSolicitud`.
- `maxDocumentos` debe tener limite interno.
- `maxFragmentosPorDocumento` debe tener limite interno.
- `incluirUrlsTemporales` debe ser `false` por defecto.
- La API no debe leer documentos si el request solo necesita metadata y `incluirResumen=false`, `incluirFragmentos=false`.

## Contrato response

```json
{
  "schemaVersion": "solicitud-document-context-v1",
  "contextStatus": "ready",
  "requestId": "uuid",
  "solicitud": {
    "radicado": "string",
    "idTareaWf": 0,
    "idSolicitud": 0
  },
  "documents": [
    {
      "sourceType": "solicitud",
      "documentId": 123,
      "stableSourceId": "solicitud:IMP01:123",
      "cabinet": "IMP01",
      "fileName": "documento.pdf",
      "documentType": "PETICION",
      "extension": ".pdf",
      "contentHash": "sha256-opcional",
      "extractionStatus": "ready",
      "summary": "Resumen breve sanitizado.",
      "fragments": [
        {
          "fragmentId": "solicitud:IMP01:123:001",
          "page": 1,
          "text": "Fragmento sanitizado..."
        }
      ]
    }
  ],
  "missingData": [],
  "warnings": [],
  "limits": {
    "maxDocuments": 20,
    "maxFragmentsPerDocument": 5,
    "truncated": false
  }
}
```

## Estados del contexto

```text
ready
```

Hay documentos relacionados y el contexto solicitado esta disponible.

```text
partial
```

Hay documentos, pero alguno no pudo extraerse, esta pendiente, fue truncado o excedio limites.

```text
empty
```

No se encontraron documentos relacionados para los filtros dados.

```text
failed
```

Error tecnico impide entregar contexto confiable.

```text
stale
```

Existe contexto documental indexado, pero el hash, fecha de fuente o reconciliacion indica que puede estar desactualizado.

## Reglas para tool-calling

El contrato debe ser estable y facil de consumir por un agente:

- No devolver HTML como contrato principal.
- No devolver bytes.
- No devolver paths fisicos.
- Usar IDs estables: `stableSourceId`, `fragmentId`.
- Incluir `contextStatus`.
- Incluir `warnings`.
- Incluir `missingData`.
- Incluir `limits.truncated`.
- Mantener nombres de campos consistentes.
- Retornar arrays vacios, no `null`, cuando no haya documentos/fragmentos.
- Evitar texto ambiguo fuera de campos estructurados.

## Seguridad

Prohibido exponer:

- bytes de documentos.
- paths fisicos.
- connection strings.
- tokens.
- contenido no solicitado.
- SQL sensible.
- texto completo si excede limites.

Regla de extraccion:

`VisualizacionDocumentoService` no debe ser usado como contrato de extraccion para IA. Ese servicio esta orientado a UI y descarga: resuelve documento, genera token temporal y permite obtener bytes. Para AgentContext se debe crear una abstraccion interna, por ejemplo `DocumentContextResolver` o `DocumentExtractionLocator`, que pueda reutilizar piezas de ubicacion/rutas, pero que nunca entregue en contratos publicos:

- path fisico.
- bytes.
- URL temporal.
- tokens de descarga.

Piezas reutilizables permitidas internamente:

- `IReemplazoPdfDocumentLocationRepository`.
- `IStorageRouteRepository`.
- `IStorageFolderLegacyPolicy`.
- `IStoragePathResolver`.

La salida publica debe limitarse a metadata, estado de extraccion, resumen, fragmentos sanitizados e identificadores estables.

Si se generan URLs temporales:

- deben estar deshabilitadas por defecto.
- deben tener TTL.
- deben respetar permisos del usuario.
- deben quedar registradas en auditoria si el repo ya maneja esa trazabilidad.

## Observabilidad

Logs estructurados:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `documentsFound`.
- `documentsReturned`.
- `documentsExtracted`.
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- texto documental completo.
- bytes.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

## Manejo de errores

El controller debe:

- usar `[ApiController]`.
- usar `[Authorize]`.
- retornar `AppResponses<T>`.
- documentar Swagger/OpenAPI.
- delegar a service.
- no acceder directo a repositorios.
- no ejecutar SQL.

Errores:

- claims faltantes -> `BadRequest`.
- request sin identificador -> `BadRequest`.
- sin documentos -> `Ok` con `contextStatus=empty`.
- error parcial de extraccion -> `Ok` con `contextStatus=partial`.
- error tecnico no recuperable -> respuesta de error con `Code`, `UserMessage`, `requestId`.

## Persistencia

Decision actual:

- El contexto documental de solicitud debe tener persistencia propia.
- Las tablas propuestas usan actualmente el prefijo `ra_contex_solic_`.
- Si no existe implementacion productiva, se recomienda corregir antes de crear tablas a `ra_context_solic_` para alinear con `ra_context_history_*` y `ra_context_solicitante_*`.
- Si ya existe dependencia sobre `ra_contex_solic_*`, mantenerlo como prefijo heredado documentado y no mezclar ambos nombres.
- La API online debe consultar contexto preparado cuando exista.
- La lectura/extraccion pesada debe quedar fuera del request online, mediante backfill, incremental, worker o indexacion bajo demanda controlada.

Motivo:

- Leer y extraer documentos en cada llamada de tool-calling puede ser costoso y lento.
- Persistir el contexto permite reuso entre llamadas del agente.
- Permite trazabilidad, estados `ready`, `partial`, `empty`, `failed` y deteccion de contexto `stale`.
- Permite controlar version de extractor, hash y reindexacion.

No persistir:

- bytes de documentos.
- paths fisicos.
- URLs temporales.
- texto completo sin limites.
- secretos.
- decisiones del agente generador.

Persistir:

- metadata documental.
- `stableSourceId`.
- hash de contenido.
- estado de extraccion.
- resumen sanitizado.
- fragmentos sanitizados.
- errores tecnicos controlados.
- version del extractor/contexto.
- fechas de indexacion y actualizacion.

### Tablas propuestas

```text
ra_contex_solic_context_index
ra_contex_solic_document_index
ra_contex_solic_document_fragment
ra_contex_solic_document_event
ra_contex_solic_checkpoint
```

### `ra_contex_solic_context_index`

Guarda el estado consolidado del contexto documental de una solicitud.

Columnas conceptuales:

- `id`.
- `radicado`.
- `id_tarea_wf`.
- `id_solicitud`.
- `context_key`: clave estable no nullable, por ejemplo `solicitud:{radicado|none}:{idTareaWf|0}:{idSolicitud|0}`.
- `default_db_alias` o `tenant_key`: particion logica obligatoria cuando la misma estructura pueda operar sobre varias bases/aliases.
- `context_status`: `ready`, `partial`, `empty`, `failed`, `stale`.
- `documents_found`.
- `documents_indexed`.
- `documents_failed`.
- `documents_pending`.
- `quality_score`.
- `completeness_score`.
- `source_hash`.
- `indexed_at`.
- `source_updated_at`.
- `context_version`.
- `created_at`.
- `updated_at`.

### `ra_contex_solic_document_index`

Guarda cada documento relacionado a la solicitud.

Columnas conceptuales:

- `id`.
- `context_id`.
- `source_type`: `solicitud`.
- `source_id`.
- `radicado`.
- `id_tarea_wf`.
- `id_documento`.
- `gabinete`.
- `stable_source_id`.
- `default_db_alias` o `tenant_key`.
- `nombre_archivo`.
- `tipo_documento`.
- `extension`.
- `content_hash`.
- `extraction_status`: `pending`, `ready`, `partial`, `failed`, `unsupported`.
- `summary_text`.
- `extractor_version`.
- `context_version`.
- `indexed_at`.
- `source_updated_at`.
- `created_at`.
- `updated_at`.

### `ra_contex_solic_document_fragment`

Guarda fragmentos sanitizados por documento.

Columnas conceptuales:

- `id`.
- `document_context_id`.
- `fragment_id`.
- `page_number`.
- `sequence`.
- `text`.
- `token_estimate`.
- `created_at`.

Reglas:

- no guardar texto completo sin limites.
- sanitizar contenido.
- respetar maximo de fragmentos por documento.

### `ra_contex_solic_document_event`

Guarda auditoria operativa de indexacion, reintentos y errores.

Columnas conceptuales:

- `id`.
- `context_id`.
- `document_context_id`.
- `event_type`: `indexed`, `reindexed`, `failed`, `skipped`, `stale`, `truncated`.
- `status`.
- `error_code`.
- `message`.
- `metadata_json`.
- `created_at`.

### `ra_contex_solic_checkpoint`

Controla procesos batch/incrementales.

Columnas conceptuales:

- `id`.
- `process_name`.
- `last_radicado`.
- `last_id_tarea_wf`.
- `last_source_id`.
- `last_processed_at`.
- `status`.
- `metadata_json`.
- `created_at`.
- `updated_at`.

## Relacion con persistencia del contexto historico

El contexto documental de solicitud y el contexto historico de respuestas pueden compartir servicios tecnicos, pero deben mantener persistencia separada:

```text
ra_contex_solic_*
  -> contexto documental de la solicitud actual

ra_context_history_*
  -> contexto historico de respuestas anteriores
```

Se pueden reutilizar:

- extractor documental.
- fragmentador.
- calculo de hash.
- reglas de seguridad.
- estados de extraccion.
- observabilidad.

No se recomienda reutilizar directamente `ra_context_history_document_index` para solicitudes, porque el nombre queda semanticamente acoplado a respuestas historicas y puede confundir gobierno, auditoria y mantenimiento.

## Politica de lectura online

La API online debe seguir esta prioridad:

1. Consultar `ra_contex_solic_context_index`.
2. Consultar documentos y fragmentos ya indexados.
3. Si no existe contexto:
   - retornar `contextStatus=empty` si no hay documentos.
   - retornar `contextStatus=partial` si existen documentos pero aun no estan indexados.
   - opcionalmente registrar evento para indexacion asincrona.
4. No hacer extraccion masiva dentro del request.

Si se permite indexacion bajo demanda, debe estar limitada por:

- numero maximo de documentos.
- tamano maximo.
- timeout.
- permisos.
- observabilidad.

## Reglas de integridad

- `context_key` debe ser unico y no nullable para identificar el contexto consolidado.
- `stable_source_id` debe ser unico por documento fuente.
- Las claves unicas deben incluir `default_db_alias` o `tenant_key` si el sistema opera con multiples bases/aliases. No se debe asumir que `radicado`, `gabinete` o `id_documento` son globalmente unicos.
- `content_hash` permite evitar reproceso.
- `context_version` permite reconstruir cuando cambie el algoritmo.
- `extractor_version` permite saber con que extractor se produjo el resumen.
- `source_updated_at` permite detectar contexto `stale` cuando exista fecha confiable.
- Mientras no exista fecha confiable, usar hash y reconciliacion periodica.

## Compatibilidad con tool-calling

La persistencia debe permitir que la API entregue un contrato estable:

- `contextStatus`.
- `documents`.
- `fragments`.
- `missingData`.
- `warnings`.
- `limits`.
- `requestId`.

La API no debe depender de abrir archivos fisicos en cada llamada del agente.

## Reglas de retencion

- Mantener metadata documental mientras exista la solicitud o segun politica institucional.
- Mantener fragmentos/resumenes mientras sean utiles para contexto y auditoria.
- Purgar eventos operativos antiguos segun ventana aprobada.
- No purgar documentos fallidos sin dejar evento de auditoria.
- Permitir reindexacion cuando cambie extractor o reglas de sanitizacion.

## SQL esperado

Debe crearse un archivo SQL separado para MySQL/MariaDB:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql
```

Ese archivo debe declarar:

- `ra_contex_solic_context_index`.
- `ra_contex_solic_document_index`.
- `ra_contex_solic_document_fragment`.
- `ra_contex_solic_document_event`.
- `ra_contex_solic_checkpoint`.

Indices minimos:

- `context_key`.
- `radicado`.
- `id_tarea_wf`.
- `id_solicitud`.
- `stable_source_id`.
- `id_documento`.
- `gabinete`.
- `context_status`.
- `extraction_status`.
- `content_hash`.
- `indexed_at`.
- `source_updated_at`.

Opcion recomendada si se habilita extraccion/resumen:

- Guardar hash, estado de extraccion, resumen y fragmentos por documento.
- No guardar paths fisicos.
- No guardar bytes.

Advertencia MySQL/MariaDB:

No se deben usar claves `UNIQUE` compuestas por columnas nullable como mecanismo principal de identidad, porque MySQL/MariaDB permite multiples filas con `NULL` dentro de claves unicas. Para evitar duplicados, usar claves estables no nullable:

```text
context_key = {defaultDbAlias}:solicitud:{radicado|none}:{idTareaWf|0}:{idSolicitud|0}
stable_source_id = {defaultDbAlias}:solicitud:{gabinete}:{idDocumento}
```

## Relacion con el agente generador

El agente generador deberia consumir dos tools:

```text
get_solicitud_document_context
get_historical_response_context
```

Flujo:

```text
Agente generador
  -> obtiene contexto documental de solicitud
  -> obtiene contexto historico de respuestas
  -> compara solicitud actual con historicos
  -> propone respuesta
```

La API documental no debe decidir la respuesta. Solo entrega evidencia.

## Pruebas obligatorias

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador.
- respuesta `ready`.
- respuesta `partial`.
- respuesta `empty`.
- error service.

Unit tests service:

- llama funcion existente de documentos relacionados.
- aplica `maxDocumentos`.
- aplica `maxFragmentosPorDocumento`.
- no devuelve bytes.
- no devuelve paths fisicos.
- marca `partial` ante extractor fallido.
- marca `empty` sin documentos.

E2E:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitud con documentos relacionados.
- solicitud sin documentos relacionados.
- documento no extraible.
- respuesta truncada por limite.
- validacion de contrato tool-calling.
- validacion de seguridad: sin bytes ni paths fisicos.

## Criterios de aceptacion

- La API reutiliza la funcion existente que lista documentos relacionados a solicitud.
- La API entrega contexto estructurado para tool-calling.
- La API no genera respuestas.
- La API no modifica estado transaccional.
- La API no devuelve bytes ni paths fisicos.
- El contrato incluye `contextStatus`, `documents`, `missingData`, `warnings` y `limits`.
- Se reutiliza extraccion/fragmentacion/hash del AgentContext cuando exista.
- El controller usa `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- Existen pruebas unitarias y E2E.
- La documentacion describe uso combinado con contexto historico.

## Decision arquitectonica recomendada

Crear esta API como componente separado:

```text
SolicitudDocumentalContext
```

No mezclarlo dentro de `RespuestaHistoricalContext`, porque son dos fuentes distintas:

- solicitud actual.
- historico de respuestas.

Pero si deben compartir utilidades de extraccion, fragmentacion, seguridad, estados y observabilidad.
