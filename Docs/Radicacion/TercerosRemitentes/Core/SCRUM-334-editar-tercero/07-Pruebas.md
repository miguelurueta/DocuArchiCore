# Pruebas

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion" -p:OutDir=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\test-out\
```

Resultado:
- PASS: 29 pruebas superadas.
- FAIL: 0.
- SKIP: 0.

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

Notas:
- El primer intento sin `OutDir` temporal fue bloqueado por DLLs en uso por Visual Studio y `DocuArchi.Api`.
- El primer intento E2E fue bloqueado porque el usuario de prueba tenia segundo factor activo. Despues de retirar segundo factor, el E2E live paso contra `http://localhost:5022`.
