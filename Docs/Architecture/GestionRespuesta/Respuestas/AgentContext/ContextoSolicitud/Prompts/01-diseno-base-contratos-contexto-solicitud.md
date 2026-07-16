# Prompt 01 - Diseno base y contratos del contexto documental de solicitud

## ROL ESPERADO

Actua como arquitecto senior .NET/C# y especialista en aplicaciones de IA generativa con conocimiento de DocuArchiCore, DocuArchi.Api, MiApp.Services, MiApp.Repository, MiApp.DTOs, MiApp.Models y pruebas en DocuArchiCore/tests.

Debes implementar solo la base contractual del componente `SolicitudDocumentalContext`, respetando patrones existentes, sin refactors amplios y sin duplicar funciones documentales ya existentes.

## CONTEXTO

Se necesita una API que entregue contexto documental de una solicitud actual para consumo por tool-calling. El componente no redacta respuestas, no ejecuta acciones transaccionales y no modifica documentos ni estados.

Funcion existente obligatoria a reutilizar:

```text
ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
```

Documento de referencia:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md
```

## OBJETIVO

Crear la base contractual:

- DTOs request/response.
- controller.
- service.
- adapter/repository si hace falta.
- contrato tool-calling estable.
- validaciones base.
- DI modular.

Endpoint oficial:

```http
POST api/GestionCorrespondencia/solicitudes/contexto-documental
```

Tool name:

```text
get_solicitud_document_context
```

## RESTRICCIONES CRITICAS

- No generar respuestas con IA.
- No ejecutar acciones transaccionales.
- No modificar documentos ni estados.
- No duplicar la consulta de documentos relacionados.
- No leer documentos fisicos masivamente dentro del endpoint online.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver texto completo sin limites.
- No exponer secretos, tokens, passwords, connection strings ni SQL sensible.
- No introducir Entity Framework.
- No agregar dependencias nuevas sin justificacion documentada.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`
- `<Modulo>`: `SolicitudDocumentalContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentFragmentDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentContextLimitsDto.cs`

Service:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`

Repository adapter, solo si es necesario:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs`
- Program.cs solo debe invocar `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Reutilizar `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)`.
- No invocar `SolicitaDocumentosRelacionadosAsync(...)` solo con `radicado`, `idTareaWf` o `idSolicitud`.
- Implementar un adapter de dominio que resuelva antes los parametros reales requeridos por el repositorio legacy:
  - `NombreGabinete`.
  - `CampoRadicado`: `RADICADO` o `ENLASE`.
  - `Radicado` efectivo.
  - paginacion.
  - filtros estructurados.
- Construir el `ListaDocumentosRadicadosTreeQueryRequestDto` desde ese adapter y mapear la salida legacy al contrato AgentContext.
- Si se crea adapter, usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
SolicitudDocumentalContextController
  -> valida [Authorize]
  -> valida claims defaulalias/usuarioid
  -> valida request
  -> SolicitudDocumentalContextService
     -> resuelve gabinete/campo/radicado efectivo mediante adapter de dominio
     -> llama funcion existente de documentos relacionados
     -> aplica limites
     -> consulta contexto persistido si existe
     -> retorna metadata/resumen/fragmentos seguros
  -> AppResponses<SolicitudDocumentalContextResponseDto>
```

El controller debe:

- usar `[ApiController]`.
- usar `[Authorize]`.
- retornar `AppResponses<T>`.
- exponer Swagger/OpenAPI con request, response, codigos HTTP y ejemplos sanitizados.
- no contener SQL.
- no acceder directo a repositorios.
- delegar a service/use case.

## CONTRATO TOOL-CALLING OBLIGATORIO

El response debe ser estable y apto para RAG. Debe incluir como minimo:

- `requestId`.
- `contextStatus`: `ready`, `partial`, `empty`, `failed` o `stale`.
- `documents`.
- `documents[].stableSourceId`.
- `documents[].fragments[].fragmentId` cuando existan fragmentos.
- `missingData`.
- `warnings`.
- `limits`.
- `sourceCoverage`.

Reglas:

- `stableSourceId` debe ser deterministico, por ejemplo `solicitud:{gabinete}:{idDocumento}`.
- `fragmentId` debe derivarse del `stableSourceId`, por ejemplo `solicitud:{gabinete}:{idDocumento}:{sequence}`.
- El contexto de solicitud es fuente factual primaria del caso actual.
- No concluir juridicamente que hubo vulneracion.
- No inventar datos medicos, fechas, nombres de anexos, funcionarios ni actuaciones no soportadas por fragmentos.
- El agente redactor debe poder citar cada afirmacion relevante con `stableSourceId` y `fragmentId`.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs estructurados:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `documentsFound`.
- `documentsReturned`.
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.
- bytes.
- paths fisicos.
- texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador.
- success `ready`.
- success `partial`.
- success `empty`.
- error service.

Unit tests service:

- valida request nulo.
- valida ausencia de identificador.
- llama funcion existente de documentos relacionados.
- aplica limites.
- no devuelve bytes.
- no devuelve paths fisicos.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal controller/service/repository.
- reportar fallos no relacionados con evidencia.

## E2E

Crear o extender en:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitud con documentos relacionados.
- solicitud sin documentos.
- request invalido.
- respuesta `partial`.
- validacion de contrato tool-calling.
- validacion de seguridad sin bytes ni paths fisicos.

## DOCUMENTACION TECNICA OBLIGATORIA

Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra la documentacion canonica.

Crear/actualizar:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/API-Contexto-Documental-Solicitud.md`

Debe incluir endpoint, Swagger/OpenAPI, request/response, funciones, parametros, retorno, errores y ejemplos tool-calling.

## CRITERIOS DE ACEPTACION

- Existe contrato API para `POST api/GestionCorrespondencia/solicitudes/contexto-documental`.
- La API reutiliza la funcion existente de documentos relacionados.
- El contrato es apto para tool-calling.
- El controller usa `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- No hay SQL ni acceso directo a repositorios en controller.
- No se devuelven bytes ni paths fisicos.
- Los errores usan `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Sanitizacion`, `requestId`, `Code` y `UserMessage`.
- La observabilidad incluye `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato request/response.
- Resultado de build.
- Resultado de pruebas.
- Ruta de documentacion.
- Riesgos residuales.
