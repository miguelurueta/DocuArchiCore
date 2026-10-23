# Prompt 03 - Persistencia y auditoria del agente redactor de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en MySQL/MariaDB, Dapper, auditoria, trazabilidad de IA, read models y gobierno de datos sensibles.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 17

Esta es la unica fase que implementa persistencia de configuracion/catalogo/bindings y auditoria. Consumir interfaces de 02, no repetirlas. El SQL asociado es propuesta de instalacion nueva para MySQL 5.1: LONGTEXT para JSON validado por aplicacion, InnoDB, fechas UTC asignadas por aplicacion. CREATE TABLE IF NOT EXISTS no migra tablas existentes. Revalidar motor/esquema, probar instalacion aislada y entregar migracion aditiva/rollback si ya hay datos.

scope_key identifica ambito autorizado resuelto por servidor, no un alias arbitrario del cliente. Todas las consultas y asociaciones config/tool/ejecucion/borrador/fuente deben validar pertenencia al mismo scope; FK por ID no acredita esa pertenencia. Definir scope como digest acotado y versionado segun contrato comun. No usar hashes como autorizacion.

Persistir configuracion efectiva inmutable y referencias de snapshot de contexto versionado (contrato de ubicacion, integridad, autorizacion y retencion), no payloads documentales completos por defecto. contextRequestId por si solo no recupera evidencia. Las fuentes documentales deben acreditar sourceVersion/extractionRef o snapshot; campos no aplicables a fuentes generales no se inventan.

Cada texto editado/regenerado crea revision inmutable con hash; fuentes y validacion quedan ligadas a esa revision. El borrador actualizado no hereda validacion ni aprobacion previa. Eventos humanos son contratos de auditoria, no implementacion de envio/aprobacion institucional. Definir concurrencia optimista, idempotencia por solicitud de ejecucion y tratamiento de reintentos para evitar doble generacion/cobro; forceRegenerate crea ejecucion nueva auditable, no evita permisos.

Publicar borrador solo tras persistir revision, fuentes, validacion y evento necesarios de manera consistente. Fallo de auditoria obligatoria no entrega exito ficticio. Retencion debe coordinar borradores, snapshots y referencias; no borrar evidencia por cascadas accidentales. Probar scopes cruzados, concurrencia, caidas, JSON invalido, revision/version de fuente y purga autorizada. No declarar compatibilidad del SQL sin ejecutar pruebas en el motor objetivo aislado.

## CONTEXTO

El agente debe dejar trazabilidad de configuracion usada, tools invocadas, contexto consultado, borrador generado, fuentes citadas, validaciones y eventos humanos. Esta persistencia no reemplaza el documento oficial ni la respuesta final.

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Exploracion-Agente-Redactor-Respuesta-IA.md
```

Tablas conceptuales sugeridas:

```text
ra_agent_config
ra_agent_tool_catalog
ra_agent_tool_binding
ra_agent_execution
ra_agent_tool_execution
ra_agent_response_draft
ra_agent_response_draft_source
ra_agent_response_draft_validation
ra_agent_response_draft_event
```

## OBJETIVO

Crear persistencia para:

- configuracion versionada del agente.
- catalogo de tools.
- binding agente/tools.
- ejecuciones del agente.
- ejecuciones de tools.
- borradores generados.
- fuentes usadas.
- validaciones.
- eventos humanos.

Crear/actualizar SQL en:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Sql/estructura-tablas-agente-redactor-respuesta.sql
```

## RESTRICCIONES CRITICAS

- No guardar secretos.
- No guardar tokens.
- No guardar connection strings.
- No guardar bytes.
- No guardar paths fisicos.
- No guardar URLs temporales.
- No guardar payload completo de tools si contiene informacion sensible.
- No guardar documentos completos ni expedientes completos.
- No guardar prompts con datos sensibles sin sanitizacion.
- No introducir Entity Framework.
- No modificar tablas fuente salvo requerimiento explicito.
- No usar identificadores nullable como unica identidad logica.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Sql/`
- `MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Persistence/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Auditing/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Repositories:

