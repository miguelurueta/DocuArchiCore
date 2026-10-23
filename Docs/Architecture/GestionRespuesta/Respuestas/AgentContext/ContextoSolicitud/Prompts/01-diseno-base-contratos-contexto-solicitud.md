# Prompt 01 - Diseno base y contratos del contexto documental de solicitud

## CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN

Leer el [diseño actualizado](../Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar.

Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada.

Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito.

Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null.

Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready.

Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles.

El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt.

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en aplicaciones de IA generativa con conocimiento de DocuArchiCore, DocuArchi.Api, MiApp.Services, MiApp.Repository, MiApp.DTOs, MiApp.Models y pruebas en DocuArchiCore/tests.

Debes implementar solo la base contractual del componente `SolicitudDocumentalContext`, respetando patrones existentes, sin refactors amplios y sin duplicar funciones documentales ya existentes.

## CONTEXTO

Se necesita una API que entregue contexto documental de una solicitud actual para consumo por tool-calling. El componente no redacta respuestas, no ejecuta acciones transaccionales y no modifica documentos ni estados.

Funcion existente obligatoria a reutilizar:

```text
ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
```

Documento de referencia:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md
```

## OBJETIVO

Crear la base contractual:

- DTOs request/response.
- controller unico compartido con prompt 05; completar el existente si ya esta creado.
- service.
- adapter/repository si hace falta.
- contrato tool-calling estable.
- validaciones base.
- DI modular.

Endpoint oficial:

```http
POST api/GestionCorrespondencia/solicitudes/contexto-documental
```

Tool name:

```text
get_solicitud_document_context
```

## RESTRICCIONES CRITICAS

- No generar respuestas con IA.
- No ejecutar acciones transaccionales.
- No modificar documentos ni estados del tramite; el mantenimiento de estados del read model corresponde a preparacion en segundo plano.
- No duplicar la consulta de documentos relacionados.
- No leer originales, extraer, disparar trabajos ni esperar OCR dentro del endpoint online.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver texto completo sin limites.
- No exponer secretos, tokens, passwords, connection strings ni SQL sensible.
- No introducir Entity Framework.
- No agregar dependencias nuevas sin justificacion documentada.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`
- `<Modulo>`: `SolicitudDocumentalContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentFragmentDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextLimitsDto.cs`

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`

Repository adapter, solo si es necesario:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs`
- Program.cs solo debe invocar `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Reutilizar `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)`.
- No invocar `SolicitaDocumentosRelacionadosAsync(...)` solo con `radicado`, `idTareaWf` o `idSolicitud`.
- Implementar un adapter de dominio que resuelva antes los parametros reales requeridos por el repositorio legacy:
  - `NombreGabinete`.
  - `CampoRadicado`: `RADICADO` o `ENLASE`.
  - `Radicado` efectivo.
  - paginacion.
  - filtros estructurados.
- Construir el `ListaDocumentosRadicadosTreeQueryRequestDto` desde ese adapter y mapear la salida legacy al contrato AgentContext.
- Si se crea adapter, usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
SolicitudDocumentalContextController
  -> valida [Authorize]
  -> valida claims defaulalias/usuarioid
  -> valida request
  -> SolicitudDocumentalContextService
     -> resuelve gabinete/campo/radicado efectivo mediante adapter de dominio
     -> valida pertenencia/autorizacion mediante adapter, sin disparar indexacion
     -> consulta contexto preparado y referencias comunes vigentes
     -> si falta preparacion: retorna partial con motivo, sin abrir originales
     -> lee fragmentos comunes autorizados y aplica limites
     -> retorna metadata, summary nullable y fragmentos trazables
  -> AppResponses<SolicitudDocumentalContextResponseDto>
```

El controller debe:

- usar `[ApiController]`.
- usar `[Authorize]`.
- retornar `AppResponses<T>`.
- exponer Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados.
- no contener SQL.
- no acceder directo a repositorios.
- delegar a service/use case.

## CONTRATO TOOL-CALLING OBLIGATORIO

El response debe ser estable y apto para RAG. Debe incluir como minimo:

- `requestId`.
- `contextStatus`: `ready`, `partial`, `empty`, `failed` o `stale`.
- `documents`.
- `documents[].stableSourceId` opaco del nucleo.
- `documents[].sourceVersion`, `documents[].extractionRef` y `availabilityReason` segun disponibilidad.
- `schemaVersion` y campos del envelope/SourceRef transversal real.
- `documents[].fragments[].fragmentId` cuando existan fragmentos.
- `missingData`.
- `warnings`.
- `limits`.
- `sourceCoverage`.

Reglas:

- `stableSourceId` conserva la identidad comun autorizada; no crear prefijo propio de solicitud.
- `fragmentId` referencia una extraccion versionada concreta; no regenerar ID con sequence.
- Si no existe resultado vigente, fragments=[] y sourceVersion/extractionRef pueden ser null segun lo que realmente se conozca.
- La ausencia de contexto preparado produce partial, no empty. Documentar politica excluida, pausa, preparacion y obsolescencia.
- Documentar mapeo aditivo/versionado de DTOs reales y pruebas de consumidores antes de congelar contrato.
- El contexto de solicitud es fuente factual primaria del caso actual.
- No concluir juridicamente que hubo vulneracion.
- No inventar datos medicos, fechas, nombres de anexos, funcionarios ni actuaciones no soportadas por fragmentos.
- El agente redactor debe poder citar cada afirmacion relevante con `stableSourceId` y `fragmentId`.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs estructurados:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `documentsFound`.
- `documentsReturned`.
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- bytes.
- paths fisicos.
- texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador.
- success `ready`.
- success `partial`.
- success `empty`.
- error service.

Unit tests service:

- valida request nulo.
- valida ausencia de identificador.
- llama funcion existente de documentos relacionados.
- aplica limites.
- no devuelve bytes.
- no devuelve paths fisicos.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal controller/service/repository.
- reportar fallos no relacionados con evidencia.

## E2E

Crear o extender en:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitud con documentos relacionados.
- solicitud sin documentos.
- request invalido.
- respuesta `partial`.
- validacion de contrato tool-calling.
- validacion de seguridad sin bytes ni paths fisicos.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/API-Contexto-Documental-Solicitud.md`

Debe incluir endpoint, Swagger/OpenAPI, request/response, funciones, parametros, retorno, errores y ejemplos tool-calling.

## CRITERIOS DE ACEPTACION

- Existe contrato API para `POST api/GestionCorrespondencia/solicitudes/contexto-documental`.
- La API reutiliza la funcion existente de documentos relacionados.
- El contrato es apto para tool-calling.
- El controller usa `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- No hay SQL ni acceso directo a repositorios en controller.
- No se devuelven bytes ni paths fisicos.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato request/response.
- Resultado de build.
- Resultado de pruebas.
- Ruta de documentacion.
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
