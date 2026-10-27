# API Contexto Historico Tool Calling

## Endpoint

`POST api/GestionCorrespondencia/respuestas/contexto-historico`

Consulta contexto historico preparado para agentes y tool calling. La API no construye contexto, no reindexa, no reconcilia, no ejecuta OCR y no lee documentos fisicos durante la request.

Actualización SCRUM-430: contrato compatible verificado en el checkout; publicación y activación productiva pendientes. El detalle del cambio, migración, commits y evidencias se conserva en su [carpeta técnica propia](../../../../../GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/README.md). La implementación original se documenta en [SCRUM-294](../../../../../GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/SCRUM-294-api-contexto-historico-tool-calling/01-Resumen.md).

## Autenticacion

- Requiere `[Authorize]`.
- Claims requeridos: `defaulalias` y `usuarioid`.
- `usuarioid` debe ser numerico y mayor que cero.
- Header opcional: `X-Request-Id`.
- Con la extensión SCRUM-430 habilitada, también se exige `IdUsuarioDa` válido y permiso vigente de lectura del documento; no se sustituye por `usuarioid`.
- `X-Request-Id` admite hasta 120 caracteres ASCII alfanuméricos o `-`, `_`, `:`, `.`. Si falta o no cumple, se usa `HttpContext.TraceIdentifier`.

## Request

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "radicado": "2026-000001",
  "idTareaWf": 10,
  "idRespuestaRadicado": 100,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

`TRAMITE_DOCUMENTO` es clasificador de tipo de tramite, no identificador unico. Si es el unico filtro, el servicio aplica limites mas estrictos.

## Response

Retorna `AppResponses<RespuestaHistoricalContextResponseDto>` con:

- `data.RequestId`
- `data.ContextStatus`: `ready`, `partial`, `empty`, `stale` en consultas exitosas
- `data.Clasificacion.PosibleMalaClasificacion`
- `data.Fuentes[]`
- `data.Respuestas[]`
- `data.Documentos[]`
- `data.DatosFaltantes[]`
- `data.Warnings[]`
- `data.Limits`
- `data.SourceCoverage`

El serializador de la API conserva PascalCase en estas propiedades (`PropertyNamingPolicy=null`); el contenedor mantiene `success`, `message`, `data`, `meta`, `errors`. Los nombres camelCase del ejemplo anterior eran una imprecisión documental, no un cambio del contrato.

### Extensión opcional AgentContext — SCRUM-430

`data.AgentContext` se omite con `AgentContext:HistoricalContract:Enabled=false`, valor por defecto. Al habilitarlo, sus nombres internos son explícitamente camelCase: `schemaVersion` (`agent-context-v1`), `requestId`, `contextRequestId`, `contextStatus`, `warnings[]`, `missingData[]`, `limits.truncated` y `sources[]`. Los campos históricos permanecen.

`requestId` conserva la correlación. `contextRequestId` es un UUID nuevo por llamada, incluso si el cliente repite `X-Request-Id`; no son intercambiables. `sources[]` contiene `sourceType`, `stableSourceId`, `sourceVersion`, `extractionRef`, `fragmentId`, `contextRequestId`, `confidence` y `usage`. Solo se anuncian citas con procedencia persistida verificable. La ausencia de versión/extracción no se rellena con valores inferidos: se devuelve contexto parcial sin esas citas. La resolución exacta es un servicio interno, sin endpoint nuevo.

Para habilitarlo se requieren ámbito servidor en `DocumentProcessing:StorageIntegration:BaseScopes`, `EvidenceRetentionDays` positivo configurado y el esquema de evidencia de SCRUM-430. Antes de anunciar citas se guardan referencias y hashes, sin texto documental; un fallo de escritura produce respuesta fallida sin fuentes comunes. Deshabilitar el flag omite el bloque y conserva la evidencia existente. Véanse [contrato y operación del cambio](../../../../../GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/05-Contratos-Api.md).

## Reglas

- `IncluirResumen=false` omite resumenes.
- `IncluirFragmentos=false` omite fragmentos.
- `IncluirUrlsTemporales=false` no devuelve URLs temporales.
- No se devuelven bytes, paths fisicos ni URLs temporales por defecto.
- Las fuentes históricas de `Fuentes` tienen `SourceId` y `StableSourceId`; los documentos pueden incluir `FragmentId`. Estos identificadores legacy no sustituyen las referencias verificables de `AgentContext.sources`.

## Advertencia Obligatoria

El contexto historico es referencia institucional/precedente operativo. No prueba los hechos del caso actual. No debe usarse como unica fuente para afirmaciones facticas del borrador.

## Errores

Los errores funcionales usan `RespuestaHistoricalContextErrorCatalog`, descriptor y factory del modulo. Se conservan `errors[].Code`, `errors[].UserMessage`, `meta.RequestId`, `meta.Status` y el significado de `message`. En fallos del servicio, `data.ContextStatus` es `failed`; con el flag habilitado, el bloque común también indica `failed` y no contiene fuentes.

El diagnóstico seguro se publica también en Production en `meta.Metadata.Stage`, `Operation` y `TechnicalDetail`; `TechnicalCode` solo se incluye cuando la causa es verificable (por ejemplo, `MYSQL_1054`). Una causa desconocida no recibe un código técnico inventado. Los errores secundarios no reemplazan la causa principal. No se publica `ex.Message` crudo, SQL, secretos, rutas, stacks ni contenido documental. La respuesta y los logs se correlacionan por `requestId`, conforme a [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).

| Resultado observado | HTTP |
|---|---|
| Consulta exitosa, incluso parcial o vacía | 200 |
| Validación o fallo devuelto por el servicio, incluida denegación documental | 400 |
| Sin autenticación Bearer válida | 401 |

El atributo Swagger que declara 500 no cambia el comportamiento del controlador, que devuelve 400 cuando `success=false`. Este endpoint no añade una política de rol con respuesta 403.

Pruebas ejecutadas y límites de cobertura: [reporte SCRUM-430](../../../../../GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/Evidencias/Resultados-E2E.md). La E2E existente con login real certifica compatibilidad con el flag apagado; la extensión habilitada se comprueba con HTTP/JWT/MySQL reales y datos sintéticos aislados.
