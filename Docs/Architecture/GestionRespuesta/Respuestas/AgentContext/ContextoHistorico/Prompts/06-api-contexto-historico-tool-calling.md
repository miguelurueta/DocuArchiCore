# Prompt 06 - API de contexto historico para consumo por tool calling

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en tools para agentes de IA. Adapta la API historica existente de manera compatible; no crees un segundo endpoint, controller ni proveedor de contexto.

## CONTEXTO

El componente de contexto historico ya debe contar con read model o repositories base. La API online no debe hacer lectura masiva ni extraccion documental. Debe consumir contexto preparado.

El componente no formula respuestas. Solo entrega contexto historico y evidencia.

Esta API es de consulta para tool-calling. No construye, reindexa, reconcilia ni reintenta contexto historico. Las operaciones de construccion pertenecen a APIs administrativas internas definidas en `09-api-operativa-indexacion-contexto-historico.md`.

## OBJETIVO

Completar las brechas verificadas del endpoint existente:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

Debe retornar `AppResponses<RespuestaHistoricalContextResponseDto>`.

## BASE VERIFICADA Y DEPENDENCIAS

Contrastar antes de editar con [la exploracion de codigo y base de datos](../Exploracion-Compatibilidad-API-Historica-20261022.md) y [el contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md). Los conteos observados son una fotografia de la conexion configurada DA, no fixtures, umbrales de aceptacion ni prueba de produccion.

El paso 1 de la guia ya encarga la normalizacion transversal. Inventariar sus cambios reales y completar aqui solo brechas pendientes: no implementar dos veces DTOs comunes, adaptadores ni resolvers. El paso 14 (prompt 12) debe cerrar la produccion/persistencia de referencias de extraccion y su resolucion versionada. Acordar primero el contrato entre ambos pasos; no declarar este paso integrado con el agente hasta comprobar esas referencias de extremo a extremo. No implementar OCR en la consulta para suplir esa dependencia.

La base ya contiene `ra_context_history_context_index`, `ra_context_history_document_index` y `ra_context_history_document_fragment`. Existen version, content_hash y metadatos; inspeccionar su semantica real antes de reutilizarlos. No crear tablas equivalentes ni suponer que version/content_hash garantizan una instantanea recuperable. Si falta persistencia, exigir migracion aditiva, transicion de lectores y rollback; no ejecutar SQL de instalacion como migracion.

## RESTRICCIONES CRITICAS

- No leer documentos fisicos en la request.
- No OCR online.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver URLs temporales de visualizacion como contexto para IA.
- No ejecutar acciones transaccionales.
- No iniciar backfill, reindexacion, reconciliacion ni reintentos.
- No usar `TRAMITE_DOCUMENTO` como identificador unico.
- No superar limites de respuesta.
- No incluir contenido sensible innecesario.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise que deben respetarse:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionRespuesta/AgentContext`

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`
- Debe usar `[ApiController]`.
- Debe usar `[Authorize]`.
- Debe retornar `AppResponses<T>`.
- Debe tener Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados.
- No SQL.
- No acceso directo a repositorios.
- Delegar a service/use case.
- No debe invocar servicios de backfill, incremental, reconciliacion ni reintentos.

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs`

DI: aplicar el patron `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` y limitar Program.cs a `builder.Services.Add<Modulo>(builder.Configuration)`. En este modulo reutilizar el extension method existente `AddRespuestaHistoricalContext` en `DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` y la llamada `builder.Services.AddRespuestaHistoricalContext(builder.Configuration)`; no duplicar registros ni colocar logica de negocio o registros individuales del modulo en Program.cs.

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## FLUJO OFICIAL

```text
Controller
  -> valida defaulalias
  -> valida usuarioid
  -> valida request
  -> Service
     -> resuelve ambito y permisos vigentes de respuestas/documentos
     -> consulta read model autorizado
     -> aplica limites
     -> agrega clasificacion/advertencias
     -> retorna contexto
