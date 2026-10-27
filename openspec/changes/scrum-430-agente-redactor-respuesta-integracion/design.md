## Context

- Jira issue key: SCRUM-430
- Jira summary: AGENTE-REDACTOR-RESPUESTA-INTEGRACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-430

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Fuente documental: Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md Revision SHA256: 7CAE12C54591C2D9DBFD64519B22D673F064C57A06D07FC1B7C25AD8CE70BE5B. Actualizacion de instrucciones; no acredita implementacion ni despliegue. Los archivos vinculados se resuelven desde la fuente del repositorio. Integracion transversal de AgentContext para respuestas IA Estado: lineamiento transversal y prompt ejecutable de normalizacion contractual; requiere evidencia antes de declararse implementado. Proposito Definir las reglas de integracion entre los componentes de contexto y el agente redactor: SolicitudDocumentalContext
  -> evidencia factual del caso actual

RespuestaHistoricalContext
  -> memoria institucional y patrones de respuesta

SolicitanteRelatedContext
  -> antecedentes asociados al mismo solicitante

AgenteRedactorRespuesta
  -> orquestador que genera borradores trazables con revision humana La frontera arquitectonica principal se mantiene: los componentes de contexto entregan evidencia estructurada; el agente consume esa evidencia y genera un borrador revisable. Ningun proveedor de contexto debe redactar respuestas, modificar estados, radicar, enviar comunicaciones ni tomar decisiones juridicas. Orden de implementacion recomendado 1. Normalizar contratos transversales de AgentContext.
