# SCRUM-249 Implementacion Detallada

## 1. Proposito del cambio

SCRUM-249 agrega una API para reemplazar paginas puntuales de un PDF ya almacenado en gabinete. El frontend no envia un PDF completo final; envia uno o varios PDFs temporales anotados, cada uno de una sola pagina, y el backend arma el nuevo PDF copiando paginas del original y sustituyendo solo las posiciones solicitadas.

La implementacion mantiene intacto el endpoint existente de reemplazo completo:

```text
POST /api/gestor-documental/documentos/reemplazopdf
```

El endpoint nuevo es:

```text
POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas
```

## 2. Ubicacion de archivos implementados

| Repo | Ruta | Proposito |
|---|---|---|
| `DocuArchi.Api` | `Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs` | Expone upload temporal, reemplazo completo y nuevo reemplazo por paginas anotadas. |
| `DocuArchi.Api` | `Program.cs` | Registra servicios nuevos en DI. |
| `MiApp.DTOs` | `DTOs/GestorDocumental/Documentos/ReemplazoPdf/ReemplazarPaginasPdfAnotadasRequest.cs` | Define request del endpoint nuevo. |
| `MiApp.DTOs` | `DTOs/GestorDocumental/Documentos/ReemplazoPdf/ReemplazarPaginasPdfAnotadasResponse.cs` | Define response del endpoint nuevo. |
| `MiApp.Services` | `Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPaginasPdfAnotadasService.cs` | Orquesta validaciones, paths, PDF preparado, reemplazo fisico y auditoria. |
| `MiApp.Services` | `Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfStorageReplacementExecutor.cs` | Ejecuta el nucleo compartido de respaldo, copia fisica, hash final y auditoria para reemplazo completo y por paginas. |
| `MiApp.Services` | `Service/GestorDocumental/Documentos/ReemplazoPdf/ReemplazoPdfAuditSummaryBuilder.cs` | Genera resumen funcional y XML derivado para interpretar `logdocuarchi.CAMPOS`. |
| `MiApp.Services` | `Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs` | Procesa PDFs con iText/iText7. |
| `MiApp.Services` | `MiApp.Services.csproj` | Agrega paquetes `itext` e `itext.bouncy-castle-adapter`. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/ReemplazoPdfControllerTests.cs` | Pruebas del controller. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/PdfPageReplacementServiceTests.cs` | Pruebas de procesamiento PDF real. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/ReemplazoPaginasPdfAnotadasServiceSourceValidationTests.cs` | Pruebas de validacion anti-desfase por hash, geometria y fingerprint. |

## 3. Contrato HTTP end-to-end

### 3.1 Upload temporal previo

El endpoint nuevo reutiliza el flujo de upload temporal existente. Para cada PDF anotado que reemplaza una pagina:

1. `POST /upload-temporal/init`
2. `PUT /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}`
3. `POST /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete`

El backend exige que cada `ArchivoTemporalId` enviado en el reemplazo final este completado.

Decision tecnica para upload temporal multipagina:

- `StorageLargeUploadService.InitAsync` genera un `RutaTemporalId` nuevo por cada archivo.
- `StorageUploadSessionStore` mantiene un solo `metadata.json` por `RutaTemporalId`.
- `GetAsync(rutaTemporalId, archivoTemporalId)` solo retorna metadata si el `ArchivoTemporalId` coincide con el unico archivo de esa ruta.
- Para no refactorizar el store temporal compartido, SCRUM-249 agrega `RutaTemporalId` en cada item de `Paginas`.
- El request mantiene `RutaTemporalId` a nivel raiz solo como fallback compatible para clientes de una sola ruta.
- El flujo multipagina real usa una ruta temporal por pagina anotada.

### 3.2 Reemplazo final por paginas

Ruta:

```text
POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas
```

Headers:

```text
Authorization: Bearer {jwt}
Content-Type: application/json
```

Claims requeridos:

| Claim | Uso |
|---|---|
| `defaulalias` | Alias de base de datos usado por repositorios. |
| `usuarioid` | Usuario propietario del upload temporal y operador de la transaccion. |

Request:

```json
{
  "NombreGabinete": "contabil",
  "IdDocumento": 15416,
  "RutaTemporalId": "usr_141_18be1f9f81524358bdf6a78e7f25f2dc",
  "OriginalPdfPassword": "solo-si-el-pdf-original-esta-protegido",
  "Paginas": [
    {
      "PageNumber": 2,
      "RutaTemporalId": "usr_141_page2",
      "ArchivoTemporalId": "af_0d22cb08fb6b4f16b3916f6759089f49.pdf",
      "ContentType": "application/pdf",
      "HashSha256Esperado": "opcionalesha256"
    },
    {
      "PageNumber": 5,
      "RutaTemporalId": "usr_141_page5",
      "ArchivoTemporalId": "af_91bbcb08fb6b4f16b3916f6759089a1.pdf",
      "ContentType": "application/pdf",
      "HashSha256Esperado": "opcionalesha256"
    }
  ],
  "Motivo": "Actualizacion de grafo PDF",
  "DescOp": "AGREGA GRAFO PDF",
  "ModuloRegistro": "DOCUARCHI",
  "Radicado": "2600466700019",
  "IdTareaWorkflow": 12873,
  "IdRutaWorkflow": 45,
  "TipologiaDocumental": "FACTURA"
}
```

Response OK:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "IdDocumento": 15416,
    "NombreGabinete": "contabil",
    "PaginasReemplazadas": [2, 5],
    "RutaArchivoFinal": "D:/imagenes/discos/CONTABIL7/00093/DIG00015416.PDF",
    "RutaRespaldo": "D:/temp/storage-temp/replacement-versions/contabil/15416/20260603101530123/f5db29fb18b94b27878db78f6743aa52/DIG00015416.PDF",
    "TamanoAnteriorBytes": 248112,
    "TamanoNuevoBytes": 251004,
    "HashAnteriorSha256": "...",
    "HashNuevoSha256": "...",
    "RequestId": "f5db29fb18b94b27878db78f6743aa52"
  },
  "meta": {
    "Status": "success"
  },
  "errors": []
}
```

