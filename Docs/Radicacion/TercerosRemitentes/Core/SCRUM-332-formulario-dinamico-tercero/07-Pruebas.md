# Pruebas

## Build

Comando:

```powershell
dotnet build .\DocuArchiCore.sln --no-restore
```

Resultado: 0 errores, warnings existentes del repo.

## Pruebas Unitarias/Focales

Comando:

```powershell
dotnet test .\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~TercerosPlantillaValidacion"
```

Resultado actualizado:

```text
Correctas! - Con error: 0, Superado: 35, Omitido: 0, Total: 35
```

Cobertura:

- `IdScript` invalido.
- Modo crear exitoso.
- Modo editar exitoso.
- Primary key duplicada.
- Sanitizacion del factory.
- Controller con claim faltante.
- Controller con service OK.
- Registro DI modular.
- Repository no filtra `cpv.Visible_Campo = 1` porque es compartido con plantilla de radicacion/autocomplete.
- Repository proyecta `cpv.Visible_Campo AS Visible_Campo`.
- Service filtra `Campos[]` por `Visible_Campo = 1` para el response de formulario.
- Service resuelve `CampoPrimaryKey` por `IdPlantillaValidacion` cuando la PK no viene dentro de campos visibles.
- Service no devuelve la primary key oculta en `Campos[]`.
- Autocomplete legacy no construye `SELECT , ...` si falta `NameCampoPrimary`; retorna error de configuracion controlado.

## E2E Real

API levantada en: `http://localhost:5000`

Comando:

```powershell
$env:RUN_SCRUM332_LIVE_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum332TercerosFormulario.live.e2e.test.js
```

Resultado:

```text
pass 1
fail 0
duration_ms 55198.3627
```

Datos reales:

- `idScript`: 794
- `campoScript`: `REMITENTE_COR`
- `idPlantillaValidacion`: 1, resuelto por `IdScript` via `relacion_script_plantilla`
- `nombrePlantillaValidacion`: `destinatario_externo`
- `primaryKey`: `id_dest_ext`
- `idRegistro`: 2
- `campoIdentificacion`: `IDENTIFICACION`
- `totalCampos`: 16
- `totalCamposVisibles`: 8
- `totalCamposNoVisibles`: 8
- `crear.fieldsCount`: 8
- `editar.fieldsCount`: 8

Campos visibles retornados:

```text
Nombre_Remitente
IDENTIFICACION
Direccion_Dest
Pais
Departemento
Municipio
CORREO_ELECTRONICO
Telefono
```

Validaciones del E2E:

- Compara `crear.Campos.length` contra `COUNT(*) WHERE Visible_Campo = 1`.
- Compara `editar.Campos.length` contra `COUNT(*) WHERE Visible_Campo = 1`.
- Verifica que todos los campos retornados tengan `Visible = true`.
- Verifica que `CampoPrimaryKey` se conserve como metadata aunque no venga dentro de `Campos[]`.

Evidencia:

```text
Tools/e2e-agent/reports/scrum-332-terceros-formulario-live/summary.json
```
