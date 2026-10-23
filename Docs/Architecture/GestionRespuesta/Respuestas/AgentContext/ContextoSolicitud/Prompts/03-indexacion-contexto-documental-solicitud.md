# Prompt 03 - Indexacion del contexto documental de solicitud

## CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN

Leer el [diseño actualizado](../Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar.

Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada.

Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito.

Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null.

Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready.

Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles.

El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt.

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en workers, indexacion documental, consistencia eventual y aplicaciones de IA generativa.

## CONTEXTO

La API online de contexto de solicitud no debe abrir archivos fisicos masivamente. Debe consultar contexto persistido en `ra_contex_solic_*`. La indexacion debe listar documentos relacionados usando funciones existentes y preparar el contexto para tool-calling.

La indexacion determina pertenencia y disponibilidad de los documentos de una solicitud; DocumentProcessing realiza la extraccion compartida, siempre en segundo plano. Este prompt no implementa otro extractor ni otra cola OCR. La integracion descrita es un objetivo de implementacion, no una capacidad ya verificada en produccion.

## DEPENDENCIAS Y LIMITE DE ESTA FASE

Leer el [orden de integracion de almacenamiento y OCR](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md), su [contrato comun](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md) y la [fase 5 de adaptacion de solicitud](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/05-adaptador-contexto-solicitud.md).

- Requiere contratos y persistencia de ContextoSolicitud 01–02 adaptados a referencias compartidas, y contratos estables de identidad, politica y disponibilidad de la fase 1 transversal.
- La integracion ejecutable requiere las fases transversales 2–3 de almacenamiento/worker. Si faltan, implementar y probar solo la base habilitada, dejando la integracion bloqueada con evidencia; no simularla como terminada.
- Consumir abstracciones internas comunes; la API de busqueda de la fase 4 no es requisito para llamar al lector interno. No invocar HTTP propio desde el indexador.
- Este prompt entrega listado, asociaciones, estados y reconciliacion de la indexacion. La fase 5 transversal integra esa base con lectura de fragmentos y tool; no depende de si misma ni exige crear otro endpoint en esta fase.
- El prompt 04 de solicitud se aplica con su actualizacion de alcance hacia DocumentProcessing, nunca como extractor independiente.

Funcion obligatoria:

```text
ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
```

## OBJETIVO

Implementar servicio de indexacion controlada:

- listar documentos relacionados.
- resolver metadata.
- crear/actualizar `ra_contex_solic_context_index`.
- crear/actualizar `ra_contex_solic_document_index`.
- registrar eventos/checkpoints.
- vincular cada documento a su resultado compartido vigente, cuando exista.
- registrar preparacion durable o asociarse a un trabajo existente cuando falte extraccion y la politica lo permita.
- distinguir pendiente, procesamiento, exclusion por politica, fallo, obsolescencia y cobertura parcial sin esperar OCR.
- reconciliar resultados y cambios documentales para mantener vigente el contexto.

## RESTRICCIONES CRITICAS

- No ejecutar indexacion masiva dentro de request HTTP.
- No duplicar consulta documental existente.
- No leer todos los documentos en memoria.
- No fallar todo el lote por un documento defectuoso.
- No guardar bytes.
- No guardar paths fisicos.
- No ejecutar acciones transaccionales sobre la solicitud.
- No abrir archivos ni ejecutar OCR, parsers o calculo pesado de hashes desde este indexador ni desde la tool online; consumir identidad/version del nucleo comun.
- No duplicar texto OCR como segunda fuente autoritativa ni crear jobs por cada solicitud que comparte el mismo documento.
- No convertir la lectura online de contexto en un disparo implicito de OCR. La preparacion pertenece al flujo de indexacion en segundo plano.
- No usar la politica de OCR como autorizacion de lectura ni omitir permisos porque el texto ya este indexado.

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

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/ISolicitudDocumentalContextIndexingService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`

Options:

- `SolicitudDocumentalContextIndexingOptions`

## REPOSITORIOS

- Reutilizar `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)`.
- Resolver antes los parametros legacy mediante adapter de dominio:
  - `NombreGabinete`.
  - `CampoRadicado`: `RADICADO` o `ENLASE`.
  - `Radicado` efectivo.
  - paginacion.
  - filtros estructurados.
- Construir `ListaDocumentosRadicadosTreeQueryRequestDto` y no duplicar la consulta documental existente.
- Usar repositorios `ra_contex_solic_*`.
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## IDENTIDAD, ASOCIACIONES Y DISPONIBILIDAD

Resolver en servidor el ambito autorizado de organizacion/base, gabinete canonico e idDocumento. No aceptar alias, gabinete arbitrario o nombres SQL como autoridad del cliente. Mantener stableSourceId estable y asociar por separado version de contenido y version/perfil de extraccion comunes; no derivar identidad de una URL, path o nombre mutable. No asumir que un alias equivale por si solo a un tenant autorizado.

Reutilizar la version del conjunto completo de archivos confirmado por almacenamiento. El indexador no puede declarar completo un documento multiarchivo por disponer de texto de un solo archivo. Si el nucleo aun no conoce su version, mantener disponibilidad pendiente y solicitar preparacion asincrona idempotente.

La pertenencia a solicitud es independiente de la extraccion: el mismo documento puede formar parte de varias solicitudes. Aplicar UNIQUE(context_id, source_key) del esquema actualizado: una asociacion actual por contexto/documento, con punteros de version/extraccion y referencias actualizados atomicamente mediante revision optimista; no impedir asociaciones multiples ni duplicar extracciones. Auditar referencias anteriores sin servirlas como vigentes. Referenciar resultados comunes, compatibles tanto con OCR como con Office, sin FK exclusiva a un trabajo OCR.

Mapear los siguientes significados a los estados reales de los DTOs/tablas. Si faltan estados, definir migracion/extension compatible y actualizar documentacion antes de usarlos; estos nombres no certifican valores HTTP existentes.

| Situacion | Comportamiento requerido |
|---|---|
| Resultado vigente y autorizado disponible | Asociarlo y reutilizarlo sin crear otro trabajo, incluso si ahora esta deshabilitado el disparo automatico. |
| Sin resultado vigente; politica habilitada | Asociarse al trabajo existente o registrar una unica intencion durable mediante el nucleo; reflejar pendiente/procesando. |
| Sin resultado vigente; politica deshabilitada | Registrar exclusion por politica; no crear job ni dejar pendiente indefinido. |
| Pendiente detenido por politica/pausa operativa | Reflejar pausa y motivo segun contrato comun; no marcar fallo del almacenamiento. |
| Formato no soportado, extraccion fallida o parcial | Mantener causa segura y cobertura real; no marcar listo completo. |
| Version reemplazada, documento borrado o desvinculado | Invalidar asociacion vigente; no servir texto antiguo como fuente actual. |
| Permiso revocado | Impedir lectura y exposicion de metadatos/fragmentos, aunque existan resultados retenidos. |

Reconciliar mediante notificacion durable y/o barrido paginado reanudable. Resolver la carrera entre consultar disponibilidad y registrar suscripcion para no perder una finalizacion; deduplicar eventos y rechazar eventos tardios de versiones anteriores. Reevaluar permisos y politica mediante los mecanismos comunes. Reactivar politica no inicia una indexacion historica masiva implicita.

Mantener contadores consistentes de encontrados, listos, pendientes, procesando, pausados, excluidos, fallidos, parciales y no soportados, sin doble conteo. Metadata indexada no equivale a texto listo. Solicitud sin documentos autorizados se distingue de consulta/listado fallido; nunca convertir un fallo del listado en empty. No declarar cobertura completa si falta una fuente requerida.

## FLUJO OFICIAL

```text
SolicitudDocumentalContextIndexingService
  -> recibe radicado/idTareaWf/idSolicitud
  -> valida ambito y permisos; resuelve gabinete/campo/radicado efectivo
  -> construye ListaDocumentosRadicadosTreeQueryRequestDto
  -> lista documentos relacionados
  -> resuelve identidad comun y version del conjunto documental
  -> upsert context_index
  -> upsert document_index como asociacion de solicitud a documento/version
  -> consulta disponibilidad comun y reutiliza resultado vigente autorizado
  -> si falta: asocia/suscribe o solicita preparacion durable segun politica
  -> registra estado, motivo seguro y referencias comunes
  -> actualiza cobertura y checkpoint de forma reanudable
  -> reconciliacion posterior actualiza asociaciones sin ejecutar OCR propio
