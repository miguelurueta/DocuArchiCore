# Prompt 03 - Persistencia y auditoria del agente redactor de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en MySQL/MariaDB, Dapper, auditoria, trazabilidad de IA, read models y gobierno de datos sensibles.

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
- `MiApp.Models/Models/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Persistence/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Auditing/`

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
