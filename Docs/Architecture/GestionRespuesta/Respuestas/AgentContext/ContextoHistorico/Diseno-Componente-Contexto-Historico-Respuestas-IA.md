# Diseno del componente: Agente de contexto historico de respuestas

Estado: diseno arquitectonico, no implementacion.

## Proposito

Crear un componente backend que consolide, indexe y mantenga actualizado el contexto historico de gestion de respuestas.

El objetivo es que otros agentes o servicios no consulten documentos crudos ni hagan multiples busquedas fragiles. Este componente debe entregar contexto curado, trazable, acotado y actualizado para que un agente generador de respuestas, u otro consumidor autorizado, pueda usarlo como evidencia.

Decision de alcance:

- Este componente no formula respuestas.
- Este componente no decide la respuesta final.
- Este componente no ejecuta acciones transaccionales.
- No debe registrar respuestas, cambiar estados, adjuntar documentos ni enviar notificaciones automaticamente.
- Su responsabilidad es consolidar informacion historica y seguir alimentando el contexto.
- La generacion de respuesta pertenece a otro agente/componente consumidor.
- La aprobacion/ejecucion queda en manos del usuario o flujo humano autorizado.

## Problema a resolver

La tabla `ra_respuesta_radicado` puede crecer significativamente. Cada respuesta puede tener documento principal y anexos. Leer historico completo, ubicar archivos fisicos, extraer texto y consolidar contexto dentro de una peticion online podria tardar minutos y afectar BD, disco y experiencia de usuario.

Dato de exploracion actual:

- Volumen aproximado de `ra_respuesta_radicado`: 500.000 registros.
- La tabla continua creciendo con nuevas respuestas y documentos.

Este volumen confirma que el procesamiento historico debe ser asincronico, por lotes, incremental y continuo. No se recomienda que una peticion de agente recorra directamente el historico completo ni que lea documentos masivamente.

Por tanto, el diseno debe separar:

- construccion historica de contexto;
- actualizacion incremental;
- consumo rapido por agente.

## Actualizacion SCRUM-288 - Persistencia base

SCRUM-288 materializa la base de persistencia del read model con tablas `ra_context_history_*`, modelos internos y repositorios dedicados.

Decisiones aplicadas:

- `ra_context_history_document_index` no almacena texto documental completo; el indice conserva resumen, metadata y estado de extraccion.
- Los fragmentos citables se almacenan en `ra_context_history_document_fragment` mediante `fragment_id` estable.
- `operation_id` es obligatorio para eventos y operaciones, permitiendo correlacion de backfill, reindex, reconciliacion y reintentos.
- `force=true` en operaciones administrativas exige `reason`.
- La API mantiene delegacion a servicios y repositorios mediante DI; no se agrega SQL en controllers ni services.
- La documentacion tecnica de detalle queda en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-288-agente-resp-context-history-persistencia/`.

## Fuentes de datos

### Fuente principal

```text
ra_respuesta_radicado
```

Campo clasificador principal:

```text
TRAMITE_DOCUMENTO / TramiteDocumento
```

Decision de exploracion:

- `TRAMITE_DOCUMENTO` agrupa por tipo de tramite.
- No identifica por si solo una solicitud, caso o expediente unico.
- En modo online para decision del agente debe combinarse con identificadores mas especificos, como `RADICADO`, `ID_TAREA_WF`, `ID_RESPUESTA_RADICADO` u otro filtro funcional disponible.
- Existe riesgo funcional de mala clasificacion: el usuario puede asignar un tipo de tramite incorrecto. Por tanto, `TRAMITE_DOCUMENTO` debe tratarse como una senal inicial, no como verdad absoluta.

Campos relevantes:

- `ID_RESPUESTA_RADICADO`
- `RADICADO`
- `ID_TAREA_WF`
- `FECHA_REGISTRO`
- `FECHA_VENCE`
- `FECHA_RESPUETA`
- `RADICADO_RESPUESTA`
- `TRAMITE_DOCUMENTO`
- `ESTADO_RESPUESTA`
- `ESTADO_APROBACION`
- `ASUNTO`
- `NOTA_RESPUESTA`
- `DESTINATARIO`
- `AREA_RESPONSABLE`
- `USUARIO_RESPONSABLE`
- `ID_IMAGEN_RESPUESTA`
- `GABINETE_RESPUESTA`
- `TIPO_RESPUESTA`
- `TIPO_RADICADO`

Requerimiento de incrementalidad:

- Actualmente no se confirma un campo confiable de modificacion en `ra_respuesta_radicado`.
- Para soportar indexacion incremental eficiente, se requiere implementar una marca de modificacion confiable.
- Campo sugerido: `FECHA_ACTUALIZACION_CONTEXTO` o `UPDATED_AT`.
- Esta marca debe actualizarse cuando cambien datos relevantes para el contexto del agente:
  - respuesta;
  - estado;
  - aprobacion;
  - documento de respuesta;
  - anexos relacionados;
  - metadata funcional relevante.
- Si no se implementa inicialmente, el worker debe operar con `ID_RESPUESTA_RADICADO > ultimo_id_procesado` y una reconciliacion periodica de registros antiguos.

Correccion arquitectonica:

Mientras no exista una marca confiable de modificacion, el componente no debe presentarse como incremental completo. El comportamiento correcto en fase inicial es:

```text
backfill por ID_RESPUESTA_RADICADO
  + checkpoint por ultimo ID procesado
  + reconciliacion periodica de ventanas antiguas
