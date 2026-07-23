# Contratos API

## DELETE /api/PlantillaRadicado/terceros/{idRegistro}

Autenticacion: Bearer token.
Claims requeridos: `defaulalias`.
Permiso requerido: `ra.interna.tercero.eliminar`.

Controller: `TercerosPlantillaValidacionController.Eliminar`.
Content-Type: `application/json`.
Response wrapper: `AppResponses<TerceroOperacionResponseDto>`.

Request route:

```json
{
  "idRegistro": 10
}
```

Request body:

```json
{
  "idScript": 794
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
      "texValue": "123 | ACME"
    }
  },
  "meta": {
    "status": "OK",
    "requestId": "trace-id"
  },
  "errors": []
}
```

## Codigos HTTP

| HTTP | Condicion | Response |
|---|---|---|
| 200 | Eliminacion exitosa | `AppResponses<TerceroOperacionResponseDto>` con `success=true` |
| 400 | Validacion, claim faltante, permiso insuficiente, registro inexistente, PK duplicada o bloqueo legacy | `AppResponses<TerceroOperacionResponseDto>` con `success=false` |
| 500 | Error de persistencia o error inesperado sanitizado | `AppResponses<TerceroOperacionResponseDto>` con `success=false` |

Errores funcionales:

| HTTP | Codigo | Escenario |
|---|---|---|
| 400 | TERCEROS_ELIMINAR_VALIDATION | Request invalido |
| 400 | TERCEROS_ELIMINAR_CLAIM_REQUIRED | Falta `defaulalias` |
| 400 | TERCEROS_ELIMINAR_FORBIDDEN | Falta permiso eliminar |
| 400 | TERCEROS_ELIMINAR_NOT_FOUND | Registro inexistente |
| 400 | TERCEROS_ELIMINAR_DUPLICATED_PK | Inconsistencia por primary key |
| 400 | TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO | El tercero tiene guias de envio relacionadas |
| 400 | TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES | El tercero esta referenciado en plantillas de radicacion |
| 400 | TERCEROS_ELIMINAR_HAS_RADICACION_RELATION | El tercero tiene relacion validacion-radicacion |
| 500 | TERCEROS_ELIMINAR_REPOSITORY_ERROR | Error controlado de persistencia |
| 500 | TERCEROS_ELIMINAR_UNEXPECTED | Error inesperado sanitizado |

## Codigos Funcionales

- `TERCEROS_ELIMINAR_VALIDATION`: entrada invalida, plantilla no resuelta o metadata insuficiente.
- `TERCEROS_ELIMINAR_CLAIM_REQUIRED`: falta claim `defaulalias`.
- `TERCEROS_ELIMINAR_FORBIDDEN`: falta permiso `ra.interna.tercero.eliminar`.
- `TERCEROS_ELIMINAR_NOT_FOUND`: no existe el tercero para la primary key resuelta.
- `TERCEROS_ELIMINAR_DUPLICATED_PK`: la primary key retorna mas de una fila.
- `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO`: existe guia en `ra_guia_interna.Destinatario_Ext`.
- `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES`: existe referencia en plantillas de radicacion.
- `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION`: existe relacion validacion-radicacion.
- `TERCEROS_ELIMINAR_REPOSITORY_ERROR`: error controlado en repository.
- `TERCEROS_ELIMINAR_UNEXPECTED`: excepcion inesperada sanitizada.

## Compatibilidad

- Reemplaza el ASMX legacy `Service_delete_tercero_plantilla_validacion_simplificada` para nuevas integraciones.
- Mantiene salida equivalente para limpieza de TomSelect mediante `rowTom.idValue`.
- No cambia endpoints existentes de formulario, crear ni editar terceros.
- Mantiene ruta bajo `api/PlantillaRadicado`, compatible con el dominio Swagger de Radicacion.

## Sanitizacion

Los errores se construyen mediante `TercerosPlantillaValidacionErrorResponseFactory`.
La respuesta no debe exponer rutas fisicas, SQL, stack traces, tokens, authorization headers, cookies, passwords ni connection strings.
Los detalles tecnicos se limitan y se acompañan de `requestId` para soporte.
