# Pruebas

## Pruebas Focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~FechaLimiteRespuestaServiceTests|FullyQualifiedName~TramiteControllerContractTests"
```

## Casos Cubiertos

- Sin `fechaBase`, conserva compatibilidad.
- Con `fechaBase`, calcula desde la fecha enviada.
- El conteo inicia en el dia siguiente.
- `idTipoTramite <= 0` retorna validacion y no consulta repos.
- Errores inesperados no exponen `Exception.Message`.
- Controller delega `fechaBase` al service.

## Resultado

Ejecutado el 2026-07-17.

```text
Correctas! - Con error: 0, Superado: 11, Omitido: 0, Total: 11
```

## Build

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado:

```text
Compilacion correcta.
0 errores
```

Advertencia conocida no introducida por SCRUM-340:

```text
NU1903: Microsoft.OpenApi 2.3.0 tiene una vulnerabilidad alta conocida.
```

## E2E Real

Ejecutado contra API local real y BD real el 2026-07-17.

```powershell
$env:RUN_SCRUM340_FECHA_LIMITE_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
node --test test\scrum340FechaLimiteFechaBase.live.e2e.test.js
```

Resultado:

```text
pass 1
fail 0
duration_ms 2989.5633
```

Evidencia:

```text
Tools/e2e-agent/reports/scrum-340-fecha-limite-fecha-base-live/summary.json
```

Datos reales validados:

| Campo | Valor |
|---|---|
| `idTipoTramite` | `1` |
| `IdPlantilla` | `67` |
| `DiasVencimiento` | `10` |
| `fechaBase` | `2026-07-16` |
| feriados cargados por API | `148` |
| sin `fechaBase` | `2026-07-31` |
| con `fechaBase` | `2026-07-30` |
| esperado calculado por E2E | `2026-07-30` |
