# Prompt 03 - Resolvers de fuente temporary-upload, stored-document y physical-path

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, No acceso directo a repositories desde controller, Delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Archivos minimos:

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

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX/actualizacion/deuda tecnica, ubicar y actualizar documentacion existente o solicitar ruta al usuario si no se encuentra.

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/` cuando aplique.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt implementa resolvers de fuente para Document Processing. No debe implementar upload por chunks, OCR, Office, routing de procesadores ni API nueva fuera de la ya definida por Document Processing.

Reglas obligatorias:

- No crear nuevo upload chunk.
- `temporary-upload` debe reutilizar el resolver/capa existente de upload ensamblado.
- `stored-document` no puede quedar como futuro; debe resolver documento almacenado real mediante gabinete/idDocumento/alias o el contrato existente equivalente.
- `physical-path` solo puede usarse en flujo interno/controlado.
- No exponer rutas fisicas en API.
- No registrar contenido documental ni path fisico sensible en logs.
- No hardcodear permisos ni claims.
- No crear nuevos servicios, DTOs, helpers, repositories ni clases extensas sueltas en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Si se modifica un archivo existente en raiz, debe ser por fachada, compatibilidad o wiring minimo; no agregar ahi responsabilidades extensas.

Organizacion esperada para componentes nuevos, ajustable al patron real del repo:

- `DocumentProcessing/Sources/`
- `DocumentProcessing/Sources/TemporaryUpload/`
- `DocumentProcessing/Sources/StoredDocument/`
- `DocumentProcessing/Sources/PhysicalPath/`
- `DocumentProcessing/Sources/Security/`

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio `Docs/Architecture/ServicioDocumentProcessing/README.md` solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Ingeniero senior backend especializado en almacenamiento documental, ownership, seguridad de rutas y resolucion de documentos existentes.

## CONTEXTO
Document Processing debe soportar desde el alcance inicial: temporary-upload, stored-document, physical-path.

## OBJETIVO
Implementar resolvers de fuente que devuelvan ruta fisica segura, metadata, extension, tamano y stableSourceId.

## RESTRICCIONES CRITICAS
- No crear nuevo upload chunk.
- temporary-upload debe reutilizar IStorageUploadPathResolver y validar Completed/ownership.
- stored-document no puede quedar futuro; debe resolver gabinete/idDocumento/alias.
- physical-path solo interno/controlado.
- No exponer rutas fisicas en API.

## ESTRUCTURA AFECTADA
- Servicios StorageUpload existentes.
- Repositorios/servicios almacenamiento documental existentes.
- DocumentProcessing/Sources/.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
- IDocumentProcessingSourceResolver
- TemporaryUploadDocumentSourceResolver
- StoredDocumentSourceResolver
- PhysicalPathDocumentSourceResolver

## CONTRATOS DE RESOLVER ESPERADOS

Crear o adaptar contrato comun:

```csharp
Task<DocumentProcessingSourceResolutionResult> ResolveAsync(DocumentProcessingSourceResolutionRequest request, CancellationToken cancellationToken);
```

`DocumentProcessingSourceResolutionRequest` minimo:

- `string SourceType`
- `string SourceRef`
- `string OperationId`
- `int UsuarioId`
- `string RequestId`
- `Dictionary<string, string>? Metadata`

`DocumentProcessingSourceResolutionResult` minimo:

- `bool Success`
- `string SourceType`
- `string StableSourceId`
- `string? SafePhysicalPath`
- `string? FileExtension`
- `string? MimeType`
- `ulong? SizeBytes`
- `string? FileHash`
- `string? OriginalName`
- `Dictionary<string, string>? SourceMetadata`
- `string? ErrorCode`
- `string? UserMessage`

Regla: `SafePhysicalPath` es interno. No debe devolverse al cliente ni registrarse completo en logs.

Servicios esperados:

- `IDocumentProcessingSourceResolver`
- `TemporaryUploadDocumentSourceResolver`
- `StoredDocumentSourceResolver`
- `PhysicalPathDocumentSourceResolver`
- `IDocumentProcessingSourceResolverFactory` si el patron del repo lo requiere

## TEMPORARY-UPLOAD

Debe reutilizar `IStorageUploadPathResolver` o el servicio equivalente existente.

Validaciones obligatorias:

- upload existe;
- upload esta `Completed` o estado final equivalente;
- usuario tiene ownership/permisos;
- ruta final ensamblada existe;
- extension y tamano son obtenibles;
- hash se calcula si aplica;
- no se recibe binario ni chunk en este resolver.

`stableSourceId` sugerido:

`docproc:temporary-upload:{uploadId}:{hash}`

Errores minimos:

- `DOCPROC_TEMP_UPLOAD_NOT_FOUND`
- `DOCPROC_TEMP_UPLOAD_NOT_COMPLETED`
- `DOCPROC_TEMP_UPLOAD_FORBIDDEN`
- `DOCPROC_TEMP_UPLOAD_PATH_NOT_FOUND`

## STORED-DOCUMENT

Debe resolver documentos ya almacenados. No puede obligar re-subida ni quedar como pendiente futuro.

Entrada esperada en `SourceRef` o metadata, ajustable al contrato real:

- `gabinete`
- `idDocumento`
- `defaultAlias` o alias equivalente

Validaciones obligatorias:

- documento existe en almacenamiento documental;
- gabinete/alias es valido;
- usuario tiene ownership/permisos;
- ruta fisica o descriptor interno existe;
- extension y tamano son obtenibles;
- hash se calcula si aplica.

`stableSourceId` sugerido:

`docproc:stored-document:{alias}:{gabinete}:{idDocumento}:{hash}`

Errores minimos:

- `DOCPROC_STORED_DOCUMENT_NOT_FOUND`
- `DOCPROC_STORED_DOCUMENT_FORBIDDEN`
- `DOCPROC_STORED_DOCUMENT_PATH_NOT_FOUND`
- `DOCPROC_STORED_DOCUMENT_INVALID_CABINET`

## PHYSICAL-PATH

Solo permitido para consumo interno/controlado.

Validaciones obligatorias:

- permiso interno explicito;
- ruta no contiene path traversal;
- ruta queda dentro de raiz permitida;
- archivo existe;
- extension permitida si aplica;
- extension, tamano y hash son obtenibles.

`stableSourceId` sugerido:

`docproc:physical-path:{hash}`

Errores minimos:

- `DOCPROC_PHYSICAL_PATH_NOT_ALLOWED`
- `DOCPROC_PHYSICAL_PATH_UNSAFE`
- `DOCPROC_PHYSICAL_PATH_NOT_FOUND`
- `DOCPROC_PHYSICAL_PATH_FORBIDDEN_EXTENSION`

## SEGURIDAD DE RUTAS Y LOGS

Reglas:

- normalizar ruta antes de validar;
- bloquear `..`, rutas UNC no autorizadas y rutas fuera de raiz permitida;
- validar raiz permitida con comparacion de ruta absoluta normalizada;
- no registrar contenido documental;
- no registrar path fisico completo si contiene informacion sensible;
- registrar `sourceType`, `stableSourceId`, extension, tamano, errorCode y durationMs;
- no exponer `SafePhysicalPath` en DTOs API.

## RELACION CON `ra_docproc_job`

El resolver no decide `processor_type`.

Flujo esperado:

1. API/servicio recibe submit.
2. Resolver valida y produce descriptor seguro.
3. Servicio crea/actualiza `ra_docproc_job` con `source_type`, `stable_source_id`, extension, tamano/hash y estado `source_resolved`.
4. Orquestador posterior selecciona `processor_type`.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Resolver valida permisos/estado, resuelve ruta, calcula hash/tamano si aplica, construye stableSourceId y no registra contenido documental.

## OBSERVABILIDAD OBLIGATORIA
sourceType, requestId, usuarioId, operationId, stableSourceId, durationMs, errorCode, metaStatus.

## PRUEBAS OBLIGATORIAS

Pruebas unitarias/focales minimas:

### `temporary-upload`

- upload completado resuelve ruta segura.
- upload no completado retorna `DOCPROC_TEMP_UPLOAD_NOT_COMPLETED`.
- upload inexistente retorna `DOCPROC_TEMP_UPLOAD_NOT_FOUND`.
- upload de otro usuario retorna `DOCPROC_TEMP_UPLOAD_FORBIDDEN`.
- ruta final inexistente retorna `DOCPROC_TEMP_UPLOAD_PATH_NOT_FOUND`.

### `stored-document`

- documento real/controlado resuelve gabinete/idDocumento/alias.
- documento inexistente retorna `DOCPROC_STORED_DOCUMENT_NOT_FOUND`.
- gabinete invalido retorna `DOCPROC_STORED_DOCUMENT_INVALID_CABINET`.
- documento sin permiso retorna `DOCPROC_STORED_DOCUMENT_FORBIDDEN`.
- ruta fisica inexistente retorna `DOCPROC_STORED_DOCUMENT_PATH_NOT_FOUND`.

### `physical-path`

- ruta segura resuelve archivo.
- path traversal retorna `DOCPROC_PHYSICAL_PATH_UNSAFE`.
- ruta fuera de raiz permitida retorna `DOCPROC_PHYSICAL_PATH_UNSAFE`.
- archivo inexistente retorna `DOCPROC_PHYSICAL_PATH_NOT_FOUND`.
- sin permiso interno retorna `DOCPROC_PHYSICAL_PATH_NOT_ALLOWED`.

### Generales

- `stableSourceId` es estable para la misma fuente.
- hash/tamano se calculan cuando aplica.
- `SafePhysicalPath` no sale en DTOs API.
- DI registra resolvers/factory mediante extension modular.
- build completo del proyecto afectado.

## E2E

E2E real obligatorio para resolucion de fuentes:

1. `temporary-upload`: usar flujo chunk/upload existente hasta estado `Completed`; luego invocar Document Processing y validar fuente resuelta.
2. `stored-document`: usar documento real/controlado ya almacenado; no re-subir; validar gabinete/idDocumento/alias y permisos.
3. `physical-path`: usar ruta interna permitida con archivo real; validar rechazo de ruta insegura.
4. Validar que `ra_docproc_job` queda con `source_type`, `stable_source_id`, extension, tamano/hash y estado `source_resolved` o equivalente.
5. Validar que no se invoca OCR ni Office en este prompt.
6. Validar que logs/evidencias no contienen contenido documental ni path fisico sensible completo.

No cerrar la tarea si `stored-document` queda como futuro o si `temporary-upload` crea un segundo mecanismo de chunks.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-source-resolvers-temporary-stored-physical/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Documentar fuentes, permisos, resolucion de ruta, errores y consultas diagnosticas.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar docs que indiquen que documentos almacenados deben subirse nuevamente.

## CRITERIOS DE ACEPTACION
Tres fuentes soportadas, pruebas y E2E pasan.
