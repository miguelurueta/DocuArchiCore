# Pruebas

## Pruebas Focales Requeridas

- Editar solo correo permite persistir sin homonimia por nombre.
- Editar solo correo no bloquea por identificacion sin cambio.
- Payload completo con solo correo cambiado no evalua reglas de nombre/identificacion.
- Editar nombre empresarial equivalente retorna homonimia.
- Editar nombre con confirmacion valida persiste.
- Editar identificacion duplicada bloquea.
- Regla compuesta evalua si cambia un campo participante y usa valores efectivos.
- El registro actual se excluye como candidato.

## E2E Real Requerido

Ruta esperada:

`Tools/e2e-agent/`

Escenarios:

1. Reproducir payload crudo de frontend y confirmar si coincide o no con contrato backend.
2. Editar solo municipio sobre un tercero real.
3. Editar solo correo sobre un tercero real.
4. Enviar payload completo donde nombre e identificacion no cambian y solo cambia ubicacion.
5. Enviar payload completo sin cambios reales.
6. Cambiar identificacion hacia un candidato real existente y verificar `409 TERCEROS_DUPLICIDAD_DETECTADA`.
7. Cambiar nombre hacia variante homonima real y verificar `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
8. Confirmar homonimia con candidatos validos y verificar persistencia.
9. Limpiar o restaurar registros modificados.
10. Guardar evidencia JSON sanitizada.

## E2E Agregadas

| Archivo | Objetivo |
|---|---|
| `Tools/e2e-agent/test/scrum360EmsaPayload.live.e2e.test.js` | Reproduce payload frontend/backend para EMSA y documenta mismatch de contrato y respuesta real. |
| `Tools/e2e-agent/test/scrum360EdicionParcialReglas.live.e2e.test.js` | Matriz de regresion para validar que edicion parcial no dispara reglas por campos sin cambio. |

## Evidencia E2E Real Del Bug

| Caso | Resultado |
|---|---|
| Payload frontend crudo con `modal/tercero/campos` | `400 TERCEROS_CREAR_VALIDATION` porque no es el contrato backend directo. |
| Payload backend equivalente para crear EMSA con NIT existente | `409 TERCEROS_DUPLICIDAD_DETECTADA`. |
| `PUT /api/PlantillaRadicado/terceros/7` con `IDENTIFICACION=8920022106` sin cambio | `409 TERCEROS_DUPLICIDAD_DETECTADA`; no persistio. |
| `PUT /api/PlantillaRadicado/terceros/7` solo `Municipio` | `400 TERCEROS_EDITAR_REQUIRED_FIELD` por `Nombre_Remitente`; la edicion parcial no fusiona valores actuales antes de validar requeridos. |
| `PUT /api/PlantillaRadicado/terceros/7` solo `CORREO_ELECTRONICO` | `400 TERCEROS_EDITAR_REQUIRED_FIELD`; mismo defecto de valores efectivos. |
| `PUT /api/PlantillaRadicado/terceros/7` payload completo sin cambios de regla | `409 TERCEROS_DUPLICIDAD_DETECTADA`; no filtra reglas por campos modificados. |

Evidencias generadas:

- `Tools/e2e-agent/reports/scrum-360-emsa-payload-live/evidence-2026-08-02T14-22-13-003Z.json`
- `Tools/e2e-agent/reports/scrum-360-editar-tercero-7-live/evidence-2026-08-02T14-38-15-404Z.json`
- `Tools/e2e-agent/reports/scrum-360-edicion-parcial-reglas-live/evidence-2026-08-02T15-02-35-454Z.json`
- `Tools/e2e-agent/reports/scrum-360-edicion-parcial-reglas-live/evidence-2026-08-02T15-15-38-888Z.json`
- `Tools/e2e-agent/reports/scrum-360-edicion-parcial-reglas-live/evidence-2026-08-02T15-37-46-963Z.json`

## Evidencia Post-Fix

| Caso | Resultado |
|---|---|
| `municipio_only` | `200 OK` |
| `correo_only` | `200 OK` |
| payload completo con ubicacion modificada y campos de regla sin cambio | `200 OK` |
| payload completo sin cambios reales | `200 OK` |
| identificacion cambiada a candidato real existente | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| nombre cambiado a homonimo real | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| nombre homonimo con confirmacion valida y candidatos revisados | `200 TERCEROS_HOMONIMIA_CONFIRMADA` |

Diagnostico: la matriz post-fix debe esperar `200` para cambios de municipio/correo/payload completo sin cambio en campos de regla. En el estado actual, el caso `id=7` bloquea por identificacion sin cambio.

## Evidencia De Esta Fase

Esta fase deja especificacion, documentacion tecnica y validacion focal del backend existente. La implementacion debe completar E2E real al tocar codigo de creacion/edicion de terceros o contrato API.

## Comandos Ejecutados

| Comando | Resultado |
|---|---|
| `openspec.cmd validate scrum-360-edicion-parcial-tercero --strict` | PASS |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\opsxj.ps1 docs-review Docs\Radicacion\TercerosRemitentes\Core\SCRUM-360-edicion-parcial-validacion-reglas-tercero` | PASS |
| `dotnet build DocuArchiCore.sln --no-restore -m:1 /nodeReuse:false -v:minimal` | PASS con advertencias existentes |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosDuplicidad" -v:minimal` | PASS: 69/69 |
| `RUN_SCRUM360_EMSA_PAYLOAD_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum360EmsaPayload.live.e2e.test.js` | PASS: reproduce contrato y bloqueo real |
| `PUT /api/PlantillaRadicado/terceros/7` con payload real EMSA | FAIL funcional esperado para bug: `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `RUN_SCRUM360_EDICION_PARCIAL_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum360EdicionParcialReglas.live.e2e.test.js` | FAIL funcional esperado para bug: matriz real confirma `TERCEROS_EDITAR_REQUIRED_FIELD` y `TERCEROS_DUPLICIDAD_DETECTADA` |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacionServiceTests\|TercerosDuplicidadValidacionServiceTests" -v:minimal` | PASS: 45/45 |
| `RUN_SCRUM360_EDICION_PARCIAL_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum360EdicionParcialReglas.live.e2e.test.js` | PASS post-fix: 7/7 escenarios reales |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacionServiceTests\|TercerosDuplicidadValidacionServiceTests" -v:minimal` | PASS post-regresion negativa: 47/47 |

