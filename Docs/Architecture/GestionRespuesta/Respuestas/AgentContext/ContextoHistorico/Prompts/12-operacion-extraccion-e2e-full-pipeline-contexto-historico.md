# Prompt 12 - Adaptacion asincrona de extraccion historica y fuentes resolubles

## ROL ESPERADO

Actua como arquitecto senior ASP.NET Core especializado en procesamiento documental, workers durables, compatibilidad HTTP y evidencia para agentes. Completa las brechas de la operacion existente; no reconstruyas SCRUM-293 ni crees otro motor OCR.

## CONTEXTO Y EVIDENCIA VERIFICADA

Leer [el contraste de codigo y base](../Exploracion-Compatibilidad-API-Historica-20261022.md), [prompt 06 de consulta](06-api-contexto-historico-tool-calling.md), [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md) y [contrato del nucleo compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md).

La exploracion local encontro endpoint extraer-documentos, servicio administrativo, adaptador DocumentProcessing y persistencia de fragmentos implementados. El controller espera RunAsync/RunBatchAsync y el adaptador espera hasta 120 segundos por documento. Esto no cumple OCR obligatorio en segundo plano sin espera HTTP.

La ruta DocumentProcessing persiste fragments_json como objetos con fragmentId/sequence/text; la consulta intenta List<string> y ante error devuelve lista vacia. La consulta SELECT de DA observo nueve filas no vacias con prefijo de array de objetos y cero con prefijo de array de strings. No afirmar incidente HTTP desplegado: falta ejecutar la prueba integrada. Otra diferencia observada fue cuatro IDs persistidos distintos de la formula :fragment:1 usada en consulta.

Existen version, content_hash, metadatos y tabla de fragmentos, pero no acreditan recuperacion de versiones anteriores. La persistencia revisada actualiza el indice antes de insertar todos los fragmentos; hay rutas de borrado de fragmentos anteriores y duplicados marcados skipped_duplicate sin referencia canonica en esa operacion. Revalidar checkout, DI y commits antes de implementar; los conteos exploratorios no son criterios de aceptacion.

## OBJETIVO Y ALCANCE

Adaptar las operaciones existentes de extraccion, estado y reintento para registrar trabajo durable y ejecutarlo en segundo plano, reutilizando DocumentProcessing/OCR/Office. Completar el vinculo entre resultado compartido, persistencia historica y fuentes versionadas consumibles por la API del paso 13.

Este es el paso 14 de la guia. Acordar primero con pasos 1 y 13 el mapping SourceRef, formatos legacy, version y resolver. El paso 13 corrige lectura/contrato publico; esta entrega completa produccion, persistencia y resolucion exacta. Entregar una matriz de responsabilidades y pruebas compartidas; no implementar dos resolvers ni cerrar cada paso con mocks del otro.

El paquete OCR/almacenamiento define identidad, politica y resultados comunes. Inventariar sus fases implementadas, pendientes y commits; no asumirlo desplegado. Reutilizar esas capacidades cuando existan. Si faltan, declarar la dependencia y su evidencia de cierre, sin introducir otra cola, extractor o esquema comun paralelo.

Fuera de alcance: nuevos motores OCR, embeddings, IA externa, redaccion/envio, migracion global de permisos o APIs y backfill automatico de todo el archivo al habilitar OCR. La preparacion de documentos antiguos requiere seleccion administrativa explicita y acotada.

## ESTRUCTURA AFECTADA Y REUTILIZACION

Rutas canonicas: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`. Dominio GestionCorrespondencia, componente GestionRespuesta/AgentContext; respetar namespaces reales existentes.

Inspeccionar desde el coordinador:

- `../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs`.
- `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs` (contiene implementacion).
- `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`.
- Dentro de esa carpeta: `DocumentProcessing/Adapters/RespuestaHistoricalDocumentProcessingAdapter.cs`, `DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs` y `DocumentProcessing/Persistence/IRespuestaHistoricalDocumentProcessingPersistenceService.cs`.
- `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs` y repositorios de operacion/lectura existentes.
- `../MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs`, lectores de resultados y workers OCR/Office.

Conservar [ApiController], [Authorize], AppResponses<T> y Swagger/OpenAPI. No SQL ni acceso directo a repositorios en controller; delegar a service/use case. Reutilizar IDapperCrudEngine, DapperCrudEngine y QueryOptions con consultas parametrizadas; no introducir Entity Framework.

DI: usar `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` y solo `builder.Services.Add<Modulo>(builder.Configuration)` en Program.cs. Reutilizar AddRespuestaHistoricalContext y extensiones DocumentProcessing existentes; no duplicar registros.

## CONTRATO ADMINISTRATIVO Y COMPATIBILIDAD

Inventariar DTOs, serializador, consumidores React y herramientas E2E antes de modificar:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
GET  api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado
POST api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos
```

