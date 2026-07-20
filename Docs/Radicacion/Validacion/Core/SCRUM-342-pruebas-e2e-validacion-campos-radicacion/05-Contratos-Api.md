# Contratos API

## GET `/api/PlantillaRadicado/listaPlantilla`

Controller: `PlantillaRadicacionController.SolicitaEstructuraCamposRadicacion`

Autenticacion: Bearer token.

Claim requerido: `defaulalias`.

Response esperado: `AppResponses<List<Class_config_general_service>>`.

Validaciones E2E:

- HTTP 200.
- `success=true`.
- `data` es arreglo.
- La lista de destinos con `validacionDinamicaDestino=true` coincide con la relacion activa descubierta en DB.

## POST `/api/PlantillaRadicado/validacion-dinamica/asignar-campos`

Controller: `PlantillaRadicacionController.AsignarCamposValidacionDinamica`

Autenticacion: Bearer token.

Claim requerido: `defaulalias`.

Request:

```json
{
  "IdScript": 799,
  "CampoRadicacion": "CODIGOCLIENTE",
  "IdPlantillaRadicacion": 67,
  "IdRegistroValidacion": "172"
}
```

Response success:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 799,
    "campoRadicacion": "CODIGOCLIENTE",
    "campos": [
      {
        "nombreCampo": "CODIGOCLIENTE",
        "tipoCampo": "VARCHAR",
        "valor": "...",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  },
  "meta": {
    "status": "OK",
    "requestId": "..."
  }
}
```

Codigos HTTP:

| HTTP | Escenario | Contrato |
|---|---|---|
| 200 | Asignacion correcta | `success=true`, `data.campos` no vacio |
| 400 | Request invalido o script invalido | `success=false`, codigo `VALIDACION_DINAMICA_*` |
| 401 | Sin token | Bloqueo por autenticacion |
| 500 | Error inesperado | Error sanitizado |

Errores funcionales verificados:

- `VALIDACION_DINAMICA_REQUEST_INVALID` para `IdScript` invalido.

## Codigos Funcionales

| Codigo | HTTP esperado | Escenario | Accion esperada |
|---|---|---|---|
| `OK` | 200 | Asignacion correcta | Aplicar campos destino |
| `VALIDACION_DINAMICA_REQUEST_INVALID` | 400 | Request incompleto o `IdScript <= 0` | Mostrar error funcional |
| `VALIDACION_DINAMICA_SCRIPT_NOT_FOUND` | 400 | Script inexistente o inactivo | Revisar configuracion de plantilla |
| `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED` | 400 | Campo origen no corresponde al script | Corregir metadata enviada |
| `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND` | 400 | No se resuelve fuente o fila seleccionada | Revisar datos de validacion |
| `VALIDACION_DINAMICA_DESTINATION_NOT_FOUND` | 400 | Destino no existe en plantilla | Revisar relacion fuente/destino |
| `VALIDACION_DINAMICA_UNEXPECTED` | 500 | Error inesperado | Mostrar mensaje generico |

## Sanitizacion

La evidencia E2E no debe persistir:

- Tokens Bearer.
- Passwords.
- Connection strings.
- Valor real de campos destino.
- Stack traces.

El test reemplaza cualquier propiedad `Valor` o `valor` por `***redacted***` dentro de responses guardados.

Compatibilidad:

- No cambia nombres de propiedades.
- No cambia ruta.
- No agrega requerimientos nuevos al frontend.
