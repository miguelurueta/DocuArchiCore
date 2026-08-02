# Pruebas

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion" -p:OutDir=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\test-out\
```

Resultado:
- PASS: 29 pruebas superadas.
- FAIL: 0.
- SKIP: 0.

dotnet build:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Evidencia esperada:
- Build del proyecto de pruebas sin errores de compilacion antes de ejecutar regresion focal.
- Si el entorno tiene DLLs bloqueadas por Visual Studio o API local, usar `-p:OutDir=...\.tmp\test-out\` como mitigacion operativa.

E2E live ejecutado:

```powershell
$env:RUN_SCRUM334_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5022'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum334EditarTercero.live.e2e.test.js
```

Resultado:
- PASS: 1 prueba live superada.
- FAIL: 0.
- Evidencia: `Tools/e2e-agent/reports/scrum-334-editar-tercero-live/summary.json`.
- Escenario: crea tercero real, ejecuta `PUT /api/PlantillaRadicado/terceros/{idRegistro}`, verifica persistencia, valida rechazo de cambio de primary key y limpia el registro creado.

Cobertura agregada:
- Controller rechaza usuario sin `DocuArchiRAClaims.TerceroEditar`.
- Controller retorna OK cuando `ActualizarAsync` responde success.
- Service rechaza `idRegistro` invalido.
- Service bloquea intento de modificar primary key.
- Service reutiliza validacion compartida para correo invalido.
- Service retorna `rowTom` actualizado despues del update.
- Repository construye `QueryOptions` con filtro por primary key y reglas unicas.

Regresion SCRUM-360 aplicada al flujo SCRUM-334:
- `ActualizarAsync_CuandoSoloCorreoCambia_UsaValoresEfectivosYNoMarcaIdentificacion`: valida que editar un campo no participante en regla no dispare duplicidad de identificacion.
- `ActualizarAsync_CuandoCampoNoPertenecePlantilla_RetornaFieldNotAllowedYNoPersiste`: valida whitelist de metadata antes de persistir.
- `ActualizarAsync_CuandoHomonimiaConfirmadaSinCandidatos_RetornaConfirmacionInvalidaYNoPersiste`: valida contrato negativo de confirmacion.
- `EvaluarAsync_CuandoCamposModificadosNoIntersectanRegla_OmiteBusquedaDeCandidatos`: valida que el motor no consulte candidatos para reglas no tocadas.

E2E live de regresion parcial:

```powershell
$env:RUN_SCRUM360_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5022'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum360EdicionParcialReglas.live.e2e.test.js
```

Evidencia:
- `Tools/e2e-agent/reports/scrum-360-edicion-parcial-reglas-live/evidence-2026-08-02T15-37-46-963Z.json`.
- `municipio_only`: 200 OK.
- `correo_only`: 200 OK.
- `full_payload_location_changed_rule_fields_unchanged`: 200 OK.
- `full_payload_without_real_changes`: 200 OK.
- `identificacion_changed_to_existing_blocks`: 409 `TERCEROS_DUPLICIDAD_DETECTADA`.
- `nombre_changed_to_homonym_requires_review`: 409 `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
- `nombre_changed_to_homonym_with_valid_confirmation_persists`: 200 `TERCEROS_HOMONIMIA_CONFIRMADA`.

Diagnostico E2E variante `emsa S.A.S`:
- Evidencia: `Tools/e2e-agent/reports/scrum-360-edicion-parcial-reglas-live/evidence-2026-08-02T16-20-23-647Z.json`.
- Resultado observado: 200 OK.
- Normalizacion observada: `EMSA` y `emsa S.A.S` normalizan a la misma base `EMSA`.
- Candidatos retornados: 0, porque el registro actual se excluye de la busqueda y no habia otro candidato real con la misma llave.
- Conclusion: el flujo de edicion esta validando el campo modificado; no bloqueo porque no encontro tercero homonimo distinto.

Notas:
- El primer intento sin `OutDir` temporal fue bloqueado por DLLs en uso por Visual Studio y `DocuArchi.Api`.
- El primer intento E2E fue bloqueado porque el usuario de prueba tenia segundo factor activo. Despues de retirar segundo factor, el E2E live paso contra `http://localhost:5022`.
