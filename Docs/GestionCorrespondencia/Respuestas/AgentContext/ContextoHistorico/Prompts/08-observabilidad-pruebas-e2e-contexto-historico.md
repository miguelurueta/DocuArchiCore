# Prompt 08 - Observabilidad, pruebas y E2E del contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en calidad, observabilidad, pruebas automatizadas y validacion E2E de componentes para IA generativa.

## CONTEXTO

El componente de contexto historico sera usado por agentes o consumidores mediante tool calling. Debe ser trazable, medible y testeable. Como no formula respuestas, la calidad se mide por completitud, estabilidad del contrato, seguridad y latencia.

## OBJETIVO

Implementar/validar estrategia completa de observabilidad y pruebas:

- unit tests;
- integration tests;
- E2E en `Tools/e2e-agent`;
- logs y metricas;
- evidencia documentada.

## RESTRICCIONES CRITICAS

- No usar datos sensibles reales en tests.
- No exponer contenido documental en logs.
- No depender de servicios externos no controlados.
- No hacer sleeps largos.
- No crear E2E fragil.
- Si una prueba requiere BD real, documentar prerequisitos.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise que deben respetarse:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionRespuesta/AgentContext`

Contrato API que las pruebas deben verificar:

- Controller en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`.
- `[ApiController]`.
- `[Authorize]`.
- `AppResponses<T>`.
- Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados.
- No SQL.
- No acceso directo a repositorios.
- Delegar a service/use case.

Repository:

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Eventos/logs por componente:

Backfill:

- `batchId`
- rango procesado
- total leidos/indexados/error
- `durationMs`
- `errorCode`
- `metaStatus`

Incremental:

- checkpoint anterior/nuevo
- modo de deteccion
- lag
- errores
- `durationMs`
- `errorCode`
- `metaStatus`

Extraccion:

- documento
- extension
- estado
- fragmentos
- `durationMs`
- `errorCode`
- `metaStatus`

API:

- requestId
- usuarioId
- filtros
- contextStatus
- conteos
- `durationMs`
- `errorCode`
- `metaStatus`

Prohibido loguear:

- texto documental completo.
- contenido documental.
- bytes.
- paths fisicos.
- tokens.
- passwords.
- connection strings.
- SQL sensible.

## PRUEBAS OBLIGATORIAS

Unit tests por capa:

- Controller.
- Service.
- Repository.
- Backfill.
- Incremental.
- Extractor.

Integration tests:

- SQL/read model.
- QueryOptions.
- upsert/consulta.
- DapperCrudEngine.

Casos minimos:

- contexto ready.
- contexto partial.
- contexto empty.
- mala clasificacion posible.
- documento pendiente.
- documento fallido.
- anexo presente.
- respuesta sin `FECHA_RESPUESTA`.
- respuesta con `FECHA_RESPUESTA`.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar unit tests.
- Ejecutar prueba focal del controller/service/repository/backfill/incremental/extractor segun alcance.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

Ruta:

```text
DocuArchiCore/Tools/e2e-agent/
```

Escenarios:

1. Backfill + API:
   - carga dataset simulado.
   - ejecuta backfill.
   - consulta contexto.
   - valida schema.

2. Incremental:
   - agrega nueva respuesta.
   - ejecuta incremental.
   - valida que aparece en contexto.

3. Seguridad:
   - confirma que no hay paths fisicos ni bytes.

4. Clasificacion:
   - caso con `TRAMITE_DOCUMENTO` posiblemente incorrecto.
   - valida advertencia.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Crear:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/GestionCorrespondencia/Respuestas/AgentContext/ContextoHistorico/Pruebas-E2E-Observabilidad-Contexto-Historico.md`

Debe incluir:

- matriz de pruebas.
- comandos ejecutados.
- evidencia.
- riesgos residuales.
- prerequisitos.
- Swagger/OpenAPI esperado.
- funciones, parametros, retorno y errores.
- resultados de build, unit, focal y E2E.

## CRITERIOS DE ACEPTACION

- Existe estrategia completa de observabilidad y pruebas para contexto historico.
- Los logs incluyen `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus` cuando aplique.
- Los logs de backfill, incremental, extraccion y API tienen campos estables y trazables.
- Los logs no exponen texto documental completo, contenido documental, bytes, paths fisicos, tokens, passwords, connection strings ni SQL sensible.
- Las pruebas verifican contrato API con `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- Las pruebas verifican que el controller no contiene SQL, no accede directo a repositorios y delega a service/use case.
- Las pruebas verifican errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- Las pruebas de repository cubren `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Existen unit tests, integration tests y E2E en `Tools/e2e-agent`.
- Los escenarios E2E cubren backfill + API, incremental, seguridad y clasificacion.
- La documentacion tecnica canonica queda actualizada.
- Pasan build, unit tests, pruebas focales y E2E o se reportan fallos no relacionados con evidencia.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Matriz de pruebas.
- Evidencia de logs/observabilidad.
- Resultado de `dotnet build`.
- Resultado de unit tests, pruebas focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.
