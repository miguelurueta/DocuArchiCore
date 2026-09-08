## Context

- Jira issue key: SCRUM-294
- Jira summary: AGENTE-RESP-CONTEXT-HISTORY-API-TOOL-CALLING
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-294

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 06 - API de contexto histórico para consumo por tool calling ROL ESPERADO Actúa como arquitecto senior .NET/C# y especialista en diseño de tools para agentes de IA generativa. Debes completar, validar y endurecer una API estable, acotada, segura, trazable y compatible con el código existente. CONTEXTO REAL DEL REPOSITORIO Este cambio no parte de cero . Ya existen componentes implementados para contexto histórico de respuestas: Controller existente: DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs Service existente: MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/IRespuestaHistoricalContextService.cs DTOs existentes: MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextRequestDto.cs MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextItemDto.cs MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentContextDto.cs DTOs relacionados del mismo folder. Repository existente: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs DI existente: DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs Endpoint administrativo separado ya definido por Prompt 09: api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/* Este prompt debe reutilizar, completar y endurecer esos componentes. No crear servicios, controllers, DTOs ni repositorios paralelos con nombres o rutas alternativas si ya existe equivalente. OBJETIVO Validar, completar y endurecer el endpoint existente: POST api/GestionCorrespondencia/respuestas/contexto-historico

Debe retornar:

AppResponses<RespuestaHistoricalContextResponseDto>

La API es de consulta para tool-calling.
No construye, reindexa, reconcilia, reintenta ni procesa contexto histórico.
Solo entrega contexto histórico preparado, evidencia estructurada, trazabilidad y advertencias.

Las operaciones de construcción pertenecen exclusivamente a las APIs administrativas internas definidas en:

Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/09-api-operativa-indexacion-contexto-historico.md

## PRINCIPIO DE COMPATIBILIDAD

Antes de modificar código:

1. Ubicar los archivos existentes.
2. Revisar contratos, tests y DI existentes.
3. Reutilizar clases actuales.
4. Evitar duplicar componentes.
5. Mantener compatibilidad con consumidores existentes salvo justificación documentada.
6. Si ya existe una capacidad parcial, completarla en el archivo existente.
7. Si el prompt pide algo que ya existe con otro nombre/ruta compatible, extender lo existente y documentar la equivalencia.

## RESTRICCIONES CRÍTICAS

- No leer documentos físicos durante la request.
- No OCR online.
- No conversión Office/PDF online.
- No extracción documental online.
- No devolver bytes.
- No devolver paths físicos.
- No devolver URLs temporales de visualización como contexto para IA por defecto.
- No ejecutar acciones transaccionales.
- No iniciar backfill.
- No iniciar reindexación.
- No iniciar reconciliación.
- No iniciar reintentos.
- No llamar servicios administrativos de indexación.
- No usar TRAMITE_DOCUMENTO como identificador único.
- No superar límites de respuesta.
- No incluir contenido sensible innecesario.
- No introducir Entity Framework.
- No poner SQL en controller.
- No acceder a repositorios desde controller.
- No duplicar controller/service/repository/DTO si ya existe equivalente.

## ESTRUCTURA CANÓNICA A RESPETAR

Dominio:

GestionCorrespondencia

Componente:

GestionRespuesta/AgentContext/ContextoHistorico

Controller:

DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs

Service existente a completar:

MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs

Interface existente:

MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/IRespuestaHistoricalContextService.cs

DTOs existentes a extender si hace falta:

MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/

Models existentes:

MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/

Repository existente a completar:

MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs

DI existente:

DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs

E2E:

Tools/e2e-agent/

Documentación canónica existente:

Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/

## CONTROLLER

Archivo:

DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs

Debe:

- Usar [ApiController].
- Usar [Authorize].
- Exponer POST api/GestionCorrespondencia/respuestas/contexto-historico.
- Retornar AppResponses<RespuestaHistoricalContextResponseDto>.
- Validar claim defaulalias.
- Validar claim usuarioid.
- Validar que usuarioid sea numérico y mayor a cero.
- Generar o propagar requestId, preferiblemente desde header X-Request-Id o HttpContext.TraceIdentifier.
- Delegar lógica al service/use case.
- No contener SQL.
- No acceder directamente a repositorios.
- No invocar servicios de backfill, incremental, reconciliación, extracción documental, OCR, Office ni reintentos.
- Tener Swagger/OpenAPI con:
    - request.
    - response.
    - códigos HTTP.
    - ejemplos sanitizados.
    - advertencias de uso.

- Mapear errores funcionales a AppResponses<T> con requestId, Code y UserMessage.

