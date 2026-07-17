# Pruebas

## Pruebas Ejecutadas

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~RadicacionCampoFijoPolicyServiceTests|FullyQualifiedName~ValidaDimensionCamposServiceTests|FullyQualifiedName~RadicacionServiceCollectionExtensionsTests"
```

Resultado:

- Total: 20
- Superadas: 20
- Fallidas: 0
- Omitidas: 0

## Cobertura Focal

- Equivalentes case-insensitive para `ASUNTO` y `ANEXOS_COR`.
- Defaults seguros de `Asunto` y `Anexos_Cor` en 60.
- Alias configurado desde opciones.
- Longitud invalida cae al default.
- Campo no configurado retorna `null` y conserva comportamiento existente.
- Validacion aplica longitud funcional configurada para `Asunto`.
- Validacion conserva `Math.Min` entre longitud fisica y longitud funcional.
- Composicion DI registra `IRadicacionCampoFijoPolicyService` desde `AddRadicacionCore`.

## Warnings Observados

El comando emitio warnings preexistentes de NuGet, vulnerabilidad conocida de `Microsoft.OpenApi` y nulabilidad en proyectos referenciados. No bloquearon la ejecucion focal.

## Configuracion De Ambiente

La configuracion fue agregada en `appsettings.json` y `appsettings.Development.json` para cubrir ejecucion base y ambiente local.
