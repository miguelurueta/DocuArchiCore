# SCRUM-215 - Integracion Frontend Delete StorageEngine (API Boundary)

## 1. Alcance funcional de este endpoint
Este endpoint implementa la frontera HTTP de eliminar documento, pero en SCRUM-215 no ejecuta aun la eliminación real DB/FS.  
Cuando pasa validaciones y toggle, responde estado de negocio controlado indicando fase pendiente.

## 2. Endpoint oficial
- Método: `DELETE`
- Ruta: `/api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Ejemplo real:
  - `/api/gestor-documental/eliminar-documento/15416`

## 3. Contrato de request (frontend -> API)

### Path Params
- `idAlmacen` (`long`, obligatorio, `> 0`)

### Headers requeridos
- `Authorization: Bearer <token>`

### Headers recomendados
- `X-Request-Id: <uuid|string-tecnico>`
  - Si no se envía, el backend lo genera automáticamente.

### Claims JWT requeridos
- `defaulalias` (alias de BD por tenant)
- `usuarioid` (identificador de usuario numérico)

### Body
- No se envía body para este delete.

## 4. Contrato de response (API -> frontend)
Tipo base:
- `AppResponses<StorageDeleteResult?>`

`StorageDeleteResult`:
```json
{
  "IdAlmacen": 15416,
  "Deleted": false,
  "RequestId": "req-frontend-001"
}
```

## 5. Ejemplos reales por estado HTTP

### 5.1 400 - Validation (`idAlmacen` inválido)
```json
{
  "success": false,
  "message": "Debe ser mayor a cero",
  "data": null,
  "meta": {
    "status": "validation"
  },
  "errors": [
    {
      "Type": "Validation",
      "Field": "idAlmacen",
      "Message": "Debe ser mayor a cero"
    }
  ]
}
```

### 5.2 400 - Feature Disabled (`DELETE_STORAGE_ENGINE_V2=false`)
```json
{
  "success": false,
  "message": "Delete StorageEngineV2 deshabilitado",
  "data": null,
  "meta": {
    "status": "feature_disabled"
  },
  "errors": [
    {
      "Type": "FeatureFlag",
      "Field": "DELETE_STORAGE_ENGINE_V2",
      "Message": "DELETE_STORAGE_ENGINE_V2 = false"
    }
  ]
}
```

### 5.3 409 - Business (fase posterior no implementada en SCRUM-215)
```json
{
  "success": false,
  "message": "Delete documental pendiente de implementación transaccional",
  "data": null,
  "meta": {
    "status": "business"
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DELETE_NOT_IMPLEMENTED",
      "Message": "La eliminación documental DB/FS se implementa en fases posteriores."
    }
  ]
}
```

### 5.4 500 - Error inesperado
```json
{
  "success": false,
  "message": "Error interno procesando eliminación documental",
  "data": null,
  "meta": {
    "status": "error"
  },
  "errors": [
    {
      "Type": "Exception",
      "Field": "delete",
      "Message": "Ocurrio un error no controlado en el endpoint de eliminar documento"
    }
  ]
}
```

## 6. Mapeo funcional recomendado en frontend
- `400 validation`: mostrar error de entrada/claims/toggle en UI administrativa.
- `409 DELETE_NOT_IMPLEMENTED`: tratar como capacidad desplegada parcialmente.
- `500`: mostrar error genérico + requestId para soporte.

No interpretar `409` como documento no encontrado en esta fase.

## 7. Ejemplos de consumo (`curl`)

### Request base
```bash
curl -X DELETE "https://{host}/api/gestor-documental/eliminar-documento/15416" \
  -H "Authorization: Bearer {token}" \
  -H "X-Request-Id: req-frontend-001"
```

### Request sin `X-Request-Id` (backend lo genera)
```bash
curl -X DELETE "https://{host}/api/gestor-documental/eliminar-documento/15416" \
  -H "Authorization: Bearer {token}"
```

## 8. Estado técnico actual para equipos frontend
- Endpoint disponible y autenticado.
- Contrato estabilizado para integración.
- Resultado de negocio final de eliminación real pendiente de siguientes tickets (restriction pipeline, snapshot, transaction, physical delete, compensation).

## 9. Checklist de integración frontend
- Enviar token con claims correctos (`defaulalias`, `usuarioid`).
- Manejar `400`, `409`, `500` explícitamente.
- Persistir `requestId` en trazas cliente.
- No asumir borrado físico o DB mientras el código funcional sea `DELETE_NOT_IMPLEMENTED`.
