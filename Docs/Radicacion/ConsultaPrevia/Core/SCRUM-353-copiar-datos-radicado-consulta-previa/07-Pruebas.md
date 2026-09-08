# Pruebas

## Cobertura SCRUM-391

Las pruebas unitarias cubren tercero externo existente/no existente, interno activo/inactivo/no existente, omisión JSON y el intento de sembrar un ID con `camposDestinoActuales`. El E2E live selecciona un origen con ambos pares válidos, verifica los contratos y confirma que el preview no persiste cambios.

| Tipo | Comando | Resultado |
|---|---|---|
| Build API | `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Exitoso, 0 errores. Warnings existentes del repo. |
| Tests focales | `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter ConsultaPreviaRadicado` | Exitoso: 28/28. |
| E2E sintaxis/skip | `node --test Tools\e2e-agent\test\consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` | Exitoso: skipped sin bandera live. |
| E2E real | `$env:RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5000'; node --test Tools\e2e-agent\test\consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` | Exitoso: 1/1. |

Evidencia E2E real:

- Archivo: `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-2026-07-29T16-54-58-366Z.json`
- Radicado: `2600466700062`
- Plantilla origen/destino: `67`
- Tipo: `entrante`
- Resultado: `200`, `success=true`
- Campos mapeados: `14`
- Campos no mapeados: `3`
- Campo sobrescritura probado: `remitente`
- `requiereConfirmacionSobrescritura`: `true`
- No persistencia: validado comparando detalle del radicado antes/despues, excluyendo solo `requestId`.

Validaciones negativas E2E:

| Escenario | Resultado |
|---|---|
| Modo invalido | 400 |
| Radicado inexistente | 404 |
| Plantilla destino invalida | 400 |
| Sin token | 401 |
| Sin `defaulalias` | Bloqueado por no tener fixture JWT sin claim. |

