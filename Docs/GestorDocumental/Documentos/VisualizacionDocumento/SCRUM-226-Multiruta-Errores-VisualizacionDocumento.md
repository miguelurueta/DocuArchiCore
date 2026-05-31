# SCRUM-226 - Visualizacion Documento multiruta y detalle de errores

## Alcance

SCRUM-226 actualiza `POST /api/gestor-documental/documentos/visualizacion/resolve` para resolver documentos fisicos usando multiples rutas activas por gabinete sin romper el contrato actual del frontend.

Se preserva:

- endpoint `POST /api/gestor-documental/documentos/visualizacion/resolve`
- endpoint `GET /api/gestor-documental/documentos/visualizacion/download/{token}`
- claims JWT `defaulalias` y `usuarioid`
- `AppResponses<VisualizacionDocumentoResponseDto?>`
- flujo PDF original
- flujo TIF/TIFF a PDF temporal
- token temporal asociado al usuario autenticado

## Flujo tecnico

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as VisualizacionDocumentoController
    participant SVC as VisualizacionDocumentoService
    participant LOC as IReemplazoPdfDocumentLocationRepository
    participant RUT as IStorageRouteRepository
    participant FS as FileSystem
    participant TIF as ITifToPdfConverterService

    FE->>API: POST /resolve { nombreGabinete, idDocumento }
    API->>API: Validar defaulalias / usuarioid
    API->>SVC: ResolveAsync(request, alias, usuarioId)
    SVC->>LOC: GetLocationByIdAsync(gabinete, idDocumento, alias)
    LOC-->>SVC: DISC / IDEX / PAG
    SVC->>RUT: GetRoutesAsync(gabinete, alias)
    RUT-->>SVC: rutas activas orden_rut ASC, IDRUT ASC
    loop por ruta deduplicada
        SVC->>FS: Resolver carpeta legacy segura
        SVC->>FS: Buscar DIG{idDocumento:D8}.*
    end
    alt PDF/imagen original
        SVC-->>API: UrlTemporal + ContentType original
    else TIF/TIFF
        SVC->>TIF: BuildTemporaryPdfFromTiffAsync
        TIF-->>SVC: PDF temporal
        SVC-->>API: UrlTemporal + application/pdf
    end
    API-->>FE: AppResponses success
```

## Consulta de rutas

Fuente: `system1rut`.

Filtros obligatorios:

- `gabinete = @nombreGabinete`
- `tipo_rut = 1`
- `est_rut = 1`

Orden obligatorio:

- `orden_rut ASC`
- `IDRUT ASC`

Implementacion:

- `StorageRouteRepository.GetRoutesAsync`
- `DapperCrudEngine`
- `QueryOptions`
- `OrderByFields`

No se permite SQL manual, `QueryAsync` directo, `ExecuteAsync` directo ni interpolacion SQL.

## Fallback multiruta

El service evalua rutas en orden de prioridad. Para cada ruta:

1. Valida `ruta_gabi`, `orden_rut` e `IDRUT`.
2. Normaliza la raiz fisica para detectar duplicados.
3. Construye carpeta legacy con `StorageFolderLegacyPolicy`.
4. Valida canonicalizacion con `IStoragePathResolver.ResolveSafePath`.
5. Busca archivos `DIG{idDocumento:D8}.*`, excluyendo XML.
6. Si encuentra archivo valido, corta la iteracion y genera token temporal.
7. Si falla, registra warning y continua con la siguiente ruta.

Si todas las rutas fallan, retorna `success=false` con `meta.status = validation`.

## Validaciones runtime

Antes de resolver filesystem se valida:

- request nulo
- `defaulalias` vacio
- `usuarioid <= 0`
- `NombreGabinete` vacio
- `IdDocumento <= 0`
- metadata nula
- `DISC <= 0`
- `IDEX <= 0`
- `PAG < 0`
- rutas inexistentes
- `ruta_gabi` vacia
- `orden_rut` o `IDRUT` no mapeados
- path traversal o ruta fuera de raiz

## Contrato de errores

Se mantiene `AppResponses<T>`.

`message`:

- diagnostico tecnico resumido
- sanitizado
- sin rutas fisicas
- sin stacktrace

`errors[].Message`:

- mensaje de usuario
- accionable
- compatible con toast warning/error

Ejemplo:

```json
{
  "success": false,
  "message": "Resolve visualizacion fallo: archivo fisico no encontrado | idDocumento=15416 | gabinete=contabil | rutasEvaluadas=2",
  "meta": {
    "status": "validation"
  },
  "errors": [
    {
      "type": "Validation",
      "field": "storage",
      "message": "No se encontró documento físico para visualización"
    }
  ]
}
```

## Matriz backend a toast

| HTTP | meta.status | Tipo | Frontend |
|---|---|---|---|
| 200 | success | OK | render visor |
| 400 | validation | Validation | `toast.warning` |
| 400 | business | Business | `toast.warning` |
| 401 | n/a | Auth | `toast.warning` |
| 403 | forbidden | Forbidden | `toast.error` |
| 500/red | error | Infrastructure | `toast.error` |

## Observabilidad

Eventos esperados:

- resolve iniciado
- ruta evaluada
- ruta duplicada omitida
- carpeta fisica faltante
- archivo fisico faltante
- ruta ganadora
- token generado por respuesta exitosa
- fallo inesperado controlado

Campos recomendados:

- `idDocumento`
- `nombreGabinete`
- `usuarioId`
- `defaultDbAlias`
- `rutaIntentoIndex`
- `ordenRuta`
- `idRuta`
- `rutasEvaluadas`
- `rutaGanadoraIndex`
- `failReason`
- `durationMs`

## Seguridad

- No se exponen rutas fisicas en response.
- No se exponen canonical paths.
- No se exponen stacktraces.
- El token temporal sigue en memoria y queda asociado al `usuarioId`.
- `download/{token}` no entrega archivo si el token no pertenece al usuario autenticado.

## Evidencia inicial

Comando focal ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageRouteRepositoryTests|VisualizacionDocumentoServiceTests"
```

Resultado:

- Total: 13
- Passed: 13
- Failed: 0
- Skipped: 0

Warnings observados:

- `NU1900` por consulta de vulnerabilidades NuGet sin acceso a `https://api.nuget.org/v3/index.json`.
- Warnings legacy preexistentes de nulabilidad/analyzers en proyectos compartidos.

Suite completo ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj
```

Resultado global observado:

- Total: 773
- Passed: 759
- Failed: 3
- Skipped: 11

Fallos no relacionados con SCRUM-226:

- `InitialContentEditorControllerTests.GetInitialContent_CuandoClaimInvalido_RetornaBadRequest`
- `InitialContentEditorControllerTests.GetInitialContent_CuandoServiceOk_RetornaOk`
- `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk`
