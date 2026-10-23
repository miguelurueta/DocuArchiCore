# Prompt 02 - Persistencia y tablas del contexto documental de solicitud

## CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN

Leer el [diseño actualizado](../Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar.

Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada.

Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito.

Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null.

Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready.

Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles.

El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt.

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en persistencia MySQL/MariaDB, read models, trazabilidad documental y componentes para IA generativa.

## CONTEXTO

El contexto documental de solicitud debe ser persistente para evitar que la API online lea archivos fisicos en cada llamada del agente. Las tablas deben usar el prefijo:

```text
ra_contex_solic_
```

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md
```

## OBJETIVO

Crear la persistencia del read model de solicitud:

- `ra_contex_solic_context_index`.
- `ra_contex_solic_document_index`.
- `ra_contex_solic_document_fragment`.
- `ra_contex_solic_document_event`.
- `ra_contex_solic_checkpoint`.

Crear/actualizar el SQL:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql
```

## RESTRICCIONES CRITICAS

- Usar `context_key` no nullable como identidad estable del contexto consolidado.
- No usar `UNIQUE(radicado, id_tarea_wf, id_solicitud)` como identidad principal, porque MySQL/MariaDB permite duplicados cuando alguna columna es `NULL`.
- Usar stable_source_id comun no nullable; no imponer unicidad global en asociaciones de solicitud.
- Usar UNIQUE(context_id, source_key) para una asociacion vigente por contexto/documento. source_key incluye ambito autorizado; verificar identidad original ante colision.
- Usar UNIQUE(document_context_id, fragment_key) para referencias comunes, donde fragment_key deriva de extractionRef + fragmentId.
- Resolver stableSourceId desde la asociacion; fragmentId/extractionRef se conservan del nucleo sin copiar texto.
- No guardar bytes.
- No guardar paths fisicos.
- No guardar URLs temporales.
- No guardar secretos.
- No guardar decisiones del agente generador.
- No guardar texto completo sin limites.
- No introducir Entity Framework.
- SQL parametrizado obligatorio.
- No modificar tablas fuente salvo requerimiento explicito.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Models:

- `MiApp.Models/Models/GestionCorrespondencia/GestionSolicitud/AgentContext/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextEventRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs`

SQL:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql`

## REPOSITORIOS

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No leer directamente desde controller.

## FLUJO OFICIAL

```text
Indexer / Service
  -> upsert ra_contex_solic_context_index
  -> upsert ra_contex_solic_document_index
  -> cambia punteros source_version/extraction_ref y referencias de fragmentos atomicamente
  -> valida revision optimista y pertenencia de cada fragmento a esa extraccion
  -> insert ra_contex_solic_document_event
  -> update ra_contex_solic_checkpoint

API online
  -> lee read model
  -> retorna contexto persistido
```

## CAMPOS MINIMOS DE TRAZABILIDAD

Aplicar el SQL propuesto actualizado y el diseño, validando tipos contra contratos comunes:
- context_index: scope_key, context_key, solicitud_identity, inventory_complete, context_status, contadores por estado, context_version como revisión optimista y fechas UTC.
- document_index: context_id, source_key, stable_source_id, id_documento, gabinete, source_version, extraction_ref, extraction_status, availability_reason y versión de política.
- document_fragment: document_context_id, fragment_key, extraction_ref, fragment_id, source_file_ref, page_number nullable y selection_order. Sin text autoritativo ni summary_text nuevo.
- document_event: scope/event_key, asociación objetivo, versión/extracción, causa segura, intentos/lease y fechas. Dedupe por evento upstream + asociación + operación, no solo upstream.
- checkpoint: scope_key/partition_key/proceso/tipo, cursor y revisión. Separar ámbitos y gabinetes; no compartir cursor global.

context_key es digest de identidad normalizada de solicitud y ámbito, no concatenación de identificadores opcionales sin resolver. source_key no incluye solicitud ni versión. Nunca truncar IDs opacos; verificar límites reales. JSON serializado en LONGTEXT y fechas UTC de aplicación para compatibilidad MySQL 5.1; no presuponer JSON nativo, CHECK ni SKIP LOCKED. Validar índices y transacciones en motor real.

Crear esquema nuevo solo si no existe. CREATE IF NOT EXISTS no migra tablas existentes: entregar script aditivo independiente si ya hay datos. Mantener texto/IDs legacy durante transición, migrar asociaciones/referencias, validar equivalencia y lectores antes de retirar nada. Conservar historia y rollback. Las versiones anteriores se auditan sin devolverlas como fuentes vigentes.

Si existe API relacionada, debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- tabla afectada.
- filas afectadas.
- `contextStatus`.
- `extractionStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit/repository tests:

- upsert de contexto.
- upsert de documento.
- insercion de fragmentos.
- insercion de eventos.
- checkpoint por proceso.
- consulta por `radicado`.
- consulta por `idTareaWf`.
- consulta por `stableSourceId`.
- fallos/exclusiones autorizados permanecen representados en cobertura; no devolver fragmentos fallidos/obsoletos como evidencia vigente.
- documento compartido entre dos solicitudes -> dos asociaciones sin violar unicidad ni duplicar texto.
- version cambiada concurrentemente -> revision rechaza escritura vieja; punteros y referencias cambian en una transaccion.
- migracion con IDs/texto legacy -> no pierde datos, valida backfill y permite rollback.
- aislar eventos/checkpoints por ambito y particion; evento repetido no duplica asociaciones.
- fechas UTC, JSON serializado e indices se verifican en el motor objetivo real.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal repository/read model.

## E2E

En `Tools/e2e-agent/`:

- crear dataset de solicitud.
- persistir contexto.
- consultar contexto.
- validar que no hay bytes ni paths.
- validar estados `ready`, `partial`, `empty`.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Crear/actualizar:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Persistencia-Contexto-Documental-Solicitud.md`

Debe incluir funciones, parametros, retorno, errores, SQL, indices, retencion y versionado.

## CRITERIOS DE ACEPTACION

- Existe SQL MySQL/MariaDB para `ra_contex_solic_*`.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas son parametrizadas.
- No se guardan bytes ni paths fisicos.
- El modelo soporta contexto persistido para tool-calling.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivo SQL creado/actualizado.
- Repositorios/modelos creados o ajustados.
- Resumen de indices.
- Resultado de pruebas.
- Riesgos residuales.


## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: Contribuir desde la capa delimitada por este prompt al nuevo POST api/GestionCorrespondencia/solicitudes/contexto-documental. Las obligaciones HTTP se verifican al integrar la API; la base, persistencia o extraccion no deben simular un proveedor terminado.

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
