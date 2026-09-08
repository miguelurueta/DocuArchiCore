# Documento Tecnico Frontend

## Objetivo

Definir como el frontend debe consumir la plantilla default de radicacion para obtener `idPlantillaRadicado` sin depender del menu del dashboard.

## Seguridad

| Regla | Detalle |
|---|---|
| Token | Enviar JWT actual en `Authorization: Bearer`. |
| Secretos | No registrar token ni password en logs del navegador. |
| Datos personales | No persistir valores devueltos por validacion dinamica fuera del formulario. |

## Tabla De Flujo

| Paso | Endpoint | Resultado |
|---:|---|---|
| 1 | `GET /api/PlantillaRadicado/plantilla-default` | Obtiene id/nombre/tipo. |
| 2 | `GET /api/PlantillaRadicado/listaPlantilla` | Obtiene campos de formulario. |
| 3 | `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos` | Asigna campos dinamicos usando el id default. |

## Consumo esperado

| Paso | Accion |
|---|---|
| 1 | Al cargar radicacion, consultar `GET /api/PlantillaRadicado/plantilla-default`. |
| 2 | Guardar `data.idPlantillaRadicado` si `success=true`. |
| 3 | Usar ese id en `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`. |
| 4 | Si la respuesta es funcionalmente negativa, omitir validacion dinamica y mostrar mensaje controlado segun politica UI. |

## Reglas de integracion

| Regla | Detalle |
|---|---|
| No usar menu | `IdPlantilla` del dashboard no es fuente confiable para radicacion. |
| No inferir id | El id debe venir del endpoint nuevo. |
| No consumir campos sensibles | Solo usar `idPlantillaRadicado`, `nombrePlantilla`, `tipoPlantilla`. |
| Compatibilidad | `listaPlantilla` se sigue usando para estructura de campos, no para cabecera de plantilla. |

## Request

```http
GET /api/PlantillaRadicado/plantilla-default
Authorization: Bearer <token>
Accept: application/json
```

## Response

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "idPlantillaRadicado": 67,
    "nombrePlantilla": "RAD_GESTION",
    "tipoPlantilla": "RADICACION ENTRANTE"
  },
  "errors": []
}
```

## Estados UI

| Estado | Comportamiento |
|---|---|
| Loading | Bloquear validacion dinamica hasta resolver id. |
| Success | Guardar `idPlantillaRadicado` en estado de formulario. |
| NotFound | Continuar sin validacion dinamica y mostrar error funcional si aplica. |
| Unauthorized | Redirigir o pedir nueva autenticacion segun politica actual. |

## Manejo De Errores

| Error | Manejo |
|---|---|
| `success=false` | Leer `message` y `errors[0].code`. |
| HTTP 400 | Tratar como error funcional controlado. |
| HTTP 500 | Mostrar mensaje generico, no detalles tecnicos. |

## Valores Que Frontend Debe Conservar

| Valor | Uso |
|---|---|
| `data.idPlantillaRadicado` | `IdPlantillaRadicacion` para validacion dinamica. |
| `data.nombrePlantilla` | Diagnostico/telemetria funcional opcional. |
| `data.tipoPlantilla` | Diagnostico/telemetria funcional opcional. |

## Checklist

| Item | Estado esperado |
|---|---|
| No usa `IdPlantilla` del menu | Obligatorio. |
| No infiere id por constante | Obligatorio. |
| No rompe `listaPlantilla` | Obligatorio. |
| Controla `success=false` | Obligatorio. |
