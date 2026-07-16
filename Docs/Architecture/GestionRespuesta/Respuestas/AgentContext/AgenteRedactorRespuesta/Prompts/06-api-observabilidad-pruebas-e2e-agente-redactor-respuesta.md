# Prompt 06 - API, observabilidad, pruebas E2E y documentacion del agente redactor

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en APIs enterprise, seguridad, Swagger/OpenAPI, observabilidad, pruebas automatizadas, E2E y documentacion tecnica mantenible.

## CONTEXTO

El `AgenteRedactorRespuesta` expone un endpoint para generar borradores revisables. Debe integrarse con patrones enterprise existentes: `[ApiController]`, `[Authorize]`, `AppResponses<T>`, errores estandarizados, logs estructurados y documentacion tecnica.

## OBJETIVO

Implementar la capa API y pruebas integrales:

- controller.
- Swagger/OpenAPI.
- respuestas `AppResponses<T>`.
- errores sanitizados.
- observabilidad.
- pruebas unitarias.
- pruebas focales.
- E2E.
- documentacion tecnica actualizada.

## RESTRICCIONES CRITICAS

- No SQL en controller.
- No repositorio directo en controller.
- No devolver payloads sensibles.
- No exponer stack traces.
- No exponer prompts internos completos.
- No devolver bytes, paths ni URLs temporales.
- No permitir acceso sin `[Authorize]`.
- No omitir validacion de claims.
- No ejecutar acciones transaccionales.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `DocuArchi.Api/Controllers/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/`
- `Tools/e2e-agent/`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `AgenteRedactorRespuestaController.cs`

DI:

- `AgenteRedactorRespuestaServiceCollectionExtensions.cs`
- debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

Tests:

- ubicar siguiendo convenciones existentes en `DocuArchiCore/tests`.
- crear pruebas focales por controller, service, generation, validation y repositories si aplican.

## REPOSITORIOS

- No se usan desde controller.
- Si la API registra auditoria, hacerlo por services.
- Toda consulta mediante repositorios parametrizados.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador
  -> [Authorize]
  -> valida defaulalias
  -> valida usuarioid
  -> valida body
  -> AgenteRedactorRespuestaService.GenerateDraftAsync
  -> AppResponses<GenerateResponseDraftResponseDto>
```

Errores:

- usar `ErrorCatalog`.
- usar `ErrorDescriptor`.
- usar `ErrorResponseFactory`.
- usar `Sanitizacion`.
- incluir `requestId`, `Code`, `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Campos:

- `requestId`.
- `executionId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `agentName`.
- `agentVersion`.
- `draftStatus`.
- `validationStatus`.
- `toolCallsCount`.
- `documentsUsed`.
- `historicalResponsesUsed`.
- `solicitanteItemsUsed`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

Metricas recomendadas:

- total solicitudes de borrador.
- borradores `draft`.
- borradores `partial`.
- respuestas `insufficient_context`.
- fallos tecnicos.
- latencia por tool.
- latencia total.
- hallazgos de validacion por tipo.

No loguear:

- borrador completo.
- fragmentos completos.
- documentos completos.
- prompts completos.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- secretos.
- tokens.
- paths.
- bytes.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Controller:

- sin authorize/claims -> error.
- request nulo -> error.
- request sin identificador -> error.
- service retorna `draft`.
- service retorna `partial`.
- service retorna `insufficient_context`.
- service lanza error -> respuesta sanitizada.

Service:

- llama orquestador.
- registra auditoria.
- aplica limites.
- respeta flags de contexto.
- no ejecuta acciones transaccionales.

Generation:

- salida JSON valida.
- salida no JSON controlada.
- fuentes obligatorias.
- advertencias cuando contexto parcial.

Validation:

- claims soportados.
- claims no soportados.
- fuente faltante.
- historico mal usado.

Security:

- no bytes.
- no paths.
- no URLs temporales.
- no secretos en logs.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal controller/service/repository.
- ejecutar E2E cuando aplique.

## E2E

Ruta:

```text
Tools/e2e-agent/
```

Escenarios minimos:

1. Solicitud con contexto completo:
   - retorna `draft`.
   - incluye `fundamento`.
   - incluye `contextRequestIds`.
   - validacion `valid` o `warning` justificada.

2. Solicitud con contexto parcial:
   - retorna `partial`.
   - incluye `advertencias`.
   - incluye `datosFaltantes`.

3. Solicitud sin evidencia:
   - retorna `insufficient_context`.
   - no inventa borrador extenso.

4. Historico disponible:
   - se usa como tono/patron.
   - no se usa como hecho actual.

5. Antecedente mismo solicitante:
   - incluye `relationshipReason`.
   - respeta confianza.
   - no asume mismos hechos.

6. Seguridad:
   - no paths.
   - no bytes.
   - no URLs temporales.
   - no secretos.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `API-Agente-Redactor-Respuesta.md`
- `Contrato-Borrador-Respuesta.md`
- `Configuracion-Agente-Redactor-Respuesta.md`
- `Orquestacion-RAG-Agente-Redactor-Respuesta.md`
- `Validacion-Borrador-Contra-Fuentes.md`
- `Persistencia-Auditoria-Agente-Redactor-Respuesta.md`
- `Pruebas-E2E-Agente-Redactor-Respuesta.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Cada documento debe incluir, segun aplique:

- endpoint.
- request/response.
- funciones.
- parametros.
- retorno.
- errores.
- observabilidad.
- pruebas.
- riesgos.
- ejemplos sanitizados.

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

- Endpoint oficial implementado.
- API documentada con Swagger/OpenAPI.
- Errores estandarizados y sanitizados.
- Logs estructurados sin datos sensibles.
- E2E cubre `draft`, `partial`, `insufficient_context` y seguridad.
- Documentacion tecnica actualizada.
- Pasan build, unit tests y pruebas focales.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato API final.
- Evidencia de build.
- Evidencia de unit tests.
- Evidencia E2E.
- Documentacion actualizada.
- Riesgos residuales.
