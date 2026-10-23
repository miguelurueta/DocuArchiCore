# Contraste del paso 13: API historica y AgentContext

Fecha: 2026-10-22. Alcance: inspeccion estatica del checkout local y consultas SELECT a la conexion configurada DA. No se ejecutaron pruebas HTTP ni se verifico produccion. No se modificaron datos, esquemas ni runtime. Los conteos son observaciones temporales, no fixtures de aceptacion.

## Codigo inspeccionado

Rutas desde el coordinador:

- `../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`: endpoint existente, claims, envelope y HTTP 400 para resultados fallidos.
- `../DocuArchi.Api/Program.cs`: registro AddRespuestaHistoricalContext y PropertyNamingPolicy=null.
- `../MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs`: Fuentes/DatosFaltantes; sin SchemaVersion ni referencias de version/extraccion/contextRequestId por fuente.
- `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs`: MapDocument lee strings de fragments_json y construye referencia `:fragment:1`; estados y conteos se calculan sobre filas limitadas; usuarioId no se transmite como filtro de lectura.
- `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`: lee indices, excluye failed por defecto, no lee la tabla de fragmentos.
- `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs`: upstreamErrors recibido pero no usado; sanitizador por palabras no garantiza eliminar rutas/datos personales.
- `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`: persiste fragment.FragmentId y contiene reemplazo de fragmentos por documento; exige estudiar conservacion de evidencia anterior.
- `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextServiceTests.cs` y `RespuestaHistoricalContextReadRepositoryTests.cs`: pruebas con dobles inspeccionadas, no ejecutadas en esta exploracion.

## Base consultada

Se reutilizo `Tools/e2e-agent/src/mysqlQuery.ps1`, cargando la conexion desde configuracion local sin imprimir credenciales. Se consultaron columnas de information_schema para ra_context_history_* y ra_docproc_*, y conteos agregados. En las conexiones WFR y WF no se encontraron esas tablas mediante el mismo filtro. No se extrajeron textos, nombres, radicados, paths ni datos personales.

| Medicion DA | Resultado |
|---|---:|
| Contextos, todos indexed | 14 |
| Documentos pending | 33 |
| Documentos pending_ocr | 5 |
| Documentos ready | 9 |
| Documentos failed | 1 |
| Documentos skipped_duplicate | 2 |
| Fragmentos persistidos / documentos con fragmentos | 9 / 9 |
| Documentos con fragments_json no vacio | 9 |
| Documentos con content_hash no vacio | 47 |
| Documentos con version mayor a 1 | 12 |
| Fragmentos cuyo ID difiere de la formula actual de API | 4 |
| Fragmentos huerfanos | 0 |
| Contextos ready con documento failed | 0 |

Tambien se observaron jobs DocumentProcessing: 130 ready, 34 failed, 5 low_quality, 16 unsupported y 3 cancelled. Son conteos globales de la tabla consultada; no acreditan relacion de todos esos jobs con los 50 documentos historicos, ni estado de workers o integracion nueva de almacenamiento.

Consulta reproducible del hallazgo de identidad (solo devuelve conteo):

```sql
SELECT COUNT(*) AS fragment_ids_distintos
FROM ra_context_history_document_fragment f
JOIN ra_context_history_document_index d ON d.id = f.document_context_id
WHERE f.fragment_id <> CONCAT(TRIM(d.stable_source_id), ':fragment:1');
```

Esto confirma diferencia entre identificadores almacenados y la formula de codigo. No demuestra por si solo que un consumidor haya sufrido un fallo HTTP. version/content_hash existentes tampoco prueban snapshot inmutable ni recuperacion de versiones anteriores. Esas garantias requieren trazabilidad de productores, persistencia y pruebas de integracion.

## Decision y limites

Ampliacion del contraste al paso 14: el endpoint extraer-documentos espera al servicio administrativo y este al adaptador DocumentProcessing, cuyo polling alcanza 120 segundos por documento. La persistencia DocumentProcessing serializa objetos FragmentId/Sequence/Text en fragments_json; la consulta intenta List<string> y ante error retorna lista vacia. SELECT adicionales por prefijo (sin extraer texto) contaron nueve filas con array de objetos y cero con array de strings. Esto requiere prueba HTTP integrada, aun no ejecutada.

Se observaron actualizacion del indice antes de completar inserciones de fragmentos, rutas de borrado de fragmentos anteriores y marcado skipped_duplicate sin referencia canonica en esa operacion. El prompt 12 actualizado exige resolver estas brechas, conservando evidencia y compatibilidad. No se ejecutaron operaciones de extraccion, reindexacion ni pruebas mutantes para este contraste.

Adaptar [prompt 06](Prompts/06-api-contexto-historico-tool-calling.md): reutilizar API/tablas, preservar contrato legacy, completar mapping transversal, referencias resolubles, cobertura, autorizacion y errores. Coordinar con paso 1 para no duplicar normalizacion y paso 14 para persistencia/resolucion versionada. No dar por revisados ni implementados los otros prompts.

El riesgo de ready con fallos ocultos se identifica en codigo, pero no se observo esa combinacion en los datos. El recorrido revisado no demuestra autorizacion por documento; tampoco demuestra una fuga desplegada. Aplican ERR-01 a ERR-08 al cambio propuesto de API; esta exploracion no declara cumplimiento runtime ni architecture-review passed. La entrega de implementacion debe registrar commits/hashes y pruebas reales por requisito.
