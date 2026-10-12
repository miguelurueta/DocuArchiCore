# Evidencia E2E SCRUM-423

## Inventario

Comando ejecutado:

```text
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-423" --format json
```

Resultado: 2 hallazgos (`documentation: 1`, `live_e2e: 1`) y `specificCoverageFound: true`. Se reutilizó y amplió el runner canónico `Tools/e2e-agent/test/scrum402EditarExpediente.live.e2e.test.js`; no se creó un flujo paralelo.

La validación sintáctica `node --check` finalizó con código 0.

## Cobertura incorporada

- `create-model` conserva ciclos contextualizados con `idInstrumento`, `idTipoInstrumento` e `idCiclo` positivos, además de `tipoInstrumento` no vacío.
- `edit-model` publica aditivamente `identificacionResponsable` y la compara con persistencia.
- El detalle general no publica el nuevo campo edit-only.
- PUT con `idResponsable = null` preserva nombre e identificación histórica.
- Se conservan el PUT exitoso y el conflicto por `rowVersion` vencida ya cubiertos por el runner.

## Ejecución viva autorizada

Comando ejecutado contra la API local temporal en `http://localhost:5022`:

```text
npm.cmd --prefix Tools/e2e-agent run e2e:scrum402
```

Resultado final: PASS, 1 prueba, 15 escenarios, 0 fallos. La autenticación local exigió segundo factor; el desafío se completó dentro de la sesión de desarrollo, el JWT fue temporal y no se escribió en archivos ni reportes.

El runner creó su propio fixture (`idExpediente=595`) y verificó:

- ciclos contextualizados positivos en `create-model`;
- contrato edit-only con identificación histórica y detalle general sin cambios;
- PUT real con `idResponsable=null`, preservando nombre e identificación;
- persistencia, cambio de `rowVersion` y un único log funcional;
- conflicto 409 con token vencido y ausencia de la mutación rechazada;
- estado funcional cerrado: `edit-model` 200 readonly con razón `estadoExpediente` y PUT 409 `EXPEDIENTE_EDIT_STATE_BLOCKED`;
- autorregistro positivo: `edit-model` 200 readonly con razón `autoRegistro` y PUT 409 `EXPEDIENTE_EDIT_AUTOREG_BLOCKED`;
- instrumento inválido, fechas invertidas y ausencia de JWT con respuestas controladas.

Las mutaciones protectoras se hicieron únicamente sobre el fixture nuevo y quedaron dentro de un `try/finally`. La comprobación posterior directa confirmó `ESTADO_EXPEDIENTE=1` y autorregistro `0`. La API temporal fue detenida y el puerto 5022 quedó cerrado.

Evidencia generada:

- `Tools/e2e-agent/reports/scrum-402-editar-expediente-live/summary.json`.
- `Tools/e2e-agent/reports/scrum-402-editar-expediente-live/report.html`.

El reporte quedó con estado `passed`, 15 escenarios y cero coincidencias de token, password, connection string u OTP. Esta ejecución satisface la tarea 6.2 y permanece separada de la evidencia Repository/Testcontainers, ejecutada posteriormente con MySQL desechable.
