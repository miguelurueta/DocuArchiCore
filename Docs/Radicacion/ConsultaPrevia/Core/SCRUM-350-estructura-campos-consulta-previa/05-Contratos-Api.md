# Contratos API

## GET estructura

Metodo: `GET`
Ruta: `/api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante|saliente`
Autenticacion: Bearer JWT
Claims requeridos: `defaulalias`, `usuarioid`
Response: `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`

## Request

Path params:

| Campo | Tipo | Requerido | Regla |
|---|---|---|---|
| `idPlantilla` | long | si | mayor que cero |

Query params:

| Campo | Tipo | Requerido | Valores |
|---|---|---|---|
| `tipo` | string | si | `entrante`, `saliente` |

Body: no aplica.

## Response success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idPlantilla": 10,
    "nombrePlantilla": "Entrante",
    "tipo": "entrante",
    "campos": [
      {
        "nombreCampo": "CONSECUTIVO_RADICADO",
        "nombreCanonico": "radicado",
        "etiqueta": "Consecutivo radicado",
        "tipoDato": "text",
        "operador": "contains",
        "orden": 1,
        "visible": true,
        "requerido": false,
        "permiteRango": false,
        "esFijo": true,
        "origen": "constante",
        "longitudMaxima": 50,
        "opciones": []
      }
    ],
    "limits": {
      "maxCampos": 100,
      "truncated": false
    }
  }
}
```

## Errores

## Codigos HTTP

| HTTP | Codigo Funcional | Escenario |
|---|---|---|
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO` | `idPlantilla <= 0` |
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO` | `tipo` no permitido |
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED` | falta claim requerido |
| 500 | `CONSULTA_PREVIA_ESTRUCTURA_REPOSITORY_ERROR` | fallo de persistencia |
| 500 | `CONSULTA_PREVIA_ESTRUCTURA_UNEXPECTED` | excepcion inesperada |

## Codigos Funcionales

- `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO`
- `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO`
- `CONSULTA_PREVIA_ESTRUCTURA_NO_CONFIGURADA`
- `CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED`
- `CONSULTA_PREVIA_ESTRUCTURA_REPOSITORY_ERROR`
- `CONSULTA_PREVIA_ESTRUCTURA_UNEXPECTED`

## Sanitizacion

El contrato publico no expone SQL, rutas fisicas, connection strings, tokens, passwords, stack traces ni contenido documental. El factory reemplaza esos detalles por marcadores seguros.

## Compatibilidad

Endpoint aditivo. No modifica contratos existentes de radicacion, pendientes, terceros ni validacion dinamica. Frontend debe tratar `nombreCanonico` como contrato moderno y `nombreCampo` como metadata tecnica para futuras consultas. `esFijo` y `origen` distinguen campos constantes (`constante`) de campos configurados en plantilla (`plantilla`).