```

Solo despues de agregar y poblar `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO` puede migrarse a incrementalidad real por fecha de modificacion.

Regla funcional de documento de respuesta:

- Cuando `FECHA_RESPUESTA` es diferente de `NULL`, el registro representa una respuesta efectiva.
- Esos registros tienen documento de respuesta asociado.
- El documento de respuesta debe resolverse usando `ID_IMAGEN_RESPUESTA`.
- Para esta resolucion se debe consultar el gabinete fijo `IMP03GESTIONTMP` por campo `ID`.
- Esta regla debe aplicarse para indexacion historica y para contexto de decision del agente.

### Anexos

```text
ra_anexos_respuesta
```

Campos:

- `id_anexo_respuesta`
- `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`
- `id_imagen_gabinete`
- `nombre_gabinete`
- `nombre_archivo`

### Documentos fisicos

Se ubican con:

- `IdImagenRespuesta` + `GabineteRespuesta`
- `id_imagen_gabinete` + `nombre_gabinete`

Para documentos de respuesta historica efectiva:

- `IdImagenRespuesta` viene de `RA_RESPUESTA_RADICADO.ID_IMAGEN_RESPUESTA`.
- El gabinete de consulta definido por negocio es `IMP03GESTIONTMP`.
- La busqueda en gabinete se hace por `ID = ID_IMAGEN_RESPUESTA`.

El flujo existente de visualizacion documental ya sabe resolver rutas y archivos:

- `VisualizacionDocumentoService`
- `StorageRouteRepository`
- `StorageFolderLegacyPolicy`
- `StoragePathResolver`

Funcion reusable identificada:

- `MiApp.Repository/Repositorio/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfDocumentLocationRepository.cs`
- Metodo: `GetLocationByIdAsync(string nombreGabinete, long idDocumento, string defaultDbAlias)`
- Consulta el gabinete dinamico indicado por `nombreGabinete`.
- Filtra por `ID`.
- Retorna:
  - `IdAlmacen`
  - `Disco`
  - `Carpeta`
  - `Paginas`
  - `TipoDocumentoEstado`
  - `TipoDocumento`

Uso recomendado para documento de respuesta:

```text
GetLocationByIdAsync("IMP03GESTIONTMP", ID_IMAGEN_RESPUESTA, defaultDbAlias)
```

## APIs y servicios reutilizables

### Historial por tarea

```text
GET api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea
```

Reutilizable para resolver respuestas asociadas a `ID_TAREA_WF`.

### Anexos de respuesta

```text
GET api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado
```

Reutilizable como logica/repository para anexos de una respuesta.

### Visualizacion documental

```text
POST api/gestor-documental/documentos/visualizacion/resolve
```

Referencia arquitectonica de reglas de ubicacion documental. Para IA no debe usarse como contrato publico de extraccion, no debe devolver URL temporal al agente y no debe exponer bytes ni paths. La extraccion debe reutilizar repositorios internos de ubicacion/rutas mediante una abstraccion propia del contexto historico.

## Principio de diseno

El agente no debe leer todo el sistema en tiempo real.

El componente debe funcionar con tres capas:

```text
1. Indexacion historica asincronica
2. Actualizacion incremental por eventos/jobs
3. API rapida de contexto para tool calling o consumo interno
```

## Arquitectura propuesta

```text
                ┌──────────────────────────────┐
                │  ra_respuesta_radicado       │
                └──────────────┬───────────────┘
                               │
                ┌──────────────▼───────────────┐
                │  Historical Context Worker   │
                │  - lee por lotes             │
                │  - ubica documentos          │
                │  - extrae texto              │
                │  - resume/indexa             │
                └──────────────┬───────────────┘
                               │
             ┌─────────────────▼─────────────────┐
             │ respuesta_agent_context_index      │
             │ respuesta_agent_document_index     │
             │ respuesta_agent_context_events     │
             └─────────────────┬─────────────────┘
                               │
                ┌──────────────▼───────────────┐
                │ API de contexto historico    │
                │ POST /respuestas/contexto    │
                └──────────────┬───────────────┘
                               │
                ┌──────────────▼───────────────┐
                │ Agente generador / consumidor│
                └──────────────────────────────┘
