# Contratos API

Metodo: `PUT`
Ruta: `/api/PlantillaRadicado/terceros/{idRegistro}`
Controller: `TercerosPlantillaValidacionController`
Autenticacion: `[Authorize]`
Claim requerido: `defaulalias`
Permiso requerido: `DocuArchiRAClaims.TerceroEditar`

Codigos HTTP:
- `200 OK`: edicion aplicada, edicion idempotente sin cambios o homonimia confirmada validamente.
- `400 Bad Request`: request invalido, campo no permitido, primary key bloqueada, confirmacion de homonimia invalida o validacion funcional.
- `401 Unauthorized`: usuario no autenticado.
- `403 Forbidden`: usuario sin permiso `TerceroEditar`.
- `404 Not Found`: `idRegistro` no existe en la tabla dinamica.
- `409 Conflict`: duplicidad bloqueante u homonimia que requiere revision.
- `500 Internal Server Error`: error inesperado sanitizado.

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

Request parcial valido:

```json
{
  "idScript": 794,
  "campos": {
    "Municipio": "ACACIAS"
  }
}
```

Request completo valido:

```json
{
  "idScript": 794,
  "idRegistro": "7",
  "campos": {
    "Nombre_Remitente": "Emsa",
    "IDENTIFICACION": "8920022106",
    "Direccion_Dest": "Calle 41 No. 32 - 29 Centro",
    "CORREO_ELECTRONICO": "maum_maum@hotmail.com",
    "Telefono": "6626722",
    "Pais": "COLOMBIA",
    "Departemento": "META",
    "Municipio": "VILLAVICENCIO"
  }
}
```

Notas de contrato:
- `idRegistro` de la ruta es la identidad autoritativa; si el body lo incluye se trata como dato informativo y no reemplaza la ruta.
- El frontend puede enviar payload parcial o completo.
- El backend persiste solo campos realmente modificados.
- Si el payload completo contiene valores iguales a base, la respuesta es 200 sin update fisico.
- Los campos obligatorios no tienen que viajar en cada PUT si ya existen en el registro actual.
- Si cambia un campo participante en una regla de duplicidad/homonimia, la regla se evalua usando valores efectivos completos.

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

Codigos Funcionales:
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
- `TERCEROS_DUPLICIDAD_DETECTADA`
- `TERCEROS_HOMONIMIA_REQUIERE_REVISION`
- `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`
- `TERCEROS_HOMONIMIA_CONFIRMADA`

Confirmacion de homonimia:

```json
{
  "idScript": 794,
  "confirmarHomonimia": true,
  "codigoConfirmacionHomonimia": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "homonimia": {
    "confirmada": true,
    "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
    "candidatosRevisados": ["15"]
  },
  "campos": {
    "Nombre_Remitente": "EMSA S.A."
  }
}
```

La confirmacion es invalida si no envia candidatos revisados, si el codigo no coincide o si los candidatos no corresponden a los detectados por la evaluacion actual.

Compatibilidad:
- El contrato acepta payload parcial y payload completo.
- `idRegistro` en route mantiene compatibilidad con el endpoint original de SCRUM-334.
- `rowTom` mantiene el mismo DTO usado por crear tercero.
- Las extensiones de homonimia son opcionales en requests sin confirmacion.

Sanitizacion:
- Las respuestas de error se construyen con `TercerosPlantillaValidacionErrorResponseFactory`.
- No se exponen connection strings, SQL interno, stack traces ni datos sensibles.
- `requestId` queda disponible para correlacion sin filtrar informacion tecnica al usuario.
