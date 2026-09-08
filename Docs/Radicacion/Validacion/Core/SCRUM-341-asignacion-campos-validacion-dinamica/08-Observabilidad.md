# Observabilidad

## Campos De Trazabilidad

| Campo | Fuente | Uso |
|---|---|---|
| `requestId` | `HttpContext.TraceIdentifier` | Correlacion de errores y E2E. |
| `idScript` | Request | Identificar configuracion de validacion. |
| `campoRadicacion` | Request | Identificar campo origen. |
| `idPlantillaRadicacion` | Request | Identificar plantilla destino. |
| `cantidadCampos` | Response | Validar campos asignados. |
| `meta.Status` | Response | Codigo funcional o estado OK. |
| `errors[].Code` | Response | Diagnostico funcional. |

## Fases Del Flujo

| Fase | Descripcion | Error asociado |
|---|---|---|
| `validacion_request` | Validar campos obligatorios y alias. | `VALIDACION_DINAMICA_REQUEST_INVALID`, `VALIDACION_DINAMICA_CLAIM_REQUIRED` |
| `consulta_script` | Leer script activo. | `VALIDACION_DINAMICA_SCRIPT_NOT_FOUND` |
| `validacion_campo` | Confirmar campo del script. | `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED` |
| `resolucion_relacion` | Leer `rel_campos_val_radic`. | `VALIDACION_DINAMICA_REPOSITORY_ERROR` |
| `consulta_fuente` | Leer fila fuente por registro seleccionado. | `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND` |
| `normalizacion_destino` | Resolver tipo/longitud y normalizar valores. | `VALIDACION_DINAMICA_DESTINATION_NOT_FOUND` |

## Evidencia E2E

Archivo:

`Tools/e2e-agent/reports/scrum-341-validacion-dinamica-live/summary.json`

Valores relevantes:

```json
{
  "login": {
    "statusCode": 200
  },
  "listaPlantilla": {
    "httpStatus": 200,
    "success": true,
    "dynamicDestinationNames": ["CODIGOCLIENTE"]
  },
  "asignacion": {
    "httpStatus": 200,
    "success": true,
    "cantidadCampos": 1
  }
}
```

## Restricciones De Logs

No registrar:

- Tokens.
- Passwords.
- Connection strings.
- SQL sensible.
- Stack traces completos en respuesta.
- Valores completos con datos personales.
- Contenido documental.

Permitido registrar:

- `requestId`.
- Codigo funcional.
- Ids tecnicos no sensibles.
- Conteo de campos destino.
- Duracion por fase si se agrega timer.
