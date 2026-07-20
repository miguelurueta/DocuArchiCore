# Riesgos Y Compatibilidad

## Compatibilidad

| Superficie | Riesgo | Mitigacion |
|---|---|---|
| `listaPlantilla` | Regresion por cambio de contrato | No se modifico el metodo ni su shape. |
| Menu dashboard | Dependencia historica de `IdPlantilla` | El nuevo endpoint no usa menu. |
| Repository | Duplicacion de SQL | Se reutilizo repository existente. |
| Frontend | Id ausente | El endpoint retorna error funcional controlado si no hay default. |

## Riesgos residuales

| Riesgo | Estado |
|---|---|
| Mas de una plantilla con `util_default_radicado=1` | El repository actual toma el primer registro segun su implementacion. Requiere gobierno de datos si aparece duplicidad. |
| Alias ausente en token | Se retorna BadRequest con contrato existente de claim validation. |
| `launchSettings.json` con comentarios | No bloquea `dotnet run`; queda registrado en stderr historico. |

## Rollback

| Paso | Accion |
|---:|---|
| 1 | Retirar ruta `GET /api/PlantillaRadicado/plantilla-default` del controller. |
| 2 | Retirar registro `IPlantillaRadicacionDefaultService` de `AddRadicacionCore`. |
| 3 | Retirar DTO y service nuevos. |
| 4 | Retirar E2E y pruebas unitarias asociadas. |
| 5 | Validar que `listaPlantilla` sigue respondiendo sin cambios. |
