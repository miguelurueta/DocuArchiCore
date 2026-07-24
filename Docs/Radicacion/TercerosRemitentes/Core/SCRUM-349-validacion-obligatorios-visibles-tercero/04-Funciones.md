# Funciones

## `CrearAsync`

Ruta:

`MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Parametros principales:

- `TerceroGuardarRequestDto request`: contiene `idScript` y diccionario `campos`.
- `string defaultAlias`: alias de base resuelto desde claims.
- `string requestId`: identificador de trazabilidad.
- `int usuarioId`: usuario autenticado.

Retorno:

- `AppResponses<TerceroOperacionResponseDto>`

Errores funcionales relevantes:

- `TERCEROS_CREAR_REQUIRED_FIELD`
- `TERCEROS_CREAR_FIELD_NOT_ALLOWED`
- `TERCEROS_CREAR_FIELD_TYPE_INVALID`

Firma:

```csharp
Task<AppResponses<TerceroOperacionResponseDto>> CrearAsync(
    TerceroGuardarRequestDto request,
    string defaultAlias,
    string requestId,
    int usuarioId)
```

Dependencias:

- `ICamposPlantillaValidacionR`
- `ITercerosPlantillaValidacionRepository`
- `ILogger<TercerosPlantillaValidacionService>`
- `ErrorResponseFactory`

Observabilidad:

- Conserva `requestId`.
- Retorna `meta.Status` con codigo funcional.
- No expone SQL, stack trace ni datos sensibles.

## `ActualizarAsync`

Ruta:

`MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Parametros principales:

- `int idRegistro`: identificador del tercero.
- `TerceroActualizarRequestDto request`: contiene `idScript` y diccionario `campos`.
- `string defaultAlias`: alias de base resuelto desde claims.
- `string requestId`: identificador de trazabilidad.
- `int usuarioId`: usuario autenticado.

Retorno:

- `AppResponses<TerceroOperacionResponseDto>`

Errores funcionales relevantes:

- `TERCEROS_EDITAR_REQUIRED_FIELD`
- `TERCEROS_EDITAR_FIELD_NOT_ALLOWED`
- `TERCEROS_EDITAR_FIELD_TYPE_INVALID`

Firma:

```csharp
Task<AppResponses<TerceroOperacionResponseDto>> ActualizarAsync(
    int idRegistro,
    TerceroActualizarRequestDto request,
    string defaultAlias,
    string requestId,
    int usuarioId)
```

Dependencias:

- `ICamposPlantillaValidacionR`
- `ITercerosPlantillaValidacionRepository`
- `ILogger<TercerosPlantillaValidacionService>`
- `ErrorResponseFactory`

Observabilidad:

- Conserva `requestId`.
- Retorna `meta.Status` con codigo funcional.
- No expone SQL, stack trace ni datos sensibles.

## `ValidateCamposGuardar`

Responsabilidad:

- Normalizar campos enviados.
- Validar whitelist contra metadata.
- Validar tipos.
- Validar obligatorios efectivos.
- Bloquear cambios de primary key.

Regla SCRUM-349:

```csharp
Visible_Campo == 1 && Obligatorio_Campo == 1 && !primaryKey
```

Campos no visibles omitidos no se agregan al payload persistido.

Firma:

```csharp
private static ValidationResult ValidateCamposGuardar(
    IReadOnlyDictionary<string, object?> campos,
    IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR> metadata,
    string campoPrimaryKey,
    string requiredCode,
    string fieldNotAllowedCode,
    string typeInvalidCode)
```

Dependencias:

- Metadata `CAMPOS_PLANTILLA_VALIDACION_PQR`.
- Catalogo de errores existente.
- Helpers internos de normalizacion y validacion.

Observabilidad:

- No registra valores de campos.
- Devuelve codigo funcional para que el caller construya `AppResponses`.

## Pruebas Agregadas

Ruta:

`tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs`

- `CrearAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField`
- `CrearAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField`
- `ActualizarAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField`
- `ActualizarAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField`

## E2E Agregada

Ruta:

`Tools/e2e-agent/test/scrum349TercerosObligatorioOculto.live.e2e.test.js`

Responsabilidad:

- Descubrir plantilla viva.
- Seleccionar campo candidato no primary key.
- Cambiar temporalmente metadata a visible obligatorio y validar error.
- Cambiar temporalmente metadata a oculto obligatorio y validar exito.
- Restaurar metadata y limpiar registro creado.