## 4. DTOs y parametros

### 4.1 `ReemplazarPaginasPdfAnotadasRequest`

| Campo | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `NombreGabinete` | `string` | Si | Tabla/gabinete donde existe el documento. Tambien se usa para resolver storage. |
| `IdDocumento` | `long` | Si | ID del documento en el gabinete. Se usa para buscar `DIG{id}.PDF`. |
| `RutaTemporalId` | `string?` | No | Fallback compatible para clientes que envian una sola ruta temporal a nivel raiz. Para multipagina real, usar `RutaTemporalId` por pagina. |
| `OriginalPdfPassword` | `string?` | No | Password transitorio para abrir el PDF original protegido. Solo se usa en memoria con iText; no se persiste ni audita su valor. |
| `SourceDocumentHashSha256` | `string?` | No | Hash del PDF original que el frontend renderizo antes de anotar. Si llega, el backend lo compara contra el PDF fisico actual antes de preparar el reemplazo. |
| `SourceDocumentVersion` | `string?` | No | Version/ETag alternativo para clientes que lo manejen. Campo reservado; la validacion backend actual usa `SourceDocumentHashSha256`. |
| `Paginas` | `IReadOnlyList<PaginaPdfAnotadaTemporalDto>` | Si | Lista de paginas a reemplazar. Maximo actual: 100. |
| `Motivo` | `string?` | No | Texto funcional del motivo de reemplazo, se registra en auditoria. |
| `DescOp` | `string?` | No | Descripcion de operacion en `logdocuarchi`. Default: `AGREGA GRAFO PDF`. |
| `ModuloRegistro` | `string?` | No | Modulo de auditoria. Se normaliza con `AuditModuleCatalog`. Default: `DOCUARCHI`. |
| `Radicado` | `string?` | No | Radicado asociado si aplica. |
| `IdTareaWorkflow` | `long?` | No | Tarea workflow relacionada. Default: `0`. |
| `IdRutaWorkflow` | `long?` | No | Ruta workflow relacionada. Default: `0`. |
| `TipologiaDocumental` | `string?` | No | Tipologia para auditoria. Si no llega, usa `TIPODOCUMENTO` del gabinete. |

### 4.2 `PaginaPdfAnotadaTemporalDto`

