# Contratos API

## POST /api/PlantillaRadicado/terceros/formulario

El endpoint mantiene request, ruta, seguridad y wrapper `AppResponses<TerceroFormularioResponseDto>`.

Metodo HTTP: `POST`
Ruta: `/api/PlantillaRadicado/terceros/formulario`
Controller: `TercerosPlantillaValidacionController`
Accion: formulario dinamico de tercero/remitente.
Autenticacion: Bearer JWT.
Claim requerido: `defaulalias`.
Headers relevantes: `Authorization`, `Content-Type: application/json`.

Request JSON:

```json
{
  "IdScript": 794,
  "Modo": "crear"
}
```

Response JSON: `AppResponses<TerceroFormularioResponseDto>`.

## Campos Nuevos

| Campo | Tipo | Fuente | Regla |
|---|---|---|---|
| `MaxLength` | `int?` | `Tipo_Campo` | `VARCHAR(n)`, `CHAR(n)`, `NVARCHAR(n)` retornan `n`; otros tipos retornan `null` |
| `ValidaCapitalText` | `bool` | `valida_capital_text` | `1` retorna `true`; otro valor retorna `false` |

## Ejemplo

```json
{
  "NombreCampo": "Nombre_Remitente",
  "AliasCampo": "Nombre peticionario",
  "TipoCampo": "VARCHAR(100)",
  "MaxLength": 100,
  "Orden": 0,
  "Visible": true,
  "Obligatorio": true,
  "ValidaCapitalText": true,
  "EsPrimaryKey": false,
  "EsCampoNombre": true,
  "EsCampoIdentificacion": false,
  "Control": "autocomplete",
  "Autocomplete": true,
  "Valor": null
}
```

## Compatibilidad

No se remueven propiedades existentes. `TipoCampo` queda como dato tecnico informativo; frontend debe usar `MaxLength`.

## Codigos HTTP Y Codigos Funcionales

El cambio no introduce codigos funcionales nuevos. Se conservan los codigos del flujo existente:

| HTTP | Escenario |
|---|---|
| 200 | formulario retornado |
| 400 | request o regla funcional invalida |
| 401 | autenticacion faltante o invalida |
| 403 | permisos insuficientes |
| 500 | error inesperado sanitizado |

## AppResponses

El wrapper conserva `success`, `message`, `data`, `meta`, `errors` y `requestId` segun el patron existente.

## Validaciones

- `MaxLength` no se inventa para tipos no textuales.
- `ValidaCapitalText` depende de `valida_capital_text`.
- `Obligatorio` conserva `Obligatorio_Campo == 1`.
- Campos invisibles no se retornan.

## Ejemplo Error

```json
{
  "success": false,
  "message": "Error funcional sanitizado",
  "data": null,
  "meta": {
    "Status": "ERROR",
    "RequestId": "trace-id"
  },
  "errors": []
}
```

## Sanitizacion

No se exponen SQL, connection strings, tokens, rutas fisicas ni stack traces completos.
