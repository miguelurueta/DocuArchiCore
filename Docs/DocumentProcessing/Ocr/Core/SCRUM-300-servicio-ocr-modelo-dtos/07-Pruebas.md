# Pruebas

## Build

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado: PASS con warnings existentes de nulabilidad/plataforma.

## Unit Tests Focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter OcrConfigurationResolverTests
```

Resultado: PASS. `5/5`.

Casos:

- Usa perfil DB activo.
- Usa fallback cuando no hay perfil DB.
- Perfil solicitado inactivo/no compatible activa fallback.
- Conserva PDF/A en snapshot.
- Crea job preparado con snapshot sin ejecutar OCR.

## E2E Tecnico

El cambio no expone API publica. La prueba E2E se limita a validar artefactos reales de configuracion y contratos sin ejecutar OCR real.

Comando esperado:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum300OcrConfiguration.e2e.test.js
```

Resultado: PASS. `1/1`.