| Campo | Tipo | Obligatorio | Descripcion |
|---|---|---|---|
| `PageNumber` | `int` | Si | Numero de pagina 1-based dentro del PDF original. No es 0-based. |
| `RutaTemporalId` | `string?` | Si para multipagina | Ruta temporal creada por el `init` del PDF anotado de esa pagina. Si no llega, el servicio usa el fallback `request.RutaTemporalId`. |
| `ArchivoTemporalId` | `string` | Si | Archivo temporal completado que contiene la pagina anotada. |
| `ContentType` | `string?` | No | Si se envia, debe ser `application/pdf`. |
| `HashSha256Esperado` | `string?` | No | Hash esperado del temporal para integridad. |
| `SourcePageWidth` | `double?` | No | Ancho de la pagina original renderizada por el frontend. Si llega, se compara contra iText `GetPageSize().GetWidth()`. |
| `SourcePageHeight` | `double?` | No | Alto de la pagina original renderizada por el frontend. Si llega, se compara contra iText `GetPageSize().GetHeight()`. |
| `SourcePageRotation` | `int?` | No | Rotacion de la pagina original renderizada. Si llega, se compara contra iText `GetRotation()`. |
| `SourcePageFingerprintSha256` | `string?` | No | Huella opcional basada en metadata normalizada de pagina, sin guardar imagen renderizada. |

### 4.3 `ReemplazarPaginasPdfAnotadasResponse`

| Campo | Tipo | Descripcion |
|---|---|---|
| `IdDocumento` | `long` | Documento reemplazado. |
| `NombreGabinete` | `string` | Gabinete procesado. |
| `PaginasReemplazadas` | `IReadOnlyList<int>` | Paginas efectivamente sustituidas, ordenadas ascendentemente. |
| `RutaArchivoFinal` | `string` | Ruta final normalizada del PDF reemplazado. |
| `RutaRespaldo` | `string` | Ruta del respaldo del PDF anterior. |
| `TamanoAnteriorBytes` | `long` | Tamano del PDF original. |
| `TamanoNuevoBytes` | `long` | Tamano del PDF preparado. |
| `HashAnteriorSha256` | `string` | Hash del PDF original antes del reemplazo. |
| `HashNuevoSha256` | `string` | Hash del PDF nuevo. |
| `RequestId` | `string` | Correlacion para logs, soporte y auditoria. |

## 5. Controller

Archivo:

```text
DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs
```

Responsabilidades:

- Mantener endpoints de upload temporal.
- Mantener endpoint de reemplazo completo.
- Agregar `PostPaginasAnotadas`.
- Validar claim `defaulalias`.
- Resolver usuario con `ICurrentUserService`.
- Resolver IP con `IIpHelper`.
- Delegar la logica de negocio al servicio.
- Convertir errores controlados en `BadRequest`.
- Convertir errores no controlados en `500`.

Metodo nuevo:

```csharp
PostPaginasAnotadas(ReemplazarPaginasPdfAnotadasRequest request)
```

Parametros enviados al servicio:

| Parametro | Origen |
|---|---|
| `request` | Body JSON del frontend. |
| `defaultDbAlias` | Claim `defaulalias`. |
| `usuario` | `ICurrentUserService.ResolveLoginOrThrow()`. |
| `usuarioId` | `ICurrentUserService.ResolveUsuarioIdOrThrow()`. |
| `ipTrans` | `IIpHelper.ObtenerDireccionIP(HttpContext)`. |
| `cancellationToken` | `HttpContext.RequestAborted`. |

## 6. Servicio orquestador

Archivo:

```text
MiApp.Services/Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPaginasPdfAnotadasService.cs
```

Implementacion:

```text
ReemplazoPaginasPdfAnotadasService
```

Este servicio contiene la transaccion logica completa. No es una transaccion DB unica porque combina filesystem y base de datos. Por eso registra fallas hibridas cuando el archivo fisico fue reemplazado y luego falla la auditoria.

### 6.1 Dependencias del servicio