Capturar contrato HTTP anterior/nuevo: nombres y tipos, message, errores, HTTP status, estados y conteos. El contrato anterior devuelve resultados finales: cambiar a accepted es un cambio semantico aunque se agreguen campos. Establecer transicion explicita y verificable de consumidores o versionado negociado antes de habilitarlo; no cambiar silenciosamente completed por accepted, ni simular compatibilidad manteniendo espera OCR. No decidir un endpoint paralelo por defecto. La entrega debe justificar el mecanismo elegido y probar consumidores afectados.

La aceptacion devuelve identificadores de operacion/correlacion y estado no terminal comprobable, sin afirmar Processed/Ready finales. La consulta de estado debe poder identificar la operacion dentro de su ambito autorizado, mostrar progreso y resultado terminal acotado, sin disparar procesamiento. Definir HTTP status de aceptacion y su compatibilidad; no confundir HTTP 202 con el campo funcional de estado ni afirmar que ambos existen ya.

Conservar seleccion por respuesta, rango acotado o stableSourceIds y documentar precedencia actual. Validar existencia, ambito y permisos en cada caso. Force exige reason sanitizado, pero no elude permisos, politica OCR ni idempotencia. DryRun no crea jobs, operaciones, eventos ni muta indices/fragmentos; solo informa seleccion/validacion acotada.

Mantener permisos operativos reales gcor.ctxhist.index.operar y los permisos especificos de estado/reindexacion existentes. Las pruebas de aceptacion de seguridad usan autenticacion/permisos reales; emulacion queda solo en pruebas aisladas y no acredita autorizacion productiva. Alias o IDs enviados no conceden acceso.

## RESTRICCIONES CRITICAS

No ejecutar OCR ni esperar extraccion en HTTP. No crear motores/colas paralelos ni tareas olvidadas. No publicar ready antes de disponer de evidencia consistente. Preservar permisos y contratos mediante una transicion comprobada; no exponer contenido documental en administracion.

## FLUJO DURABLE EN SEGUNDO PLANO

1. HTTP valida permisos, seleccion, limites, force/reason y politica; registra intencion/operacion durable en mecanismo existente o su extension justificada y responde sin esperar extraccion.
2. Dispatcher/worker recupera la operacion, reclama trabajo con lease o mecanismo equivalente y registra correlacion operacion/job/fuente/version. No Task.Run olvidado, colas solo en memoria ni procesamiento ligado a vida de request.
3. Reutiliza resultado vigente autorizado del nucleo comun. Si no existe y politica permite, solicita trabajo DocumentProcessing idempotente; OCR y Office se ejecutan en workers existentes, nunca dentro de HTTP, incluso con un documento.
4. Al completarse el job, un reconciliador/consumidor durable completa la asociacion historica y publica evidencia. Inventariar infraestructura existente y extenderla; no asumir que crear job garantiza esta continuacion.
5. GET estado consulta progreso; POST de contexto historico solo lee evidencia preparada. Un reinicio o desconexion HTTP no pierde trabajo aceptado.

Eliminar dependencia HTTP del polling de 120 segundos. Un timeout de observacion no convierte un job activo en fallo terminal ni debe borrar evidencia anterior. Probar caidas antes/despues de crear job, entrega duplicada, expiracion de lease y finalizacion concurrente. Usar entrega al menos una vez e idempotencia; no prometer exactamente una vez.

Aplicar limites de seleccion, concurrencia, archivos, paginas, texto, fragmentos y reintentos, con backoff y limite terminal. El fallo de un documento no aborta otros; el resultado del lote refleja cobertura parcial. No reintentar permanentemente un error no recuperable. Desactivacion por gabinete y pausa operativa respetan el contrato comun; resultados previos vigentes siguen utilizables si autorizados. Rehabilitar no dispara backfill historico implicito.

## IDENTIDAD, DEDUPLICACION Y VERSION

Identidad comun: ambito autorizado + gabinete canonico + idDocumento. Version: manifiesto confirmado de todos los archivos, hashes y perfil/version de extractor; no solo gabinete/id o hash de texto. El codigo tiene distintas semanticas de content_hash (archivo y texto normalizado): no equipararlas ni sobrescribirlas sin migracion explicita.