```

## Componentes

### 1. RespuestaHistoricaSourceRepository

Responsabilidad:

- Leer `ra_respuesta_radicado`.
- Filtrar por `TramiteDocumento`, `Radicado`, `IdTareaWf`, `IdRespuestaRadicado`.
- Tratar `TramiteDocumento` como tipo de tramite, no como identificador unico del caso.
- Paginar por lotes.
- No extraer documentos.
- No resumir.

Patron:

```text
MiApp.Repository -> IDapperCrudEngine -> QueryOptions
```

### 2. RespuestaAnexoContextRepository

Responsabilidad:

- Leer anexos desde `ra_anexos_respuesta`.
- Reutilizar o extraer la logica de `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository`.
- Retornar metadata de anexos.

### 3. RespuestaDocumentLocatorService

Responsabilidad:

- Convertir metadata documental en referencias resolubles:
  - documento principal;
  - anexos;
  - gabinete;
  - id documento;
  - nombre archivo si existe.
- Para respuestas efectivas (`FechaRespuesta != null`), resolver documento principal con `ID_IMAGEN_RESPUESTA` sobre gabinete `IMP03GESTIONTMP`.
- Reutilizar `IReemplazoPdfDocumentLocationRepository.GetLocationByIdAsync`.

No debe devolver bytes.

Puede reutilizar piezas de:

- `VisualizacionDocumentoService`
- repositorios de ruta/gabinete existentes.

### 4. DocumentTextExtractionService

Responsabilidad:

- Leer archivo fisico de forma controlada.
- Extraer texto segun tipo:
  - PDF;
  - DOCX;
  - TXT;
  - imagen con OCR si se habilita;
  - TIF/TIFF con conversion previa si aplica.
- Limitar tamano.
- Trocear en fragmentos.
- Calcular hash/version del contenido.

Debe ser invocado por worker, no por peticion online ordinaria.

No debe depender del contrato publico de `VisualizacionDocumentoService`. Ese servicio esta orientado a UI y descarga temporal. La extraccion para contexto historico debe usar una abstraccion interna de ubicacion/extraccion que pueda reutilizar repositorios de ruta y gabinete, pero que no propague paths, bytes ni URLs temporales al contrato de tool-calling.

### 5. RespuestaHistoricalContextIndexer

Responsabilidad:

- Orquestar lectura historica por lotes.
- Ubicar documentos.
- Extraer texto.
- Generar resumen deterministico.
- Persistir indices.

Modo de ejecucion:

- Job programado.
- Job manual.
- Job incremental por cambio.
- Worker continuo con checkpoints para procesar el crecimiento diario.

### 6. RespuestaHistoricalContextService

Responsabilidad:

- Resolver la peticion de contexto.
- Leer contexto ya indexado.
- Aplicar filtros y limites.
- Retornar paquete de contexto.
- Si hay faltantes criticos, marcarlos como `PendingExtraction`, no bloquear por minutos.
- Evaluar coherencia entre `TRAMITE_DOCUMENTO` declarado y contenido/documentos disponibles.
- Marcar posibles inconsistencias de clasificacion para que el consumidor no use contexto incorrecto.

### 7. RespuestaTramiteClassificationAdvisor

Responsabilidad:

- Comparar el tipo de tramite declarado contra senales del caso:
  - asunto;
  - nota de solicitud;
  - texto extraido de documentos;
  - historico de respuestas similares;
  - destinatario/area responsable;
  - tipo de radicado.
- Sugerir tipos de tramite candidatos cuando la clasificacion parezca debil.
- No cambiar automaticamente el tramite en fase inicial.
- Entregar al agente una advertencia estructurada, por ejemplo `PossibleMisclassification`.

### 8. RespuestaHistoricalContextController

Endpoint recomendado:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

Se recomienda `POST` porque el request puede crecer e incluir filtros, flags y modo de consumo.

La ruta `contexto-agente` queda descartada como contrato canonico porque este componente no es el agente redactor; es un proveedor de memoria historica. El endpoint oficial para implementacion debe ser `POST api/GestionCorrespondencia/respuestas/contexto-historico`.

## Integracion transversal AgentContext

Este componente debe cumplir la guia transversal:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md
```

