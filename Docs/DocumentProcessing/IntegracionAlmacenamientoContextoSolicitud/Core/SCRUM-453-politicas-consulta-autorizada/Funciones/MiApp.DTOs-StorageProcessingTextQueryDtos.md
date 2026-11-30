# StorageProcessingTextQueryDtos

Repo: **MiApp.DTOs**. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs`.

Contratos/modelos del módulo; propiedades y reglas públicas en el diccionario.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingSearchQueryDto.Validate

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto`. Acceso Public.

**Firma exacta:**

```text
Validate(validationContext: System.ComponentModel.DataAnnotations.ValidationContext): System.Collections.Generic.IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult>
```

**Responsabilidad:** Rechaza consultas cuyo contenido efectivo sea demasiado corto aunque incluyan espacios exteriores.

**Validaciones y comportamiento:** Valida combinaciones del DTO (herencia de base o longitud efectiva de consulta) sin consultar datos ni autorizar. XML describe el parámetro real y la secuencia de errores; se conserva la firma de IValidatableObject.

**Parámetros:** validationContext: System.ComponentModel.DataAnnotations.ValidationContext.

| Parámetro | Significado real |
|---|---|
| validationContext | Contexto de DataAnnotations de la consulta. |

**Retorno:** `System.Collections.Generic.IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult>`. Rechazo de consulta corta o secuencia vacía; no ejecuta búsqueda ni evalúa permisos.

**Errores/excepciones:** La validación devuelve ValidationResult, no ejecuta SQL ni autorización; la frontera MVC proyecta400 conforme05.

**Dependencias:** System.ComponentModel.DataAnnotations; sin IO, DI ni autorización. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** No registra logs ni correlación por sí mismo.

**Pruebas que lo cubren:** [ StorageProcessingAdmissionTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdmissionTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDomainTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDomainTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** IValidatableObject.Validate(ValidationContext) impone firma y nombre; System.ComponentModel.DataAnnotations ejecuta este contrato.

**Trazabilidad semántica histórica:** ``MiApp.DTOs:DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryDtos.cs:MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto.Validate`0(:ValidationContext)``; hash miembro `f9f9e9e4fc6e75d41b97522e5410633721575fb0aa9ba28e6b4b96dbc04b497e` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
