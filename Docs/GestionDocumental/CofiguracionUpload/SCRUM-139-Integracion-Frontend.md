# SCRUM-139 — Integración Frontend — Configuración Upload

## API

- Método: `GET`
- Ruta: `/api/gestor-documental/configuracion-upload`
- Querystring requerido: `nameProceso`
- Claim requerido: `defaulalias` (usado como `defaultDbAlias`)

## Request

Ejemplo:

`GET /api/gestor-documental/configuracion-upload?nameProceso=EDITOR`

## Contrato de respuesta

Tipo desde SCRUM-315: `AppResponses<List<ConfiguracionUploadResponseDto>>`

### Wrapper: `AppResponses<T>`

Definición (DTO real): `..\MiApp.DTOs\DTOs\Utilidades\AppResponses.cs`

- `success` (bool): indica si la operación fue exitosa.
- `message` (string): mensaje de estado (`YES`, `Sin resultados`, mensaje de validación/error).
- `data` (T): para este endpoint, lista de `ConfiguracionUploadResponseDto`.
- `meta` (AppMeta|null): no se usa en este endpoint (puede venir `null`).
- `errors` (object[]|null): lista de errores. En validación/errores controlados suele contener `AppError`.

### DTO: `ConfiguracionUploadResponseDto`

Definición: `..\MiApp.DTOs\DTOs\GestorDocumental\ConfiguracionUpload\ConfiguracionUploadResponseDto.cs`

- `IdConfigUploadGestion` (int?)
- `ExtensionUpload` (string?)
- `LengUpload` (long?)
- `NameProceso` (string?)
- `EstadoProceso` (int?)

Campos:

- `success`: `true | false`
- `message`: texto de estado
- `data`: lista de `ConfiguracionUploadResponseDto`
- `errors`: lista de errores (si aplica)

## Ejemplos de respuesta

### 1) Con resultados (`message = "YES"`)

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "idConfigUploadGestion": 1,
      "extensionUpload": "PDF",
      "lengUpload": 10485760,
      "nameProceso": "WF_RADICACION",
      "estadoProceso": 1
    }
  ],
  "meta": null,
  "errors": []
}
```

- `success = true`
- `data` contiene elementos

SCRUM-315 mantiene compatibilidad funcional con el request frontend existente. En el ambiente publicado validado, el request esperado es:

`GET /DocuArchiApi/api/gestor-documental/configuracion-upload?nameProceso=CORRESPO`

El response debe venir poblado, no con campos `null`:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdConfigUploadGestion": 3,
      "ExtensionUpload": ".PDF,.DOC,.DOCX,.ZIP,.XLS,.XLSX",
      "LengUpload": 600000000,
      "NameProceso": "CORRESPO",
      "EstadoProceso": 1
    }
  ],
  "meta": null,
  "errors": []
}
```

### 2) Sin resultados (`message = "Sin resultados"`)

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": [],
  "meta": null,
  "errors": []
}
```

- `success = true`
- `data = []`
- `message = "Sin resultados"`

### 3) Error / validación (ej: `nameProceso` vacío)

```json
{
  "success": false,
  "message": "NameProceso requerido",
  "data": [],
  "meta": null,
  "errors": [
    {
      "type": "Validation",
      "field": "nameProceso",
      "message": "NameProceso requerido"
    }
  ]
}
```

- `success = false`
- `data = []`
- `errors` contiene `AppError`

## UX recomendaciones

- Empty state: mostrar “Sin resultados” y permitir reintentar/ajustar `nameProceso`.
- Error state: mostrar `message` y, si existe, detalle de `errors`.