Reglas obligatorias:

- Incluir `schemaVersion` en la respuesta.
- Usar estados normalizados: `ready`, `partial`, `empty`, `stale`, `failed`.
- Exponer fuentes historicas con `stableSourceId` y `fragmentId` compatibles con el `SourceRef` comun.
- Incluir `defaultDbAlias` o `tenantKey` en identidades persistidas cuando el despliegue opere sobre multiples aliases o bases.
- Mantener la responsabilidad limitada a memoria historica institucional; no redacta ni decide.

## Contrato conceptual

### Request

```json
{
  "tramiteDocumento": "string",
  "radicado": "string",
  "idTareaWf": 0,
  "idRespuestaRadicado": 0,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "decision"
}
```

Reglas:

- Debe existir al menos un identificador: `tramiteDocumento`, `radicado`, `idTareaWf` o `idRespuestaRadicado`.
- Para modo online de decision, `tramiteDocumento` por si solo debe requerir limites estrictos o un filtro adicional, porque representa un tipo de tramite.
- Dado el volumen aproximado de 500.000 registros, la API online debe preferir contexto indexado y no consultas historicas amplias contra la tabla fuente.
- `maxRespuestas` y `maxDocumentos` deben tener limites superiores.
- `incluirUrlsTemporales` debe ser opcional y controlado.