```

Si se crea API administrativa, debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- `radicado`.
- `idTareaWf`.
- `documentsFound`.
- `documentsIndexed`.
- `documentsPending`.
- `documentsFailed`.
- contadores de cobertura excluida, parcial, pausada y no soportada segun DTO aprobado.
- identificadores seguros de documento, version, trabajo y decision de politica para correlacion, sin contenido ni rutas.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- solicitud sin documentos -> `empty`.
- solicitud con documentos -> indexa metadata.
- request con solo `idTareaWf` -> resuelve gabinete/campo/radicado efectivo.
- request con solo `idSolicitud` -> resuelve gabinete/campo/radicado efectivo o retorna error funcional trazable.
- fallo resolviendo `NombreGabinete` o `CampoRadicado` -> no llama repositorio legacy y registra evento.
- documento defectuoso -> evento `failed` sin romper lote.
- calcula `stableSourceId`.
- no crea `stableSourceId` inestable basado en URL temporal, path o nombre de archivo cambiante.
- respeta limites.
- no guarda bytes ni paths fisicos.
- resultado vigente -> reutiliza referencia; cero jobs nuevos, incluso con disparo automatico deshabilitado.
- resultado ausente y politica habilitada -> preparacion durable idempotente, sin ejecutar OCR en indexacion/HTTP.
- resultado ausente y politica deshabilitada -> exclusion explicita, sin pending indefinido.
- misma identidad en dos solicitudes -> dos asociaciones y una sola extraccion compartida.
- mismo idDocumento en bases/gabinetes diferentes -> aislamiento de asociaciones y resultados.
- permiso revocado -> no devuelve texto ni metadatos restringidos.
- evento duplicado, fuera de orden o de version antigua -> no duplica ni restaura una version obsoleta.
- resultado completado durante suscripcion -> reconciliacion no pierde la finalizacion.
- reemplazo, borrado o desvinculacion -> invalida asociacion vigente.
- documento multiarchivo parcialmente extraido -> cobertura parcial, no ready completo.
- fallo de listado -> fallo trazable, nunca solicitud empty.
- contadores y checkpoints coherentes tras interrupcion/reanudacion.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal de indexacion.

## E2E

En `Tools/e2e-agent/`:

- Preparar fixtures sinteticos autorizados de tres documentos: extraccion vigente, pendiente y excluido por politica; incorporar variantes OCR y Office soportadas.
- Ejecutar indexacion real con DB y nucleo compartido; validar asociaciones, versiones, contadores y checkpoints en `ra_contex_solic_*`.
- Arrancar/reanudar worker, terminar el pendiente y verificar convergencia por reconciliacion, sin otra extraccion por solicitud.
- Comprobar que consulta documental y contexto apuntan a la misma referencia de resultado/fragmento vigente cuando las capas de lectura esten integradas.
- Consultar API de contexto cuando exista y verificar cobertura parcial por exclusion, sin esperar OCR. Si la API de prompt 05 aun falta, registrar esa prueba como pendiente; no inventar endpoint para esta fase ni afirmar E2E HTTP aprobado.
- Repetir con reemplazo y revocacion de permisos: el resultado anterior no se entrega como contexto vigente.

## DOCUMENTACION TECNICA OBLIGATORIA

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Indexacion-Contexto-Documental-Solicitud.md`

Debe incluir funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION

- La indexacion reutiliza la funcion existente de documentos relacionados.
- No se ejecuta carga pesada en request online.
- Se persiste metadata en `ra_contex_solic_*`.
- Se registran eventos/checkpoints.
- Cada asociacion utiliza identidad autorizada y version del resultado compartido; una extraccion puede alimentar varias solicitudes sin duplicarse.
- Politica deshabilitada sin resultado disponible produce exclusion explicita; resultado vigente autorizado sigue siendo reutilizable.
- Notificaciones/reconciliacion recuperan pendientes y descartan versiones antiguas; cambios de permisos o pertenencia impiden servir fuentes invalidadas.
- OCR sigue exclusivamente en segundo plano y los contadores no presentan contexto incompleto como completo.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Resumen del flujo de indexacion.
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