```

## CONTRATO TOOL CALLING

La respuesta debe ser deterministica y estructurada:

- `requestId`.
- `contextStatus`: `ready`, `partial`, `empty`, `stale`, `failed` mediante mapeo compatible del contrato publico.
- `clasificacion.posibleMalaClasificacion`.
- `fuentes[]` con IDs estables: `sourceId`, `stableSourceId`, `fragmentId` cuando aplique.
- `respuestas[]` con metadata.
- `documentos[]` con resumen/fragmentos si existen.
- `datosFaltantes[]`.
- `warnings[]`.
- `limits`.
- `sourceCoverage` o equivalente para indicar si el contexto fue usado, truncado o si existen afirmaciones sin soporte.

Regla de consumo:

El contexto historico es referencia institucional/precedente operativo. No prueba los hechos del caso actual y no debe usarse como unica fuente para afirmaciones facticas del borrador.

### Compatibilidad del envelope y SourceRef

El DTO actual declara `RequestId`, `ContextStatus`, `Fuentes`, `DatosFaltantes`, `Respuestas`, `Documentos`, `Warnings`, `Limits` y `SourceCoverage`. Program.cs configura PropertyNamingPolicy=null. Capturar HTTP serializado antes/despues, incluyendo atributos/converters, e inventariar consumidores reales. No asumir camelCase por los ejemplos de este prompt ni renombrar Fuentes/DatosFaltantes a sources/missingData. Establecer mapping explicito, version de schema y extension aditiva o adaptador acordado en el paso 1, sin duplicar campos con significados divergentes. Mantener arrays vacios en colecciones.

El SourceRef comun identifica al proveedor como historico; conservar respuesta/documento/anexo como subtipo compatible en lugar de sobrescribir el SourceType legacy. Definir confianza con procedencia verificable; no copiar automaticamente ClassificationConfidence como confianza de cada fragmento ni inventar confianza alta. El uso institucional no demuestra hechos actuales.

Leer o resolver los IDs persistidos de `ra_context_history_document_fragment`; actualmente la API lee fragments_json y reconstruye un unico ID con sufijo `:fragment:1`. No generar referencias por posicion local. Cada fragmento citable debe vincular identidad estable de documento dentro del ambito autorizado, fragmentId y version/extractionRef o un snapshot auditable equivalente. Mantener compatibilidad con Fragmentos como lista de strings y con fuentes antiguas mediante mapping explicito; no cambiar su tipo directamente.

El resolver debe recuperar la evidencia exacta consultada por contextRequestId, sourceType, stableSourceId y fragmentId, con version/extractionRef desde SourceRef o snapshot. RequestId de correlacion no constituye por si solo snapshot ni permiso. Identificar el mecanismo de conservacion ante reindexacion, eliminacion y retencion; no resolver silenciosamente al texto mas reciente. Si no existe mapping fiable para una referencia legacy, informar fuente no resoluble; no fabricar identidad ni certificar el borrador. No imponer un job OCR a fuentes de metadata.

### Estados, cobertura y limites

Definir una matriz exhaustiva de estados internos frente al contrato publico. `indexed` describe indexacion, no disponibilidad de evidencia. Contemplar pending, pending_ocr, processing, paused, excluded, ready, partial, failed, unsupported, stale y skipped_duplicate segun el productor real; no agregar estados arbitrarios a la API. Un duplicado solo cuenta como cubierto si remite a un resultado canonico vigente, autorizado y resoluble.

Calcular cobertura sobre inventario autorizado, antes de excluir contenido fallido o aplicar limites. No publicar como cero fallos que la consulta ya filtro. `partial` puede no tener texto por preparacion/pausa/exclusion; `empty` requiere inventario autorizado completo sin evidencia elegible, no solo cero filas del indice; `ready` exige suficiencia y vigencia verificadas. Fallo de consulta no equivale a empty. Si el indice no acredita cobertura, informar limitacion sin lanzar backfill online.

Detectar truncamiento real con limite+1 u otro mecanismo comprobable, despues de aplicar permisos; cantidad igual al limite no prueba truncamiento. Unificar Limits.Truncated, SourceCoverage y las marcas de fuentes, incluyendo limite de documentos. Definir presupuesto acotado de fragmentos/texto/tamano de respuesta sin cortar referencias o UTF-8 de forma invalida. No usar AfirmacionesSinSoporte para afirmar que se valido un borrador: esta API no recibe ni valida borradores; documentar su semantica legacy y el mapping de cobertura.

### Autorizacion y consulta compartida

Authorize y claims no sustituyen permiso vigente por respuesta/documento/gabinete. En el recorrido revisado usuarioId se valida y registra, pero no se propaga como restriccion de lectura al repositorio. Identificar y reutilizar el mecanismo real de autorizacion; probar usuario permitido/denegado, ambito/alias, gabinete y revocacion antes de conteos, limites y texto. No afirmar aislamiento por tenant solo por IDs o por nombre del alias, ni exigir una migracion global de permisos.

Conservar consulta sin originales, OCR, polling, encolado ni reindexacion. Reutilizar resultado preparado autorizado aunque la politica desactive nuevas extracciones; distinguir desactivacion de revocacion de acceso. Los documentos antiguos requieren preparacion administrativa explicita. La integracion propuesta de almacenamiento no implica que ya exista backfill ni procesamiento universal.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`
- `usuarioId`
- `durationMs`
- `errorCode`
- `metaStatus`
- presencia de filtros y limites, sin valores personales/documentales
- conteos del contexto retornado, nunca su contenido
- `contextStatus`
- conteos

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- bytes.
- paths fisicos.
- texto extraido completo.

