# DocumentProcessingErrorResponseFactory

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/Core/DocumentProcessingErrorResponseFactory.cs`.

Compatibilidad de Build histórico y proyección de descriptor/causas seguras; SecondaryFailure preserva fallos de rollback.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## DocumentProcessingErrorResponseFactory.Build

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.Core`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorResponseFactory`. Acceso Public.

**Firma exacta:**

```text
Build<T>(code: string, requestId: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
```

**Responsabilidad:** Conserva el contrato de errores histórico de jobs y delega la proyección segura al mecanismo compartido.

**Validaciones y comportamiento:** Conserva código, mensaje y status del catálogo histórico de jobs y delega la proyección al descriptor compartido; no cambia el contrato anterior.

**Parámetros:** code: string, requestId: string, error: System.Exception? = null.

| Parámetro | Significado real |
|---|---|
| code | Código del catálogo histórico de jobs. |
| requestId | Correlación de la petición. |
| error | Causa interna opcional que no se serializa directamente. |

**Retorno:** `MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`. Respuesta compatible con message/Code/status previos y diagnóstico seguro.

**Errores/excepciones:** Conserva catálogo histórico de jobs y delega la factory; código histórico fuera de catálogo mantiene ArgumentOutOfRangeException. No cambia message/Code/HTTP del consumidor previo.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeRetryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeRetryTests.cs), [ StorageProcessingAdmissionTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdmissionTests.cs), [ StorageProcessingDispatchPipelineTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchPipelineTests.cs), [ StorageProcessingDomainTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDomainTests.cs), [ StorageProcessingMySqlTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingMySqlTests.cs), [ StorageProcessingRecoveryMySqlTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingRecoveryMySqlTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/Core/DocumentProcessingErrorResponseFactory.cs:MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorResponseFactory.Build`1(:string,:string,:Exception?)``; hash miembro `feab83a2abdf34dee677238f8e35a4d0a6db62c9da5be0dbb7690c70babd71b8` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## DocumentProcessingErrorResponseFactory.CrearErrorDesdeDescriptor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.Core`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorResponseFactory`. Acceso Public.

**Firma exacta:**

```text
CrearErrorDesdeDescriptor<T>(descriptor: MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor, requestId: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
```

**Responsabilidad:** Reutiliza descriptor, diagnóstico controlado, sanitización y detección de fallos secundarios del módulo.

**Validaciones y comportamiento:** Proyecta el descriptor controlado mediante Metadata/KnownCause/Sanitize y detección secundaria existentes; no serializa la excepción ni su texto crudo.

**Parámetros:** descriptor: MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor, requestId: string, error: System.Exception? = null.

| Parámetro | Significado real |
|---|---|
| descriptor | Descriptor controlado del catálogo de la superficie revisada. |
| requestId | Correlación de la petición. |
| error | Causa interna opcional, excluida del envelope. |

**Retorno:** `MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`. Envelope de error sin mensajes crudos del proveedor.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_ARTIFACT_MISSING. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** No hay prueba directa identificada por nombre de método/tipo; las pruebas de consumidores se registran en07. Riesgo residual: no se afirma cobertura de rama ni porcentaje individual. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/Core/DocumentProcessingErrorResponseFactory.cs:MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorResponseFactory.CrearErrorDesdeDescriptor`1(:DocumentProcessingErrorDescriptor,:string,:Exception?)``; hash miembro `daa05a8248455facf74e65948bc4513e4ea6bb8933855788e25c9d0afad626d4` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
