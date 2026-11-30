# StorageProcessingPolicyDtos

Repo: **MiApp.DTOs**. Ruta: `DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs`.

Contratos/modelos del módulo; propiedades y reglas públicas en el diccionario.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## UpdateStorageProcessingPolicyRequestDto.Validate

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto`. Acceso Public.

**Firma exacta:**

```text
Validate(validationContext: System.ComponentModel.DataAnnotations.ValidationContext): System.Collections.Generic.IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult>
```

**Responsabilidad:** Impide solicitar herencia para la política base, que no tiene un nivel superior.

**Validaciones y comportamiento:** Valida combinaciones del DTO (herencia de base o longitud efectiva de consulta) sin consultar datos ni autorizar. XML describe el parámetro real y la secuencia de errores; se conserva la firma de IValidatableObject.

**Parámetros:** validationContext: System.ComponentModel.DataAnnotations.ValidationContext.

| Parámetro | Significado real |
|---|---|
| validationContext | Contexto de DataAnnotations de esta petición. |

**Retorno:** `System.Collections.Generic.IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult>`. Rechazo de modo base inválido o secuencia vacía cuando la combinación es válida.

**Errores/excepciones:** La validación devuelve ValidationResult, no ejecuta SQL ni autorización; la frontera MVC proyecta400 conforme05.

**Dependencias:** System.ComponentModel.DataAnnotations; sin IO, DI ni autorización. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** No registra logs ni correlación por sí mismo.

**Pruebas que lo cubren:** [ StorageProcessingAdmissionTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdmissionTests.cs), [ StorageProcessingDispatchRepositoryTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchRepositoryTests.cs), [ StorageProcessingDomainTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDomainTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** IValidatableObject.Validate(ValidationContext) impone firma y nombre; System.ComponentModel.DataAnnotations ejecuta este contrato.

**Trazabilidad semántica histórica:** ``MiApp.DTOs:DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyDtos.cs:MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto.Validate`0(:ValidationContext)``; hash miembro `0e6083dac4aa52ec5de35400a1decd3322b28f5b8b5667911522408484e3b916` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
