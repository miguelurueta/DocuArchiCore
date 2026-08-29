# Contratos API

## Extension de respuesta SCRUM-391

La ruta y el request no cambian. En cada elemento de `data.campos` la respuesta puede incluir:

```json
{
  "nombreCanonico": "remitente",
  "valor": "Nombre visible",
  "referencia": {
    "rol": "remitente",
    "tipo": "tercero_externo",
    "id": 123,
    "nombreCampoIdDestino": "Destinatario_Externo_id_Dest_Ext"
  }
}
```

Para un campo común o una referencia no válida, `referencia` se omite. Los únicos pares son `remitente/tercero_externo/Destinatario_Externo_id_Dest_Ext` y `destinatario/remitente_interno/Remit_Dest_Interno_id_Remit_Dest_Int`.

Metodo: `POST`

Ruta: `/api/radicacion/consulta-previa/copiar-datos`

Autenticacion: Bearer JWT. Claims requeridos: `defaulalias`, `usuarioid`.

Request:

```json
{
  "radicadoOrigen": "2600466700062",
  "idPlantillaOrigen": 67,
  "idPlantillaDestino": 67,
  "tipoDestino": "entrante",
  "modo": "remplaza",
  "camposDestinoActuales": {
    "remitente": "VALOR PREVIO"
  }
}
```

Response `200 OK`:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicadoOrigen": "2600466700062",
    "idPlantillaOrigen": 67,
    "idPlantillaDestino": 67,
    "tipoDestino": "entrante",
    "modo": "remplaza",
    "campos": [
      {
        "nombreCampoOrigen": "REMITENTE",
        "nombreCampoDestino": "REMITENTE",
        "nombreCanonico": "remitente",
        "etiqueta": "REMITENTE",
        "valor": "EMSA",
        "estrategia": "copiar",
        "sobrescribeValorExistente": true
      }
    ],
    "camposNoMapeados": [],
    "requiereConfirmacionSobrescritura": true,
    "requestId": "trace-id"
  },
  "errors": [],
  "meta": {
    "status": "ok",
    "requestId": "trace-id",
    "responseVersion": "1.0"
  }
}
```

Codigos HTTP:

| HTTP | Codigo funcional | Escenario |
|---|---|---|
| 200 | n/a | Payload preparado. |
| 400 | `CONSULTA_PREVIA_COPIAR_REQUEST_INVALIDO` | Body nulo. |
| 400 | `CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_INVALIDO` | Radicado vacio o demasiado largo. |
| 400 | `CONSULTA_PREVIA_COPIAR_PLANTILLA_ORIGEN_INVALIDA` | Plantilla origen invalida. |
| 400 | `CONSULTA_PREVIA_COPIAR_PLANTILLA_DESTINO_INVALIDA` | Plantilla destino invalida. |
| 400 | `CONSULTA_PREVIA_COPIAR_TIPO_DESTINO_INVALIDO` | Tipo fuera de `entrante|saliente`. |
| 400 | `CONSULTA_PREVIA_COPIAR_MODO_INVALIDO` | Modo fuera de `remplaza|agrega`. |
| 400 | `CONSULTA_PREVIA_COPIAR_CLAIM_REQUIRED` | Falta `defaulalias` o `usuarioid`. |
| 401 | n/a | JWT ausente/invalido. |
| 404 | `CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_NOT_FOUND` | Radicado origen no existe. |
| 409 | `CONSULTA_PREVIA_COPIAR_SIN_CAMPOS_COMPATIBLES` | No hay campos copiables. |
| 500 | `CONSULTA_PREVIA_COPIAR_REPOSITORY_ERROR` | Error controlado de dependencia. |
| 500 | `CONSULTA_PREVIA_COPIAR_UNEXPECTED` | Error inesperado sanitizado. |

## Codigos Funcionales

Los codigos funcionales son `CONSULTA_PREVIA_COPIAR_REQUEST_INVALIDO`, `CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_INVALIDO`, `CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_NOT_FOUND`, `CONSULTA_PREVIA_COPIAR_PLANTILLA_ORIGEN_INVALIDA`, `CONSULTA_PREVIA_COPIAR_PLANTILLA_DESTINO_INVALIDA`, `CONSULTA_PREVIA_COPIAR_TIPO_DESTINO_INVALIDO`, `CONSULTA_PREVIA_COPIAR_MODO_INVALIDO`, `CONSULTA_PREVIA_COPIAR_SIN_CAMPOS_COMPATIBLES`, `CONSULTA_PREVIA_COPIAR_CLAIM_REQUIRED`, `CONSULTA_PREVIA_COPIAR_REPOSITORY_ERROR` y `CONSULTA_PREVIA_COPIAR_UNEXPECTED`.

## Compatibilidad

Endpoint nuevo. No modifica contratos de estructura, query ni detalle. Frontend puede integrarlo de forma incremental desde la accion `copiar_datos_radicado`.

## Sanitizacion

Los errores se generan con `ConsultaPreviaRadicadoErrorResponseFactory`. No se debe exponer SQL, rutas fisicas, connection strings, tokens, stack traces ni payload documental.
