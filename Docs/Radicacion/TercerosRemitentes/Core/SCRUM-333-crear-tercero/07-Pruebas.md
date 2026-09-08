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
- 20 tests ejecutados.
- 20 superados.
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
- Service: `CrearAsync_CuandoCamposVienenComoJsonElement_NormalizaAntesDeRepositorio`
- Repository: `CrearRegistroAsync_MarcaIdentificacionComoUnicaAunqueMetadataUnicoNoEsteActiva`
- Repository: `CrearRegistroAsync_CuandoNoVieneIdentificacion_MarcaNombreComoUnicoExacto`
- DI: registro de service y repository.
- Service duplicidad: reglas configurables activas se evaluan antes de persistir.
- Service homonimia: crear con homonimia sin confirmacion retorna revision requerida.
- Service homonimia: confirmacion sin candidatos revisados es invalida.
- Service homonimia: confirmacion con candidatos validos permite persistir.
- Service duplicidad: si falta el servicio de duplicidad, la operacion debe bloquear con error tecnico controlado.

E2E real ejecutado:

```powershell
$env:RUN_SCRUM333_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum333CrearTercero.live.e2e.test.js
```

Resultado: correcto.

Resumen E2E:
- 1 test ejecutado.
- 1 superado.
- 0 fallidos.
- 0 omitidos.
- Escenario real descubierto: `idScript=794`, tabla dinamica `destinatario_externo`, primary key `id_dest_ext`.
- La prueba hace login real, crea tercero por `POST /api/PlantillaRadicado/terceros`, verifica persistencia en tabla dinamica, valida rechazo de duplicado y limpia el registro creado.
- Evidencia local generada en `Tools/e2e-agent/reports/scrum-333-crear-tercero-live/summary.json` (ruta ignorada por git).

Regresion relacionada obligatoria:
- La matriz SCRUM-360 valida que las reglas de duplicidad/homonimia son obligatorias y que la confirmacion de homonimia exige candidatos.
- Crear conserva `camposModificados = null`; por tanto las reglas se evaluan todas, a diferencia de editar.

Hallazgo corregido por E2E:
- El request HTTP llega como `Dictionary<string, object?>` con valores `JsonElement`; se normalizan los valores antes de invocar el repositorio para que Dapper no reciba `JsonElement`.

Pruebas no ejecutadas y motivo:
- Integration repository con MySQL/Testcontainers: no ejecutado; requiere Docker y schema dinamico real.
