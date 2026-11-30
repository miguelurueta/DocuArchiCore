# StorageProcessingResultModels

Repo: **MiApp.Models**. Ruta: `Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingResultModels.cs`.

Contratos/modelos del módulo; propiedades y reglas públicas en el diccionario.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingFileResult..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult`. Acceso Public.

**Firma exacta:**

```text
.ctor(ManifestFileId: long, LogicalFileId: string, Availability: string, DocprocJobId: long?, Processor: string?, ArtifactId: long?, TextLength: int?, MeanConfidence: decimal?, ErrorCode: string?): No aplica
```

**Responsabilidad:** Inspección interna de un archivo que conserva el contrato posicional existente y la causa del procesador.

**Validaciones y comportamiento:** Registro interno: conserva los nueve parámetros posicionales del contrato histórico y añade propiedad ProcessorErrorCode separada; XML explica parámetros reales y no atribuye una ruta pública al archivo lógico.

**Parámetros:** ManifestFileId: long, LogicalFileId: string, Availability: string, DocprocJobId: long?, Processor: string?, ArtifactId: long?, TextLength: int?, MeanConfidence: decimal?, ErrorCode: string?.

| Parámetro | Significado real |
|---|---|
| ManifestFileId | Archivo del manifiesto confirmado. |
| LogicalFileId | Identificador lógico sin ubicación física. |
| Availability | Disponibilidad observada del resultado. |
| DocprocJobId | Job padre existente o null. |
| Processor | Procesador registrado del archivo. |
| ArtifactId | Artefacto de texto disponible o null. |
| TextLength | Longitud de texto conocida o null. |
| MeanConfidence | Confianza OCR conocida o null. |
| ErrorCode | Código histórico de disponibilidad del archivo. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** No aplica una validación HTTP por construir el modelo; los consumidores acreditan invariantes y errores.

**Dependencias:** ManifestFileId: long, LogicalFileId: string, Availability: string, DocprocJobId: long?, Processor: string?, ArtifactId: long?, TextLength: int?, MeanConfidence: decimal?, ErrorCode: string? Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** No registra logs ni correlación por sí mismo.

**Pruebas que lo cubren:** [ StorageProcessingTextQueryServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingTextQueryServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Models:Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingResultModels.cs:MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingFileResult.primary(:long,:string,:string,:long?,:string?,:long?,:int?,:decimal?,:string?)``; hash miembro `fd971eaaeafd1944f77375448b042f2732e480311d92807c5be69e22c0028a44` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
