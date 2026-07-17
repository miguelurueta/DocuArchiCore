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

## E2E

No ejecutado.

Motivo: no existe escenario E2E especifico en `Tools/e2e-agent` para `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta` y el cambio no agrega flujo UI multi-paso. La cobertura aplicada fue:

- prueba unitaria de calculo con `fechaBase`;
- prueba unitaria de validacion de `idTipoTramite`;
- prueba unitaria de sanitizacion de error;
- contract tests de controller con y sin `fechaBase`;
- build del API.