Reutilizar stableSourceId/fragmentId/extractionRef del nucleo, con mapping legacy persistido cuando proceda. No regenerar IDs por posicion ni imponer un nuevo ID por contexto. Un documento puede participar en varias respuestas/solicitudes: mantener asociaciones autorizadas al resultado compartido. Deduplicar extraccion, no eliminar pertenencia ni permisos.

skipped_duplicate solo acredita cobertura cuando enlaza un resultado canonico resoluble y vigente. No basta marcar cero fragmentos ni ignorar errores de actualizacion. SourceRef o snapshot de contextRequestId debe resolver exactamente la version consultada, nunca el ultimo texto. Si expiracion/retencion impide recuperarla, devolver fuente no resoluble. Retener evidencia no concede acceso actual.

## PERSISTENCIA Y MIGRACION COMPATIBLE

Reutilizar ra_context_history_document_index/document_fragment/context_index/context_events/index_operation/checkpoint y tablas comunes existentes segun su responsabilidad. No crear duplicados ni una copia autoritativa nueva de OCR. El texto historico legacy requiere transicion explicita hacia referencias comunes; no borrarlo mediante una reinstalacion de esquema.

Cerrar la incompatibilidad objects-versus-strings con paso 13: reconocer formatos legacy y actuales con validacion, preservar IDs y probar lectura por HTTP. JSON malformado no equivale silenciosamente a contexto vacio. Mantener compatibilidad de Fragmentos publico sin cambiar List<string> directamente por objetos.

Publicar ready solo cuando fragmentos/referencias, conteos y version esten completos y resolubles. Usar transaccion cuando pertenezcan a la misma base o staging con publicacion atomica y reconciliacion cuando intervengan resultados externos. Documentar fronteras reales; no prometer transaccion distribuida. Probar fallo entre actualizar indice e insertar fragmentos y lectura concurrente.

No borrar ni reemplazar evidencia citada al iniciar reintento. Conservar snapshot/version anterior conforme a retencion y permisos, invalidando uso como vigente cuando corresponda. Publicar nueva version de forma controlada; conteos idempotentes deben expresar fragmentos disponibles, no solo inserciones de este intento. Definir migracion aditiva, rollback y compatibilidad del motor real; scripts de instalacion no migran una base existente.

## ESTADOS Y OBSERVABILIDAD

Separar operacion aceptada/en curso/terminal, estado DocumentProcessing y disponibilidad historica. Definir mapping de pending, pending_ocr, processing, retry_pending, paused, excluded, ready, partial, low_quality, failed, unsupported, cancelled, stale y skipped_duplicate segun componentes reales. No inventar estados soportados. Pendiente tras aceptar HTTP es valido; pendiente perdido indefinidamente no lo es. No declarar lote completed antes de terminar/publicar todos sus elementos o explicar exclusiones.

Registrar requestId, operationId, jobId, etapa, operacion, errorCode, metaStatus, duracion, usuario/ambito autorizado y conteos seguros. No registrar texto documental, fragmentos, nombres personales, bytes, tokens, passwords, connection strings, SQL sensible, URLs temporales, paths ni ex.Message crudo. Respuestas administrativas contienen referencias y estados acotados, no texto. El diagnostico de fallo asincrono se consulta por operacion; no cambia retrospectivamente un guardado exitoso.

## PRUEBAS OBLIGATORIAS

Antes de implementar, realizar inventario local E2E de `Tools/e2e-agent/` y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica, unit tests con dobles e integracion HTTP real. Un test de regex no acredita E2E HTTP.

Inventariar y reutilizar pruebas existentes antes de crear otra suite:

- `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalDocumentProcessingAdapterTests.cs`.
- `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalDocumentProcessingPersistenceServiceTests.cs` y pruebas de extractor/controller/consulta historica relacionadas.
- `Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js`.
- `Tools/e2e-agent/test/scrum324ContextHistoryDocumentProcessingPersistence.live.e2e.test.js`.
- `Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js` y `scrum325ContextHistoryIndexacionAdminApis.live.e2e.test.js`.

Ejecutar dotnet build de proyectos afectados, unit tests y prueba focal de controller/service/repository con DapperCrudEngine y QueryOptions. Registrar comandos reales y resultados; no atribuir errores ajenos sin evidencia. Para HTTP probar permisos, claims/model binding, casing y contrato legacy/nuevo, dryRun sin mutaciones, seleccion/rangos/limites, force/reason y consulta de estado sin efectos secundarios.

E2E real opt-in con fixtures sinteticos autorizados, API/BD/archivos/workers reales:

