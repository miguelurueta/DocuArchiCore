# Documento Tecnico Frontend

## Objetivo

Consumir acciones de Consulta Previa desde menús/acciones modernas, sin controles WebForms.

## Flujo

| Paso | UI | Endpoint | Guarda estado |
|---|---|---|---|
| 1 | Usuario elige fila origen | N/A | `radicadoOrigen`, `idPlantilla`, `tipo` |
| 2 | Usuario elige acción | N/A | `modo`, `tipoRelacion` |
| 3 | UI valida dry-run | POST acción con `confirmar=false` | response completa |
| 4 | UI muestra confirmación | N/A | `request` original |
| 5 | UI confirma | POST acción con `confirmar=true` | resultado aplicado |

## Campos

| Campo | Tipo | Obligatorio | Fuente | Regla UI |
|---|---|---|---|---|
| `radicadoOrigen` | string | si | fila origen | no editar tras seleccionar |
| `radicadoDestino` | string | si para flujo actual | selector/búsqueda | debe existir |
| `idRadicacionTemporal` | number | no | flujo futuro | no usar sin soporte backend |
| `modo` | string | si | segmented control | `agrega` o `remplaza` |
| `tipoRelacion` | string | sólo relacionar | select | `relacionado`, `antecedente`, `respuesta`, `otro` |
| `confirmar` | boolean | no | UI | primer request `false`; segundo `true` |

## Estados UI

| Estado | Condición |
|---|---|
| Loading | llamada HTTP activa |
| Confirmación | `aplicado=false` y validación exitosa |
| Aplicado | `aplicado=true` |
| Duplicado | `duplicadoEvitado=true` |
| Sin permiso | HTTP 403 |
| Error funcional | HTTP 400/404/409 con `meta.Status` |