2. Implementar SolicitudDocumentalContext como fuente factual primaria.
3. Implementar RespuestaHistoricalContext como memoria institucional.
4. Implementar SolicitanteRelatedContext con gobierno de identidad.
5. Implementar auditoria y validacion de fuentes.
6. Implementar AgenteRedactorRespuesta. El agente redactor debe ser el ultimo componente en habilitarse. Si los proveedores de contexto no son estables, el agente tendera a compensar con conocimiento general, lo que aumenta el riesgo de alucinacion. Dependencia de extracción compartida para solicitud Aplicar el [diseño actualizado de ContextoSolicitud](ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md) y el [paquete OCR/almacenamiento](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Es una integración propuesta, no un despliegue verificado. DocumentProcessing procesa OCR/Office en segundo plano; la tool consulta evidencia preparada sin abrir originales, disparar preparación ni esperar workers. La fase transversal 01 define identidad/política antes de contratos y persistencia de solicitud; almacenamiento/worker habilitan indexación y adaptador. La fase transversal 05 reutiliza esos componentes y completa la misma API. No crear otro extractor, cola ni endpoint por ejecutar ambos paquetes. Reutilizar resultados vigentes autorizados aunque se desactive OCR. Si falta resultado y la política por gabinete lo excluye, informar exclusión y cobertura parcial; no dejar pendiente indefinido. Cambios de versión, borrado, desvinculación o permisos invalidan su uso como fuente vigente. Validar estos casos y la reutilización de una extracción por varias solicitudes. Contrato transversal obligatorio Todo proveedor de contexto para tool-calling debe retornar un envelope comun: {
  "schemaVersion": "solicitud-context-v1",
  "requestId": "ctx-...",
  "contextStatus": "ready|partial|empty|stale|failed",
  "warnings": [],
  "missingData": [],
  "limits": {
    "truncated": false
  },
  "sources": []
} Campos obligatorios: `schemaVersion`: version del contrato de salida. `requestId`: identificador de la llamada de contexto. `contextStatus`: estado normalizado del proveedor. `warnings`: advertencias operativas, juridicas, de privacidad o de calidad. `missingData`: datos faltantes que limitan el uso del contexto. `limits`: limites aplicados y estado de truncamiento. `sources`: referencias trazables cuando el proveedor entregue evidencia fragmentada. Regla: Las colecciones deben retornar arrays vacios, no `null`. Estados normalizados Los proveedores de contexto deben usar exclusivamente: ready
partial
empty
stale
failed Significado: `ready`: contexto suficiente y vigente. `partial`: cobertura incompleta, truncada o en preparación; puede no contener fragmentos todavía. Incluye exclusión por política o pausa sin presentarlas como error de almacenamiento. `empty`: listado autorizado completo confirma ausencia de documentos elegibles; no equivale a preparación pendiente ni fallo del listado. `stale`: existe contexto, pero puede estar desactualizado frente a la fuente. `failed`: error tecnico o funcional impide entregar contexto confiable. El agente redactor traduce esos estados a sus estados operativos: draft
partial
insufficient_context
failed SourceRef comun Todas las fuentes citables deben poder expresarse con un `SourceRef` comun: {
  "sourceType": "solicitud|historico|solicitante|plantilla|politica|general",
  "stableSourceId": "src-ejemplo-501",
  "sourceVersion": "version-ejemplo-1",
  "extractionRef": "extraccion-ejemplo-1",
  "fragmentId": "fragmento-ejemplo-1",
  "contextRequestId": "ctx-solic-001",
  "confidence": "alta|media|baja",
  "usage": "Hecho central usado para redactar el borrador."
} Reglas: `stableSourceId` debe conservar la identidad común del documento dentro de su ámbito autorizado, independiente de la solicitud y de la versión; no generar otro ID por proveedor de contexto. `fragmentId` debe conservar la referencia inmutable del fragmento de la extracción común; no regenerarlo con secuencia local. `sourceVersion` y `extractionRef` vinculan conjunto de archivos y resultado/perfil/versiones de extractor. Los campos de versión del ejemplo son extensión propuesta: inspeccionar SourceRef y consumidores reales, establecer mapeo compatible y schemaVersion antes de incorporarlos. Otros tipos de fuente conservan su identidad/versionado propio; no imponerles artificialmente un job OCR. `contextRequestId` permite reconstruir que respuesta de contexto consulto el agente. `confidence` es obligatorio para fuentes historicas y de solicitante. `usage` debe explicar como se uso la fuente. Resolucion de fuentes para validacion La validacion `validate_response_against_context` no debe depender solo de texto en memoria. Debe poder resolver una fuente por: contextRequestId + sourceType + stableSourceId + fragmentId La resolución debe recuperar exactamente la versión/extractionRef consultada, desde SourceRef o desde el snapshot auditado de contextRequestId; nunca resolver silenciosamente al último texto disponible. La retención de evidencia histórica no concede permisos actuales de lectura. Si la versión no puede comprobarse, registrar fuente no resoluble; no validar el borrador contra otra versión. Si el fragmento ya no puede resolverse, la validacion debe devolver un hallazgo: source_not_found Si el contexto fue truncado, debe devolver: truncated_context Tenant y defaultDbAlias Todos los componentes observan `defaultDbAlias`, pero la persistencia debe hacerlo parte de la identidad logica cuando aplique. Recomendacion obligatoria para implementacion: agregar `default_db_alias` o `tenant_key` en tablas indice y de auditoria; incluirlo en claves unicas de contexto y fuente; incluirlo en busquedas por `context_key`, `stable_source_id`, `solicitante_key`, `case_key`, `execution_id` y `draft_key` cuando el dato pueda repetirse entre tenants; no confiar en `radicado`, `idDocumento` o `gabinete` como identidad global. Ejemplos: UNIQUE KEY ux_context_tenant_key (default_db_alias, context_key)
UNIQUE KEY ux_source_tenant_stable (default_db_alias, stable_source_id) Estos ejemplos son de identidad de fuente, no de pertenencia a solicitudes. Para el read model de solicitud aplicar el esquema actualizado: scope_key/context_key para contexto y UNIQUE(context_id, source_key) para asociación actual a documento, con punteros versionados y revisión optimista. No imponer stable_source_id único global en esa tabla: varias solicitudes pueden compartir documento/extracción. scope_key es ámbito autorizado resuelto por servidor; un alias enviado por cliente no constituye autorización. No exponer claves internas de ámbito en IDs públicos. Endpoints canonicos Endpoints oficiales para tool-calling: POST api/GestionCorrespondencia/solicitudes/contexto-documental
POST api/GestionCorrespondencia/respuestas/contexto-historico
POST api/GestionCorrespondencia/solicitantes/contexto-relacionado
POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador El endpoint historico canonico es: POST api/GestionCorrespondencia/respuestas/contexto-historico La ruta `contexto-agente` queda descartada para evitar ambiguedad, porque el componente historico no es el agente. Prioridad de fuentes del agente El agente redactor debe respetar esta prioridad: 1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA Reglas: La solicitud actual es la unica fuente factual primaria del caso. El historico aporta estructura, tono y patrones institucionales; no prueba hechos actuales. El contexto del solicitante aporta continuidad; no prueba identidad de hechos. El conocimiento general nunca debe completar datos faltantes del expediente. Reglas anti-alucinacion El agente no debe: concluir juridicamente que hubo vulneracion, incumplimiento o responsabilidad; afirmar acciones que el sistema no ejecuto; inventar fechas, medicamentos, diagnosticos, anexos, funcionarios o decisiones; convertir antecedentes historicos en hechos del caso actual; convertir `misma persona` en `mismos hechos`; redactar respuesta final oficial sin revision humana. Gobierno de privacidad Campos sensibles: `draft_text`. `summary_text`. `fragment_text`. `metadata_json`. `sources_json`. identificadores del solicitante. datos de salud, tutelas, historia clinica o medicamentos. Reglas: No guardar bytes, paths fisicos ni URLs temporales. No guardar secretos, tokens, passwords ni connection strings. No guardar documento/correo/direccion completos cuando un hash sea suficiente. Definir sal/pepper de hashing fuera de base de datos. Definir politica de retencion para borradores y fragmentos. Evitar guardar prompts completos cuando contengan datos personales. Prefijos de persistencia Prefijos definidos: ra_contex_solic_*
  -> contexto documental de la solicitud actual

ra_context_history_*
  -> contexto historico de respuestas

ra_context_solicitante_*
  -> contexto relacionado del solicitante

ra_agent_*
  -> configuracion, ejecucion, auditoria y borradores del agente Nota: Conservar `ra_contex_solic_*` en esta integración, conforme al diseño y SQL de solicitud. No renombrarlo ni mezclarlo con `ra_context_solic_*`. Su persistencia guarda asociaciones/referencias de extracción común, sin otra copia autoritativa de texto. Si existen tablas, texto o IDs legacy, exigir migración aditiva verificada, transición de lectores y rollback; el SQL propuesto de instalación nueva no migra una base desplegada. Criterios de listo para implementacion Antes de escribir codigo del agente redactor debe existir: contrato transversal con `schemaVersion`, `requestId`, `contextStatus`, `warnings`, `missingData`, `limits` y `sources`; `SourceRef` comun; endpoints canonicos cerrados; estados normalizados; tenant/defaultDbAlias definido en persistencia; politica de privacidad y retencion; pruebas E2E de cada proveedor de contexto; validacion de borrador contra fuentes resolubles. Riesgos si no se normaliza colisiones entre tenants o gabinetes; fuentes imposibles de revalidar; historico usado como prueba del caso actual; antecedentes del solicitante usados como duplicidad automatica; borradores con afirmaciones sin soporte; auditoria incompleta del uso de IA; dificultad para evolucionar contratos sin romper al agente. APLICABILIDAD / CONTRATO DE ERRORES Tipo: API existente. Alcance: Normalizar de manera compatible el contrato de POST api/GestionCorrespondencia/respuestas/contexto-historico y definir contratos comunes para los proveedores futuros. No implementar los proveedores ni el generador completo en esta entrega. Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs. ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida. ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible. ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor. ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente. ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma. ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original. Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado. EXPLORACION E2E Y EVIDENCIA DE ENTREGA Antes de implementar, realizar inventario local E2E de `Tools/e2e-agent/` y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica de archivos, unit tests con dobles e integracion HTTP real. Un test que busca texto con regex no acredita E2E HTTP. Ejecutar build, unit tests y prueba focal segun la capa afectada. Ejecutar E2E real del recorrido que esta entrega habilita, con fixtures sinteticos autorizados y evidencia sanitizada; documentar dependencias pendientes sin declarar el recorrido completo aprobado. Las verificaciones de seguridad y errores son incrementales, no se posponen al ultimo prompt. DOCUMENTACION Y TRAZABILIDAD DE ESTA ENTREGA Ubicar documentacion existente y actualizar documentacion existente cuando cambie el componente; conservar sus enlaces y no duplicar reportes. Para tickets nuevos usar `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el dominio/componente y ticket reales segun la guia de orden de implementacion. Para nuevas entregas, la numeracion canonica es: `01-Resumen.md`, `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md`, mas contexto del ticket y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md` en Mermaid. Documentar funciones, parametros, retorno y errores. Los nombres `02-Cambios-Tecnicos.md` y `05-Pruebas.md` presentes en instrucciones anteriores son convenciones historicas: actualizar esos archivos si ya existen en el ticket, pero no crear una segunda copia junto a `03-Cambios-Tecnicos.md` y `07-Pruebas.md`. Esta regla resuelve la numeracion documental anterior de este prompt; no renombrar historicos sin actualizar enlaces. Los documentos de Architecture conservan el diseno; la evidencia de implementacion va en la carpeta tecnica del ticket. Registrar matriz requisito → codigo → prueba → resultado y los commits de repos hermanos. ROL ESPERADO Actua como arquitecto senior ASP.NET Core responsable del contrato comun AgentContext y de su adaptacion compatible sobre el historico existente. OBJETIVO Adaptar el contrato publico del historico y establecer DTOs/abstracciones compartidos para los proveedores futuros, incluyendo referencias resolubles y errores seguros. No construir aqui los tres proveedores completos ni el agente redactor. Inventariar consumidores antes de decidir campos aditivos, adaptadores o versionado. RESTRICCIONES CRITICAS Conservar los contratos consumidos y los componentes existentes. No renombrar Fuentes/DatosFaltantes ni retirar campos del DTO historico sin estrategia y pruebas de compatibilidad. Definir mapeo al envelope comun con schemaVersion y SourceRef. Resolver el alcance del tenant y persistencia/versionado de evidencia: requestId solo no permite reconstruir el contenido consultado. Las claves propuestas sin tenant deben revisarse frente al aislamiento real por base; no asumir ni aislamiento ni fuga sin evidencia. Usar `DocuArchi.Api/Controllers/<Dominio>/<Componente>/` para fronteras HTTP, [ApiController], [Authorize], AppResponses<T> y Swagger/OpenAPI. No SQL ni acceso directo a repositorios en controller; delegar a service/use case. Reutilizar DapperCrudEngine + QueryOptions y consultas parametrizadas; no introducir Entity Framework. En DI usar `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` y solo `builder.Services.Add<Modulo>(builder.Configuration)` en Program.cs. Inspeccionar y conservar los namespaces existentes antes de elegir ubicacion de nuevas abstracciones. PRUEBAS OBLIGATORIAS Exigir build, unit tests, prueba focal de mapping/contrato y E2E HTTP real del historico adaptado. Probar contrato anterior y nuevo, tenant autorizado/denegado, referencia exacta tras reindexacion, fuente eliminada, truncamiento, estados vacios/parciales y fallos sanitizados. Para proveedores aun inexistentes, entregar fixtures y especificaciones de contrato sin afirmar pruebas de implementacion ejecutadas. CRITERIOS DE ACEPTACION Existe matriz de correspondencia del historico al contrato comun, con version, estados, colecciones y fuentes. La resolucion de fuentes distingue contenido consultado de contenido actual e identifica explicitamente ausencia o truncamiento. Los consumidores actuales conservan comportamiento observado. Se entregan contratos reutilizables y criterios verificables para los proveedores siguientes, con evidencia de errores segun la norma. No declarar terminados solicitud, solicitante ni generador por cerrar esta fase. ENTREGABLE FINAL Entregar archivos y commits revisados, contratos antes/despues, decisiones de compatibilidad, aislamiento y retencion, evidencia de pruebas realmente ejecutadas y pendientes por proveedor. Publicar documentacion tecnica en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/<SCRUM>-agentcontext-contrato-transversal/` conforme al patron indicado arriba.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-430-agente-redactor-respuesta-integracion.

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