## Context

- Jira issue key: SCRUM-435
- Jira summary: AGENTE-REDACTOR-RESPUESTA-API
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-435

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
<!-- documentation-radiography-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- Calidad documental obligatoria radiografia-v1 de esa norma: secuencia propia por API, clases con atributos/operaciones reales, filtros/helpers HTTP y visor con SVG/PNG. Declarar qualityPolicy en cada documentation-local.json y qualityReview en diagram-contract.json; publish bloquea omisiones.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 05 - API de contexto documental de solicitud para tool-calling CONTRATO COMPARTIDO Y ORDEN DE INTEGRACIÓN Leer el diseño actualizado y el paquete OCR/almacenamiento . Son diseño propuesto, no evidencia de integración desplegada. Inventariar implementación/consumidores reales y commits antes de editar. Fase transversal 01 define identidad/política/referencias. Solicitud 01–02 preparan contrato/persistencia; fases transversales 02–03 habilitan almacenamiento y lector común; Solicitud 03–04 preparan asociaciones/fragmentos, 05 completa el mismo endpoint y 06 prueba el recorrido. Fase transversal 05 integra estas entregas, no crea implementaciones duplicadas. Si una dependencia falta, declarar pendiente su verificación; no simularla como terminada. Usar stableSourceId opaco del núcleo con ámbito autorizado + gabinete + documento; sourceVersion identifica conjunto completo de archivos y extractionRef identifica resultado/perfil/versión de extractor. fragmentId proviene de ese resultado; no derivarlo de secuencia local ni prefijo solicitud. Conservar SourceRef/schemaVersion/contextRequestId del contrato transversal real con mapeo explícito. No exponer alias DB ni claves internas de ámbito. Asociación actual única por contexto + source_key; actualizar versión, extracción y referencias de fragmentos atómicamente con revisión optimista. Versiones históricas permanecen en núcleo y auditoría. Una extracción puede alimentar varias solicitudes. ra_contex_solic_document_fragment guarda referencias, no otra copia autoritativa de text. text se obtiene del lector común autorizado; summary es nullable y no se inventa a partir de OCR. Página desconocida es null. Los estados públicos agregados siguen ready/partial/empty/failed/stale. Disponibilidad documental propuesta: pending/processing/paused/excluded/ready/partial/failed/unsupported/stale, con availabilityReason controlado. Mapear a contratos reales y versionar extensiones con pruebas; no renombrar jobs existentes. sourceCoverage distingue inventario completo y contadores por estado exclusivos, calculados para documentos autorizados. Documentos retornados y con fragmentos cuentan la respuesta limitada; metadata indexada no implica ready. Reutilizar resultado vigente autorizado aunque se desactive el disparo OCR. Sin resultado y política deshabilitada: excluded, sin pending infinito. Preparación asíncrona solo desde el indexador autorizado, no desde lectura de la tool. Reemplazo, borrado, desvinculación, revocación o evento tardío no pueden entregar texto obsoleto como vigente. Mantener cobertura parcial cuando falten fuentes requeridas, incluso sin fragmentos; empty solo tras listado autorizado completo sin documentos elegibles. El SQL es referencia de instalación nueva, no migración: inspeccionar esquema existente y preparar transición aditiva/rollback antes de modificar unicidades, texto o IDs legacy. Mantener prefijo ra_contex_solic_. No borrar datos ni ejecutar SQL en producción como consecuencia de este prompt. ROL ESPERADO Actua como arquitecto senior .NET/C# y especialista en diseno de APIs para tools de agentes de IA generativa. CONTEXTO El agente generador necesita una tool rapida y deterministica para obtener contexto documental de la solicitud actual. La API debe leer contexto persistido en ra_contex_solic_* y no abrir documentos fisicos masivamente. OBJETIVO Completar el controller/DTOs definidos en prompt 01; reutilizar su ruta y registro, sin crear otra API paralela: POST api/GestionCorrespondencia/solicitudes/contexto-documental Retornar: AppResponses<SolicitudDocumentalContextResponseDto> RESTRICCIONES CRITICAS No generar respuestas. No ejecutar acciones transaccionales. No abrir originales, ejecutar extractores, solicitar preparacion ni esperar OCR desde la consulta online. No devolver bytes. No devolver paths fisicos. No devolver URLs temporales en el contrato de contexto IA. No retornar texto completo sin limites. No SQL en controller. No repository directo en controller. ESTRUCTURA AFECTADA Rutas canonicas enterprise: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ MiApp.DTOs/DTOs/<Dominio>/<Componente>/ MiApp.Models/Models/<Dominio>/<Componente>/ MiApp.Services/Service/<Dominio>/<Componente>/ MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Tools/e2e-agent/ Para este cambio: <Dominio> : GestionCorrespondencia <Componente> : GestionSolicitud/AgentContext RUTA ESPERADA DE LOS NUEVOS SERVICIOS Controller: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs Service: MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextService.cs MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs REPOSITORIOS Leer ra_contex_solic_* . Reutilizar funcion existente si debe listar metadata faltante. Usar IDapperCrudEngine , DapperCrudEngine y QueryOptions . Toda consulta debe ser parametrizada. No introducir Entity Framework. FLUJO OFICIAL Controller
  -> valida [Authorize]
  -> valida claims
  -> valida request
  -> Service
     -> consulta context_index
     -> consulta document_index
     -> autoriza solicitud/documentos y verifica revision/version
     -> obtiene fragmentos comunes vigentes mediante lector interno
     -> aplica limites y calcula cobertura autorizada
     -> si falta contexto: partial con motivo, sin disparar trabajo
     -> arma contrato tool-calling
  -> AppResponses<T> CONTRATO DE RESPUESTA TOOL-CALLING El contrato debe retornar arrays vacios y nunca null en colecciones. Este ejemplo propuesto de data no certifica DTO desplegado; incorporar el envelope transversal real, congelar schemaVersion/OpenAPI tras inspeccionar consumidores y conservar compatibilidad. summary, page y referencias aun desconocidas son nullable; no inventarlas: {
  "schemaVersion": "solicitud-document-context-v2",
  "contextStatus": "partial",
  "requestId": "ejemplo-correlacion",
  "solicitud": { "radicado": "SOL-EJEMPLO", "idTareaWf": 10, "idSolicitud": 20 },
  "documents": [{
    "sourceType": "solicitud",
    "documentId": 120,
    "stableSourceId": "src-ejemplo-120",
    "sourceVersion": "version-ejemplo-1",
    "extractionRef": "extraccion-ejemplo-1",
    "cabinet": "gabinete-autorizado",
    "fileName": "peticion.pdf",
    "documentType": "peticion",
    "extension": ".pdf",
    "extractionStatus": "partial",
    "availabilityReason": "SOURCE_PARTIALLY_EXTRACTED",
    "summary": null,
    "fragments": [{
      "fragmentId": "fragmento-ejemplo-1",
      "sourceFileRef": "archivo-ejemplo-1",
      "page": null,
      "text": "Solicito copia del expediente..."
    }]
  }],
  "missingData": ["Extraccion incompleta del documento 120."],
  "warnings": ["Cobertura parcial; no asumir contenido de archivos pendientes."],
  "limits": { "maxDocuments": 20, "maxFragmentsPerDocument": 5, "truncated": false },
  "sourceCoverage": {
    "inventoryComplete": true,
    "documentsFound": 1, "documentsReturned": 1, "documentsWithFragments": 1,
    "documentsReady": 0, "documentsPending": 0, "documentsProcessing": 0,
    "documentsPaused": 0, "documentsExcluded": 0, "documentsPartial": 1,
    "documentsFailed": 0, "documentsUnsupported": 0, "documentsStale": 0
  }
} Reglas de lectura: No leer directamente texto legacy como fuente vigente; resolver referencias con lector comun autorizado y limitado. Aplicar permisos antes de seleccion/conteos/snippets y revalidar vigencia para evitar mezcla de versiones durante lectura. Si cambia revision, reintento acotado o respuesta no lista sin fragmentos obsoletos. Falta de preparacion: partial. Listado fallido: failed/error segun contrato. empty solo tras confirmar inventario autorizado completo sin documentos. summary=null cuando no exista productor explicito; OCR no garantiza resumen. page=null si no se conoce. Fallo al recuperar artefacto comun: estado/motivo seguro, no texto vacio que aparente extraccion exitosa. Nuevos estados/campos requieren mapeo de serializacion y pruebas de consumidores; no cambiar significado de message ni HTTP status existentes. Reglas de uso por agentes: La solicitud actual es fuente factual primaria del caso. Cada hecho relevante usado en un borrador debe poder rastrearse a stableSourceId y, cuando aplique, fragmentId . No afirmar detalles no incluidos en fragmentos o metadata. No concluir que hubo vulneracion, responsabilidad, cumplimiento o incumplimiento juridico; redactar como alegacion, solicitud, manifestacion o informacion disponible. No mezclar antecedentes historicos como hechos del caso actual. Controller: [ApiController] . [Authorize] . AppResponses<T> . Swagger/OpenAPI. no SQL. no acceso directo a repositorios. delegar a service/use case. Errores: Usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion . Todo error funcional debe incluir requestId , Code y UserMessage . OBSERVABILIDAD OBLIGATORIA Logs: requestId . usuarioId . defaultDbAlias . radicado . idTareaWf . contextStatus . documentsReturned . fragmentsReturned . durationMs . errorCode . metaStatus . No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo. PRUEBAS OBLIGATORIAS Controller: claim faltante. request invalido. ready . partial . empty . service error. Service: aplica limites. no retorna fragmentos si incluirFragmentos=false . no retorna summary si incluirResumen=false . no retorna URLs si incluirUrlsTemporales=false . retorna arrays vacios, no null. Pruebas de impacto: ejecutar dotnet build . ejecutar unit tests. ejecutar prueba focal controller/service/repository. E2E En Tools/e2e-agent/ : dataset persistido ready . dataset partial . dataset empty . validar schema tool-calling. validar seguridad sin bytes ni paths. DOCUMENTACION TECNICA OBLIGATORIA Crear/actualizar: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/API-Contexto-Documental-Solicitud-ToolCalling.md Debe incluir Swagger/OpenAPI, request/response, funciones, parametros, retorno, errores y ejemplos. CRITERIOS DE ACEPTACION Existe endpoint oficial. Contrato apto para tool-calling. No devuelve bytes ni paths fisicos. Usa contexto persistido ra_contex_solic_* . Controller cumple [ApiController] , [Authorize] , AppResponses<T> y Swagger/OpenAPI. Pasan build, unit tests, prueba focal y E2E. ENTREGABLE FINAL Archivos creados/modificados. Contrato final. Resultado de pruebas. Riesgos residuales. APLICABILIDAD / CONTRATO DE ERRORES Tipo: API nueva. Alcance: Contribuir desde la capa delimitada por este prompt al nuevo POST api/GestionCorrespondencia/solicitudes/contexto-documental. Las obligaciones HTTP se verifican al integrar la API; la base, persistencia o extraccion no deben simular un proveedor terminado. Aplicar ERR-01 a ERR-08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs. ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida. ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible. ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor. ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente. ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma. ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original. Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado. EXPLORACION E2E Y EVIDENCIA DE ENTREGA Antes de implementar, realizar inventario local E2E de Tools/e2e-agent/ y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica de archivos, unit tests con dobles e integracion HTTP real. Un test que busca texto con regex no acredita E2E HTTP. Ejecutar build, unit tests y prueba focal segun la capa afectada. Ejecutar E2E real del recorrido que esta entrega habilita, con fixtures sinteticos autorizados y evidencia sanitizada; documentar dependencias pendientes sin declarar el recorrido completo aprobado. Las verificaciones de seguridad y errores son incrementales, no se posponen al ultimo prompt. DOCUMENTACION Y TRAZABILIDAD DE ESTA ENTREGA Ubicar documentacion existente y actualizar documentacion existente cuando cambie el componente; conservar sus enlaces y no duplicar reportes. Para tickets nuevos usar Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ , sustituyendo placeholders por el dominio/componente y ticket reales segun la guia de orden de implementacion. Para nuevas entregas, la numeracion canonica es: 01-Resumen.md , 02-Modelo-De-Requerimientos.md , 03-Cambios-Tecnicos.md , 04-Funciones.md , 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md , 07-Pruebas.md , 08-Observabilidad.md , 09-Riesgos-Y-Compatibilidad.md , mas contexto del ticket y Diagramas/01-Casos-De-Uso.md , Diagramas/02-Secuencia.md , Diagramas/03-Estados.md , Diagramas/04-Clases.md en Mermaid. Documentar funciones, parametros, retorno y errores. Los nombres 02-Cambios-Tecnicos.md y 05-Pruebas.md presentes en instrucciones anteriores son convenciones historicas: actualizar esos archivos si ya existen en el ticket, pero no crear una segunda copia junto a 03-Cambios-Tecnicos.md y 07-Pruebas.md . Esta regla resuelve la numeracion documental anterior de este prompt; no renombrar historicos sin actualizar enlaces. Los documentos de Architecture conservan el diseno; la evidencia de implementacion va en la carpeta tecnica del ticket. Registrar matriz requisito → codigo → prueba → resultado y los commits de repos hermanos.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-435-agente-redactor-respuesta-api.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |