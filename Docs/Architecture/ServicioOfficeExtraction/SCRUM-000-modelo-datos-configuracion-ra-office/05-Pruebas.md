# Pruebas

Pruebas agregadas:

- `OfficeConfigurationResolverTests`
- `OcrDependencyInjectionTests` con registro Office en `AddDocumentProcessing`.

Comando validado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~OfficeConfigurationResolverTests|FullyQualifiedName~OcrDependencyInjectionTests"
```

Resultado: 7 pruebas superadas.