Auditoria opcional:

- registrar uso de contexto en `ra_context_history_context_events`.

## PRUEBAS OBLIGATORIAS

Controller:

- claim faltante.
- request invalido.
- success ready.
- success partial.
- empty.
- service error.

Service:

- aplica limites.
- marca `partial` si hay documentos pendientes.
- marca posible mala clasificacion si repository lo indica.
- no retorna texto si `incluirFragmentos=false`.
- no retorna URLs si `incluirUrlsTemporales=false`.
- retorna `stableSourceId` y `fragmentId` cuando existan fragmentos.
- incluye advertencia de uso del historico como referencia, no prueba del caso actual.

Compatibilidad e integracion obligatorias:

- Reutilizar y extender RespuestaHistoricalContextServiceTests, RespuestaHistoricalContextReadRepositoryTests y las pruebas de controller/DI existentes; registrar rutas y commits revisados.
- HTTP serializado anterior/nuevo: casing, tipos, colecciones, codigos, message y HTTP status; no validar solo objetos C#.
- Fixtures sinteticos con fragmentId persistido diferente de `:fragment:1`, multiples fragmentos, reindexacion de la misma fuente, version eliminada y permisos revocados. Acreditar recuperacion exacta o resultado explicito no resoluble.
- Estados indexed/pending_ocr/failed/skipped_duplicate y nuevos estados disponibles; datos faltantes sin falsos ready/empty; conteos autorizados incluso con documentos fallidos excluidos del contenido.
- Limites con N-1, N y N+1 filas, truncamiento de documentos/texto y coherencia entre fuentes, Limits y SourceCoverage.
- Verificar que consulta y resolucion no invocan extraccion, backfill, lectura fisica ni esperas de worker.
- Probar errores de repositorio con Success=false y causa interna, excepciones y rutas de claims/model binding. La fabrica actual ignora upstreamErrors y su sanitizador no garantiza eliminacion de rutas/datos personales: corregir reutilizando infraestructura, sin volcar detalle crudo. El controller actualmente transforma resultados fallidos en HTTP 400; documentar y probar compatibilidad antes de decidir cualquier cambio. Aplicar ERR-01 a ERR-08 tambien en Production.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal del controller/service/repository.
- Ejecutar prueba focal de repositorios con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent`:

- simular read model con contexto listo.
- llamar tool/API.
- verificar schema estable.
- verificar que no hay bytes ni paths.
- verificar que no hay URLs temporales por defecto.
- verificar trazabilidad por `stableSourceId`/`fragmentId`.
- verificar caso partial.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar y enlazar documentacion existente de la API y las entregas SCRUM-323/SCRUM-324 de DocumentProcessing/ContextoHistorico. Actualizar referencias vigentes sin sobrescribir evidencia historica. Publicar los cambios de este ticket en su propia carpeta `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-contrato-transversal/`. Usar el ticket real, no SCRUM-000. Aplicar la numeracion canonica de la seccion final; no crear duplicados con los nombres historicos de la lista siguiente.

Crear:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md`