| Dependencia | Proposito |
|---|---|
| `IStorageLargeUploadService` | Verifica que los archivos temporales esten completados y pertenezcan al usuario. |
| `IStorageUploadPathResolver` | Resuelve root temporal y path final de cada temporal. |
| `StorageUploadCleanupHostedService` | Ejecuta limpieza periodica de temporales abandonados por TTL. |
| `StorageUploadCleanupService` | Borra sesiones `usr_*` expiradas y PDFs preparados expirados; no borra respaldos `replacement-versions`. |
| `IStoragePathResolver` | Resuelve paths seguros bajo storage final. |
| `IStorageRouteRepository` | Obtiene ruta base de almacenamiento por gabinete. |
| `IStorageFolderLegacyPolicy` | Calcula carpeta fisica final usando disco/carpeta legado. |
| `IReemplazoPdfDocumentLocationRepository` | Consulta documento en la tabla/gabinete. |
| `IFirmaElectronicaDocumentoService` | Bloquea reemplazo si el documento esta firmado digitalmente. |
| `ILogDocuarchiRepository` | Inserta auditoria en `logdocuarchi`. |
| `IReemplazoPdfStorageReplacementExecutor` | Centraliza backup, hash anterior/nuevo, copia fisica, verificacion hash final e insercion de auditoria. |
| `IPdfPageReplacementService` | Crea PDF preparado reemplazando paginas con iText. |
| `ILogger<ReemplazoPaginasPdfAnotadasService>` | Registra fases, errores y fallas hibridas. |

### 6.2 Flujo interno

1. Genera `requestId`.
2. Valida campos basicos del request.
3. Normaliza `ModuloRegistro`.
4. Obtiene lock por `{NombreGabinete}:{IdDocumento}`.
5. Busca el documento en gabinete.
6. Verifica firma electronica.
7. Resuelve ruta fisica final del PDF.
8. Valida que el archivo final sea `.pdf`.
9. Agrupa paginas por `RutaTemporalId` y verifica temporales completados por ruta.
10. Resuelve y valida path de cada temporal usando la ruta de su propia pagina.
11. Valida extension `.pdf` y hash opcional.
12. Anti-desfase: si llegan hash del documento y metadata/fingerprint de pagina, compara esos valores contra el PDF fisico actual antes de preparar el reemplazo.
13. Construye path de PDF preparado bajo root temporal.
14. Llama `IPdfPageReplacementService`.
15. Invoca `IReemplazoPdfStorageReplacementExecutor`.
16. El ejecutor calcula hashes y tamanos.
17. El ejecutor copia respaldo del PDF original.
18. El ejecutor copia PDF preparado sobre archivo final.
19. El ejecutor verifica que el hash final coincida con el preparado.
20. El ejecutor inserta auditoria `logdocuarchi` usando el factory de auditoria del flujo.
21. Elimina temporales consumidos y el PDF preparado del request.
22. Devuelve `AppResponses<ReemplazarPaginasPdfAnotadasResponse?>`.

Nota sobre multipagina:

El servicio resuelve `RutaTemporalId` por pagina. Si el item no trae ruta, usa `request.RutaTemporalId` como fallback. Luego agrupa por ruta y llama `EnsureCompletedAsync` una vez por cada grupo, de modo que el frontend puede usar el `init` actual una vez por PDF anotado y aun asi ejecutar un reemplazo multipagina en una sola llamada final.

Nota sobre anti-desfase:

La validacion implementada no compara imagenes pixel a pixel. El backend calcula SHA-256 del PDF fisico actual y usa iText para leer geometria/rotacion de pagina. Si el frontend envio valores capturados al renderizar y estos no coinciden, se rechaza con validacion funcional, por ejemplo `Field = sourceDocumentHashSha256`, `Field = sourcePageWidth`, `Field = sourcePageHeight`, `Field = sourcePageRotation` o `Field = sourcePageFingerprintSha256`.

### 6.3 Paths generados

PDF preparado:

```text
{tempRoot}/replacement-prepared/{nombreGabinete}/{idDocumento}/{requestId}/DIG{idDocumento}_prepared.pdf
```

Respaldo:

```text
{tempRoot}/replacement-versions/{nombreGabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivoFinalOriginal}
```

La ruta de respaldo incluye milisegundos y `requestId`. Esta correccion evita que dos reemplazos del mismo documento ejecutados en el mismo segundo intenten crear el mismo archivo de respaldo. La politica se aplica tanto al reemplazo completo como al reemplazo de paginas anotadas mediante `ReplacementBackupPathBuilder`.

Ambos paths se validan con contencion bajo `tempRoot` para evitar traversal.

### 6.4 Limpieza de temporales

Los archivos bajo `usr_*` y `replacement-prepared` son temporales operativos. Despues de un reemplazo exitoso:

