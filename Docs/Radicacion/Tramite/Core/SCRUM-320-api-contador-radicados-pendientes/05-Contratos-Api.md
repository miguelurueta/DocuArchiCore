# Contratos API

## GET /api/radicacion/pendientes/contador

- Controller: `RadicacionPendientesController`
- Accion: `Contador`
- Autenticacion: Bearer JWT
- Claims requeridos: `defaulalias`, `usuarioid`
- Request body: no aplica
- Query params: no aplica

## Respuesta Exitosa Con Pendientes

Los ejemplos se expresan en camelCase para consumo frontend. En la ejecucion E2E real del 2026-07-06 el host .NET devolvio propiedades PascalCase (`TotalPendientes`); el cliente debe usar el serializer existente del proyecto o normalizar ambos formatos mientras no haya una politica global camelCase confirmada.

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "totalPendientes": 58
  },
  "meta": {
    "status": "ok",
    "requestId": "0HNMRLS792Q8T:00000002",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

## Respuesta Exitosa Sin Pendientes

```json
{
  "success": true,
  "message": "Sin pendientes",
  "data": {
    "totalPendientes": 0
  },
  "errors": []
}
```

## Errores

| HTTP | Code | Escenario | UserMessage |
|---|---|---|---|
| 400 | RADICACION_CONTADOR_CLAIM_INVALID | `usuarioid` no numerico | No fue posible identificar el usuario autenticado. |
| 400 | RADICACION_CONTADOR_VALIDATION | usuario/plantilla no resoluble | Mensaje funcional controlado |
| 400 | RADICACION_CONTADOR_REPOSITORY_ERROR | fallo de consulta | No fue posible consultar el contador de radicados pendientes. |
| 500 | RADICACION_CONTADOR_UNEXPECTED | error inesperado | No fue posible consultar el contador de radicados pendientes. |
