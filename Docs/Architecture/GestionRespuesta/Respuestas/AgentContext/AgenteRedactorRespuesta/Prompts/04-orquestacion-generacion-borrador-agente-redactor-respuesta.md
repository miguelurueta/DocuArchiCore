# Prompt 04 - Orquestacion RAG y generacion del borrador de respuesta

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en Agentic RAG empresarial, generacion controlada, prompts de sistema, salida estructurada JSON, evaluacion de suficiencia de contexto y human-in-the-loop.

## CONTEXTO

El agente debe generar borradores editables usando fuentes priorizadas:

```text
1. Evidencia de la solicitud actual
2. Metadata actual del tramite
3. Antecedentes directos del mismo solicitante
4. Contexto historico institucional por similitud/tramite
5. Normas, plantillas o politicas internas
6. Conocimiento general de IA
```

El agente no debe leer documentos fisicos. Debe consumir contexto preparado mediante tools.

## OBJETIVO

Implementar la orquestacion de generacion:

- resolver configuracion efectiva.
- llamar tools habilitadas.
- consolidar contexto.
- evaluar suficiencia.
- construir instrucciones del modelo.
- generar salida estructurada.
- normalizar resultado.
- validar reglas basicas antes de retornar.
- registrar auditoria.

## RESTRICCIONES CRITICAS

- No inventar hechos.
- No afirmar acciones no realizadas.
- No concluir juridicamente.
- No usar historico como prueba del caso actual.
- No usar antecedentes del mismo solicitante como prueba automatica.
- No enviar ni radicar.
- No modificar estado.
- No usar conocimiento general para llenar datos faltantes.
- No ocultar incertidumbre.
- No devolver borrador sin advertencias cuando haya contexto parcial.
- No devolver texto plano sin estructura.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Generation/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Tools/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Models/Models/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `IRespuestaDraftAgent.cs`
- `RespuestaDraftAgent.cs`
- `IResponseDraftPromptBuilder.cs`
- `ResponseDraftPromptBuilder.cs`
- `IResponseDraftContextAssembler.cs`
- `ResponseDraftContextAssembler.cs`
- `IResponseDraftSufficiencyEvaluator.cs`
- `ResponseDraftSufficiencyEvaluator.cs`
- `IResponseDraftResultNormalizer.cs`
- `ResponseDraftResultNormalizer.cs`

Controller si se expone API de generacion:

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

- Usar repositorios de auditoria del agente si existen.
- No consultar directamente tablas de contexto desde el agente; consumir APIs/tools de contexto.
- No SQL en orquestador salvo a traves de repositorios propios de auditoria.

## FLUJO OFICIAL

```text
RespuestaDraftAgent
  -> carga configuracion efectiva
  -> invoca get_solicitud_document_context
  -> si aplica, invoca get_historical_response_context
  -> si aplica, invoca get_solicitante_related_context
  -> consolida contexto
  -> evalua suficiencia
  -> si insufficient_context: retorna datos faltantes sin generar borrador extenso
  -> construye prompt de sistema y mensajes
  -> llama proveedor IA mediante abstraccion
  -> normaliza JSON
  -> valida salida basica
  -> registra auditoria
  -> retorna borrador estructurado
```

Estados:

- `draft`: contexto suficiente y borrador generado.
- `partial`: borrador generado con advertencias o faltantes no bloqueantes.
- `insufficient_context`: no hay evidencia suficiente para redactar confiablemente.
- `failed`: error tecnico.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `executionId`.
- `requestId`.
- `usuarioId`.
- `agentName`.
- `agentVersion`.
- `contextRequestIds`.
- `contextStatusSolicitud`.
- `contextStatusHistorico`.
- `contextStatusSolicitante`.
- `sufficiencyStatus`.
- `draftStatus`.
- `sourceCount`.
- `unsupportedClaimsDetected`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- prompt completo si contiene datos sensibles.
- borrador completo en logs.
- fragmentos completos.
- payloads completos de tools.
- passwords.
- contenido documental.
- SQL sensible.
- connection strings.
- secretos.
- tokens.

## PRUEBAS OBLIGATORIAS

Unit tests:

- contexto solicitud `empty` -> `insufficient_context`.
- contexto solicitud `partial` -> `partial`.
- contexto historico no disponible -> continua si solicitud actual es suficiente.
- contexto solicitante con baja confianza -> solo advertencia, no hecho.
- respuesta del modelo no JSON -> error controlado o normalizacion fallida.
- salida con afirmacion sin fuente -> warning o invalidacion.
- no incluye historico como hecho del caso.
- no concluye juridicamente vulneracion.
- no inventa datos faltantes.

Pruebas focales obligatorias:

- ejecutar prueba focal de orquestacion del agente.
- ejecutar prueba focal de prompt builder.
- ejecutar prueba focal de evaluador de suficiencia.
- ejecutar prueba focal de normalizador de resultado.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- tutela salud con contexto solicitud e historico -> `partial` con advertencias.
- solicitud administrativa simple -> `draft`.
- solicitud sin documento principal -> `insufficient_context`.
- antecedente del mismo solicitante con confianza baja -> advertencia.
- historico similar pero tramite mal clasificado -> advertencia.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Orquestacion-RAG-Agente-Redactor-Respuesta.md`
- `Prompt-Sistema-Agente-Redactor-Respuesta.md`
- `Estados-Agente-Redactor-Respuesta.md`
- `Ejemplos-Salida-Agente-Redactor-Respuesta.md`

Debe incluir:

- prioridad de fuentes.
- reglas anti-alucinacion.
- estados.
- schema de salida.
- ejemplos de `draft`, `partial`, `insufficient_context`.
- limites de uso del historico y solicitante.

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

- El agente consume tools, no documentos fisicos.
- La salida es JSON estructurado.
- Toda afirmacion relevante tiene fuente o advertencia.
- El agente retorna `insufficient_context` cuando falta evidencia critica.
- El borrador exige revision humana.
- Pasan build, unit tests y E2E.

## ENTREGABLE FINAL

- Servicios de orquestacion.
- Prompt builder.
- Evaluador de suficiencia.
- Normalizador de resultado.
- Documentacion actualizada.
- Resultado de pruebas.
- Riesgos residuales.