### Response

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "query": {
      "tramiteDocumento": "string",
      "radicado": "string",
      "idTareaWf": 0
    },
    "schemaVersion": "historical-context-v1",
    "contextStatus": "ready|partial|empty|stale|failed",
    "resumenOperativo": {
      "totalRespuestas": 0,
      "ultimaRespuestaFecha": "2026-06-19T00:00:00Z",
      "tieneDocumentos": true,
      "tieneAnexos": true,
      "estadosEncontrados": [],
      "datosFaltantes": [],
      "observaciones": [],
      "clasificacion": {
        "tramiteDocumentoDeclarado": "string",
        "confianza": "alta|media|baja",
        "posibleMalaClasificacion": false,
        "tramitesCandidatos": []
      }
    },
    "respuestas": [
      {
        "idRespuestaRadicado": 0,
        "radicado": "string",
        "radicadoRespuesta": "string",
        "tramiteDocumento": "string",
        "fechaRegistro": "2026-06-19T00:00:00Z",
        "fechaRespuesta": "2026-06-19T00:00:00Z",
        "estadoRespuesta": 0,
        "estadoAprobacion": 0,
        "asunto": "string",
        "notaRespuesta": "string",
        "tipoRespuesta": "string",
        "documentoPrincipal": {
          "idDocumento": 0,
          "gabinete": "string",
          "nombreArchivo": "string",
          "estadoIndexacion": "ready|pending|failed",
          "resumen": "string",
          "fragmentos": []
        },
        "anexos": []
      }
    ],
    "fuentes": [
      {
        "sourceType": "historico",
        "stableSourceId": "string",
        "fragmentId": "string",
        "contextRequestId": "uuid",
        "confidence": "alta|media|baja",
        "usage": "Referencia de estructura, tono o antecedente institucional.",
        "tipo": "respuesta|documento|anexo",
        "idDocumento": 0,
        "gabinete": "string",
        "hash": "string",
        "indexedAt": "2026-06-19T00:00:00Z"
      }
    ]
  },
  "errors": []
}
```

## Persistencia propuesta

### ra_context_history_context_index

Guarda contexto agregado por respuesta/tramite.

Campos sugeridos:

```text
id
tramite_documento
radicado
id_tarea_wf
id_respuesta_radicado
context_status
summary_text
decision_hints_json
source_hash
source_updated_at
indexed_at
expires_at
version
```

### ra_context_history_document_index

Guarda texto/resumen por documento.

Campos sugeridos:

```text
id
source_type
id_respuesta_radicado
id_anexo_respuesta
id_documento
gabinete
stable_source_id
nombre_archivo
content_hash
extraction_status
extracted_text
summary_text
fragments_json
metadata_json
indexed_at
error_message
version
```

Regla:

- `extracted_text` es interno, opcional, limitado y sanitizado; no debe devolverse completo por la API de contexto.
- Para citacion/auditoria fina se recomienda tabla separada de fragmentos con `fragment_id`.

Regla de identidad:

`stable_source_id` debe ser no nullable y unico. Debe construirse de forma deterministica para evitar duplicados aun cuando `id_anexo_respuesta` sea `NULL`.

Ejemplos:

```text
historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}
historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}
```

No se recomienda depender de un `UNIQUE` compuesto que incluya columnas nullable, porque MySQL/MariaDB permite multiples filas con `NULL` en claves unicas.

### ra_context_history_context_events

Auditoria e incrementalidad.

Campos sugeridos:

```text
id
event_type
tramite_documento
id_respuesta_radicado
id_documento
gabinete
payload_json
status
created_at
processed_at
error_message
```

### ra_context_history_index_operation

Auditoria de ejecuciones administrativas de construccion/indexacion.

Esta tabla agrupa una ejecucion operativa completa y no reemplaza eventos ni checkpoints:

```text
id
operation_id
operation_type
operation_status
request_id
default_db_alias
triggered_by_user_id
triggered_by_user_name
reason
dry_run
force
tramite_documento
desde_id_respuesta_radicado
hasta_id_respuesta_radicado
desde_fecha
hasta_fecha
batch_size
max_registros
processed_count
skipped_count
failed_count
stale_count
enqueued_count
previous_checkpoint_json
current_checkpoint_json
payload_json
warnings_json
error_code
error_message
started_at
finished_at
created_at
updated_at
```

Valores esperados:

```text
operation_type: backfill, reindex, reconciliation, retry_failed, status
operation_status: accepted, running, completed, failed, rejected, cancelled
```

Reglas:

- `operation_id` debe ser unico y aparecer en logs/respuestas administrativas.
- `dry_run=true` no debe avanzar checkpoints ni modificar read model.
- `force=true` exige `reason`.
- Los eventos detallados deben poder referenciar `operation_id`.
- No guardar texto documental completo, paths, bytes ni URLs temporales en `payload_json`.

## Estrategia de carga historica

### Backfill inicial

Proceso batch:

```text
1. Leer `TRAMITE_DOCUMENTO` distintos como tipos de tramite.
2. Procesar por lotes.
3. Leer respuestas asociadas.
4. Leer documentos principales y anexos.
5. Extraer texto.
6. Guardar resumen e indice.
```

Reglas:

- Lotes pequenos.
- Reintentos controlados.
- Checkpoint.
- No bloquear API.
- No reprocesar documentos cuyo hash no cambio.
- Continuar desde el ultimo `ID_RESPUESTA_RADICADO` o fecha procesada.
- Reconciliar periodicamente registros antiguos por si hubo cambios fuera del flujo normal.
- Cuando exista campo confiable de modificacion, preferir checkpoint por fecha de modificacion sobre checkpoint solo por ID.

### Actualizacion incremental

Disparadores posibles:

- Nueva respuesta registrada.
- Nuevo anexo registrado.
- Cambio de estado.
- Job programado de reconciliacion.

Si no hay eventos disponibles inicialmente, usar job polling por fechas/IDs.

Como la tabla crece continuamente, la actualizacion incremental debe ser parte permanente del sistema, no una tarea eventual posterior al backfill inicial.

Politica por fase:

```text
Fase inicial sin UPDATED_AT:
  - procesar nuevos IDs
  - reconciliar ventanas antiguas
  - marcar registros dudosos como stale si hay diferencias de hash/fuente

