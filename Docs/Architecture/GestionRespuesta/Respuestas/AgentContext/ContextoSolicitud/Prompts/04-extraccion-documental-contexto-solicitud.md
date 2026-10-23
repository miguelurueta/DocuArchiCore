# Prompt 04 - Adaptador de extracción compartida para contexto de solicitud

## CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN

Leer el [diseño actualizado](../Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar.

Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada.

Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito.

Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null.

Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready.

Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles.

El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt.

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en procesamiento documental, seguridad y lectura de evidencia versionada.

## CONTEXTO

Este prompt reemplaza el diseño anterior de extracción local. OCR/Office se ejecutan en DocumentProcessing, en segundo plano. Solicitud no resuelve archivos originales, no calcula hashes ni fragmenta por cuenta propia. Se conserva el nombre del archivo para no romper enlaces.

## OBJETIVO

Implementar un adaptador de resultados comunes:
- resolver disponibilidad mediante identidad autorizada y version;
- consultar extractionRef y fragmentos del lector común;
- seleccionar referencias bajo limites de documentos, fragmentos y tokens;
- enlazarlas en ra_contex_solic_* y proyectar estados;
- entregar a la tool texto sanitizado y limitado, con referencias trazables.

La preparación durable y pertenencia corresponden al prompt 03; este adaptador no crea otra suscripción ni otra cola. La fase transversal 05 reutiliza este componente para integrar la tool.

Separar dos operaciones del adaptador: preparación de referencias en segundo plano (puede escribir la proyección) y lectura online de referencias ya preparadas (solo lectura). El servicio de la tool nunca invoca la operación de preparación/persistencia. No interpretar el flujo siguiente como una única operación transaccional ejecutada desde HTTP.

## RESTRICCIONES CRITICAS

- No ejecutar OCR ni parsers en este componente, ni abrir originales o llamar VisualizacionDocumentoService para obtener bytes.
- No esperar trabajos, ni copiar el polling del adaptador histórico.
- No regenerar fragmentId, contentHash o sourceVersion.
- No guardar bytes, paths físicos, URLs temporales ni texto documental como otra fuente autoritativa.
- No generar resumen semántico con IA; summary nullable cuando no hay productor explícito.
- No bloquear API online ni agregar dependencias pesadas para extracción.
- No reutilizar fragmentos de versión anterior para ocultar una extracción fallida.

## ESTRUCTURA AFECTADA

Rutas canónicas:
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Models/Models/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/
- MiApp.Repository/Repositorio/<Dominio>/<Componente>/
- Tools/e2e-agent/

Dominio: GestionCorrespondencia. Componente: GestionSolicitud/AgentContext.
Revisar ISolicitudDocumentalExtractionService/SolicitudDocumentalExtractionService bajo MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/. Si existen, adaptar su responsabilidad con compatibilidad; no crear otro servicio paralelo por el cambio de nombre conceptual.

## REPOSITORIOS Y LECTOR COMÚN

Reutilizar ra_contex_solic_document_index, document_fragment y document_event para asociaciones/referencias. Usar IDapperCrudEngine, DapperCrudEngine y QueryOptions, SQL parametrizado; no introducir Entity Framework.

El lector común transversal es dependencia previa. IDocumentProcessingOcrTextReadService existente solo cubre OCR: reutilizarlo detrás del adaptador común y mapear Office mediante su implementación real. No asumir cobertura de Office o multiarchivo por el nombre de una interfaz. No ligar la asociación exclusivamente a ra_ocr_job.

Verificar que extractionRef pertenece al documento/version autorizados y que cada fragmento pertenece a esa extracción. Página desconocida null; no confundir número de chunk con página. Respetar retención y manejar referencia rota/artefacto ausente como disponibilidad fallida o pendiente de recuperación controlada; no devolver texto vacío como éxito.

## FLUJO OFICIAL

```text
SolicitudDocumentalExtractionService (adaptador)
  -> recibe asociación preparada por indexador
  -> valida ámbito, permisos, revisión y versión
  -> consulta resultado común vigente
  -> si no disponible: proyecta estado/motivo sin disparar OCR
  -> selecciona referencias comunes con límites
  -> persiste referencias atómicamente con revisión optimista
  -> entrega lectura limitada desde resultado común autorizado
  -> registra evento/estado sin contenido documental
```

No crear API administrativa aquí. Si se modifica una frontera HTTP existente, usar [ApiController], [Authorize], AppResponses<T> y Swagger/OpenAPI; no SQL ni acceso directo a repositorios en controller, delegar a service/use case. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion con requestId, Code y UserMessage.

## OBSERVABILIDAD OBLIGATORIA

Registrar requestId, usuarioId cuando resuelto, documento/ref de extracción/version, estado, conteos, durationMs, errorCode y metaStatus. No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths físicos ni texto extraído completo.

## PRUEBAS OBLIGATORIAS

- build, unit tests y prueba focal del adaptador.
- OCR/Office reales mapean al mismo contrato de referencias.
- mismo resultado reutilizado por dos solicitudes sin nuevo job ni texto duplicado.
- documento sin resultado, política excluida o pausa: estado explícito, cero llamada de extracción.
- documento parcial multiarchivo: partial y referencias solo a archivos realmente extraídos.
- cambio de versión durante selección: reintento acotado o rechazo de referencias viejas.
- fragmento ajeno a extractionRef, permiso revocado o artefacto ausente: no entrega evidencia inválida.
- límites de tokens/fragmentos, página desconocida null y summary no inventado.
- ningún camino de lectura abre originales, recalcula hashes o espera workers.

## E2E

En Tools/e2e-agent/ preparar documentos sintéticos OCR y Office mediante el núcleo real; consumir el mismo resultado desde consulta documental y contexto de solicitud, comprobando identidad, versión y fragmentos. Verificar resultado ausente, parcial, obsoleto y permiso revocado. Registrar dependencias faltantes; mocks prueban lógica aislada, no integración.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Extraccion-Documental-Contexto-Solicitud.md`

Debe incluir funciones, parametros, retorno, errores, formatos soportados, limites y seguridad.

## CRITERIOS DE ACEPTACION

- El adaptador reutiliza extraccion comun OCR/Office, sin parsers, jobs ni motores independientes.
- No bloquea API online.
- Persiste referencias comunes versionadas y entrega texto limitado mediante lector autorizado; no inventa resumen.
- No guarda bytes ni paths fisicos.
- Registra estados y eventos.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Formatos/resultados comunes soportados y mapeo de referencias.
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
