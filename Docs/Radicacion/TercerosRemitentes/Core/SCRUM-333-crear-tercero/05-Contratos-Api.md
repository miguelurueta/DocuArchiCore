# Contratos API

Metodo: POST
Ruta: `/api/PlantillaRadicado/terceros`
Autenticacion: Bearer JWT
Claims requeridos:
- `defaulalias`
- permiso `ra.interna.tercero.adicionar`

Request:

```json
{
  "IdScript": 794,
  "Campos": {
    "IDENTIFICACION": "123",
    "NOMBRE": "ACME"
  }
}
```

Request con confirmacion de homonimia:

```json
{
  "IdScript": 794,
  "ConfirmarHomonimia": true,
  "CodigoConfirmacionHomonimia": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "Homonimia": {
    "Confirmada": true,
    "CodigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
    "CandidatosRevisados": ["15"]
  },
  "Campos": {
    "Nombre_Remitente": "EMSA S.A.",
    "IDENTIFICACION": "900123456"
  }
}
```

Response 200:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "IdScript": 794,
    "IdRegistro": 10,
    "RowTom": {
      "IdValue": 10,
      "TexValue": "123 | ACME"
    }
  },
  "meta": {
    "Status": "OK",
    "RequestId": "trace-id"
  },
  "errors": []
}
```

Codigos HTTP:
- 200: tercero creado o tercero creado con homonimia confirmada.
- 400: validacion funcional, claim faltante, permiso insuficiente, campo invalido o confirmacion de homonimia invalida.
- 409: duplicidad bloqueante u homonimia que requiere revision.
- 500: error tecnico controlado o inesperado sanitizado.

Codigos funcionales:
- `TERCEROS_CREAR_VALIDATION`
- `TERCEROS_CREAR_CLAIM_REQUIRED`
- `TERCEROS_CREAR_FORBIDDEN`
- `TERCEROS_CREAR_FIELD_NOT_ALLOWED`
- `TERCEROS_CREAR_REQUIRED_FIELD`
- `TERCEROS_CREAR_DUPLICATED_FIELD`
- `TERCEROS_CREAR_REPOSITORY_ERROR`
- `TERCEROS_CREAR_UNEXPECTED`
- `TERCEROS_DUPLICIDAD_DETECTADA`
- `TERCEROS_DUPLICIDAD_CANDIDATO_REQUIERE_REVISION`
- `TERCEROS_DUPLICIDAD_REGLAS_CONFIG_INVALIDA`
- `TERCEROS_DUPLICIDAD_EVALUACION_ERROR`
- `TERCEROS_HOMONIMIA_REQUIERE_REVISION`
- `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`
- `TERCEROS_HOMONIMIA_CONFIRMADA`

Contrato de homonimia:
- Si el backend detecta homonimia confirmable, responde error funcional con `data.Homonimia` y candidatos.
- El frontend debe mostrar candidatos y reenviar confirmacion explicita.
- La confirmacion valida exige codigo de regla coincidente y `CandidatosRevisados` no vacio.
- Los candidatos revisados deben corresponder a los candidatos detectados por la evaluacion actual.

Compatibilidad:
- `ConfirmarHomonimia`, `CodigoConfirmacionHomonimia` y `Homonimia` son opcionales para creaciones sin homonimia.
- `rowTom` mantiene `IdValue` como primary key real y `TexValue` solo como texto visible.

Sanitizacion:
- Errores se construyen con `TercerosPlantillaValidacionErrorResponseFactory`.
- No se expone SQL, connection strings, stack traces ni `ex.Message` crudo hacia frontend.

