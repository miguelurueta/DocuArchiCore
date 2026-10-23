# Prompt 02 - Configuracion, catalogo de tools y bindings del agente redactor

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en configuracion de agentes IA, tool-calling, seguridad por permisos, DI, opciones por ambiente y desacoplamiento de proveedores de IA.

## CONTRATO COMUN Y DEPENDENCIAS DE ESTA RONDA

Leer [contrato transversal](../../Integracion-AgentContext-Respuestas-IA.md), [consulta historica actualizada](../../ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md), [extraccion historica asincrona](../../ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) y [contrato OCR compartido](../../../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Revalidar codigo y commits en repos hermanos antes de implementar. La exploracion local no encontro implementacion del agente; DA reporto MySQL 5.1.37-community sin ra_agent_*. No asumir despliegue de solicitud/solicitante ni de las nuevas fases OCR.

Reutilizar contratos y servicios de contexto existentes, mediante adaptadores autorizados. No consultar sus tablas crudas, abrir archivos, lanzar OCR, encolar extraccion ni esperar workers desde generacion, tools o validacion. Un contexto partial puede no contener texto: evaluar suficiencia de evidencia factual antes de generar. Sin evidencia critica devolver insufficient_context sin borrador; partial del agente requiere borrador sustentable con faltantes no bloqueantes. Fallo tecnico de proveedor requerido no equivale a empty; definir mapping a failed y errores sanitizados. Historico/solicitante opcionales pueden degradar cobertura, nunca suplir hechos actuales.

SourceRef debe resolver version exacta: sourceType, stableSourceId, fragmentId, contextRequestId y sourceVersion/extractionRef o snapshot equivalente. Reutilizar mapping compatible del paso 1; no regenerar IDs ni resolver al ultimo texto. Respetar permisos actuales aunque exista snapshot. No imponer referencias OCR a metadata/politicas. El proveedor historico conserva Fuentes/DatosFaltantes y casing real hasta una transicion probada; no asumir el ejemplo JSON como contrato HTTP existente.

Definir schemaVersion del borrador, arrays vacios, semantica de errores y de estados de validacion. No declarar valid cuando no se ejecuto validacion. Identificar caso y solicitante desde ambito autorizado del servidor, comprobar coherencia entre radicado/idTareaWf/idSolicitud; claims/IDs por si solos no conceden acceso.

Rutas nuevas del agente se alinean con GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta. Reutilizar namespaces existentes si aparece implementacion posterior; no mover codigo ajeno por uniformidad. Cada fase publica evidencia en su SCRUM real conforme a la guia, sin mezclar entregas anteriores. Aplican ERR-01 a ERR-08 segun la seccion de errores; PASS textual no certifica runtime.

## ALCANCE EJECUTABLE DEL PASO 16

Esta fase define options, validacion, catalogo tipado e interfaces de configuracion; la persistencia SQL y sus repositorios se implementan exclusivamente en 03. Eliminar duplicacion entre IAgentConfigurationRepository e IAgentConfigRepository: acordar una interfaz y un responsable, sin dos implementaciones para la misma configuracion. No crear API administrativa opcional salvo alcance expresamente definido.

Configurar bindings hacia handlers permitidos y contratos versionados; no permitir URLs arbitrarias, hosts/rutas fuera de allowlist, redirecciones que eludan restricciones ni credenciales recibidas del modelo. El modelo no cambia alias, identidad, permisos, politica OCR o limites. Validar parametros de cada tool contra schema y ambito del caso. Los nombres de tools pueden ser constantes de contratos; configurabilidad no significa ejecucion arbitraria.

validate_response_against_context y register_agent_context_usage son capacidades obligatorias del orquestador, no decisiones optativas del modelo. Auditoria interna autorizada no equivale a habilitar tools de radicacion/envio/aprobacion. Si faltan validacion o auditoria requeridas, no publicar borrador como listo. Tools de contexto son de consulta; gestionar requeridas/opcionales sin saltar seguridad.

Fijar snapshot de configuracion efectiva por ejecucion, presupuesto global de tiempo/tokens/llamadas, cancelacion y reintentos acotados. No multiplicar el presupuesto por cada retry. Resolver secretos por mecanismos existentes; validar compatibilidad de parametros con el proveedor seleccionado sin imponer uno en esta fase. Probar tool no registrada, parametros manipulados, cambio de configuracion durante ejecucion y prohibicion de esperar OCR.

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
- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Models/Models/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Configuration/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Tools/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/`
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

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/AgenteRedactorRespuestaConfigurationController.cs`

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

Interfaces a acordar aqui; implementacion de persistencia exclusivamente en prompt 03:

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
