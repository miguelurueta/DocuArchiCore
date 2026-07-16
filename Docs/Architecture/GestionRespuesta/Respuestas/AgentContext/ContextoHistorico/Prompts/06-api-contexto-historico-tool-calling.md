# Prompt 06 - API de contexto historico para consumo por tool calling

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en diseno de tools para agentes de IA generativa. Debes crear una API estable, acotada, segura y trazable.

## CONTEXTO

El componente de contexto historico ya debe contar con read model o repositories base. La API online no debe hacer lectura masiva ni extraccion documental. Debe consumir contexto preparado.

El componente no formula respuestas. Solo entrega contexto historico y evidencia.

Esta API es de consulta para tool-calling. No construye, reindexa, reconcilia ni reintenta contexto historico. Las operaciones de construccion pertenecen a APIs administrativas internas definidas en `09-api-operativa-indexacion-contexto-historico.md`.

## OBJETIVO

Implementar endpoint:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

Debe retornar `AppResponses<RespuestaHistoricalContextResponseDto>`.

## RESTRICCIONES CRITICAS

- No leer documentos fisicos en la request.
- No OCR online.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver URLs temporales de visualizacion como contexto para IA.
- No ejecutar acciones transaccionales.
- No iniciar backfill, reindexacion, reconciliacion ni reintentos.
- No usar `TRAMITE_DOCUMENTO` como identificador unico.
- No superar limites de respuesta.
- No incluir contenido sensible innecesario.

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

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`
- Debe usar `[ApiController]`.
- Debe usar `[Authorize]`.
- Debe retornar `AppResponses<T>`.
- Debe tener Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados.
- No SQL.
- No acceso directo a repositorios.
- Delegar a service/use case.
- No debe invocar servicios de backfill, incremental, reconciliacion ni reintentos.

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextService.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/`
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## FLUJO OFICIAL

```text
Controller
  -> valida defaulalias
  -> valida usuarioid
  -> valida request
  -> Service
     -> consulta read model
     -> aplica limites
     -> agrega clasificacion/advertencias
     -> retorna contexto
```

## CONTRATO TOOL CALLING

La respuesta debe ser deterministica y estructurada:

- `requestId`.
- `contextStatus`: `ready`, `partial`, `empty`, `stale`.
- `clasificacion.posibleMalaClasificacion`.
- `fuentes[]` con IDs estables: `sourceId`, `stableSourceId`, `fragmentId` cuando aplique.
- `respuestas[]` con metadata.
- `documentos[]` con resumen/fragmentos si existen.
- `datosFaltantes[]`.
- `warnings[]`.
- `limits`.
- `sourceCoverage` o equivalente para indicar si el contexto fue usado, truncado o si existen afirmaciones sin soporte.

Regla de consumo:

El contexto historico es referencia institucional/precedente operativo. No prueba los hechos del caso actual y no debe usarse como unica fuente para afirmaciones facticas del borrador.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`
- `usuarioId`
- `durationMs`
- `errorCode`
- `metaStatus`
- filtros
- contexto retornado
- `contextStatus`
- conteos

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- bytes.
- paths fisicos.
- texto extraido completo.

Auditoria opcional:

- registrar uso de contexto en `ra_context_history_context_events`.

## PRUEBAS OBLIGATORIAS

Controller:

- claim faltante.
- request invalido.
- success ready.
- success partial.
- empty.
- service error.

Service:

- aplica limites.
- marca `partial` si hay documentos pendientes.
- marca posible mala clasificacion si repository lo indica.
- no retorna texto si `incluirFragmentos=false`.
- no retorna URLs si `incluirUrlsTemporales=false`.
- retorna `stableSourceId` y `fragmentId` cuando existan fragmentos.
- incluye advertencia de uso del historico como referencia, no prueba del caso actual.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias relacionadas.
- Ejecutar prueba focal del controller/service/repository.
- Ejecutar prueba focal de repositorios con `DapperCrudEngine` y `QueryOptions`.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia.

## E2E

En `Tools/e2e-agent`:

- simular read model con contexto listo.
- llamar tool/API.
- verificar schema estable.
- verificar que no hay bytes ni paths.
- verificar que no hay URLs temporales por defecto.
- verificar trazabilidad por `stableSourceId`/`fragmentId`.
- verificar caso partial.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md`

Incluir:

- endpoint.
- Swagger/OpenAPI.
- codigos HTTP.
- auth/claims.
- request/response completo.
- ejemplos.
- reglas de limites.
- significado de estados.
- advertencias de mala clasificacion.
- funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION

- Existe endpoint `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- El endpoint retorna `AppResponses<RespuestaHistoricalContextResponseDto>`.
- El controller usa `[ApiController]`, `[Authorize]`, Swagger/OpenAPI y ejemplos sanitizados.
- El controller no contiene SQL ni acceso directo a repositorios.
- El service valida `defaulalias`, `usuarioid`, request y limites.
- La API no lee documentos fisicos durante la request.
- La API no ejecuta OCR online.
- La API no devuelve bytes ni paths fisicos.
- La API no devuelve URLs temporales como evidencia para IA por defecto.
- La API no ejecuta acciones transaccionales.
- `TRAMITE_DOCUMENTO` se trata como clasificador por tipo de tramite, no como identificador unico.
- La respuesta incluye `contextStatus`, fuentes estables, respuestas, documentos, datos faltantes y advertencias.
- La respuesta permite auditar fuente y fragmento usados por tool-calling.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas quedan parametrizadas y no se introduce Entity Framework.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Contrato final de request/response.
- Ejemplos de tool calling.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales.
