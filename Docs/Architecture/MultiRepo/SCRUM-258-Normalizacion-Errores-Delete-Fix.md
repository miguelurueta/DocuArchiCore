# SCRUM-258 - Normalizacion de errores de EliminarDocumento

## Resumen

SCRUM-258 corrige la regresion de contrato HTTP/MVC en `DeleteDocumentoController` y normaliza el envelope de errores de eliminacion documental sin activar `DELETE_STORAGE_ENGINE_V2` ni cambiar reglas funcionales de borrado.

El cambio afecta codigo productivo en:

- `DocuArchi.Api`
- `MiApp.Services`

El repo coordinador `DocuArchiCore` conserva OpenSpec, documentacion y pruebas de contrato.

## Causa raiz

La normalizacion previa centralizo estados HTTP dentro de `MiApp.Services` usando conceptos de ASP.NET y el controlador devolvia errores con `StatusCode(...)` de forma generica.

Eso introduce dos problemas:

- `400` dejaba de materializarse como `BadRequestObjectResult`.
- `404` dejaba de materializarse como `NotFoundObjectResult`.
- La capa `MiApp.Services` quedaba acoplada al stack HTTP/MVC para resolver errores del caso de uso.

En paralelo, `DeleteErrorResponseFactory` no estaba preservando correctamente el mensaje tecnico seguro recibido como `sourceMessage` dentro de `AppError.Message`.

## Contrato HTTP/MVC

El contrato objetivo queda asi:

| Codigo HTTP | Resultado MVC esperado | Uso |
|---|---|---|
| 400 | `BadRequestObjectResult` | validacion, feature flag deshabilitado |
| 404 | `NotFoundObjectResult` | documento o relacion no encontrada |
| 403 | `ObjectResult` con `StatusCode = 403` | permisos/ownership |
| 409 | `ObjectResult` con `StatusCode = 409` | bloqueos funcionales o concurrencia |
| 500 | `ObjectResult` con `StatusCode = 500` | errores tecnicos no recuperables |

La decision tecnica fue crear un mapper HTTP en API:

```text
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteHttpResultMapper.cs
```

Ese mapper es el unico punto que traduce status enteros del catalogo a resultados MVC concretos.

## Contrato de Services

`MiApp.Services` conserva el catalogo de errores de DELETE, pero no debe depender del stack MVC para esta normalizacion.

Para SCRUM-258 se corrigio el boundary especifico:

- `DeleteErrorCatalog` ya no usa `Microsoft.AspNetCore.Http.StatusCodes`.
- `DeleteErrorResponseFactory` no usa tipos MVC/HTTP.
- Los status HTTP quedan como enteros dentro del descriptor.
- La traduccion a `ActionResult` queda en `DocuArchi.Api`.

Nota arquitectonica: `MiApp.Services` puede conservar dependencias ASP.NET preexistentes en otras areas del proyecto. SCRUM-258 no intenta resolver toda esa deuda; solo evita que la normalizacion de errores DELETE agregue o conserve ese acoplamiento.

## Sanitizacion

`DeleteErrorResponseFactory` preserva `sourceMessage` seguro en `AppError.Message` y mantiene `AppError.UserMessage = descriptor.UserMessage`.

Se sanitizan:

- rutas Windows;
- rutas Linux;
- rutas UNC;
- consultas SQL;
- passwords/secrets/tokens;
- bearer tokens;
- cookies/connection strings;
- stack traces;
- saltos de linea;
- mensajes excesivos.

Si el codigo de error no existe o el descriptor queda inconsistente, el factory cae a `DEL-INT-UNEXPECTED` con `requestId` garantizado.

## AppSettings

No se activa `DELETE_STORAGE_ENGINE_V2`.

El valor de desarrollo queda:

```json
"DELETE_STORAGE_ENGINE_V2": false
```

No se conserva `CleanupIntervalMinutes` como parte de SCRUM-258 porque pertenece a configuracion operacional fuera del alcance de normalizacion de errores.

## Validaciones ejecutadas

| Validacion | Resultado | Observacion |
|---|---|---|
| `openspec.cmd validate scrum-258-normalizacion-errores-eliminar-documento --strict` | Passed | PostHog fallo por red restringida, no invalida OpenSpec |
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore -p:UseSharedCompilation=false -m:1` | Passed | 0 warnings, 0 errores en compilacion incremental final |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore -p:UseSharedCompilation=false -m:1` | Passed | 0 warnings, 0 errores en compilacion incremental final |
| `dotnet build DocuArchiCore.sln --no-restore -p:UseSharedCompilation=false -m:1` | Passed | 1 warning NU1510 existente en `DocuArchiCore.csproj` |
| `dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore -p:UseSharedCompilation=false -m:1` | Passed | 23 warnings existentes de nulabilidad/tests |
| Tests focales `DeleteDocumentoControllerTests`, `DeleteErrorResponseFactoryTests`, `EliminarDocumentoUseCaseTests` | Passed | 39/39 |
| `StorageAnexoRespuestaErrorTests` | Failed preexistente/no relacionado | `Catalog_ShouldExposeAllRequiredCodes` espera solo `STORAGE_ANEXO_RESPUESTA_*`, pero el catalogo tambien expone `DELETE_RESPONSE_ATTACHMENT_*` |

## Riesgos residuales

- `MiApp.Services` conserva deuda historica de dependencias ASP.NET en otras zonas del proyecto.
- `StorageAnexoRespuestaErrorTests.Catalog_ShouldExposeAllRequiredCodes` requiere ajuste de criterio o separacion de catalogos en otro ticket.
- El cambio no valida comportamiento real contra base de datos ni filesystem; solo contrato unitario, compilacion y envelope de errores.

## Criterios cerrados

- `400` vuelve a `BadRequestObjectResult`.
- `404` vuelve a `NotFoundObjectResult`.
- `403/409/500` preservan status explicito.
- `MiApp.Services` no referencia MVC/HTTP en la normalizacion de errores DELETE.
- `sourceMessage` seguro se conserva en `AppError.Message`.
- Mensajes sensibles se redactan.
- `UserMessage` se mantiene desde descriptor.
- `DELETE_STORAGE_ENGINE_V2` permanece deshabilitado.