- `ReemplazoPdfService` elimina el `RutaTemporalId` consumido por el reemplazo completo.
- `ReemplazoPaginasPdfAnotadasService` elimina cada `RutaTemporalId` usado por las paginas anotadas.
- `ReemplazoPaginasPdfAnotadasService` elimina `{tempRoot}/replacement-prepared/{nombreGabinete}/{idDocumento}/{requestId}`.
- Si la limpieza falla, se registra warning y la respuesta exitosa no cambia porque el reemplazo fisico y la auditoria ya terminaron.

Para cargas abandonadas, `StorageUploadCleanupHostedService` ejecuta periodicamente `IStorageUploadCleanupService.CleanupExpiredAsync`. La limpieza por TTL solo borra sesiones `usr_*` expiradas y directorios de request expirados bajo `replacement-prepared`. No borra `replacement-versions`, porque esos archivos son respaldos operativos referenciados por auditoria.

### 6.5 Nucleo compartido de reemplazo fisico

`ReemplazoPdfStorageReplacementExecutor` es usado por:

- `ReemplazoPdfService`, para reemplazo completo del documento.
- `ReemplazoPaginasPdfAnotadasService`, para reemplazo de paginas anotadas despues de generar el PDF preparado.

Responsabilidades comunes:

- calcular tamaño y hash SHA-256 del PDF actual;
- calcular tamaño y hash SHA-256 del PDF nuevo/preparado;
- crear respaldo con `ReplacementBackupPathBuilder`;
- copiar el PDF nuevo sobre la ruta final;
- recalcular hash final y validar que coincida con el PDF nuevo;
- insertar `logdocuarchi`;
- registrar log critico si la auditoria falla despues de aplicar el reemplazo fisico.

Cada flujo conserva su propio JSON `CAMPOS` mediante `BuildLogEntry`, pero el tramo filesystem/auditoria ya no esta duplicado.

### 6.6 Interpretacion de auditoria

`logdocuarchi.CAMPOS` sigue siendo JSON tecnico. Para facilitar lectura por soporte, el flujo de paginas anotadas agrega:

- `resumenUsuario`: texto funcional con documento, gabinete, paginas reemplazadas, respaldo y hashes.
- `xmlResumen`: XML derivado como string JSON, sin bytes PDF, sin imagenes renderizadas y sin passwords.

Esta decision permite vistas legibles o transformaciones XML sin cambiar el tipo ni la estructura base del campo persistido.

## 7. Procesador PDF

Archivo:

```text
MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs
```

Implementacion:

```text
PdfPageReplacementService
```

Paquetes usados:

| Paquete | Version |
|---|---|
| `itext` | `9.6.0` |
| `itext.bouncy-castle-adapter` | `9.6.0` |

Entrada tecnica:

```text
PdfPageReplacementCommand
```

| Campo | Descripcion |
|---|---|
| `SourcePdfPath` | PDF original almacenado en gabinete. |
| `OutputPdfPath` | PDF preparado que se escribira antes del reemplazo final. |
| `OriginalPdfPassword` | Password transitorio para abrir y re-cifrar el PDF preparado cuando el original esta protegido. |
| `Pages` | Lista de `PdfPageReplacementItem`. |

Cada `PdfPageReplacementItem` contiene:

| Campo | Descripcion |
|---|---|
| `PageNumber` | Pagina 1-based a reemplazar. |
| `AnnotatedSinglePagePdfPath` | PDF temporal anotado de una sola pagina. |

Funcionamiento:

- Abre el PDF original con `PdfReader`; si llega `OriginalPdfPassword`, usa `ReaderProperties.SetPassword`.
- Obtiene `totalPages`.
- Valida paginas duplicadas, pagina fuera de rango y temporales existentes.
- Abre cada temporal y exige exactamente una pagina.
- Crea `PdfWriter` para el PDF preparado. Si llega `OriginalPdfPassword`, configura `WriterProperties.SetStandardEncryption` para que el PDF final conserve proteccion por password.
- Recorre desde pagina 1 hasta `totalPages`.
- Si la pagina esta en reemplazos, crea una pagina de salida con el tamaño/orientacion de la pagina original y encaja la unica pagina del temporal dentro de esa caja.
- Si la pagina no esta en reemplazos, copia la pagina original.
- Devuelve total de paginas, paginas reemplazadas y tamano del output.

Notas:

- La pagina reemplazada conserva el tamaño fisico del PDF original, no el tamaño del temporal anotado.
- El re-cifrado conserva la proteccion funcional por password, pero no copia byte a byte el diccionario de cifrado original, owner password ni permisos exactos.

## 8. Repositorios y modelos reutilizados

### 8.1 `IReemplazoPdfDocumentLocationRepository`

Ruta:

```text
MiApp.Repository/Repositorio/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfDocumentLocationRepository.cs
```

Metodo:

```csharp
GetLocationByIdAsync(string nombreGabinete, long idDocumento, string defaultDbAlias)
```

Consulta la tabla del gabinete y trae:

| Columna DB | Modelo | Uso |
|---|---|---|
| `ID` | `IdAlmacen` | Identificador del documento. |
| `DISC` | `Disco` | Calculo de carpeta fisica. |
| `IDEX` | `Carpeta` | Calculo de carpeta fisica. |
| `PAG` | `Paginas` | Metadata historica del gabinete. |
| `DBT` | `TipoDocumentoEstado` | Estado/tipo interno. |
| `TIPODOCUMENTO` | `TipoDocumento` | Fallback para auditoria. |

El repositorio valida que `NombreGabinete` sea identificador SQL seguro con regex `^[a-zA-Z0-9_]+$`.

### 8.2 `StorageDocumentLocationModel`

Ruta:

```text
MiApp.Models/Models/GestorDocumental/Documentos/ReemplazoPdf/StorageDocumentLocationModel.cs
```

Modelo de lectura usado para resolver ubicacion logica del documento.

### 8.3 `ILogDocuarchiRepository`

Inserta `LogDocuarchiEntryModel` en `logdocuarchi`.

Campos relevantes enviados:

| Campo | Valor |
|---|---|
| `IdTran` | `IdDocumento`. |
| `DescOp` | Request `DescOp` o `AGREGA GRAFO PDF`. |
| `UserOper` | Login resuelto. |
| `RutDocu` | Ruta final del PDF reemplazado. |
| `ModuloRegistro` | Modulo normalizado. |
| `Gabinete` | `NombreGabinete`. |
| `Campos` | JSON con detalle tecnico del reemplazo. |
| `IpTrans` | IP resuelta por controller. |
| `Radicado` | Request `Radicado`. |
| `IdTareaWorkflow` | Request o `0`. |
| `IdRutaWorkflow` | Request o `0`. |
| `TipologiaDocumental` | Request o `TIPODOCUMENTO`. |

### 8.4 `AuditModuleCatalog`

Normaliza modulos de auditoria permitidos:

- `DOCUARCHI`
- `WORKFLOW`
- `PRODUCCION`
- `RADICACION`

Tambien acepta alias como `DA_CONSULTA_LIBRE`, `GD_PRODUCCION` y `WF`.

## 9. Validaciones implementadas

| Fase | Validacion |
|---|---|
| Request | Request no nulo. |
| Request | `defaultDbAlias` requerido. |
| Request | `usuario` requerido. |
| Request | `usuarioId > 0`. |
| Request | `NombreGabinete` requerido. |
| Request | `IdDocumento > 0`. |
| Request | `RutaTemporalId` requerido por pagina o fallback raiz. |
| Request | `Paginas` requerido y maximo 100. |
| Request | `PageNumber > 0`. |
| Request | Sin paginas duplicadas. |
| Request | `ArchivoTemporalId` requerido. |
| Request | `ContentType`, si llega, debe ser `application/pdf`. |
| Auditoria | `ModuloRegistro` debe normalizar en catalogo. |
| Documento | Existe registro en gabinete. |
| Documento | Documento no firmado electronicamente. |
| Storage | Existe ruta de almacenamiento del gabinete. |
| Storage | Existe carpeta fisica final. |
| Storage | Existe archivo `DIG{idDocumento}`. |
| Storage | Archivo final debe tener extension `.pdf`. |
| Temporal | Temporales deben estar `COMPLETED`. |
| Temporal | Path temporal debe quedar bajo `tempRoot`. |
| Temporal | Archivo temporal existe. |
| Temporal | Extension temporal `.pdf`. |
| Temporal | Hash SHA-256 opcional debe coincidir. |
| PDF | PDF original tiene paginas. |
| PDF | Pagina solicitada dentro de rango. |
| PDF | PDF temporal contiene exactamente una pagina. |
| PDF | Anti-desfase: hash del documento y metadata/fingerprint de pagina deben coincidir con la version renderizada por el frontend cuando esos valores llegan en el request. |
| Reemplazo | Hash del archivo final debe coincidir con hash del PDF preparado. |