Si ya existen atributos ProducesResponseType, completarlos con ejemplos Swagger/OpenAPI siguiendo el patrón local del proyecto.

## SERVICE

Archivo existente:

MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs

Debe:

- Reutilizar IRespuestaHistoricalContextService.
- Validar:
    - defaultDbAlias.
    - usuarioId > 0.
    - request.
    - filtros mínimos.
    - límites.

- Consultar únicamente read model preparado.
- Aplicar límites internos.
- Aplicar límites más estrictos cuando el único filtro sea TramiteDocumento.
- Tratar TRAMITE_DOCUMENTO como clasificador de tipo de trámite, no como identificador único.
- Agregar clasificación y advertencias.
- Calcular contextStatus:
    - ready
    - partial
    - empty
    - stale

- No retornar failed como estado público salvo que el contrato existente lo exija; si existe hoy, documentar compatibilidad y evaluar si debe mapearse a partial o error funcional.
- Respetar IncluirFragmentos.
- Respetar IncluirResumen.
- Respetar IncluirUrlsTemporales=false por defecto.
- Garantizar que no se devuelvan URLs temporales, bytes ni paths físicos.
- Incluir advertencia fija:
    - El contexto histórico es referencia institucional/precedente operativo.
    - No prueba los hechos del caso actual.
    - No debe usarse como única fuente para afirmaciones fácticas del borrador.

- No llamar servicios administrativos.
- No ejecutar acciones transaccionales.
- No leer documentos físicos.
- No ejecutar OCR.
- No extraer texto online.

## DTO REQUEST

Archivo existente:

MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextRequestDto.cs

Debe soportar, como mínimo:

public sealed class RespuestaHistoricalContextRequestDto
{
    public string? TramiteDocumento { get; set; }
    public string? Radicado { get; set; }
    public long? IdTareaWf { get; set; }
    public long? IdRespuestaRadicado { get; set; }
    public int? MaxRespuestas { get; set; }
    public int? MaxDocumentos { get; set; }
    public bool IncluirResumen { get; set; } = true;
    public bool IncluirFragmentos { get; set; } = true;
    public bool IncluirUrlsTemporales { get; set; } = false;
    public string? Modo { get; set; } = "contexto";
}

Si se agregan campos, deben ser compatibles hacia atrás.

## DTO RESPONSE

Archivo existente:

MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs

La respuesta debe ser determinística, estructurada y estable para tool-calling.

Debe incluir:

- requestId.
- contextStatus.
- clasificacion.posibleMalaClasificacion.
- fuentes[] o equivalente explícito documentado.
- respuestas[].
- documentos[].
- datosFaltantes[].
- warnings[].
- limits.
- sourceCoverage.

### Requisito sobre fuentes[]

Actualmente pueden existir respuestas[] y documentos[] con SourceId/StableSourceId.

Debes hacer una de estas dos opciones:

#### Opción A - Preferida

Agregar una colección top-level:

public List<RespuestaHistoricalSourceDto> Fuentes { get; set; } = [];

Con elementos que permitan trazabilidad estable:

