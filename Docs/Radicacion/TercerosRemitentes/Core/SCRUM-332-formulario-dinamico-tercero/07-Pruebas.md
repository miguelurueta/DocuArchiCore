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

Resultado actualizado SCRUM-356:

```text
Correctas! - Con error: 0, Superado: 62, Omitido: 0, Total: 62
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
- SCRUM-356: `ObtenerFormularioAsync` retorna `MaxLength` para `VARCHAR(n)`, `CHAR(n)` y `NVARCHAR(n)`.
- SCRUM-356: `ObtenerFormularioAsync` retorna `MaxLength = null` para `TEXT`, `INT`, `DECIMAL(10,2)` y `DATE`.
- SCRUM-356: `ObtenerFormularioAsync` retorna `ValidaCapitalText = true` cuando `valida_capital_text = 1`.
- SCRUM-356: campos invisibles no aparecen aunque tengan longitud o capitalizacion configurada.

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

## E2E Real SCRUM-356

Comando:

```powershell
$env:RUN_SCRUM356_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum356TercerosFormularioMetadata.live.e2e.test.js
```

Resultado:

```text
tests 1
pass 1
fail 0
skipped 0
duration_ms 24510.1127
```

Datos reales:

- `idScript`: 794
- `idPlantillaValidacion`: 1
- `nombrePlantillaValidacion`: `destinatario_externo`
- `visibleFieldsCount`: 8

Validaciones:

- Compara los campos visibles de `campos_plantilla_validacion` contra `Campos[]` del endpoint.
- Verifica que `MaxLength` de la API coincida con `Tipo_Campo` textual real (`VARCHAR(100)`, `VARCHAR(40)`, `VARCHAR(135)`).
- Verifica que `ValidaCapitalText` de la API coincida con `valida_capital_text`.
- Confirma que la API expone 8 campos visibles para la plantilla 1 sin campos ocultos.

Evidencia:

```text
Tools/e2e-agent/reports/scrum-356-terceros-formulario-metadata-live/summary.json
```
