# Prompt 02 - Configuracion, catalogo de tools y bindings del agente redactor

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en configuracion de agentes IA, tool-calling, seguridad por permisos, DI, opciones por ambiente y desacoplamiento de proveedores de IA.

## CONTEXTO

El `AgenteRedactorRespuesta` debe consumir tools configurables. No debe tener endpoints, nombres de tools, modelos ni parametros de generacion cableados en el codigo.

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Exploracion-Agente-Redactor-Respuesta-IA.md
```

Tools minimas:

```text
get_solicitud_document_context
get_historical_response_context
get_solicitante_related_context
validate_response_against_context
register_agent_context_usage
```

## OBJETIVO

Implementar la configuracion del agente y catalogo de tools:

- opciones strongly typed.
- proveedor de configuracion efectiva.
- catalogo de tools.
- bindings agente/tool.
- limites por tool.
- timeouts.
- permisos requeridos.
- auditoria de llamadas.
- habilitacion/deshabilitacion por ambiente/version.

## RESTRICCIONES CRITICAS

- No guardar secretos en base de datos ni archivos de configuracion versionados.
- No permitir tools transaccionales en fase inicial.
- No permitir tools que radican, envian, aprueban o modifican estado.
- No permitir que una tool retorne bytes, paths fisicos o URLs temporales al agente.
- No invocar tools no registradas o no habilitadas.
- No acoplar configuracion a un proveedor IA especifico.
- No fallar silenciosamente si falta una tool requerida.
- No usar reflection insegura para ejecutar handlers arbitrarios.

## ESTRUCTURA AFECTADA

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Controllers/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Models/Models/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Tools/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/AgenteRedactorRespuestaServiceCollectionExtensions.cs`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `IAgentConfigurationProvider.cs`
- `AgentConfigurationProvider.cs`
- `IAgentToolRegistry.cs`
- `AgentToolRegistry.cs`
- `IAgentToolInvoker.cs`
- `AgentToolInvoker.cs`
- `IAgentToolSecurityPolicy.cs`
- `AgentToolSecurityPolicy.cs`

Controller si se expone API administrativa o de consulta de configuracion:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaConfigurationController.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/AgenteRedactorRespuestaServiceCollectionExtensions.cs`
- Debe implementar extension method modular, por ejemplo `AddAgenteRedactorRespuesta(builder.Configuration)`.

Options:

- `AgenteRedactorRespuestaOptions.cs`
- `AgentToolOptions.cs`
- `AgentGenerationOptions.cs`

DTOs/modelos:

- `AgentConfigurationDto.cs`
- `AgentToolDefinitionDto.cs`
- `AgentToolBindingDto.cs`
- `AgentToolInvocationRequestDto.cs`
- `AgentToolInvocationResultDto.cs`

## REPOSITORIOS

Si se implementa persistencia:

- `IAgentConfigurationRepository.cs`
- `AgentConfigurationRepository.cs`
- `IAgentToolCatalogRepository.cs`
- `AgentToolCatalogRepository.cs`

Reglas:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No acceder desde controller.

## FLUJO OFICIAL

```text
AgenteRedactorRespuestaService
  -> solicita configuracion activa a IAgentConfigurationProvider
  -> obtiene tools habilitadas en IAgentToolRegistry
  -> valida permisos y limites con IAgentToolSecurityPolicy
  -> entrega configuracion efectiva a RespuestaDraftAgent
```

Si se crea controller para configuracion o catalogo:

- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.
- debe delegar a service/use case.

Configuracion minima:

```json
{
  "agentName": "RespuestaDraftAgent",
  "agentVersion": "1.0",
  "modelProvider": "azure-openai",
  "modelName": "configurado-por-ambiente",
  "temperature": 0.2,
  "maxOutputTokens": 3000,
  "topP": 1.0,
  "systemPromptVersion": "respuesta-draft-v1",
  "responseSchemaVersion": "draft-response-v1",
  "timeoutMs": 60000,
  "maxToolCalls": 5,
  "requireHumanApproval": true,
  "enabledTools": [
    "get_solicitud_document_context",
    "get_historical_response_context",
    "get_solicitante_related_context",
    "validate_response_against_context"
  ]
}
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`.
- `executionId`.
- `usuarioId`.
- `agentName`.
- `agentVersion`.
- `toolName`.
- `toolVersion`.
- `toolEnabled`.
- `toolRequired`.
- `timeoutMs`.
- `requiresUserContext`.
- `requiredPermission`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- payload completo sensible.
- passwords.
- contenido documental.
- SQL sensible.
- secretos.
- tokens.
- headers de autenticacion.
- connection strings.
- paths fisicos.
- bytes.

## PRUEBAS OBLIGATORIAS

Unit tests:

- carga configuracion activa.
- falla si no hay configuracion activa.
- falla si falta tool requerida.
- ignora tool deshabilitada.
- bloquea tool transaccional no permitida.
- valida timeout.
- valida limite maximo de tool calls.
- valida permisos requeridos.
- no expone secretos en logs ni response.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- agente con tools minimas habilitadas.
- agente sin historico habilitado.
- agente con tool requerida deshabilitada -> error funcional.
- timeout de tool -> `partial` o `failed` segun criticidad.
- tool no autorizada -> error sanitizado.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Configuracion-Agente-Redactor-Respuesta.md`
- `Catalogo-Tools-Agente-Redactor-Respuesta.md`
- `Seguridad-Tools-Agente-Redactor-Respuesta.md`

Debe incluir:

- parametros configurables.
- tools disponibles.
- permisos.
- limites.
- timeouts.
- politica de deshabilitacion.
- ejemplos por ambiente.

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

- La configuracion efectiva se resuelve por servicio dedicado.
- Las tools se invocan solo si estan registradas, habilitadas y autorizadas.
- No existen endpoints ni proveedores IA cableados en el agente.
- Las tools transaccionales estan bloqueadas por defecto.
- Pasan build, unit tests y E2E focal.

## ENTREGABLE FINAL

- Servicios de configuracion y tools.
- Contratos DTO/modelos.
- Documentacion actualizada.
- Resultado de pruebas.
- Riesgos residuales.
