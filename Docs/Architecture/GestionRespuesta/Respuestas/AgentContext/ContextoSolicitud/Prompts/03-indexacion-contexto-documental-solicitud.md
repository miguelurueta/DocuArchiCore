# Prompt 03 - Indexacion del contexto documental de solicitud

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en workers, indexacion documental, consistencia eventual y aplicaciones de IA generativa.

## CONTEXTO

La API online de contexto de solicitud no debe abrir archivos fisicos masivamente. Debe consultar contexto persistido en `ra_contex_solic_*`. La indexacion debe listar documentos relacionados usando funciones existentes y preparar el contexto para tool-calling.

Funcion obligatoria:

```text
ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)
```

## OBJETIVO

Implementar servicio de indexacion controlada:

- listar documentos relacionados.
- resolver metadata.
- crear/actualizar `ra_contex_solic_context_index`.
- crear/actualizar `ra_contex_solic_document_index`.
- registrar eventos/checkpoints.
- dejar documentos en estado `pending` si requieren extraccion.

## RESTRICCIONES CRITICAS

- No ejecutar indexacion masiva dentro de request HTTP.
- No duplicar consulta documental existente.
- No leer todos los documentos en memoria.
- No fallar todo el lote por un documento defectuoso.
- No guardar bytes.
- No guardar paths fisicos.
- No ejecutar acciones transaccionales sobre la solicitud.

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

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/ISolicitudDocumentalContextIndexingService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`

Options:

- `SolicitudDocumentalContextIndexingOptions`

## REPOSITORIOS

- Reutilizar `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(...)`.
- Resolver antes los parametros legacy mediante adapter de dominio:
  - `NombreGabinete`.
  - `CampoRadicado`: `RADICADO` o `ENLASE`.
  - `Radicado` efectivo.
  - paginacion.
  - filtros estructurados.
- Construir `ListaDocumentosRadicadosTreeQueryRequestDto` y no duplicar la consulta documental existente.
- Usar repositorios `ra_contex_solic_*`.
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
SolicitudDocumentalContextIndexingService
  -> recibe radicado/idTareaWf/idSolicitud
  -> resuelve gabinete/campo/radicado efectivo
  -> construye ListaDocumentosRadicadosTreeQueryRequestDto
  -> lista documentos relacionados
  -> calcula stableSourceId
  -> upsert context_index
  -> upsert document_index
  -> registra eventos
  -> actualiza checkpoint
```

Si se crea API administrativa, debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- `radicado`.
- `idTareaWf`.
- `documentsFound`.
- `documentsIndexed`.
- `documentsPending`.
- `documentsFailed`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- solicitud sin documentos -> `empty`.
- solicitud con documentos -> indexa metadata.
- request con solo `idTareaWf` -> resuelve gabinete/campo/radicado efectivo.
- request con solo `idSolicitud` -> resuelve gabinete/campo/radicado efectivo o retorna error funcional trazable.
- fallo resolviendo `NombreGabinete` o `CampoRadicado` -> no llama repositorio legacy y registra evento.
- documento defectuoso -> evento `failed` sin romper lote.
- calcula `stableSourceId`.
- no crea `stableSourceId` inestable basado en URL temporal, path o nombre de archivo cambiante.
- respeta limites.
- no guarda bytes ni paths fisicos.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal de indexacion.

## E2E

En `Tools/e2e-agent/`:

- simular solicitud con 3 documentos.
- ejecutar indexacion.
- validar tablas `ra_contex_solic_*`.
- consultar API y validar `ready` o `partial`.

## DOCUMENTACION TECNICA OBLIGATORIA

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
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Indexacion-Contexto-Documental-Solicitud.md`

Debe incluir funciones, parametros, retorno y errores.

## CRITERIOS DE ACEPTACION

- La indexacion reutiliza la funcion existente de documentos relacionados.
- No se ejecuta carga pesada en request online.
- Se persiste metadata en `ra_contex_solic_*`.
- Se registran eventos/checkpoints.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Resumen del flujo de indexacion.
- Resultado de pruebas.
- Riesgos residuales.
