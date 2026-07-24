# Pruebas

## Tests Focales

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion" --verbosity minimal
```

Resultado:

- Estado: PASS
- Total: 72
- Superado: 72
- Error: 0
- Omitido: 0
- Duracion reportada: 183 ms

Advertencias no bloqueantes observadas:

- `NU1900`: no se pudo consultar vulnerabilidades en `https://api.nuget.org/v3/index.json`.
- `NU1903`: vulnerabilidad conocida en `Microsoft.OpenApi 2.3.0`, preexistente al cambio.
- Advertencias de nulabilidad en tests existentes, preexistentes al cambio.

## Cobertura Nueva

- Crear no falla por campo obligatorio no visible ausente.
- Actualizar no falla por campo obligatorio no visible ausente.
- Crear sigue fallando por campo visible obligatorio ausente.
- Actualizar sigue fallando por campo visible obligatorio ausente.
- Campo no visible omitido no se agrega artificialmente al payload persistido.
- Repository create/update no se invoca cuando falta un campo visible obligatorio.

## E2E Real

Archivo:

`Tools/e2e-agent/test/scrum349TercerosObligatorioOculto.live.e2e.test.js`

Comando:

```powershell
$env:RUN_SCRUM349_LIVE_E2E='1'; npm.cmd --prefix Tools\e2e-agent test -- test/scrum349TercerosObligatorioOculto.live.e2e.test.js
```

Resultado ejecutado:

- Estado: PASS
- Total: 1
- Superado: 1
- Error: 0
- Omitido: 0
- Duracion reportada: 97.55 s
- Evidencia: `Tools/e2e-agent/reports/scrum-349-terceros-obligatorio-oculto-live/summary.json`

La prueba reutiliza la infraestructura live existente del agente E2E:

- login real con `E2E_USER` y `E2E_PASSWORD`.
- API real contra `E2E_BASE_URL`.
- DB real desde `SCRUM349_MYSQL_CONNECTION_STRING` o `appsettings.*`.
- metadata real de `campos_plantilla_validacion`.

Escenarios cubiertos:

- Campo candidato temporalmente `Visible_Campo_pqr = 1` y `Obligatorio_Campo = 1`: crear sin enviarlo debe retornar `TERCEROS_CREAR_REQUIRED_FIELD`.
- Campo candidato temporalmente `Visible_Campo_pqr = 0` y `Obligatorio_Campo = 1`: crear sin enviarlo debe retornar 200.
- Campo candidato temporalmente `Visible_Campo_pqr = 1` y `Obligatorio_Campo = 1`: actualizar sin enviarlo debe retornar `TERCEROS_EDITAR_REQUIRED_FIELD`.
- Campo candidato temporalmente `Visible_Campo_pqr = 0` y `Obligatorio_Campo = 1`: actualizar sin enviarlo debe retornar 200 y persistir el cambio.

La prueba restaura la metadata original en `finally` y elimina el registro creado salvo que `SCRUM349_E2E_KEEP_RECORD=1`.

## Evidencia Live SCRUM-349

Escenario real usado:

- `idScript`: 794
- plantilla: `destinatario_externo`
- campo candidato: `ra_val_nombre_tipo_identificacion`
- `Id_campo_Plantilla`: 25
- estado original: `Visible_Campo_pqr = 1`, `Obligatorio_Campo = 0`

Resultados:

- Crear con campo candidato visible y obligatorio omitido: HTTP 400, `TERCEROS_CREAR_REQUIRED_FIELD`.
- Crear con campo candidato oculto y obligatorio omitido: HTTP 200, `idRegistro = 272`.
- Actualizar con campo candidato visible y obligatorio omitido: HTTP 400, `TERCEROS_EDITAR_REQUIRED_FIELD`.
- Actualizar con campo candidato oculto y obligatorio omitido: HTTP 200, persistencia verificada.
- Cleanup: registro eliminado y metadata restaurada.

## Build

Comando ejecutado:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --verbosity minimal
```

Resultado:

- Estado: PASS
- Errores: 0
- Advertencias: 2
- Duracion reportada: 3.29 s
