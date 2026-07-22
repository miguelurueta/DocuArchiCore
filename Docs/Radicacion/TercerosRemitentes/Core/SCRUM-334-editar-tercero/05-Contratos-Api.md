# Contratos API

Metodo: `PUT`
Ruta: `/api/PlantillaRadicado/terceros/{idRegistro}`
Controller: `TercerosPlantillaValidacionController`
Autenticacion: `[Authorize]`
Claim requerido: `defaulalias`
Permiso requerido: `DocuArchiRAClaims.TerceroEditar`

Request:

```json
{
  "idScript": 794,
  "campos": {
    "IDENTIFICACION": "123",
    "NOMBRE": "ACME EDITADO",
    "CORREO": "contacto@acme.test"
  }
}
```

Response success:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 794,
    "idRegistro": 10,
    "rowTom": {
      "idValue": 10,
      "texValue": "123 | ACME EDITADO"
    }
  },
  "meta": {
    "status": "OK",
    "requestId": "req"
  },
  "errors": []
}
```

Errores funcionales principales:
- `TERCEROS_EDITAR_VALIDATION`
- `TERCEROS_EDITAR_CLAIM_REQUIRED`
- `TERCEROS_EDITAR_FORBIDDEN`
- `TERCEROS_EDITAR_NOT_FOUND`
- `TERCEROS_EDITAR_DUPLICATED_PK`
- `TERCEROS_EDITAR_FIELD_NOT_ALLOWED`
- `TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN`
- `TERCEROS_EDITAR_DUPLICATED_FIELD`
- `TERCEROS_EDITAR_REPOSITORY_ERROR`
- `TERCEROS_EDITAR_UNEXPECTED`