## Regresion Negativa Y Contrato

Cobertura focal obligatoria por `backend-architecture-review` y `OPSXJ_BACKEND_RULES`:

| Caso | Prueba | Resultado |
|---|---|---|
| Campo no permitido en payload de edicion | `ActualizarAsync_CuandoCampoNoPertenecePlantilla_RetornaFieldNotAllowedYNoPersiste` | Bloquea con `TERCEROS_EDITAR_FIELD_NOT_ALLOWED` y no persiste. |
| Intento de modificar primary key | `ActualizarAsync_CuandoRequestIncluyePrimaryKey_RetornaPrimaryKeyChangeForbidden` | Bloquea con `TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN` y no persiste. |
| Correo invalido | `ActualizarAsync_CuandoEmailInvalido_UsaValidacionCompartidaYRetornaFieldTypeInvalid` | Bloquea con `TERCEROS_EDITAR_FIELD_TYPE_INVALID`. |
| Registro inexistente | `ActualizarAsync_CuandoRegistroNoExiste_RetornaNotFound` | Retorna `TERCEROS_EDITAR_NOT_FOUND`. |
| Primary key duplicada en lectura | `ActualizarAsync_CuandoPrimaryKeyDuplicada_RetornaDuplicatedPk` | Retorna error funcional de PK duplicada. |
| Requerido omitido pero existente en BD | `ActualizarAsync_CuandoSoloCorreoCambia_UsaValoresEfectivosYNoMarcaIdentificacion` | Usa valores efectivos y permite editar. |
| Requerido omitido y vacio en BD | `ActualizarAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField` | Bloquea con `TERCEROS_EDITAR_REQUIRED_FIELD`. |
| Regla sin campo modificado | `EvaluarAsync_CuandoCamposModificadosNoIntersectanRegla_OmiteBusquedaDeCandidatos` | No consulta candidatos ni dispara regla. |
| Homonimia confirmada sin candidatos en edicion | `ActualizarAsync_CuandoHomonimiaConfirmadaSinCandidatos_RetornaConfirmacionInvalidaYNoPersiste` | Bloquea con `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` y no persiste. |

## Resultado

OpenSpec y docs-review validan correctamente. Build completo y tests focales de terceros/duplicidad pasan. La E2E real post-fix confirmo que la edicion parcial valida obligatorios contra valores efectivos, omite reglas sin campos participantes modificados y persiste solo campos realmente modificados.
