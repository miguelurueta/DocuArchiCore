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
- 200: tercero creado.
- 400: validacion funcional, claim faltante o permiso insuficiente.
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