Fase con UPDATED_AT:
  - checkpoint por fecha de modificacion
  - reprocesar registros modificados
  - conservar eventos de reindexacion
```

## APIs operativas de construccion

La construccion del contexto historico debe exponerse, si se requiere control por API, mediante endpoints administrativos internos. Estas APIs no son tools del agente y no deben ser consumidas por el flujo de redaccion.

Regla de frontera:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
  -> consulta rapida para tool-calling

POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/*
  -> operacion interna de construccion, reproceso y monitoreo
```

Todas las APIs operativas deben:

- usar `[Authorize]`;
- exigir rol/permiso tecnico de administracion;
- validar `defaulalias` y `usuarioid`;
- retornar `AppResponses<T>`;
- registrar auditoria con `requestId`/`correlationId`;
- aplicar limites estrictos;
- delegar a servicios/use cases;
- no contener SQL en controller;
- no devolver texto documental completo, bytes, paths fisicos ni URLs temporales.
- registrar cada ejecucion en `ra_context_history_index_operation`;
- asociar eventos detallados con `operation_id` cuando aplique.

### Iniciar backfill

```http
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill
```

Uso:

- iniciar carga historica por lotes;
- continuar desde checkpoint;
- acotar por rango de `ID_RESPUESTA_RADICADO`;
- acotar opcionalmente por `TRAMITE_DOCUMENTO`.

Request conceptual:

```json
{
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "batchSize": 500,
  "tramiteDocumento": "ACCION_TUTELA_SALUD",
  "force": false,
  "dryRun": false,
  "reason": "Backfill inicial controlado"
}
```

Response conceptual:

```json
{
  "requestId": "uuid",
  "operationId": "ctx-hist-build-001",
  "status": "accepted|running|completed|failed|rejected",
  "mode": "backfill",
  "checkpoint": {
    "fromId": 0,
    "toId": 0,
    "lastProcessedId": 0
  },
  "limits": {
    "batchSize": 500,
    "dryRun": false
  },
  "warnings": []
}
```

### Reindexar respuesta

```http
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar
```

Uso:

- reprocesar una respuesta especifica;
- recalcular hash;
- reextraer documentos;
- regenerar resumenes/fragmentos;
- registrar evento `reindexed`.

Request conceptual:

```json
{
  "idRespuestaRadicado": 88012,
  "force": true,
  "includeDocuments": true,
  "includeAttachments": true,
  "reason": "Cambio de documento o version de extractor"
}
```

### Reconciliar ventana

```http
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar
```

Uso:

- comparar fuente contra read model;
- detectar faltantes;
- detectar cambios por hash/fuente;
- marcar registros `stale`;
- encolar reprocesos.

Request conceptual:

```json
{
  "desde": "2026-01-01T00:00:00Z",
  "hasta": "2026-06-21T23:59:59Z",
  "desdeIdRespuestaRadicado": 0,
  "hastaIdRespuestaRadicado": 0,
  "maxRegistros": 10000,
  "dryRun": true,
  "reason": "Reconciliacion programada"
}
```

### Estado de indexacion

```http
GET api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
```

Debe devolver:

- ultimo checkpoint;
- operaciones recientes;
- registros procesados;
- pendientes;
- fallidos;
- `stale`;
- lag de indexacion;
- errores recientes;
- duracion promedio por lote.

### Reintentar fallidos

```http
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
```

Uso:

- tomar registros con `failed`;
- aplicar limite de reintentos;
- reprocesar errores recuperables;
- preservar eventos de error anteriores;
- no reintentar errores no recuperables sin `force`.

Request conceptual:

