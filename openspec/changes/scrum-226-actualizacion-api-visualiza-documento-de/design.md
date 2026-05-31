## Context

- Jira issue key: `SCRUM-226`
- Jira summary: `ACTUALIZACION-API-VISUALIZA-DOCUMENTO-DETALLE-ERRORES`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-226

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Current Flow

La API actual resuelve visualizacion con este pipeline:

1. `VisualizacionDocumentoController.Resolve`
2. Valida claims JWT `defaulalias` y `usuarioid`
3. `VisualizacionDocumentoService.ResolveAsync`
4. `IReemplazoPdfDocumentLocationRepository.GetLocationByIdAsync`
5. `IStorageRouteRepository.GetRouteAsync`
6. `IStorageFolderLegacyPolicy.ResolveFolder`
7. `IStoragePathResolver.ResolveSafePath`
8. Busqueda fisica de `DIG{idDocumento:D8}`
9. Conversion TIF a PDF si aplica
10. Registro de token temporal en `IMemoryCache`
11. `download/{token}` entrega el archivo si el token pertenece al usuario

El punto debil es el paso 5: solo se obtiene una ruta de `system1rut`. Para gabinetes con multiples rutas activas, una primera ruta sin carpeta/archivo produce error aunque otra ruta ordenada pueda resolver el documento.

## Goals

- Resolver documentos usando multiples rutas activas por gabinete.
- Aplicar fallback ordenado por prioridad (`orden_rut ASC`, `IDRUT ASC`).
- Deduplicar rutas fisicas repetidas.
- Mantener endpoint, DTOs publicos y `AppResponses<T>`.
- Mantener flujo TIF/PDF/token/download.
- Evitar paths fisicos, canonical paths, stacktraces y secretos en responses.
- Separar diagnostico tecnico backend (`message`) del mensaje de usuario (`errors[].Message`).
- Garantizar que todo acceso a DB use `DapperCrudEngine` + `QueryOptions`.

## Data Access Design

`StorageRouteRepository` debe exponer un nuevo metodo:

```csharp
Task<IReadOnlyList<StorageRouteModel>> GetRoutesAsync(string nombreGabinete, string defaultDbAlias);
```

Reglas de consulta:

- Tabla: `system1rut`
- Filtros:
  - `gabinete = nombreGabinete.Trim()`
  - `tipo_rut = 1`
  - `est_rut = 1`
- Columnas minimas:
  - `gabinete AS NombreGabinete`
  - `ruta_gabi AS RutaAlmacenamiento`
  - `orden_rut AS OrdenRuta`
  - `IDRUT AS IdRuta`
- Orden obligatorio:
  - `orden_rut ASC`
  - `IDRUT ASC`
- Acceso permitido:
  - `IDapperCrudEngine.GetAllAsync<T>(QueryOptions)`
  - `QueryOptions.OrderByFields`
- Acceso prohibido:
  - SQL manual
  - `QueryAsync` directo
  - `ExecuteAsync` directo
  - concatenacion/interpolacion SQL

`GetRouteAsync` debe mantenerse para compatibilidad con almacenamiento, reemplazo PDF y eliminacion. Puede reutilizar internamente `GetRoutesAsync(...).FirstOrDefault()` si no rompe las pruebas existentes.

`StorageRouteModel` requiere mapear `OrdenRuta` e `IdRuta` para observabilidad y ordenamiento verificable. Este cambio es interno y no modifica DTOs publicos.

## Service Design

`VisualizacionDocumentoService.ResolveAsync` debe conservar la firma actual:

```csharp
Task<AppResponses<VisualizacionDocumentoResponseDto?>> ResolveAsync(
    VisualizacionDocumentoRequestDto request,
    string defaultDbAlias,
    int usuarioId);
```

Flujo propuesto:

1. Validar request, alias, usuario, gabinete e idDocumento.
2. Obtener metadata del documento con `IReemplazoPdfDocumentLocationRepository`.
3. Validar metadata:
   - `DISC > 0`
   - `IDEX > 0`
   - `PAG >= 0`
   - `IdAlmacen` consistente con `request.IdDocumento` cuando aplique
4. Obtener rutas activas con `GetRoutesAsync`.
5. Validar que exista al menos una ruta con `RutaAlmacenamiento`.
6. Deduplicar rutas por path canonico normalizado.
7. Para cada ruta ordenada:
   - construir carpeta legacy con `StorageFolderLegacyPolicy`
   - calcular path seguro con `IStoragePathResolver.ResolveSafePath`
   - validar existencia de carpeta
   - resolver archivos `DIG{idDocumento:D8}` excluyendo XML
   - si hay archivo valido, detener fallback
   - si falla, registrar warning estructurado y continuar
8. Si todas fallan, retornar validation controlado.
9. Si el archivo es TIF/TIFF o tiene sidecars numericos, mantener conversion TIF->PDF.
10. Registrar token temporal en cache por usuario y retornar `UrlTemporal`.

## Runtime Validation

Validaciones obligatorias antes de ejecutar resolucion fisica:

- `request == null`
- `defaultDbAlias` vacio
- `usuarioId <= 0`
- `NombreGabinete` vacio o whitespace
- `IdDocumento <= 0`
- metadata nula
- `DISC <= 0`
- `IDEX <= 0`
- `PAG < 0`
- rutas nulas/vacias
- `ruta_gabi` nula/vacia
- `orden_rut` ausente o no mapeable
- `IDRUT` ausente o no mapeable cuando se use para desempate
- path traversal o ruta fuera de raiz
- source-of-truth inconsistente entre request y metadata

Si una validacion falla:

- No continuar al siguiente paso riesgoso.
- No ejecutar acceso fisico si la metadata/ruta base es invalida.
- Retornar `AppResponses` con `meta.status = "validation"` salvo errores de infraestructura controlados.
- Loggear detalle tecnico internamente.

## Error Contract

Se preserva `AppResponses<VisualizacionDocumentoResponseDto?>`.

Reglas:

- `message`: diagnostico tecnico resumido y sanitizado para backend/soporte.
- `errors[].Message`: texto amigable y accionable para usuario.
- `meta.Status`: compatible con frontend (`validation`, `business`, `forbidden`, `error`, `success`).
- No incluir rutas fisicas completas, canonical paths, stacktrace ni detalles sensibles.

Ejemplo:

```json
{
  "success": false,
  "message": "Resolve visualizacion fallo: documento fisico no encontrado | idDocumento=15416 | gabinete=contabil | rutasEvaluadas=2",
  "meta": { "status": "validation" },
  "errors": [
    {
      "type": "Validation",
      "field": "storage",
      "message": "No se encontro documento fisico para visualizacion"
    }
  ]
}
```

Compatibilidad toast:

- `400` + `validation` o `business`: `toast.warning`
- `401`: `toast.warning`
- `403`, red, infraestructura o fallback inesperado: `toast.error`

## Observability

Logs requeridos:

- Information:
  - resolve iniciado
  - ruta evaluada
  - hit exitoso
  - token generado
- Warning:
  - carpeta faltante
  - archivo faltante
  - ruta duplicada
  - ruta inaccesible/timeout
  - metadata incompleta
- Error:
  - path traversal
  - source-of-truth inconsistente
  - fallo inesperado de resolucion fisica
  - fallo conversion TIF/PDF

Campos recomendados:

- `idDocumento`
- `nombreGabinete`
- `usuarioId`
- `defaultDbAlias`
- `totalRutasEvaluadas`
- `rutaIntentoIndex`
- `ordenRuta`
- `idRuta`
- `rutaGanadoraIndex`
- `resultadoIntento`
- `failReason`
- `extensionResolved`
- `fileResolutionMode`
- `durationMs`

Las rutas fisicas completas solo pueden aparecer en logs internos cuando sean necesarias para soporte; nunca en response.

## Security

- Construccion de rutas solo con `StorageFolderLegacyPolicy`, `Path.Combine` e `IStoragePathResolver.ResolveSafePath`.
- No concatenar paths manualmente.
- Validar que toda ruta final quede bajo la raiz de almacenamiento.
- No exponer rutas fisicas, canonical paths ni stacktraces.
- Mantener token temporal asociado al `usuarioId` y TTL actual de 15 minutos.

## Cache Policy

Cache de rutas queda opcional para esta implementacion. Si se implementa:

- TTL maximo recomendado: 5 minutos.
- Key por `defaultDbAlias` + `nombreGabinete`.
- Nunca cache infinita.
- Debe respetar cambios de configuracion al reiniciar la API.

## Tests

Repository:

- `GetRoutesAsync` consulta `system1rut` con filtros legacy.
- Usa `OrderByFields` con `orden_rut ASC`, `IDRUT ASC`.
- `GetRouteAsync` mantiene `Limit = 1` o devuelve primera ruta compatible.
- Error de engine se transforma en excepcion controlada.

Service:

- primera ruta sin carpeta/archivo y segunda ruta exitosa.
- todas las rutas fallan y retorna validation controlado.
- rutas duplicadas se evalua una sola vez y genera warning.
- metadata con `DISC <= 0`, `IDEX <= 0` o `PAG < 0` no intenta fisico.
- `ruta_gabi` vacia no intenta fisico.
- path traversal se controla sin exponer path.
- flujo PDF original conserva token y content type.
- flujo TIF/TIFF conserva conversion a PDF.

Controller:

- endpoint `POST /api/gestor-documental/documentos/visualizacion/resolve` intacto.
- claims `defaulalias` y `usuarioid` siguen obligatorias.
- `success=false` retorna `BadRequest`.
- response con `UrlTemporal` genera `UrlTemporalAbsoluta`.
- split `message` tecnico / `errors[].Message` usuario.
- `meta.status` compatible con frontend.

## Implementation Notes

- No crear controller nuevo.
- No crear endpoint nuevo.
- No duplicar repository de rutas.
- Evitar refactors ajenos al flujo de visualizacion.
- Si las pruebas requieren filesystem, usar directorios temporales por test y limpiar al terminar.
- Si se requiere abstraccion para filesystem solo debe agregarse si reduce acoplamiento y facilita pruebas sin tocar comportamiento publico.

## Validation Command

Ejecutar antes de cerrar refinamiento/implementacion:

```powershell
openspec.cmd validate scrum-226-actualizacion-api-visualiza-documento-de
```
