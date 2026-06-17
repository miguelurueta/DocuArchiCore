# Pruebas

## Build

Comando ejecutado:

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado:

```text
Build exitoso.
0 errores.
Warnings existentes del workspace.
```

## Tests focales

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RadicacionCabinetIndexProvider|FullyQualifiedName~RadicacionDependencyInjection|FullyQualifiedName~CabinetIndexContractAndFlow"
```

Resultado:

```text
Total: 14
Superados: 14
Fallidos: 0
Omitidos: 0
```

## Cobertura funcional

| Prueba | Cobertura |
| --- | --- |
| `BuildAsync_ShouldUseSourceTrdAndFrontendDocumentType` | Fuente RADICACION tiene prioridad para TRD y frontend conserva tipo documental. |
| `BuildAsync_ShouldUseSeedFallbackForMissingTrdFields` | Fallback controlado desde seed con warnings. |
| `BuildAsync_ShouldFailWhenFrontendDocumentTypeIsMissing` | Tipo documental frontend es obligatorio. |
| `BuildAsync_ShouldFailWhenSourceFoundHasNoTrdFields` | Fuente marcada Found sin TRD es invalida. |
| `BuildAsync_ShouldPassDefaultDbAliasToSourceService` | Alias se propaga hacia el source service. |
| `AddStorageEngine_ShouldRegisterRadicacionSourceServicesAndRepositories` | DI registra source services, repositories de SCRUM-279 y provider SCRUM-280. |

## E2E

No se ejecuta E2E en SCRUM-280.

Justificacion:

- No hay endpoint nuevo.
- No hay contrato HTTP nuevo.
- No cambia JSON publico.
- No cambia controller.
- No cambia flujo end-to-end completo.
- El cambio queda cubierto por build, tests focales, DI y validacion OpenSpec.

