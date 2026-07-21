# Pruebas

## Build

Comando:

```powershell
dotnet build .\DocuArchiCore.sln --no-restore
```

Resultado: 0 errores, warnings existentes del repo.

## Pruebas Unitarias/Focales

Comando:

```powershell
dotnet test .\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~TercerosPlantillaValidacion"
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 8, Omitido: 0, Total: 8
```

Cobertura:

- `IdScript` invalido.
- Modo crear exitoso.
- Modo editar exitoso.
- Primary key duplicada.
- Sanitizacion del factory.
- Controller con claim faltante.
- Controller con service OK.
- Registro DI modular.

## E2E Real

API levantada en: `http://localhost:5022`

Comando:

```powershell
$env:RUN_SCRUM332_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5022'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum332TercerosFormulario.live.e2e.test.js
```

Resultado:

```text
pass 1
fail 0
duration_ms 43214.1201
```

Datos reales:

- `idScript`: 794
- `campoScript`: `REMITENTE_COR`
- `nombrePlantillaValidacion`: `destinatario_externo`
- `primaryKey`: `id_dest_ext`
- `idRegistro`: 2
- `campoIdentificacion`: `IDENTIFICACION`
- `fieldsCount`: 16

Evidencia:

```text
Tools/e2e-agent/reports/scrum-332-terceros-formulario-live/summary.json
```
