# Contratos API

## Crear Tercero

Metodo HTTP: `POST`

Ruta: `api/PlantillaRadicado/terceros`

Controller: `TercerosPlantillaValidacionController`

Accion: crear tercero/remitente dinamico.

Autenticacion/autorizacion: Bearer token, claim `defaulalias`, permiso real de crear tercero.

Claims requeridos: `defaulalias` y claims de usuario usados por el permission service existente.

Feature flags: no agrega feature flag nuevo.

Headers relevantes:

| Header | Uso |
|---|---|
| `Authorization: Bearer <token>` | Autenticacion. |
| `Content-Type: application/json` | Body JSON. |
| `Accept: application/json` | Response JSON. |

Request JSON sin confirmacion:

```json
{
  "idScript": 794,
  "campos": {
    "Nombre_Remitente": "TAX META",
    "IDENTIFICACION": "999123456"
  }
}
```

Response JSON con homonimia:

```json
{
  "success": false,
  "message": "Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar.",
  "data": {
    "idScript": 794,
    "idRegistro": 0,
    "duplicidad": {
      "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
      "accion": "PERMITIR_CON_CONFIRMACION",
      "comparador": "EXACTO_NORMALIZADO",
      "campos": [
        {
          "nombreCampo": "Nombre_Remitente",
          "normalizador": "NOMBRE_SIN_SUFIJO_JURIDICO",
          "valorNormalizado": "TAX META",
          "requiereUnicoCampo": true
        }
      ],
      "candidatos": [
        {
          "idRegistro": 152,
          "texto": "TAX META S. A.",
          "valores": {
            "Nombre_Remitente": "TAX META S. A."
          }
        }
      ]
    },
    "homonimia": {
      "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
      "accion": "PERMITIR_CON_CONFIRMACION",
      "comparador": "EXACTO_NORMALIZADO"
    }
  },
  "meta": {
    "status": "TERCEROS_HOMONIMIA_REQUIERE_REVISION",
    "requestId": "trace-id"
  },
  "errors": [
    {
      "code": "TERCEROS_HOMONIMIA_REQUIERE_REVISION",
      "userMessage": "Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar."
    }
  ]
}
```

Request JSON con confirmacion:

```json
{
  "idScript": 794,
  "confirmarHomonimia": true,
  "codigoConfirmacionHomonimia": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "homonimia": {
    "confirmada": true,
    "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
    "candidatosRevisados": [152]
  },
  "campos": {
    "Nombre_Remitente": "TAX META",
    "IDENTIFICACION": "999123456"
  }
}
```

Response JSON success confirmado:

```json
{
  "success": true,
  "message": "Operacion realizada correctamente.",
  "data": {
    "idScript": 794,
    "idRegistro": 338,
    "homonimia": null
  },
  "meta": {
    "status": "TERCEROS_HOMONIMIA_CONFIRMADA",
    "requestId": "trace-id"
  },
  "errors": []
}
```

## Editar Tercero

Metodo HTTP: `PUT`

Ruta: `api/PlantillaRadicado/terceros/{idRegistro:int}`

Controller: `TercerosPlantillaValidacionController`

Accion: actualizar tercero/remitente dinamico.

Autenticacion/autorizacion: Bearer token, claim `defaulalias`, permiso real de editar tercero.

Claims requeridos: `defaulalias` y claims de usuario usados por el permission service existente.

Feature flags: no agrega feature flag nuevo.

Headers relevantes: iguales a crear.

Request JSON: mismo contrato que crear, con `idRegistro` en ruta.

Response JSON: mismos codigos funcionales de crear; en edicion el candidato propio se excluye.

## AppResponses

Todas las respuestas usan `AppResponses<TerceroOperacionResponseDto>`.

| Campo | Uso |
|---|---|
| `success` | Indica si la operacion se completo. |
| `message` | Mensaje publico sanitizado. |
| `data` | Resultado de tercero o detalle de duplicidad/homonimia. |
| `meta.status` | Codigo funcional para UI. |
| `meta.requestId` | Trazabilidad. |
| `errors[]` | Errores con `Code` y `UserMessage`. |

## Codigos HTTP

| HTTP | Codigo funcional | Uso |
|---:|---|---|
| 200 | `OK` o `TERCEROS_HOMONIMIA_CONFIRMADA` | Operacion exitosa, con o sin confirmacion. |
| 400 | `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` | Confirmacion incompleta o no corresponde a la regla detectada. |
| 409 | `TERCEROS_HOMONIMIA_REQUIERE_REVISION` | Hay candidatos homonimos y falta revision explicita. |
| 409 | `TERCEROS_DUPLICIDAD_DETECTADA` | Regla fuerte bloqueante. |
| 500 | Codigo tecnico catalogado | Error inesperado sanitizado. |

## Codigos De Error Funcional

| Codigo | UserMessage |
|---|---|
| `TERCEROS_HOMONIMIA_REQUIERE_REVISION` | Existe un tercero con nombre empresarial equivalente. Revise los candidatos antes de continuar. |
| `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` | La confirmacion de homonimia no corresponde a la regla o candidatos detectados. |
| `TERCEROS_HOMONIMIA_CONFIRMADA` | La homonimia fue revisada y confirmada. |
| `TERCEROS_DUPLICIDAD_DETECTADA` | Existe un tercero duplicado segun una regla bloqueante. |

## Validaciones

- `idScript` debe resolver plantilla activa.
- `campos` debe cumplir metadata.
- Confirmacion solo aplica si el resultado detectado es homonimia confirmable.
- `codigoConfirmacionHomonimia` debe coincidir con `codigoRegla`.
- `homonimia.candidatosRevisados` es obligatorio cuando se confirma homonimia.
- `homonimia.candidatosRevisados` debe corresponder a los candidatos detectados por backend; la implementacion actual exige coincidencia del conjunto revisado contra el conjunto detectado.
- Confirmacion de homonimia no omite reglas `BLOQUEAR`.

## Ejemplos Error

Confirmacion invalida:

```json
{
  "success": false,
  "message": "La confirmacion de homonimia no es valida.",
  "data": {
    "idScript": 794,
    "idRegistro": 0
  },
  "meta": {
    "status": "TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA",
    "requestId": "trace-id"
  },
  "errors": [
    {
      "code": "TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA",
      "userMessage": "La confirmacion de homonimia no corresponde a la regla o candidatos detectados."
    }
  ]
}
```

## Compatibilidad Hacia Atras

- `idScript` y `campos` no cambian.
- Los campos nuevos son opcionales.
- `data.Duplicidad` se conserva para clientes existentes.
- `data.Homonimia` permite a clientes nuevos diferenciar revision de homonimia.
- No se agregan tablas, columnas ni nombres fisicos al payload.
