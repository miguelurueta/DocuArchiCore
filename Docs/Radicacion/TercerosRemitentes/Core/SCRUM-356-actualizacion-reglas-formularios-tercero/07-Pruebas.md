# Pruebas

## Build

Comando ejecutado:

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado:

```text
0 errores, 9 warnings existentes del repositorio/dependencias
```

## Unitarias/Focales

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion"
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 62, Omitido: 0, Total: 62
```

Cobertura SCRUM-356:

- `VARCHAR(40)` retorna `MaxLength = 40`.
- `varchar(135)` retorna `MaxLength = 135`.
- `CHAR(40)` retorna `MaxLength = 40`.
- `NVARCHAR(80)` retorna `MaxLength = 80`.
- `TEXT`, `INT`, `DECIMAL(10,2)` y `DATE` retornan `MaxLength = null`.
- `valida_capital_text = 1` retorna `ValidaCapitalText = true`.
- Campo invisible no aparece aunque tenga reglas configuradas.

## E2E Real

API levantada en: `http://localhost:5000`

Prueba ejecutada:

```text
Tools/e2e-agent/test/scrum356TercerosFormularioMetadata.live.e2e.test.js
```

Comando:

```powershell
$env:RUN_SCRUM356_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum356TercerosFormularioMetadata.live.e2e.test.js
```

Resultado:

```text
tests 1
pass 1
fail 0
skipped 0
duration_ms 24510.1127
```

Datos reales:

- `idScript`: 794
- `idPlantillaValidacion`: 1
- `nombrePlantillaValidacion`: `destinatario_externo`
- `visibleFieldsCount`: 8
- `statusCode`: 200
- `requestId`: `0HNNCVGN6A63O:00000002`

Campos validados contra MySQL:

| Campo | Tipo DB | MaxLength esperado | MaxLength API | ValidaCapitalText esperado | ValidaCapitalText API |
| --- | --- | ---: | ---: | --- | --- |
| `Nombre_Remitente` | `VARCHAR(100)` | 100 | 100 | true | true |
| `IDENTIFICACION` | `VARCHAR(40)` | 40 | 40 | false | false |
| `Direccion_Dest` | `VARCHAR(100)` | 100 | 100 | false | false |
| `Pais` | `VARCHAR(100)` | 100 | 100 | false | false |
| `Departemento` | `VARCHAR(100)` | 100 | 100 | false | false |
| `Municipio` | `VARCHAR(100)` | 100 | 100 | false | false |
| `CORREO_ELECTRONICO` | `VARCHAR(135)` | 135 | 135 | false | false |
| `Telefono` | `VARCHAR(100)` | 100 | 100 | false | false |

Evidencia:

```text
Tools/e2e-agent/reports/scrum-356-terceros-formulario-metadata-live/summary.json
```