1. Preparar caso de prueba y documento nuevo o historico seleccionado; no fijar respuesta 615 ni modificar expedientes reales por defecto.
2. Solicitar extraccion y verificar aceptacion durable sin espera OCR; detener/reiniciar worker y demostrar recuperacion.
3. Esperar desde el runner acotadamente (no desde el servidor HTTP) hasta estado terminal y verificar correlacion.
4. Verificar publicacion atomica, formato persistido y referencias; consultar API del paso 13 y comprobar texto sintetico/fragmentId exacto. Un COUNT de fragmentos no acredita consumo por el agente.
5. Reindexar/reintentar y probar que la fuente previa resuelve su version exacta o devuelve no resoluble explicitamente; verificar permisos revocados.
6. Probar multiples archivos/paginas, identidad entre gabinetes/ambitos, reuso entre contextos, duplicados y carreras sin publicar ready incompleto.
7. Probar desactivacion/pausa, low_quality, unsupported, fallos recuperables/no recuperables, timeout con job aun activo y errores sanitizados en Production.

Se exige al menos un camino exitoso con evidencia realmente consultable. Todos los documentos pending_ocr/unsupported no acreditan cierre full-pipeline; reportar escenarios negativos por separado. No ejecutar backfill global para obtener evidencia. Consultas SQL de evidencia deben devolver conteos, estados, referencias autorizadas y hashes, nunca LEFT(fragment_text) ni mensajes de proveedor crudos. Guardar resultados sanitizados; no publicar datos de produccion.

## DOCUMENTACION TECNICA OBLIGATORIA

Patron general: `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, reemplazando todos los placeholders por el dominio, componente y ticket reales descritos a continuacion.

Ubicar documentacion existente, actualizar documentacion existente en sus enlaces/contratos vigentes y conservar evidencia historica de SCRUM-293/297/323/324/325. El nuevo ticket documenta exclusivamente su cambio en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-fragmentos-resolubles/`. Resolver el SCRUM real antes de cerrar; no reutilizar SCRUM-293 como identificador del cambio nuevo.

Crear 01-Resumen.md, 02-Modelo-De-Requerimientos.md, 03-Cambios-Tecnicos.md, 04-Funciones.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md, 09-Riesgos-Y-Compatibilidad.md y Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md, Diagramas/04-Clases.md en Mermaid. Documentar funciones, parametros, retornos y errores; contratos completos antes/despues, consumidores, migracion, rollout/rollback y dependencia de fases OCR/almacenamiento y paso 13.

Los nombres historicos 02-Cambios-Tecnicos.md y 05-Pruebas.md solo se conservan donde ya existen; para el ticket nuevo usar 03-Cambios-Tecnicos.md y 07-Pruebas.md sin crear duplicados.

Actualizar documentos Architecture pertinentes de API operativa, extraccion y E2E sin duplicar reportes. Entregar matriz requisito -> codigo -> prueba -> resultado, commits de repos hermanos, comandos y hashes de evidencia. No renombrar documentos historicos sin actualizar referencias.

## CRITERIOS DE ACEPTACION

- Se adapta operacion existente, sin otro extractor, worker de OCR o cola paralela.
- HTTP no procesa ni espera OCR; aceptacion durable, compatibilidad de consumidores y consulta de estado estan probadas.
- Worker/reconciliacion recupera trabajo tras reinicio y maneja duplicados/reintentos idempotentes.
- La API publica los fragmentos realmente persistidos, con identidad y version resolubles; la prueba atraviesa escritura y HTTP.
- ready no es visible con persistencia incompleta; reindexacion no cambia silenciosamente la evidencia citada.
- Permisos, gabinete/politica, dryRun, force/reason, limites y estados tienen pruebas, incluidos errores ERR-01 a ERR-08.
- Existe camino E2E exitoso; mocks o conteos aislados no acreditan cierre. Dependencias pendientes se declaran sin marcar implementacion terminada.
- Documentacion por SCRUM real, contratos, evidencia y rollback entregados.

## ENTREGABLE FINAL

Entregar archivos y commits modificados, contratos y consumidores revisados, decisiones de compatibilidad/asincronia, dependencias cerradas/pendientes, SQL/migracion cuando aplique, resultados de build/tests/E2E realmente ejecutados, documentacion tecnica y riesgos residuales. No declarar runtime aprobado por PASS textual.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.
Alcance: Adaptar el contrato y manejo de errores de las operaciones historicas descritas en este prompt sobre controllers y servicios existentes. Reutilizar la implementacion y limitar el cambio a las brechas verificadas.

Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado.
