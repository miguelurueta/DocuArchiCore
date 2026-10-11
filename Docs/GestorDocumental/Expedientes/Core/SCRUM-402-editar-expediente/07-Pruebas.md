# Pruebas

Build ejecutado:

```powershell
dotnet build DocuArchiCore.sln --configuration Release --no-restore
```

Resultado:
- PASS con 0 errores.
- Warnings preexistentes del solution, incluyendo nullability, CA1416 y NU1903 en `Microsoft.OpenApi`.

Pruebas unitarias/focales:
- Comando ejecutado:

```powershell
dotnet test DocuArchiCore.sln --configuration Release --no-restore
```

- Resultado: PASS por codigo de salida 0.
- Observacion: el comando no emitio detalle de proyectos/casos ejecutados en esta ejecucion.
- No se agregaron pruebas automatizadas nuevas en esta tanda.

E2E:
- Inventario ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope SCRUM-402 --format json
```

- Resultado: encontro 13 referencias de documentacion y `specificCoverageFound=false`.
- Decision inicial: no habia escenario declarativo especifico para SCRUM-402.
- Validacion real posterior ejecutada con API local en `http://localhost:5022` y configuracion temporal `Tools/e2e-agent/config.scrum402.local.json`.
- Comando base ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.scrum402.local.json --flow auto --no-interactive --target gestion-expedientes
```

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260923T021704Z-gestion-expedientes/api-e2e-auto-20260923T021704Z.summary.json`.
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260923T021704Z-gestion-expedientes/api-e2e-auto-20260923T021704Z.report.html`.
- Resultado:
  - Login: PASS, HTTP 200, token presente.
  - Base URL: `http://localhost:5022`.
  - Planned steps: 9.
  - Executed steps: 9.
  - Missing inputs: 0.
  - Failures: 0.
  - Warnings: 4, por mutaciones bloqueadas por politica local (`allowMutations=false`).
  - `GET /api/gestion-expedientes/create-model`: PASS HTTP 200.
  - `GET /api/gestion-expedientes/capabilities`: PASS HTTP 200.
  - `GET /api/gestion-expedientes/1`: PASS HTTP 200.
  - `GET /api/gestion-expedientes/1/edit-model`: PASS HTTP 200 y validacion de contrato OK.
  - `GET /api/gestion-expedientes/tipos-expediente`: PASS HTTP 200.
- No se ejecuto `--allow-mutations` porque habilitaria `POST/PUT` reales contra datos locales, incluyendo actualizacion de expediente; requiere confirmacion explicita del responsable del ambiente.

E2E real con mutaciones autorizado sobre base de datos de prueba:
- Configuracion temporal usada: `Tools/e2e-agent/config.scrum402.local.json`.
- Expediente de prueba usado para edicion: `idExpediente=586`.
- Comando ejecutado:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.scrum402.local.json --flow auto --no-interactive --target gestion-expedientes --allow-mutations
```

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260923T024631Z-gestion-expedientes/api-e2e-auto-20260923T024631Z.summary.json`.
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260923T024631Z-gestion-expedientes/api-e2e-auto-20260923T024631Z.report.html`.
- Resultado relevante para SCRUM-402:
  - Login: PASS, HTTP 200.
  - `POST /api/gestion-expedientes/search`: PASS, HTTP 200.
  - `PUT /api/gestion-expedientes/586`: PASS, HTTP 200, validacion de contrato OK.
  - `POST /api/gestion-expedientes`: PASS, HTTP 201, validacion de contrato OK.
  - Log de API observado: `Edit expediente completed ... MetaStatus success`.
- El flujo global termino `failed` despues del PUT por `POST /api/gestion-expedientes/586/validar-seleccion` con HTTP 400 y clasificacion `response_incomplete` por `errors.0.message` faltante. Ese endpoint pertenece al flujo de seleccion/validacion existente y queda fuera del alcance funcional principal de SCRUM-402; no invalida la evidencia del endpoint nuevo de edicion, que paso con escritura real.

E2E focalizado QA implementado y ejecutado:
- Archivo: `Tools/e2e-agent/test/scrum402EditarExpediente.live.e2e.test.js`.
- Script npm: `npm.cmd --prefix Tools/e2e-agent run e2e:scrum402`.
- Reporte JSON: `Tools/e2e-agent/reports/scrum-402-editar-expediente-live/summary.json`.
- Reporte HTML: `Tools/e2e-agent/reports/scrum-402-editar-expediente-live/report.html`.
- Resultado: PASS, 1 test, 10 escenarios, 0 fallos.
- Fixture creado automaticamente en BD de prueba:
  - `idExpediente=591`.
  - `codigoUnico=2600000609`.
- Escenarios cubiertos:
  - `setup-crea-expediente-fixture-201`: crea expediente fixture real para no depender de datos manuales.
  - `edit-model-inexistente-404`: valida expediente inexistente con `EXPEDIENTE_EDIT_NOT_FOUND`.
  - `edit-model-existente-200`: valida contrato y capacidades del modelo de edicion.
  - `put-editar-expediente-200`: ejecuta escritura real de edicion.
  - `get-edit-model-verifica-persistencia-200`: verifica que el cambio quedo persistido.
  - `put-rowversion-viejo-409`: valida concurrencia con `EXPEDIENTE_EDIT_CONCURRENCY`.
  - `put-instrumento-invalido-404`: valida referencia de instrumento invalida con `EXPEDIENTE_EDIT_INSTRUMENT_NOT_FOUND`.
  - `put-fechas-invertidas-400`: valida regla de fechas con `EXPEDIENTE_EDIT_DATES_INVALID`.
  - `put-sin-jwt-401`: valida autenticacion obligatoria.
  - `usuario-organigrama-controlado-no-500`: valida usuario restringido sin 500; resultado observado `403 EXPEDIENTE_EDIT_FORBIDDEN`.
- Verificaciones adicionales:
  - `CodigoUnico` preservado despues del `PUT`.
  - Nombre, alias y folios persistidos en `expediente_archivo`.
  - `rowVersion` cambia despues de editar.
  - Retencion queda expuesta/configurada despues de editar.
  - Log funcional `EDITA UNIDAD` registrado en `ra_log_expediente`.
  - El intento con `rowVersion` viejo no persiste cambios.

Riesgo residual:
- Falta prueba automatizada de repository con MySQL/Testcontainers para verificar nombres exactos de columnas en ambientes con datos reales.
- El runner generico `flow auto` mezcla endpoints de busqueda, creacion, edicion, seleccion y consultas bajo el mismo tag `GestorDocumental`; para QA se agrego una prueba live focalizada SCRUM-402 independiente del flujo generico.
# Regresion de integridad

La cobertura focal verifica:

- solo estado funcional `1` editable;
- codec opaco con round-trip y rechazo estricto;
- codigos diferentes para token ausente e invalido;
- lectura unica de responsable activo sin perder texto historico;
- filtro atomico por expediente y version;
- conflicto sin insercion de log;
- regresion del contexto contextual de ciclos en `edit-model`.

