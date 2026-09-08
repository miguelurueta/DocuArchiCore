# Prompt 02 - Persistencia y tablas del contexto documental de solicitud

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en persistencia MySQL/MariaDB, read models, trazabilidad documental y componentes para IA generativa.

## CONTEXTO

El contexto documental de solicitud debe ser persistente para evitar que la API online lea archivos fisicos en cada llamada del agente. Las tablas deben usar el prefijo:

```text
ra_contex_solic_
```

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md
```

## OBJETIVO

Crear la persistencia del read model de solicitud:

- `ra_contex_solic_context_index`.
- `ra_contex_solic_document_index`.
- `ra_contex_solic_document_fragment`.
- `ra_contex_solic_document_event`.
- `ra_contex_solic_checkpoint`.

Crear/actualizar el SQL:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql
```

## RESTRICCIONES CRITICAS

- Usar `context_key` no nullable como identidad estable del contexto consolidado.
- No usar `UNIQUE(radicado, id_tarea_wf, id_solicitud)` como identidad principal, porque MySQL/MariaDB permite duplicados cuando alguna columna es `NULL`.
- Usar `stable_source_id` no nullable y unico para cada documento fuente.
- Usar `fragment_id` no nullable y unico para cada fragmento.
- Guardar `stable_source_id` tambien en fragmentos para permitir citas RAG sin depender solo de joins.
- No guardar bytes.
- No guardar paths fisicos.
- No guardar URLs temporales.
- No guardar secretos.
- No guardar decisiones del agente generador.
- No guardar texto completo sin limites.
- No introducir Entity Framework.
- SQL parametrizado obligatorio.
- No modificar tablas fuente salvo requerimiento explicito.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Models:

- `MiApp.Models/Models/GestionCorrespondencia/GestionSolicitud/AgentContext/`

Repository:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ISolicitudDocumentalContextEventRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs`

SQL:

- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Sql/estructura-tablas-contexto-documental-solicitud.sql`

## REPOSITORIOS

- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No leer directamente desde controller.

## FLUJO OFICIAL

```text
Indexer / Service
  -> upsert ra_contex_solic_context_index
  -> upsert ra_contex_solic_document_index
  -> replace/merge ra_contex_solic_document_fragment con stable_source_id y fragment_id
  -> insert ra_contex_solic_document_event
  -> update ra_contex_solic_checkpoint

API online
  -> lee read model
  -> retorna contexto persistido
```

## CAMPOS MINIMOS DE TRAZABILIDAD

`ra_contex_solic_context_index` debe incluir:

- `context_key`.
- `context_status`.
- `quality_score`.
- `completeness_score`.
- `freshness_score`.
- `source_hash`.
- `source_updated_at`.

`ra_contex_solic_document_index` debe incluir:

- `stable_source_id`.
- `id_documento`.
- `gabinete`.
- `extraction_status`.
- `content_hash`.
- `summary_text` limitado y sanitizado.

`ra_contex_solic_document_fragment` debe incluir:

- `stable_source_id`.
- `fragment_id`.
- `page_number`.
- `sequence`.
- `text` limitado y sanitizado.
- `token_estimate`.

El texto persistido es material de apoyo RAG, no expediente completo ni sustituto del repositorio documental oficial.

Si existe API relacionada, debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- tabla afectada.
- filas afectadas.
- `contextStatus`.
- `extractionStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit/repository tests:

- upsert de contexto.
- upsert de documento.
- insercion de fragmentos.
- insercion de eventos.
- checkpoint por proceso.
- consulta por `radicado`.
- consulta por `idTareaWf`.
- consulta por `stableSourceId`.
- no retorna documentos `failed` salvo peticion explicita.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal repository/read model.

## E2E

En `Tools/e2e-agent/`:

- crear dataset de solicitud.
- persistir contexto.
- consultar contexto.
- validar que no hay bytes ni paths.
- validar estados `ready`, `partial`, `empty`.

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Persistencia-Contexto-Documental-Solicitud.md`

Debe incluir funciones, parametros, retorno, errores, SQL, indices, retencion y versionado.

## CRITERIOS DE ACEPTACION

- Existe SQL MySQL/MariaDB para `ra_contex_solic_*`.
- Los repositorios usan `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Las consultas son parametrizadas.
- No se guardan bytes ni paths fisicos.
- El modelo soporta contexto persistido para tool-calling.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivo SQL creado/actualizado.
- Repositorios/modelos creados o ajustados.
- Resumen de indices.
- Resultado de pruebas.
- Riesgos residuales.
