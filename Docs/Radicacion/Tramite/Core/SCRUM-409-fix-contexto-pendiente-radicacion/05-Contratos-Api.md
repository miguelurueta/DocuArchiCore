# Contratos API

## GET /api/radicacion/pendientes/estado-activo

- Autenticacion: Bearer JWT.
- Claims requeridos: `defaulalias`, `usuarioid`.
- Request body: no aplica.
- Query params: no aplica.
- Response: `AppResponses<RadicacionPendienteEstadoActivoDto>`.

## Fragmento Con Activo

```json
{
  "success": true,
  "data": {
    "TieneActivoEstado0": true,
    "TipoPlantillaId": 1,
    "ContextoDocumental": {
      "IdTipoTramite": 1,
      "TipoPlantillaTramite": "RADICACION ENTRANTE"
    }
  },
  "errors": []
}
```

## Fragmento Sin Activo

```json
{
  "success": true,
  "data": {
    "TieneActivoEstado0": false,
    "ContextoDocumental": null
  },
  "errors": []
}
```

## Compatibilidad

El campo nuevo es nullable y aditivo. Los consumidores existentes pueden ignorarlo. Frontend debe normalizar PascalCase/camelCase como en la documentacion base SCRUM-319.
