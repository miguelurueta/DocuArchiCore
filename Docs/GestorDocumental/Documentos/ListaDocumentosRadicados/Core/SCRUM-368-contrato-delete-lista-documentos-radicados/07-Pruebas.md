# Pruebas

## Cobertura agregada

- Origen válido: normalización, `DocumentId`, `IdAlmacen`, gabinete, `SourceModule`, `CanDelete` y mapeo DELETE.
- Origen inválido: `CanDelete=false`, sin acción de eliminar.
- Origen ausente: respuesta de filas válida y sin origen de eliminación.
- `ver_documento` conserva compatibilidad con `DocumentId`.
- `eliminar_item` no devuelve `deleted` ficticio.
- Excepción de repository: error sanitizado con código, mensaje de usuario y `requestId`.

## Evidencia

| Comando | Resultado | Evidencia |
| --- | --- | --- |
| `dotnet build ../MiApp.Services/MiApp.Services.csproj --no-restore` | Correcto, 0 errores. | Salida local de compilación. |
| `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore` | Correcto, 0 errores; advertencias preexistentes. | Salida local de compilación. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ListaDocumentosRadicadoServiceTests\|FullyQualifiedName~ListaDocumentosRadicadosContractRegressionTests"` | Correcto: 19 superadas, 0 fallidas. | Incluye unitarias de service y contrato de controller/DTO. |

Para permitir compilar el proyecto de pruebas se actualizan cinco mocks preexistentes de `TercerosPlantillaValidacionServiceTests` con el parámetro ya obligatorio `camposModificados`; no cambia código de producción ni comportamiento de este SCRUM.

## E2E

No se ejecuta E2E porque este cambio backend no incluye la implementación frontend que debe enviar `SourceModule`, ni hay ambiente documental autorizado disponible. La cobertura alternativa son pruebas unitarias y de contrato; antes de desplegar debe verificarse manualmente el query y el DELETE contra un gabinete de prueba autorizado.
