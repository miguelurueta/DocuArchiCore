# Prompt 01 - Diseno base y contratos del componente de contexto historico

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en aplicaciones de IA generativa, con conocimiento del ecosistema DocuArchiCore, DocuArchi.Api, MiApp.Services, MiApp.Repository, MiApp.DTOs, MiApp.Models y tests en DocuArchiCore/tests.

Debes trabajar como agente implementador enterprise: leer el contexto real del repo antes de editar, respetar patrones existentes, evitar refactors amplios, implementar solo el alcance solicitado y dejar pruebas/documentacion verificables.

## CONTEXTO

Se requiere construir un componente de contexto historico de respuestas para IA. Este componente no redacta respuestas y no ejecuta acciones transaccionales. Su responsabilidad es consolidar, indexar y entregar contexto historico de gestion de respuestas para que otros consumidores o agentes generadores puedan usarlo como evidencia.

Fuente principal:

- Tabla: `ra_respuesta_radicado`
- Volumen aproximado: 500.000 registros y creciendo.
- Campo `TRAMITE_DOCUMENTO`: agrupa por tipo de tramite, no identifica un caso unico.
- Campo `FECHA_RESPUESTA`: cuando es diferente de `NULL`, indica respuesta efectiva con documento de respuesta.
- Documento de respuesta: usar `ID_IMAGEN_RESPUESTA` y consultar el gabinete fijo `IMP03GESTIONTMP` por `ID`.

Funciones existentes a reutilizar:

- `SolicitaEstructuraRespuestaIdTarea`
- `SolicitaDocumentosAdjuntosRespuestaRadicado`
- `IReemplazoPdfDocumentLocationRepository.GetLocationByIdAsync(...)`
- `VisualizacionDocumentoService` solo como referencia arquitectonica de reglas de ubicacion. No debe usarse como contrato publico de extraccion, no debe devolver URL temporal al agente y no debe exponer bytes ni paths.
- `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)` para documentos relacionados a solicitud cuando aplique.

Documentos de referencia:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Exploracion-API-Contexto-Historico-Respuestas.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Diseno-Componente-Contexto-Historico-Respuestas-IA.md`

## OBJETIVO

Definir e implementar la base contractual del componente de contexto historico:

- DTOs de request/response.
- Nombres oficiales de servicios, repositorios y controller.
- Contrato API para consulta de contexto.
- Interfaces sin implementar logica pesada de extraccion ni worker.
- Validaciones base.
- Registro DI siguiendo patron del repo.

## RESTRICCIONES CRITICAS

- No implementar extraccion documental pesada en este prompt.
- No implementar worker/backfill en este prompt.
- No implementar busqueda semantica en este prompt. Si se disena a futuro, debe ser RAG hibrido gobernado: primero filtros estructurados/read model/permisos, despues recuperacion semantica acotada.
- No crear endpoints que devuelvan bytes o paths fisicos.
- No crear endpoints que devuelvan URL temporal de visualizacion como evidencia para IA.
- No permitir que `TRAMITE_DOCUMENTO` sea usado como identificador unico del caso.
- No ejecutar acciones transaccionales: no registrar respuestas, no cambiar estados, no adjuntar documentos, no enviar notificaciones.
- No SQL en controller.
- No repository directo desde controller.
- Usar `AppResponses<T>`.
- Usar `IClaimValidationService` para `defaulalias` y `usuarioid` si aplica.
- No duplicar logica ya existente.
- No registrar contenido sensible/documental en logs.
- No agregar dependencias nuevas salvo justificacion tecnica documentada.

## ESTRUCTURA AFECTADA

Revisar como minimo:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/`
- `MiApp.Models/Models/GestionCorrespondencia/`
- `DocuArchi.Api/Program.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/` si existe patron aplicable
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`

## RUTA ESPERADA DE NUEVAS PIEZAS

Rutas canonicas enterprise que deben quedar explicitamente respetadas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

Para este cambio, usar dominio/componente:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionRespuesta/AgentContext`
- `<Modulo>`: `RespuestaHistoricalContext`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextItemDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalDocumentContextDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalClassificationDto.cs`

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/IRespuestaHistoricalContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextService.cs`

Repository interface/base:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/IRespuestaHistoricalContextReadRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextReadRepository.cs`

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`

El controller debe cumplir:

- Decorar con `[ApiController]`.
- Decorar con `[Authorize]`.
- Usar `AppResponses<T>`.
- No SQL.
- No acceso directo a repositorios.
- Delegar a service/use case.
- Exponer Swagger/OpenAPI con request, response, codigos HTTP, contrato `AppResponses<T>` y ejemplos sanitizados.

DI:

- Crear extension modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs solo debe tener una llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.
- No registrar servicios internos directamente en `Program.cs`.

## FLUJO OFICIAL

```text
Controller
  -> valida claims y request
  -> Service
     -> valida reglas funcionales
     -> Repository/read model o respuesta parcial
     -> arma AppResponses<RespuestaHistoricalContextResponseDto>
```

Endpoint recomendado:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

Request conceptual:

