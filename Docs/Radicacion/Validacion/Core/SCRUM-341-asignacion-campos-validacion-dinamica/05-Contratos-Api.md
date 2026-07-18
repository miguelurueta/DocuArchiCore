# Contratos API

## Autenticacion

Todos los endpoints involucrados requieren JWT:

```http
Authorization: Bearer {jwt}
```

Claims esperados:

| Claim | Uso |
|---|---|
| `defaulalias` | Alias de base de datos validado por backend. No se recibe desde frontend. |
| Usuario/claims existentes | Se conservan segun politica actual de radicacion. |

## Endpoint De Carga De Plantilla

```http
GET /api/PlantillaRadicado/listaPlantilla
```

Contrato existente:

- No cambia ruta.
- No cambia request.
- No rompe campos existentes.
- Agrega metadata aditiva por campo.

Metadata aditiva:

```json
{
  "name_campo": "CODIGOCLIENTE",
  "disable_campo": 1,
  "validacionDinamicaDestino": true,
  "validacionDinamicaOrigen": "CODIGOCLIENTE",
  "idScriptOrigen": 799
}
```

Evidencia E2E:

```json
{
  "httpStatus": 200,
  "success": true,
  "totalCampos": 13,
  "dynamicDestinationNames": ["CODIGOCLIENTE"]
}
```

## Endpoint De Asignacion Dinamica

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
Content-Type: application/json
```

Controller:

`PlantillaRadicacionController.AsignarCamposValidacionDinamica`

Request:

```json
{
  "idScript": 799,
  "campoRadicacion": "CODIGOCLIENTE",
  "idPlantillaRadicacion": 67,
  "idRegistroValidacion": "172"
}
```

Campos request:

| Campo | Tipo | Requerido | Regla |
|---|---|---:|---|
| `idScript` | number | Si | Mayor que cero. Debe existir y estar activo. |
| `campoRadicacion` | string | Si | Debe corresponder al campo del script activo. |
| `idPlantillaRadicacion` | number | Si | Mayor que cero. Define plantilla destino. |
| `idRegistroValidacion` | string | Si | Identificador del registro fuente seleccionado. |

Response success:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 799,
    "campoRadicacion": "CODIGOCLIENTE",
    "cantidadCampos": 1,
    "campos": [
      {
        "nombreCampo": "CODIGOCLIENTE",
        "tipoCampo": "VARCHAR",
        "valor": "valor-normalizado",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  },
  "meta": {
    "status": "OK",
    "requestId": "trace-id"
  },
  "errors": []
}
```

Response funcional con error:

```json
{
  "success": false,
  "message": "VALIDACION_DINAMICA_FIELD_NOT_ALLOWED",
  "data": null,
  "meta": {
    "status": "VALIDACION_DINAMICA_FIELD_NOT_ALLOWED",
    "requestId": "trace-id"
  },
  "errors": [
    {
      "code": "VALIDACION_DINAMICA_FIELD_NOT_ALLOWED",
      "message": "Campo de radicacion no permitido para el script."
    }
  ]
}
```

## Codigos HTTP

| Codigo | Escenario |
|---:|---|
| 200 | Asignacion exitosa o lista vacia funcional. |
| 400 | Request invalido, claim faltante, script no valido, campo no permitido, destino/fuente no encontrados. |
| 401 | Token ausente o invalido segun politica existente. |
| 403 | Usuario no autorizado segun politica existente. |
| 500 | Error inesperado sanitizado. |

## Codigos Funcionales

| Codigo | Escenario | Accion frontend sugerida |
|---|---|---|
| `VALIDACION_DINAMICA_REQUEST_INVALID` | Request incompleto o invalido. | Revisar payload enviado y no reintentar automaticamente. |
| `VALIDACION_DINAMICA_CLAIM_REQUIRED` | Falta `defaulalias`. | Cerrar sesion o renovar token. |
| `VALIDACION_DINAMICA_SCRIPT_NOT_FOUND` | Script no existe/inactivo. | Mostrar error funcional y refrescar plantilla. |
| `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED` | Campo no corresponde al script. | No aplicar valores; revisar metadata local. |
| `VALIDACION_DINAMICA_DESTINATION_NOT_FOUND` | Destino no existe en plantilla. | Refrescar plantilla y reportar configuracion. |
| `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND` | Registro fuente no existe. | Solicitar nueva seleccion al usuario. |
| `VALIDACION_DINAMICA_REPOSITORY_ERROR` | Error controlado de persistencia. | Mostrar error y permitir reintento manual. |
| `VALIDACION_DINAMICA_UNEXPECTED` | Error inesperado. | Mostrar error generico con requestId. |

## Compatibilidad

- `listaPlantilla` solo agrega propiedades nuevas.
- Los destinos dinamicos se identifican por `name_campo`.
- No se modifica contrato de autocomplete.
- No se modifica registro de radicacion.
- No se cambia Swagger de dominios nuevos; la ruta `api/PlantillaRadicado` ya pertenece a Radicacion.

## Sanitizacion

No exponer en response ni logs publicos:

- SQL.
- Stack traces.
- Connection strings.
- Tokens.
- Passwords.
- Valores completos sensibles.