public sealed class RespuestaHistoricalSourceDto
{
    public string SourceId { get; set; } = string.Empty;
    public string StableSourceId { get; set; } = string.Empty;
    public string? FragmentId { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public long? IdRespuestaRadicado { get; set; }
    public long? IdDocumento { get; set; }
    public string Usage { get; set; } = "reference";
    public bool Truncated { get; set; }
}

#### Opción B - Compatible

Si no se agrega fuentes[], documentar formalmente que:

- respuestas[] representa fuentes de respuesta.
- documentos[] representa fuentes documentales.
- sourceId, stableSourceId y fragmentId dentro de esas colecciones son el equivalente funcional de fuentes[].

Esta opción solo es válida si las pruebas validan trazabilidad equivalente.

## TRAZABILIDAD DE FUENTES

Toda fuente retornada debe tener IDs estables:

- sourceId.
- stableSourceId cuando aplique.
- fragmentId cuando aplique.

Reglas:

- sourceId puede ser interno por respuesta/documento.
- stableSourceId debe ser estable entre consultas para la misma fuente.
- fragmentId debe existir cuando se devuelvan fragmentos.
- Si los fragmentos actuales son List<string>, evaluar migrar a objetos estructurados sin romper compatibilidad:

public sealed class RespuestaHistoricalFragmentDto
{
    public string FragmentId { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int? PageNumber { get; set; }
    public decimal? Score { get; set; }
}

Si por compatibilidad se conserva List<string>, debe existir otra forma verificable de asociar fragmentos a fragmentId.

## SOURCE COVERAGE

sourceCoverage debe indicar, como mínimo:

- respuestas encontradas.
- documentos encontrados.
- documentos pendientes.
- documentos fallidos si aplica.
- si se usó solo read model.
- si hubo truncamiento.
- si existen afirmaciones/contexto sin soporte suficiente.
- si fragmentos fueron omitidos por IncluirFragmentos=false.
- si resumen fue omitido por IncluirResumen=false.

Ejemplo conceptual:

{
  "respuestasEncontradas": 2,
  "documentosEncontrados": 3,
  "documentosPendientes": 1,
  "documentosFallidos": 0,
  "usaSoloReadModel": true,
  "truncated": false,
  "fragmentosOmitidos": false,
  "resumenOmitido": false,
  "afirmacionesSinSoporte": false
}

## REPOSITORY

Archivo existente:

MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs

Debe:

- Usar IDapperCrudEngine.
- Usar DapperCrudEngine.
- Usar QueryOptions.
- Consultar únicamente read models preparados.
- No introducir Entity Framework.
- No leer documentos físicos.
- No devolver paths físicos.
- No devolver URLs temporales.
- No devolver bytes.
- No hacer OCR.
- No extraer contenido documental online.
- Mantener consultas parametrizadas.

### Punto obligatorio a revisar

Actualmente puede existir una condición tipo:

AND id_respuesta_radicado IN (...)

construida vía RawConditions.

Debe corregirse o justificarse técnicamente.

Preferido:

- Usar MultiValueFilters, RawParameters o mecanismo equivalente de QueryOptions para parametrizar el IN.
- Si DapperCrudEngine no soporta IN parametrizado de forma segura, implementar una mejora acotada y probada en QueryOptions/repository sin romper consumidores.

No aceptar concatenación de valores provenientes del request.
Aunque los IDs se filtren como long, el criterio de aceptación exige parametrización.

## ERRORES

Usar los componentes existentes del módulo:

RespuestaHistoricalContextErrorCatalog
RespuestaHistoricalContextErrorDescriptor
RespuestaHistoricalContextErrorResponseFactory

Deben cumplir el espíritu de:

- ErrorCatalog.
- ErrorDescriptor.
- ErrorResponseFactory.
- Sanitización.

Todo error funcional debe incluir:

- requestId.
- Code.
- UserMessage.
- meta.Status.

La sanitización debe evitar exponer:

- tokens.
- passwords.
- connection strings.
- SQL sensible.
- paths físicos.
- bytes.
- texto documental completo.
- detalles internos innecesarios.

## FLUJO OFICIAL

Controller
  -> valida defaulalias
  -> valida usuarioid
  -> valida requestId
  -> valida shape básico del request si aplica
  -> Service
     -> valida defaultDbAlias
     -> valida usuarioId
     -> valida request
     -> normaliza filtros
     -> aplica limites
     -> consulta read model
     -> consulta documentos preparados si aplica
     -> agrega clasificacion
     -> agrega fuentes/trazabilidad
     -> agrega advertencias
     -> retorna contexto

## CONTRATO TOOL CALLING

La respuesta debe ser apta para consumo por tool-calling:

- determinística.
- estructurada.
- estable.
- sin contenido operativo peligroso.
- sin datos físicos del storage.
- sin URLs temporales por defecto.
- con trazabilidad de fuentes.
- con límites explícitos.
- con advertencias claras.

Regla obligatoria de consumo:

El contexto histórico es referencia institucional/precedente operativo.
No prueba los hechos del caso actual.
No debe usarse como única fuente para afirmaciones fácticas del borrador.

## OBSERVABILIDAD OBLIGATORIA

Logs obligatorios:

- requestId.
- usuarioId.
- durationMs.
- errorCode.
- metaStatus.
- filtros usados.
- contextStatus.
- conteos:
    - respuestas.
    - documentos.
    - fuentes.
    - fragmentos.
    - truncamientos.

- indicador de si se omitieron fragmentos.
- indicador de si se omitió resumen.

No loguear:

- tokens.
- passwords.
- connection strings.
- contenido documental completo.
- SQL sensible.
- bytes.
- paths físicos.
- texto extraído completo.
- URLs temporales.

Auditoría opcional:

- Registrar uso de contexto en:

ra_context_history_context_events

Solo si ya existe patrón para eventos de uso y sin convertir esta API en transaccional pesada.

## PRUEBAS OBLIGATORIAS

### Controller

Agregar o completar pruebas para:

- claim defaulalias faltante.
- claim usuarioid faltante.
- usuarioid inválido.
- request inválido.
- success ready.
- success partial.
- success empty.
- service error.
- no invoca repositorios directamente.
- no contiene SQL.
- retorna AppResponses<RespuestaHistoricalContextResponseDto>.
- Swagger/OpenAPI contiene contrato y ejemplos sanitizados si el patrón local permite validarlo.

### Service

Agregar o completar pruebas para:

- aplica límites internos.
- aplica límites estrictos si solo llega TramiteDocumento.
- marca partial si hay documentos pendientes.
- marca stale si el read model lo indica.
- marca empty sin resultados.
- marca posibleMalaClasificacion si repository lo indica.
- no retorna fragmentos si IncluirFragmentos=false.
- no retorna resumen si IncluirResumen=false.
- no retorna URLs si IncluirUrlsTemporales=false.
- retorna stableSourceId.
- retorna fragmentId cuando existan fragmentos.
- incluye advertencia de uso del histórico como referencia, no prueba del caso actual.
- valida usuarioId > 0.
- no llama servicios administrativos.
- no ejecuta backfill/reindex/reconcile/retry.
- no lee documentos físicos.

### Repository

Agregar o completar pruebas para:

- usa IDapperCrudEngine.
- usa QueryOptions.
- filtros simples parametrizados.
- consulta por lista de IDs sin concatenación insegura.
- no devuelve columnas de bytes.
- no devuelve paths físicos.
- no devuelve URLs temporales.
- no usa Entity Framework.
- usa tablas/read models preparados:
    - ra_context_history_context_index.
    - ra_context_history_document_index.

### Pruebas de impacto obligatorias

Ejecutar:

dotnet build

Ejecutar pruebas unitarias relacionadas:

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "RespuestaHistoricalContext"

Ejecutar prueba focal de controller/service/repository.

Ejecutar prueba focal de repositorios con DapperCrudEngine y QueryOptions.

Si algún test existente falla por causa no relacionada, reportarlo con evidencia:

- comando.
- error relevante.
- razón por la que no está relacionado.
- riesgo residual.

## E2E

En:

Tools/e2e-agent/

Crear o extender escenario de E2E para la API de consulta tool-calling.

Debe:

- simular o preparar read model con contexto listo.
- llamar:

POST api/GestionCorrespondencia/respuestas/contexto-historico

- verificar schema estable.
- verificar AppResponses<T>.
- verificar requestId.
- verificar contextStatus.
- verificar sourceCoverage.
- verificar que no hay bytes.
- verificar que no hay paths físicos.
- verificar que no hay URLs temporales por defecto.
- verificar trazabilidad por sourceId.
- verificar trazabilidad por stableSourceId.
- verificar trazabilidad por fragmentId cuando existan fragmentos.
- verificar caso ready.
- verificar caso partial.
- verificar caso empty.
- verificar IncluirFragmentos=false.
- verificar IncluirResumen=false.
- verificar advertencia de que el histórico no prueba hechos del caso actual.

No usar las APIs administrativas contexto-historico/indexacion/* como parte del flujo normal de esta tool, salvo para preparación controlada del dataset E2E y documentándolo como setup, no como
comportamiento de la tool.

## DOCUMENTACIÓN TÉCNICA OBLIGATORIA

Primero ubicar documentación existente.

Actualizar preferentemente:

Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/API-Contexto-Historico-ToolCalling.md

Si no existe, crearla.

También actualizar documentación existente bajo:

Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/

Crear o actualizar carpeta del cambio:

Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-api-contexto-historico-tool-calling/

Archivos obligatorios:

01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md

La documentación debe incluir:

- endpoint.
- Swagger/OpenAPI.
- códigos HTTP.
- auth/claims.
- request completo.
- response completo.
- ejemplos sanitizados.
- reglas de límites.
- significado de estados:
    - ready
    - partial
    - empty
    - stale

- advertencias de mala clasificación.
- regla de que TRAMITE_DOCUMENTO no es identificador único.
- funciones.
- parámetros.
- retorno.
- errores.
- trazabilidad por sourceId, stableSourceId, fragmentId.
- reglas de IncluirResumen.
- reglas de IncluirFragmentos.
- reglas de IncluirUrlsTemporales.
- pruebas ejecutadas.
- riesgos residuales.

## CRITERIOS DE ACEPTACIÓN

- Existe endpoint:

POST api/GestionCorrespondencia/respuestas/contexto-historico

- El endpoint retorna:

AppResponses<RespuestaHistoricalContextResponseDto>

- Se reutiliza el controller existente.
- Se reutiliza el service existente.
- Se reutilizan DTOs existentes, extendiéndolos solo si hace falta.
- Se reutiliza el repository existente.
- No se crean componentes paralelos innecesarios.
- El controller usa [ApiController].
- El controller usa [Authorize].
- El controller tiene Swagger/OpenAPI y ejemplos sanitizados.
- El controller no contiene SQL.
- El controller no accede directamente a repositorios.
- El controller delega al service/use case.
- El service valida defaultDbAlias.
- El service valida usuarioId.
- El service valida request y límites.
- La API no lee documentos físicos durante la request.
- La API no ejecuta OCR online.
- La API no ejecuta extracción documental online.
- La API no devuelve bytes.
- La API no devuelve paths físicos.
- La API no devuelve URLs temporales como evidencia para IA por defecto.
- La API no ejecuta acciones transaccionales.
- La API no invoca backfill, reindexación, reconciliación ni reintentos.
- TRAMITE_DOCUMENTO se trata como clasificador por tipo de trámite, no como identificador único.
- La respuesta incluye contextStatus.
- La respuesta incluye clasificación.
- La respuesta incluye fuentes o equivalente documentado.
- La respuesta incluye respuestas.
- La respuesta incluye documentos.
- La respuesta incluye datos faltantes.
- La respuesta incluye advertencias.
- La respuesta incluye límites.
- La respuesta incluye sourceCoverage.
- La respuesta permite auditar fuente y fragmento usados por tool-calling.
- IncluirFragmentos=false omite fragmentos.
- IncluirResumen=false omite resúmenes.
- IncluirUrlsTemporales=false no devuelve URLs temporales.
- Los repositorios usan IDapperCrudEngine, DapperCrudEngine y QueryOptions.
- Las consultas quedan parametrizadas.
- No se introduce Entity Framework.
- Los errores usan catálogo, descriptor, factory y sanitización del módulo.
- Todo error funcional incluye requestId, Code y UserMessage.
- La observabilidad incluye requestId, usuarioId, durationMs, errorCode y metaStatus.
- Los logs no exponen tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths físicos ni texto extraído completo.
- Pasan build, unit tests, pruebas focales y E2E.
- La documentación técnica queda actualizada.

## ENTREGABLE FINAL

Entregar:

- Archivos creados/modificados.
- Confirmación de que no se duplicaron componentes existentes.
- Contrato final de request.
- Contrato final de response.
- Ejemplos de tool calling.
- Resultado de dotnet build.
- Resultado de pruebas unitarias.
- Resultado de pruebas focales.
- Resultado de E2E.
- Ruta de documentación técnica actualizada.
- Riesgos residuales.
- Si algo no se pudo ejecutar, indicar bloqueo concreto con evidencia.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-294-agente-resp-context-history-api-tool-cal.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR https://github.com/miguelurueta/DocuArchiCore/pull/435

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | full_reconstruct | none | DTO contract remains additive and build/tests pass in final reconstruct. |
| 2 | MiApp.Repository | implementation | full_reconstruct | none | Repository filtering remains parametrized and focal tests pass in final reconstruct. |
| 3 | MiApp.Services | implementation | full_reconstruct | MiApp.DTOs, MiApp.Repository | Service contract/limits/source coverage pass focal tests in final reconstruct. |
| 4 | DocuArchi.Api | implementation | full_reconstruct | MiApp.DTOs, MiApp.Services | Controller/API contract passes build, OpenSpec and E2E evidence in final reconstruct. |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | Required PR. Must include OpenSpec artifacts, docs, E2E evidence, and validation summary. |

Rationale:

- The change updates an existing API contract and its supporting DTO/service/repository behavior without introducing a breaking API route.
- Cross-repo code changes are compatible and validated together through the final integration PR because the local workspace builds the referenced projects as one solution.
- Traceability-only rows remain in `sync.md` to make impacted repos explicit without opening empty PRs.
- The final integration PR must declare `Validation Mode = full_reconstruct` and include build, focal unit tests, static E2E, and live E2E results.

Validation evidence for the final integration PR:

- `openspec.cmd validate scrum-294-agente-resp-context-history-api-tool-cal`: passed.
- `dotnet build DocuArchiCore.sln`: passed with pre-existing warnings.
- `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "RespuestaHistoricalContext"`: passed, 12/12.
- `npm.cmd --prefix Tools/e2e-agent test -- test/scrum294ContextHistoryToolCalling.e2e.test.js`: passed, 2/2.
- `RUN_SCRUM294_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum294ContextHistoryToolCalling.live.e2e.test.js`: passed, 1/1 against `http://localhost:5000`.
- Live evidence file: `Tools/e2e-agent/reports/scrum-294-context-history-tool-calling-live/evidence-2026-07-16T20-01-57-646Z.json`.
