# Pruebas

## Comandos ejecutados

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders"
```

Resultado:

```text
Correctas - Con error: 0, Superado: 33, Omitido: 0, Total: 33
```

Observaciones:

- La primera ejecucion sin permisos elevados fallo por acceso denegado al escribir `obj` en `MiApp.Models`, repo satelite fuera de la raiz writable del sandbox.
- La ejecucion con permisos elevados paso.
- Se observaron warnings existentes de nulabilidad/plataforma y `NU1900` por consulta de vulnerabilidades NuGet bloqueada por red; no bloquean el filtro focal.

## Cobertura agregada

| Caso | Cobertura |
|---|---|
| RADICACION conserva `ID_TIPODOCUMENTO` | Cubierto. |
| RADICACION conserva `TIPODOCUMENTO` | Cubierto. |
| Provider completa TRD cuando trae valor | Cubierto. |
| Seed fallback cuando provider no trae valor | Cubierto. |
| Provider-wins no RADICACION | Cubierto. |
| Duplicado seed falla controlado | Cubierto. |
| Duplicado provider falla controlado | Cubierto. |
| Campo obligatorio vacio falla controlado | Cubierto. |

## E2E

No se ejecuto E2E porque el cambio queda limitado al merge/validacion interna de Cabinet Index Providers, sin cambios en API, frontend, StorageEngineV2 end-to-end, persistencia ni contrato publico.
