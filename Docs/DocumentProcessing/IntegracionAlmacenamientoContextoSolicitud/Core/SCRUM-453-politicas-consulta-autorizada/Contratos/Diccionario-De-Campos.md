# Diccionario de DTOs públicos

Fuente: cuatro archivos DTO del alcance, inventario Roslyn y contratos reales. Namespace MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud. DeclaredRequired solo refleja modificador C#, no obligación funcional. En requests, Required de DataAnnotations exige presencia; null en tipos nullable permite detectar omisiones de false/0. Responses se construyen en servidor, no se envían de vuelta como request. Tipos internos Models se inventarían en04 y no equivalen a JSON público.

Request DTOs con JsonUnmappedMemberHandling.Disallow rechazan campos ajenos. GET admite solo propiedades del DTO FromQuery. Los DTOs de salida no tienen validación MVC de entrada; sus Range no sustituyen la construcción correcta en el servicio. Tipos long/ulong exigen considerar precisión JS. C# string? e int? admiten null; string no nullable puede inicializarse vacío y no significa Required de entrada.

## ResumeStorageProcessingOperationRequestDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| expectedRevision | ExpectedRevision: long? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión positiva observada de la intención u operación existente. |
| idempotencyKey | IdempotencyKey: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(120, MinimumLength = 1); System.Text.Json.Serialization.JsonPropertyNameAttribute("idempotencyKey") | Clave de repetición administrativa; no concede autorización. |

## RetryStorageProcessingIntentRequestDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| expectedRevision | ExpectedRevision: long? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión positiva observada de la intención u operación existente. |
| idempotencyKey | IdempotencyKey: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(120, MinimumLength = 1); System.Text.Json.Serialization.JsonPropertyNameAttribute("idempotencyKey") | Clave de repetición administrativa; no concede autorización. |

## StartStorageProcessingBackfillRequestDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| batchSize | BatchSize: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("batchSize") | Tamaño del lote de recorrido durable. |
| gabinete | Gabinete: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| idempotencyKey | IdempotencyKey: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(120, MinimumLength = 1); System.Text.Json.Serialization.JsonPropertyNameAttribute("idempotencyKey") | Clave de repetición administrativa; no concede autorización. |

## StorageProcessingIntentPageDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| items | Items: System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto> | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("items") | Intenciones de la página. |
| page | Page: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| total | Total: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("total") | Total exacto del filtro autorizado. |

## StorageProcessingIntentQueryDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| documentId | DocumentId: long? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional del gabinete autorizado. |
| gabinete | Gabinete: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Page: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| status | Status: string? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A(waiting_physical_confirmation&#124;ready&#124;paused&#124;dispatched&#124;completed&#124;failed&#124;cancelled&#124;obsolete)\\z"); System.Text.Json.Serialization.JsonPropertyNameAttribute("status") | Estado de intención del catálogo vigente. |

## StorageProcessingIntentSummaryDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| attempts | Attempts: int | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("attempts") | Intentos de despacho efectivamente registrados. |
| contentVersion | ContentVersion: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("contentVersion") | Versión del conjunto confirmado cuando se materializó. |
| createdAt | CreatedAt: System.DateTime | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("createdAt") | Fecha de creación UTC. |
| documentId | DocumentId: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional del gabinete autorizado. |
| extractorVersion | ExtractorVersion: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("extractorVersion") | Versión del extractor. |
| gabinete | Gabinete: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| intentId | IntentId: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("intentId") | Identificador de intención del ámbito autenticado. |
| lastErrorCode | LastErrorCode: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("lastErrorCode") | Código público controlado del último fallo, sin detalle crudo. |
| profileVersion | ProfileVersion: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("profileVersion") | Versión del perfil de extracción. |
| revision | Revision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("revision") | Revisión usada para concurrencia optimista. |
| status | Status: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("status") | Estado de intención del catálogo vigente. |
| updatedAt | UpdatedAt: System.DateTime? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("updatedAt") | Fecha de modificación UTC cuando existe. |

## StorageProcessingOperationAcceptedDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| operationId | OperationId: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("operationId") | Identificador público opaco de la operación. |
| status | Status: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("status") | Estado de intención del catálogo vigente. |
| statusUrl | StatusUrl: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("statusUrl") | Ruta relativa de consulta; coincide con Location. |

## StorageProcessingOperationStatusDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingOperationDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| checkpoint | Checkpoint: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("checkpoint") | Referencia opaca de avance; no es SQL ni ruta. |
| createdAt | CreatedAt: System.DateTime | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("createdAt") | Fecha de creación UTC. |
| failedCount | FailedCount: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("failedCount") | Documentos con fallo registrado. |
| finishedAt | FinishedAt: System.DateTime? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("finishedAt") | Fecha de finalización UTC cuando existe. |
| gabinete | Gabinete: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| kind | Kind: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("kind") | Tipo de operación administrativa. |
| operationId | OperationId: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("operationId") | Identificador público opaco de la operación. |
| processedCount | ProcessedCount: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("processedCount") | Documentos procesados por la operación. |
| revision | Revision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("revision") | Revisión usada para concurrencia optimista. |
| skippedCount | SkippedCount: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("skippedCount") | Documentos omitidos conforme a política y vigencia. |
| status | Status: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("status") | Estado de intención del catálogo vigente. |
| updatedAt | UpdatedAt: System.DateTime? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("updatedAt") | Fecha de modificación UTC cuando existe. |

## StorageProcessingPauseDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| effectivePaused | EffectivePaused: bool | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("effectivePaused") | Pausa operativa efectiva. |
| gabinete | Gabinete: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| paused | Paused: bool | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("paused") | Pausa explícita; false también debe enviarse como valor presente. |
| revision | Revision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("revision") | Revisión del nivel consultado. |

## StorageProcessingPolicyDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| baseRevision | BaseRevision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("baseRevision") | Revisión de política base considerada. |
| cabinetRevision | CabinetRevision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("cabinetRevision") | Revisión de override considerada. |
| effectiveEnabled | EffectiveEnabled: bool | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("effectiveEnabled") | Habilitación efectiva de procesamiento. |
| effectivePaused | EffectivePaused: bool | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("effectivePaused") | Pausa operativa efectiva. |
| gabinete | Gabinete: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| maxBytes | MaxBytes: ulong? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("maxBytes") | Límite positivo de bytes, sujeto a los límites efectivos del perfil. |
| maxPages | MaxPages: int? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("maxPages") | Límite positivo de páginas, sujeto al perfil efectivo. |
| mode | Mode: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("mode") | Modo base enabled/disabled, o override inherit/enabled/disabled. |
| profileKey | ProfileKey: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("profileKey") | Perfil configurado; su existencia y compatibilidad se comprueban en servidor. |
| revision | Revision: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("revision") | Revisión del nivel consultado. |

## StorageProcessingPolicyQueryDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| gabinete | Gabinete: string? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |

## UpdateStorageProcessingPauseRequestDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| expectedRevision | ExpectedRevision: long? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "0", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión observada; cero permite crear una política todavía ausente. |
| gabinete | Gabinete: string? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| paused | Paused: bool? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("paused") | Pausa explícita; false también debe enviarse como valor presente. |

## UpdateStorageProcessingPolicyRequestDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| expectedRevision | ExpectedRevision: long? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "0", "9223372036854775807"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("expectedRevision") | Revisión observada; cero permite crear una política todavía ausente. |
| gabinete | Gabinete: string? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| maxBytes | MaxBytes: ulong? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(ulong), "1", "18446744073709551615"); System.Text.Json.Serialization.JsonPropertyNameAttribute("maxBytes") | Límite positivo de bytes, sujeto a los límites efectivos del perfil. |
| maxPages | MaxPages: int? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("maxPages") | Límite positivo de páginas, sujeto al perfil efectivo. |
| mode | Mode: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A(enabled&#124;disabled&#124;inherit)\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.Text.Json.Serialization.JsonPropertyNameAttribute("mode") | Modo base enabled/disabled, o override inherit/enabled/disabled. |
| profileKey | ProfileKey: string? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A\\S(?:.{0,78}\\S)?\\z"); System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("profileKey") | Perfil configurado; su existencia y compatibilidad se comprueban en servidor. |

## StorageProcessingDocumentTextDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| availability | Availability: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("availability") | Disponibilidad real; no equivale al número de coincidencias. |
| contentVersion | ContentVersion: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("contentVersion") | Versión del conjunto confirmado. |
| diagnostics | Diagnostics: System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto> | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("diagnostics") | Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias. |
| documentId | DocumentId: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional que restringe la búsqueda. |
| extractorVersion | ExtractorVersion: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("extractorVersion") | Versión del extractor aplicado. |
| fragments | Fragments: System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextFragmentDto> | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("fragments") | Fragmentos seguros de la página cuando están disponibles. |
| gabinete | Gabinete: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Page: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| profileVersion | ProfileVersion: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("profileVersion") | Versión del perfil aplicado. |

## StorageProcessingSearchItemDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| availability | Availability: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("availability") | Disponibilidad real; no equivale al número de coincidencias. |
| contentVersion | ContentVersion: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("contentVersion") | Versión del conjunto confirmado. |
| documentId | DocumentId: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional que restringe la búsqueda. |
| extractorVersion | ExtractorVersion: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("extractorVersion") | Versión del extractor aplicado. |
| fragmentReference | FragmentReference: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("fragmentReference") | Referencia de fragmento de la extracción exacta. |
| gabinete | Gabinete: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| logicalFileId | LogicalFileId: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("logicalFileId") | Nombre lógico validado, sin directorio físico. |
| pageNumber | PageNumber: int? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("pageNumber") | Página conocida; null cuando el formato no la provee. |
| profileVersion | ProfileVersion: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("profileVersion") | Versión del perfil aplicado. |
| snippet | Snippet: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("snippet") | Extracto de hasta 320 caracteres, limitado por el servicio. |

## StorageProcessingSearchPageDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| diagnostics | Diagnostics: System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingTextDiagnosticDto> | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("diagnostics") | Diagnósticos de archivos autorizados y vigentes; no convierte una extracción fallida en ausencia de coincidencias. |
| items | Items: System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchItemDto> | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("items") | Coincidencias autorizadas vigentes. |
| page | Page: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | Solo salida; conservar null cuando corresponda | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| total | Total: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("total") | Total del conjunto autorizado antes de paginar. |

## StorageProcessingSearchQueryDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| documentId | DocumentId: long? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional que restringe la búsqueda. |
| gabinete | Gabinete: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Page: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |
| query | Query: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(200, MinimumLength = 3); System.Text.Json.Serialization.JsonPropertyNameAttribute("query") | Texto literal; se valida longitud tras quitar espacios exteriores. |

## StorageProcessingTextDiagnosticDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| code | Code: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("code") | Código público controlado de disponibilidad. |
| documentId | DocumentId: long | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("documentId") | Documento opcional que restringe la búsqueda. |
| logicalFileId | LogicalFileId: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("logicalFileId") | Nombre lógico validado, sin directorio físico. |
| technicalCode | TechnicalCode: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("technicalCode") | Causa conocida del procesador; null cuando no está acreditada. |
| technicalDetail | TechnicalDetail: string? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("technicalDetail") | Detalle controlado de la causa, disponible también en Production. |
| userMessage | UserMessage: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("userMessage") | Mensaje funcional seguro. |

## StorageProcessingTextFragmentDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Salida: solo servidor.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| logicalFileId | LogicalFileId: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("logicalFileId") | Nombre lógico validado, sin directorio físico. |
| pageNumber | PageNumber: int? | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("pageNumber") | Página conocida; null cuando el formato no la provee. |
| referenceKey | ReferenceKey: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("referenceKey") | Referencia opaca de evidencia exacta. |
| sequence | Sequence: int | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("sequence") | Secuencia del fragmento dentro del archivo. |
| text | Text: string | Solo salida; conservar null cuando corresponda | System.Text.Json.Serialization.JsonPropertyNameAttribute("text") | Contenido del fragmento autorizado. |

## StorageProcessingTextQueryDto

Repo: MiApp.DTOs. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`. Entrada: consultar uso exacto path/query/body en05.

| Campo JSON | Propiedad C# / tipo | Obligación funcional | Atributos | Descripción/regla |
|---|---|---|---|---|
| fileId | FileId: long? | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(typeof(long), "1", "9223372036854775807"); System.Text.Json.Serialization.JsonPropertyNameAttribute("fileId") | Archivo lógico del manifiesto opcional; no es una ruta. |
| gabinete | Gabinete: string? | Sí (DataAnnotations Required) | System.ComponentModel.DataAnnotations.RegularExpressionAttribute("\\A[A-Za-z0-9_]{1,80}\\z"); System.ComponentModel.DataAnnotations.RequiredAttribute; System.ComponentModel.DataAnnotations.StringLengthAttribute(80); System.Text.Json.Serialization.JsonPropertyNameAttribute("gabinete") | Gabinete solicitado; el servidor debe acreditarlo dentro de la base autenticada. |
| page | Page: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 2147483647); System.Text.Json.Serialization.JsonPropertyNameAttribute("page") | Página pública contada desde uno. |
| pageSize | PageSize: int | No; ver regla condicional/default de05 | System.ComponentModel.DataAnnotations.RangeAttribute(1, 100); System.Text.Json.Serialization.JsonPropertyNameAttribute("pageSize") | Cantidad máxima de elementos de la página. |

## Condiciones que no expresan solo atributos

Mode inherit está prohibido para base; Query.Trim debe mantener>=3. Perfil/motor/límites se acreditan en servicio. Gabinete/IDs se acreditan contra identidad y permisos. Retry/resume requieren CAS/lease/estado/versión válidos. Backfill conserva checkpoint; idempotencyKey no es autorización. Defaults page=1,pageSize=25,batchSize=25 provienen de inicializadores. Una revisión0 solo es válida para alta de política/pausa aún ausentes.