```json
{
  "maxRegistros": 500,
  "errorCode": "DOCUMENT_EXTRACTION_FAILED",
  "force": false,
  "reason": "Reintento operativo controlado"
}
```

## Seguridad

El contexto del agente debe respetar permisos del usuario.

Reglas:

- Validar `defaulalias`.
- Validar `usuarioid`.
- No exponer paths fisicos.
- No exponer bytes.
- No exponer documentos sin autorizacion.
- Auditar tool calls.
- Registrar IDs y conteos, no contenido sensible en logs.

## Politica de costos

La API online no debe:

- recorrer historico completo;
- abrir cientos de archivos;
- ejecutar OCR masivo;
- esperar minutos;
- devolver documentos completos.

Debe:

- leer indices preparados;
- devolver maximos configurados;
- indicar contexto parcial si falta indexacion;
- permitir detalle bajo demanda.

## Consumo recomendado

El componente puede exponerse como tool para otros agentes, pero su salida es contexto, no una respuesta redactada.

### Tool/API principal

```text
SolicitaContextoHistoricoRespuestaRadicado
```

Usada para obtener contexto consolidado y evidencia historica.

### Tool secundaria

```text
SolicitaDetalleDocumentoContextoRespuesta
```

Usada solo si el consumidor necesita ampliar un documento especifico.

### Tool de clasificacion asistida

```text
EvaluaClasificacionTramiteRespuesta
```

Usada cuando el consumidor detecta que el tipo de tramite declarado podria no corresponder al contenido real de la solicitud.

### Tool operativa futura de auditoria

```text
RegistraUsoContextoHistoricoRespuestaRadicado
```

Guarda que contexto fue entregado, evidencia usada y trazabilidad. No registra propuestas de respuesta ni modifica el estado del tramite.

## Decision arquitectonica recomendada

No hacer lectura completa online.

Implementar:

```text
indexacion asincronica + cache/read model + consumo rapido por tool calling
```

El consumidor debe recibir contexto historico ya preparado, y solo pedir detalle puntual si falta informacion.

## Fases

La separacion por fases es una decision arquitectonica para controlar riesgo, costo y complejidad.

El componente combina tres capacidades de distinta madurez:

- contexto relacional estructurado;
- extraccion de texto documental;
- busqueda semantica/reclasificacion asistida.

Implementarlas todas al mismo tiempo aumentaria el riesgo de latencia alta, errores de extraccion, consumo excesivo de CPU/disco y baja trazabilidad de decisiones del agente. Por eso se propone entregar valor progresivo: primero contexto confiable, luego texto documental, y finalmente inteligencia semantica.

### Fase 1

- Crear API de contexto con metadata historica.
- Consultar read model si existe.
- Si no existe, retornar contexto parcial desde BD con limite bajo.
- No OCR.
- No texto completo.

### Fase 2

- Worker de indexacion historica.
- Tabla de documentos indexados.
- Extraccion de texto para PDF/DOCX/TXT.
- Fragmentos trazables.
- Senales de reclasificacion asistida cuando `TRAMITE_DOCUMENTO` no coincide con contenido/documentos.

### Fase 3

- OCR imagen/TIF.
- Resumen semantico.
- Busqueda vectorial o semantica si se justifica.
- Auditoria completa del uso de contexto por consumidores/agentes.
- Clasificacion semantica avanzada de tipo de tramite con sugerencias y confianza.

## Preguntas abiertas

- `TRAMITE_DOCUMENTO` agrupa por tipo de tramite. Queda por definir que combinacion de campos identifica mejor el caso concreto en modo online.
- El usuario puede clasificar mal el tramite. Requerimiento: tratar `TRAMITE_DOCUMENTO` como senal inicial y agregar validacion/reclasificacion asistida.
- Volumen actual aproximado de `ra_respuesta_radicado`: 500.000 registros.
- Que porcentaje de respuestas tiene documentos/anexos?
- Que formatos documentales predominan?
- No hay confirmacion de fecha confiable de modificacion en la tabla fuente. Requerimiento: implementar marca de modificacion para indexacion incremental eficiente.
- Se requiere busqueda semantica o basta resumen/index relacional?
- Este componente no propone respuestas ni ejecuta acciones. Solo consolida, indexa y entrega contexto historico.