Incluir:

- endpoint.
- Swagger/OpenAPI.
- codigos HTTP.
- auth/claims.
- request/response completo.
- ejemplos.
- reglas de limites.
- significado de estados.
- advertencias de mala clasificacion.
- funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION

- Existe endpoint `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- El endpoint retorna `AppResponses<RespuestaHistoricalContextResponseDto>`.
- El controller usa `[ApiController]`, `[Authorize]`, Swagger/OpenAPI y ejemplos sanitizados.
- El controller no contiene SQL ni acceso directo a repositorios.
- El service valida `defaulalias`, `usuarioid`, request y limites.
- La API no lee documentos fisicos durante la request.
- La API no ejecuta OCR online.
- La API no devuelve bytes ni paths fisicos.
- La API no devuelve URLs temporales como evidencia para IA por defecto.
- La API no ejecuta acciones transaccionales.
- `TRAMITE_DOCUMENTO` se trata como clasificador por tipo de tramite, no como identificador unico.
- La respuesta incluye `contextStatus`, fuentes estables, respuestas, documentos, datos faltantes y advertencias.
- La respuesta permite auditar fuente y fragmento usados por tool-calling.
- Existe matriz de compatibilidad con el paso 1 y evidencia de referencias persistidas/versionadas integradas con el paso 14; no se declara esta integracion completada usando referencias fabricadas o fixtures solamente.
- La cobertura y los permisos se calculan antes de limites y exclusiones de contenido; se prueban todos los casos de compatibilidad e integracion anteriores.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Contrato final de request/response.
- Ejemplos de tool calling.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.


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

## EXPLORACION E2E Y EVIDENCIA DE ENTREGA

Antes de implementar, realizar inventario local E2E de `Tools/e2e-agent/` y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica de archivos, unit tests con dobles e integracion HTTP real. Un test que busca texto con regex no acredita E2E HTTP.

Ejecutar build, unit tests y prueba focal segun la capa afectada. Ejecutar E2E real del recorrido que esta entrega habilita, con fixtures sinteticos autorizados y evidencia sanitizada; documentar dependencias pendientes sin declarar el recorrido completo aprobado. Las verificaciones de seguridad y errores son incrementales, no se posponen al ultimo prompt.

## DOCUMENTACION Y TRAZABILIDAD DE ESTA ENTREGA

Ubicar documentacion existente y actualizar documentacion existente cuando cambie el componente; conservar sus enlaces y no duplicar reportes. Para tickets nuevos usar `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el dominio/componente y ticket reales segun la guia de orden de implementacion.

Para nuevas entregas, la numeracion canonica es: `01-Resumen.md`, `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md`, mas contexto del ticket y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md` en Mermaid. Documentar funciones, parametros, retorno y errores.

Los nombres `02-Cambios-Tecnicos.md` y `05-Pruebas.md` presentes en instrucciones anteriores son convenciones historicas: actualizar esos archivos si ya existen en el ticket, pero no crear una segunda copia junto a `03-Cambios-Tecnicos.md` y `07-Pruebas.md`. Esta regla resuelve la numeracion documental anterior de este prompt; no renombrar historicos sin actualizar enlaces. Los documentos de Architecture conservan el diseno; la evidencia de implementacion va en la carpeta tecnica del ticket. Registrar matriz requisito → codigo → prueba → resultado y los commits de repos hermanos.
