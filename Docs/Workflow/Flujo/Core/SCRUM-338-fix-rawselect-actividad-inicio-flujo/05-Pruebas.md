# Pruebas

## Comando focal

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~SolicitaDatosActividadInicioFlujoRepositoryTests
```

## Cobertura esperada

- `RawSelect` contiene `COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo`.
- `Columns` no contiene `COALESCE`.
- `TableName` sigue siendo `wf_registro_actividaes_flujos_trabajo`.
- `Filters` conserva `wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO`.
- `Filters` conserva `ACTIVIDAD_INICIO`.
- `Limit = 1`.
- `DefaultAlias` queda trimmeado.
- `GetAllAsync<SolicitaDatosActividadInicioFlujo>` se invoca una sola vez.

## Resultado final

Ejecutado con permiso elevado tras detener el proceso `DocuArchi.Api (28464)` que bloqueaba la DLL:

```text
Correctas! - Con error: 0, Superado: 5, Omitido: 0, Total: 5, Duracion: 355 ms - TramiteDiasVencimiento.Tests.dll (net10.0)
```

Warnings:

- `NU1900`: no se pudo consultar vulnerabilidades en `https://api.nuget.org/v3/index.json`.
- Warnings de nulabilidad existentes en proyectos satelite y tests.

## Intentos previos

Primer intento:

- El build compilo proyectos satelite hasta `MiApp.Repository`.
- Fallo por permiso de escritura en `MiApp.Repository/obj` dentro del sandbox.

Segundo intento con permiso elevado:

- El build compilo `MiApp.Repository`.
- Fallo porque el proceso `DocuArchi.Api (28464)` bloqueaba `DocuArchi.Api/bin/Debug/net10.0/MiApp.Repository.dll`.

Tercer intento:

- Se detuvo `DocuArchi.Api (28464)`.
- La prueba focal paso con 5 tests correctos.

## Pruebas no ejecutadas

No se ejecutaron contract tests, DI tests ni E2E porque el cambio no toca API, DTO, JSON, DI ni flujo end-to-end. Es un fix focal de repository.
