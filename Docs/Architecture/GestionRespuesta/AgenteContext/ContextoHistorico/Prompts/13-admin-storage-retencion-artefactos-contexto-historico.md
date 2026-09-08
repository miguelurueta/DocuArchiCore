# Prompt 13 - Administracion de storage, artefactos y retencion de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en almacenamiento de artefactos, retencion, seguridad de rutas, auditoria y soporte operacional.

## CONTEXTO

OCR y Office generan artefactos y chunks que son necesarios para diagnostico, auditoria y reprocesamiento. La configuracion de storage y retencion esta repartida entre opciones OCR/Office, tablas de artefactos y politicas implicitas como `CleanupArtifacts`, `KeepArtifactsOnSuccess` y `KeepArtifactsOnFailure`. Exponer rutas o contenido documental seria un riesgo.

## OBJETIVO

Implementar APIs administrativas de consulta y validacion de storage/retencion para artefactos de Contexto Historico, sin exponer paths internos, bytes ni contenido documental.

## ENDPOINTS PROPUESTOS

```text
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/configuracion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/storage
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/retencion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/validacion
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/artefactos/resumen?operationId=...
```

## CAMPOS ADMINISTRATIVOS

Cubrir:

- `ArtifactStorage.Provider`;
- `RootKey`;
- `RelativeBasePath`;
- `CreateDirectories`;
- `WriteManifest`;
- `CleanupArtifacts`;
- `KeepArtifactsOnSuccess`;
- `KeepArtifactsOnFailure`;
- artifact policy efectiva;
- cantidad de artefactos por tipo;
- artefactos sin hash;
- artefactos huerfanos;
- artefactos asociados a jobs fallidos;
- artefactos asociados a snapshots de configuracion.

## REGLAS DE SANITIZACION

No exponer:

- `RootPath` completo;
- rutas absolutas;
- rutas temporales;
- URLs firmadas;
- bytes de archivo;
- contenido extraido;
- manifests completos si contienen paths.

Permitido:

- `rootKey`;
- `relativeBasePath`;
- `artifactType`;
- `sizeBytes`;
- `mimeType`;
- `hash`;
- `accessPolicy`;
- `storageProvider`;
- `sanitizedLocation`.

## VALIDACIONES

Detectar:

- storage sin `RootKey`;
- provider no soportado;
- artefactos sin hash;
- artefactos con path fisico visible;
- artefactos huerfanos;
- mismatch entre artefactos OCR/Office y `ra_docproc_artifact`;
- retencion inconsistente con politica activa;
- exceso de artefactos conservados en exitosos.

## CONTRATOS DTO

Crear:

- `RespuestaHistoricalArtifactStorageConfigDto`;
- `RespuestaHistoricalArtifactRetentionPolicyDto`;
- `RespuestaHistoricalArtifactValidationDto`;
- `RespuestaHistoricalArtifactRiskDto`;
- `RespuestaHistoricalArtifactAdminSummaryDto`.

## CRITERIOS DE ACEPTACION

- API es read-only.
- No retorna paths fisicos completos.
- Identifica riesgos de storage y retencion.
- Permite filtrar por `operationId`, `processorType`, `artifactType`, `status`.
- Usa paginacion y limites.
- Documenta consultas SQL de evidencia sin incluir datos sensibles.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.
