# Prompt 06 - Observabilidad, pruebas y E2E del contexto documental de solicitud

## CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN

Leer el [diseño actualizado](../Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar.

Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada.

Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito.

Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null.

Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready.

Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles.

El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt.

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en calidad, observabilidad, pruebas automatizadas y validacion E2E de APIs para tool-calling.

## CONTEXTO

El contexto documental de solicitud sera consumido por agentes mediante tool-calling. Debe ser rapido, seguro, trazable y estable.

## OBJETIVO

Implementar/validar:

- logs estructurados.
- metricas.
- unit tests.
- pruebas focales.
- E2E en `Tools/e2e-agent`.
- documentacion de evidencia.

## RESTRICCIONES CRITICAS

- No usar datos sensibles reales en tests.
- No exponer contenido documental en logs.
- No depender de servicios externos no controlados.
- No sleeps largos.
- No E2E fragil.
- Para certificar esta integracion, usar BD, archivos, worker y proveedor real controlado; documentar prerequisitos. Si falta infraestructura, marcar bloqueado el escenario, no aprobarlo con mocks.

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

Contrato API a validar:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs`.
- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI.
- no SQL.
- no acceso directo a repositorios.
- delegar a service/use case.

Repositorios:

- `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- consultas parametrizadas.
- sin Entity Framework.

Errores:

- `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`.
- `requestId`, `Code`, `UserMessage`.

## FLUJO OFICIAL

```text
Tests
  -> almacenan fixtures y procesan por DocumentProcessing en segundo plano
  -> indexan asociaciones y referencias comunes en ra_contex_solic_*
  -> reconcilian resultados sin ejecutar otro extractor
  -> llaman API
  -> validan contrato tool-calling
  -> validan seguridad y observabilidad
```

## OBSERVABILIDAD OBLIGATORIA

Campos:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `contextStatus`.
- `documentsFound`.
- `documentsReturned`.
- `documentsIndexed`.
- `documentsFailed`.
- `fragmentsReturned`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- controller.
- service.
- repository.
- indexing.
- adaptador de resultados comunes.

Casos minimos:

- `ready`.
- `partial`.
- `empty`.
- `failed`.
- `stale`.
- documento no soportado.
- documento pendiente.
- request sin identificador.
- request con solo `idTareaWf` resuelve `NombreGabinete`, `CampoRadicado` y `Radicado` efectivo.
- request con solo `idSolicitud` resuelve `NombreGabinete`, `CampoRadicado` y `Radicado` efectivo o falla con error funcional sanitizado.
- fallo de adapter antes de llamar `SolicitaDocumentosRelacionadosAsync(...)`.
- claim faltante.
- truncamiento por limites.
- sin bytes ni paths.
- sin URLs temporales.
- `stableSourceId` presente en documentos.
- `fragmentId` presente en fragmentos.
- `sourceCoverage` consistente con documentos y fragmentos retornados.
- no hay afirmaciones sin fuente en ejemplos de salida.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal por capa.

## E2E

Ruta:

```text
Tools/e2e-agent/
```

Escenarios obligatorios sobre fixtures sintéticos:

| Caso | Evidencia esperada |
|---|---|
| Almacenamiento con OCR habilitado y worker parado | Guardado exitoso, intención durable; contexto partial sin esperar OCR. |
| Reanudación y finalización real | Reconciliación cambia disponibilidad y entrega referencias comunes vigentes. |
| Dos solicitudes y consulta documental comparten documento | Una extracción lógica, mismos IDs/version/fragmentos y asociaciones independientes. |
| Política deshabilitada sin resultado | Excluded explícito, sin pendiente infinito ni job creado por la tool. |
| Política deshabilitada con resultado vigente | Reutiliza evidencia autorizada sin reprocesar. |
| Pausa/reanudación y evento repetido/tardío | Estados coherentes; no duplicación ni restauración de versión antigua. |
| Reemplazo, borrado, desvinculación | La API no entrega texto anterior como fuente vigente. |
| Permiso revocado, dos bases/gabinetes con igual id | Cero lectura, snippets, metadatos o conteos cruzados. |
| Multiarchivo parcialmente procesado | Cobertura partial; no ready por extraer solo el principal. |
| OCR y Office | Mismo contrato común y página null cuando desconocida. |
| Artefacto ausente, proveedor caído, listado fallido | Motivo seguro; no empty/ready engañoso, original conservado. |
| Sin contexto preparado o inventario incompleto | Partial con motivo; consulta no dispara preparación. |
| Sin documentos elegibles tras listado autorizado completo | Empty válido. |
| Límites/truncamiento | Contadores coherentes, inventoryComplete y coverage honestos, sin doble conteo. |
| Migración desde IDs/texto legacy | Asociación compartida, transición de lectores y rollback probados sin pérdida. |
| Contrato/errores Production | HTTP serializado, compatibilidad de consumidores, sanitización y correlación según ERR-01..08. |

Verificar construcción de ListaDocumentosRadicadosTreeQueryRequestDto desde idSolicitud/idTareaWf mediante adapter, sin duplicar consulta. Probar carrera consulta/suscripción y revisión optimista entre lectura y respuesta. Distinguir schemaVersion, contextRequestId y requestId conforme al contrato transversal real.

Medir latencia de consulta con worker detenido; debe responder por disponibilidad sin esperar procesamiento. Registrar entorno y tiempos observados, no inventar umbrales cumplidos. Probar con motor SQL objetivo, transacciones, unicidades y checkpoints por ámbito.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Pruebas-E2E-Observabilidad-Contexto-Solicitud.md`

Debe incluir matriz de pruebas, comandos ejecutados, funciones, parametros, retorno, errores, evidencia y riesgos.

## CRITERIOS DE ACEPTACION

- Existe cobertura de observabilidad y E2E.
- La API cumple contrato enterprise.
- Los logs no exponen datos sensibles.
- El contrato tool-calling es estable.
- Pasan build, unit tests, pruebas focales y E2E.

## ENTREGABLE FINAL

- Matriz de pruebas.
- Evidencia de ejecucion.
- Resultado de build.
- Resultado de E2E.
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