## 10. Estados y errores

Estados funcionales del flujo:

| Estado | Descripcion |
|---|---|
| `IN_PROGRESS` | Upload temporal iniciado o recibiendo chunks. |
| `COMPLETED` | Temporal listo para reemplazo. |
| `CANCELLED` | Temporal cancelado por frontend. |
| `validation` | Error controlado de input, negocio, storage o PDF. |
| `success` | Reemplazo aplicado y auditado. |
| `error` | Falla no controlada. |
| `falla hibrida` | Archivo fisico reemplazado pero auditoria fallo. Se registra log critico. |

Errores esperados:

- `400`: alias faltante.
- `400`: usuario invalido.
- `400`: documento no existe.
- `400`: documento firmado.
- `400`: temporal incompleto/no existe/no PDF/hash invalido.
- `400`: pagina duplicada/fuera de rango.
- `400`: PDF temporal corrupto o multipagina.
- `500`: excepcion no controlada en controller.

## 11. Inyeccion de dependencias

Archivo:

```text
DocuArchi.Api/Program.cs
```

Registros agregados:

```text
IReemplazoPaginasPdfAnotadasService -> ReemplazoPaginasPdfAnotadasService
IPdfPageReplacementService -> PdfPageReplacementService
```

No se agrego repositorio nuevo para SCRUM-249; se reutilizaron repositorios/modelos ya existentes del reemplazo PDF, almacenamiento, firma y auditoria.

## 12. Pruebas implementadas

Controller:

- `PostPaginasAnotadas_CuandoServicioOk_RetornaOk`
- `PostPaginasAnotadas_CuandoFaltaAlias_RetornaBadRequest`
- `PostPaginasAnotadas_CuandoUsuarioInvalido_RetornaBadRequest`
- `PostPaginasAnotadas_CuandoServicioFalla_RetornaBadRequest`

PDF:

- reemplaza una pagina y conserva total;
- rechaza temporal multipagina;
- rechaza pagina fuera de rango;
- reemplaza multiples paginas;
- rechaza paginas duplicadas;
- rechaza PDF temporal corrupto;
- preserva portrait/landscape;
- conserva paginas no modificadas.
- conserva tamaño/orientacion original en paginas reemplazadas aunque el temporal tenga otro formato.
- re-cifra la salida cuando el original protegido se abre con `OriginalPdfPassword`.
- rechaza render frontend desfasado por hash de documento.
- rechaza render frontend desfasado por geometria de pagina.
- acepta reemplazo cuando hash, geometria y fingerprint coinciden, y audita solo flags derivados.
- prueba de regresion del reemplazo completo usando el mismo ejecutor compartido.

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "PdfPageReplacementServiceTests|ReemplazoPdfControllerTests" --no-restore
```

Resultado:

```text
16 passed, 0 failed, 0 skipped
```

## 13. Diagramas

Los diagramas estan separados del documento principal:

- `diagramas/SCRUM-249-Diagrama-Secuencia.md`
- `diagramas/SCRUM-249-Diagrama-Clases.md`
- `diagramas/SCRUM-249-Diagrama-Estados.md`
- `diagramas/SCRUM-249-Casos-Uso.md`

## 14. Consideraciones para personas externas al proyecto

Para entender el flujo, leer en este orden:

1. `SCRUM-249-Requerimientos-Tecnicos.md`
2. `SCRUM-249-Integracion-Frontend-Reemplazo-Paginas-PDF-Anotadas.md`
3. `SCRUM-249-Implementacion-Detallada.md`
4. `SCRUM-249-Procesamiento-PDF.md`
5. `SCRUM-249-Auditoria-LogDocuArchi.md`
6. Diagramas en la carpeta `diagramas`

La idea central es: el frontend sube un PDF anotado por cada pagina modificada; cada pagina conserva su propio `RutaTemporalId` y `ArchivoTemporalId`; el backend valida ownership y estado por ruta; iText copia todas las paginas del original, sustituyendo las indicadas; luego se respalda el original, se reemplaza el archivo final y se audita la operacion.
