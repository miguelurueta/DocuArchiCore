# Funciones

## `TercerosPlantillaValidacionPermissionService.ObtenerPermisos`

Repo: `MiApp.Services`
Responsabilidad: construir `TerceroPermisosDto` desde claims JWT actuales.
Parametros: ninguno.
Retorno: `TerceroPermisosDto`.
Dependencias: `ICurrentUserService`.
Pruebas: `TercerosPlantillaValidacionControllerTests.ObtenerFormulario_CuandoServiceOk_RetornaOk`.

## `ValidarFormulario`

Repo: `MiApp.Services`
Firma: `AppResponses<TerceroFormularioResponseDto>? ValidarFormulario(TerceroFormularioRequestDto request, string requestId)`
Responsabilidad: exigir adicionar para `modo=crear` y editar para `modo=editar`.
Errores: `TERCEROS_PERMISOS_VALIDATION`, `TERCEROS_PERMISOS_FORBIDDEN`.

## `ValidarAutocomplete`

Repo: `MiApp.Services`
Firma: `AppResponses<List<TerceroCampoAutocompleteOptionDto>>? ValidarAutocomplete(string requestId)`
Responsabilidad: permitir autocomplete solo si existe al menos un permiso de tercero.
Errores: `TERCEROS_PERMISOS_FORBIDDEN`.

## `ValidarCrear`, `ValidarEditar`, `ValidarEliminar`

Repo: `MiApp.Services`
Responsabilidad: validar el claim puntual de la mutacion.
Retorno: `null` si autorizado o `AppResponses<TerceroOperacionResponseDto>` si bloqueado.

## `TercerosPlantillaValidacionService.ObtenerFormularioAsync`

Repo: `MiApp.Services`
Cambio: acepta opcionalmente `TerceroPermisosDto` y lo copia al response.
Compatibilidad: conserva overload anterior, que devuelve permisos en `false` por defecto.

## `CurrentUserService.HasPermission`

Repo: `MiApp.Services`
Cambio: compara permisos con `Trim()` y `StringComparison.OrdinalIgnoreCase`.
Retorno: `bool`.
