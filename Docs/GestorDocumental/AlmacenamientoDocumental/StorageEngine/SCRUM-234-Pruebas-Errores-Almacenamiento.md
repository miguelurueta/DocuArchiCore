# SCRUM-234 Pruebas Errores Almacenamiento

## Objetivo

Validar que los errores de almacenamiento sean seguros, estables y compatibles con frontend.

## Casos cubiertos

| Caso | Esperado |
|---|---|
| Request null | `STO-VAL-REQUEST-NULL`, `meta.status=validation` |
| Gabinete vacio | `STO-VAL-GABINETE-REQUIRED` |
| Documentos vacio | `STO-VAL-DOCUMENTOS-REQUIRED` |
| Error transaccional | `STO-DB-TRANSACTION-FAILED`, HTTP 500 |
| Error fisico | `STO-FS-COPY-FAILED`, sin ruta fisica |
| Alias faltante | `STO-AUTH-ALIAS-REQUIRED` |
| Usuario no resoluble | `STO-AUTH-USER-UNRESOLVED` |
| Feature disabled | `STO-BIZ-FEATURE-DISABLED` |
| Chunk invalido | `STO-TMP-CHUNK-INVALID` |
| Catalogo incompleto | falla test de descriptor |

## Pruebas automatizadas

- `StorageErrorCatalogTests`
- `AlmacenarDocumentoUseCaseTests`
- `AlmacenamientoDocumentalControllerTests`

## Comando focal

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageErrorCatalogTests|AlmacenarDocumentoUseCaseTests|AlmacenamientoDocumentalControllerTests"
```

Resultado SCRUM-234:

- Total: 37
- Passed: 37
- Failed: 0
- Skipped: 0

## Suite completa

Comando:

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
```

Resultado observado:

- Passed: 788
- Failed: 3
- Skipped: 11
- Total: 802

Fallos no relacionados con almacenamiento:

- `InitialContentEditorControllerTests.GetInitialContent_CuandoClaimInvalido_RetornaBadRequest`
- `InitialContentEditorControllerTests.GetInitialContent_CuandoServiceOk_RetornaOk`
- `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk`

## Validaciones de seguridad

Las pruebas verifican que:

- no se exponga SQL en `message`
- no se exponga password/token en `message`
- no se exponga ruta fisica en `message`
- `errors[].Message` sea amigable
- `errors[].Code` exista
- `meta.requestId` exista