```json
{
  "tramiteDocumento": "string",
  "radicado": "string",
  "idTareaWf": 0,
  "idRespuestaRadicado": 0,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

Reglas:

- Debe existir al menos uno: `tramiteDocumento`, `radicado`, `idTareaWf`, `idRespuestaRadicado`.
- Si solo llega `tramiteDocumento`, aplicar limites estrictos y advertir que es clasificador por tipo de tramite.
- `maxRespuestas` y `maxDocumentos` deben tener topes internos.
- `incluirUrlsTemporales` debe ser opcional y por defecto `false`.
- La respuesta debe incluir identificadores trazables: `requestId`, `sourceId`, `stableSourceId`, `fragmentId` cuando aplique, `warnings`, `limits` y cobertura de fuentes.
- El historico debe tratarse como referencia/precedente operativo, no como prueba del caso actual.

## OBSERVABILIDAD OBLIGATORIA

Logs estructurados:

- `requestId`
- `usuarioId`
- `defaultDbAlias`
- `durationMs`
- `errorCode`
- `metaStatus`
- filtros recibidos
- limites aplicados
- cantidad de respuestas retornadas
- cantidad de documentos/anexos retornados
- `contextStatus`
- duracion en ms

No loguear:

- texto extraido completo
- contenido documental
- paths fisicos
- connection strings
- tokens
- passwords
- SQL sensible

Errores:

- Usar el patron existente `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`.
- Aplicar `Sanitizacion` de mensajes antes de exponerlos.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage` en errores/metadata.

## PRUEBAS OBLIGATORIAS

Unit tests controller:

- claim `defaulalias` faltante -> `BadRequest`.
- request sin filtros -> `BadRequest`.
- `maxRespuestas` invalido -> `BadRequest`.
- service success -> `Ok`.
- service error -> `BadRequest`.

Unit tests service:

- valida request nulo.
- valida ausencia de identificadores.
- aplica limites por defecto.
- trata `tramiteDocumento` como clasificador, no identificador unico.
- retorna contexto vacio con `success=true` y `message="Sin resultados"` cuando no hay datos.

Repository tests/mocks:

- no ejecutar SQL concatenado.
- usar `IDapperCrudEngine` / `QueryOptions`.

Pruebas de impacto obligatorias:

- Ejecutar `dotnet build` del proyecto/solucion impactada.
- Ejecutar pruebas unitarias nuevas y existentes relacionadas.
- Ejecutar prueba focal del controller/service/repository creado.
- Si algun test existente falla por causa no relacionada, reportarlo con evidencia y no ocultarlo.

## E2E

Crear o extender pruebas en:

- `DocuArchiCore/Tools/e2e-agent/`

Escenarios minimos:

- request invalido sin filtros.
- request con `idTareaWf`.
- request con solo `tramiteDocumento` debe retornar advertencia/limite aplicado.
- respuesta exitosa con `contextStatus`.

## DOCUMENTACION TECNICA OBLIGATORIA

Actualizar/crear:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-XXX-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Integracion-Frontend-Contexto-Historico.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Arquitectura-Contexto-Historico.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Pruebas-Contexto-Historico.md`

Debe incluir:

- endpoint oficial.
- request/response.
- Swagger/OpenAPI.
- codigos HTTP.
- significado de `contextStatus`.
- reglas de `TRAMITE_DOCUMENTO`.
- limites.
- seguridad.
- ejemplos de tool calling.
- funciones, parametros, retorno y errores.
- diagramas Mermaid o representacion renderizable.

Si esta tarea se interpreta como fix, correccion, actualizacion, deuda tecnica o refactor:

- ubicar documentacion existente.
- actualizar documentacion existente.
- solicitar ruta al usuario si no se encuentra la documentacion canonica.

## CRITERIOS DE ACEPTACION

- Existe contrato API base para consultar contexto historico de respuestas.
- El componente no genera respuestas y no ejecuta acciones transaccionales.
- El controller queda en la ruta canonica indicada y usa `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- El controller no contiene SQL ni acceso directo a repositorios.
- El service aplica validaciones y limites de consulta.
- `TRAMITE_DOCUMENTO` se trata como clasificador por tipo de tramite, no como identificador unico.
- No se devuelven bytes documentales ni paths fisicos.
- No se devuelven URLs temporales como mecanismo de contexto para IA.
- La respuesta incluye `contextStatus`, metadata de limites y advertencias cuando aplique.
- La respuesta incluye fuentes trazables con `stableSourceId` y `fragmentId` cuando exista fragmentacion.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Los logs no exponen tokens, passwords, connection strings, contenido documental ni SQL sensible.
- DI queda en extension modular y `Program.cs` solo invoca `builder.Services.Add<Modulo>(builder.Configuration)`.
- Se actualiza documentacion tecnica obligatoria, contratos API y diagramas.
- Pasan build, unit tests, pruebas focales y E2E definidos.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Resumen de contrato API.
- Resumen de validaciones y limites.
- Resultado de `dotnet build`.
- Resultado de pruebas unitarias, focales y E2E.
- Ruta de documentacion tecnica actualizada.
- Riesgos residuales y decisiones pendientes.
