# Pruebas

Comandos ejecutados:

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: correcto con warnings existentes, incluyendo NU1903 de `Microsoft.OpenApi`.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|CamposPlantillaValidacionR"
```

Resultado: correcto.

Resumen:
- 19 tests ejecutados.
- 19 superados.
- 0 fallidos.
- 0 omitidos.

Durante la ejecucion se corrigieron firmas obsoletas en tests existentes no funcionales de SCRUM-333 para permitir compilar el proyecto:
- `PlantillaRadicacionControllerTokenRadicadoContractTests.cs`
- `PlantillaRadicacionControllerTokenExpedienteRadicadoContractTests.cs`
- `PlantillaRadicacionDefaultServiceTests.cs`

Cobertura agregada:
- Service: `CrearAsync_IdScriptInvalido_RetornaErrorValidacion`
- Service: `CrearAsync_CampoNoPermitido_RetornaFieldNotAllowed`
- Service: `CrearAsync_CuandoRepositoryOk_RetornaRowTom`
- Controller: `Crear_CuandoPermisoFalta_RetornaBadRequest`
- Controller: `Crear_CuandoServiceOk_RetornaOk`
- Repository: `SolicitaCamposPlantillaValidacionPqr_UsaObligatorioCampoDeLaPlantilla`
- Service: `CrearAsync_CuandoVarcharSuperaLongitud_RetornaFieldTypeInvalid`
- Service: `CrearAsync_CuandoIntNoEsNumerico_RetornaFieldTypeInvalid`
- Service: `CrearAsync_CuandoCampoCorreoMarcadoNoTieneFormatoCorreo_RetornaFieldTypeInvalid`
- Repository: `CrearRegistroAsync_MarcaIdentificacionComoUnicaAunqueMetadataUnicoNoEsteActiva`
- Repository: `CrearRegistroAsync_CuandoNoVieneIdentificacion_MarcaNombreComoUnicoExacto`
- DI: registro de service y repository.

Pruebas no ejecutadas y motivo:
- E2E real en `Tools/e2e-agent`: no ejecutado por falta de ambiente/credenciales/datos reales de `idScript`.
- Integration repository con MySQL/Testcontainers: no ejecutado; requiere Docker y schema dinamico real.