- `IAgentConfigRepository.cs`
- `AgentConfigRepository.cs`
- `IAgentToolCatalogRepository.cs`
- `AgentToolCatalogRepository.cs`
- `IAgentExecutionRepository.cs`
- `AgentExecutionRepository.cs`
- `IAgentDraftRepository.cs`
- `AgentDraftRepository.cs`
- `IAgentDraftSourceRepository.cs`
- `AgentDraftSourceRepository.cs`
- `IAgentDraftValidationRepository.cs`
- `AgentDraftValidationRepository.cs`
- `IAgentDraftEventRepository.cs`
- `AgentDraftEventRepository.cs`

Services:

- `IAgentExecutionAuditService.cs`
- `AgentExecutionAuditService.cs`
- `IAgentDraftAuditService.cs`
- `AgentDraftAuditService.cs`

Controller si se expone API administrativa o de auditoria:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.
- debe delegar a service/use case.

DI:

- debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No SQL en controller.
- Repositorios deben retornar modelos acotados, no payloads sensibles completos.

## FLUJO OFICIAL

```text
Inicio ejecucion
  -> crear ra_agent_execution
  -> registrar configuracion efectiva
  -> registrar tools invocadas en ra_agent_tool_execution
  -> generar borrador
  -> crear ra_agent_response_draft
  -> crear ra_agent_response_draft_source
  -> crear ra_agent_response_draft_validation
  -> registrar evento created
```

Eventos humanos posteriores:

```text
Usuario edita / aprueba / descarta / exporta
  -> insertar ra_agent_response_draft_event
  -> no modificar historial previo sin auditoria
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `executionId`.
- `draftId`.
- `usuarioId`.
- `agentConfigId`.
- `toolName`.
- `contextRequestId`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `status`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- texto completo si contiene datos sensibles.
- documentos completos.
- prompts con datos sensibles.
- payloads completos de tools.
- passwords.
- contenido documental.
- SQL sensible.
- secretos.
- tokens.
- paths.
- bytes.

## PRUEBAS OBLIGATORIAS

Repository/unit tests:

- crear configuracion de agente.
- obtener configuracion activa.
- crear ejecucion.
- registrar tool execution.
- guardar borrador.
- guardar fuentes.
- guardar validacion.
- registrar evento humano.
- no permitir duplicidad de `execution_id`.
- no permitir fuente sin `draft_id`.
- no guardar URL temporal ni path fisico en fuentes.
- consultas parametrizadas.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- generar borrador y verificar trazabilidad completa.
- tool falla y queda registrada.
- borrador partial conserva advertencias y fuentes.
- validacion warning queda persistida.
- evento humano `approved` queda registrado sin alterar el borrador original.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Persistencia-Auditoria-Agente-Redactor-Respuesta.md`
- `Sql/estructura-tablas-agente-redactor-respuesta.sql`
- `Eventos-Humanos-Borrador-Respuesta.md`

Debe incluir:

- modelo entidad-relacion.
- tablas.
- indices.
- retencion.
- seguridad.
- ejemplos de auditoria.
- limites de datos sensibles.

Documentacion canonica enterprise obligatoria:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/03-Funciones.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/04-Contratos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Observabilidad.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Modelo-De-Requerimientos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`

Documentar funciones, parametros, retorno y errores. Los diagramas deben usar Mermaid.

## VALIDACIONES ENTERPRISE OBLIGATORIAS

- API critica debe exigir `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.
- Si se toca repository/repositorio/persistencia, exigir `DapperCrudEngine` + `QueryOptions`; no implementar SQL artesanal si existe patron local aplicable.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.
- No SQL en controller.
- No acceso directo a repositories desde controller.
- Controller debe delegar a service/use case.

## CRITERIOS DE ACEPTACION

- Existe SQL propuesto para auditoria del agente.
- La ejecucion del agente queda trazable.
- Las tools invocadas quedan trazables.
- Las fuentes usadas por el borrador quedan trazables.
- No se guardan bytes, paths, URLs temporales ni secretos.
- Pasan build, unit tests y prueba focal de repositorios.

## ENTREGABLE FINAL

- SQL creado/actualizado.
- Repositorios/modelos creados o ajustados.
- Servicios de auditoria.
- Documentacion actualizada.
- Resultado de pruebas.
- Riesgos residuales.


## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: Contribuir desde la capa delimitada por este prompt al nuevo POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador. Las fases de contratos/configuracion/persistencia no acreditan generacion real ni cierre HTTP antes de sus dependencias.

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
