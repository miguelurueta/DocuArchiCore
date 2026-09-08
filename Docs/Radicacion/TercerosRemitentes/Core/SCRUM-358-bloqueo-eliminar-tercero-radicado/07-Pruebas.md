# Pruebas

## Pruebas Focales

Build implicito:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj
```

El build se ejecuto de forma implicita mediante:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacionRepositoryTests|TercerosPlantillaValidacionServiceTests"
```

El comando ejecuta restore/build de los proyectos referenciados antes de correr los tests. No se ejecuto un `dotnet build` separado porque no agrega cobertura adicional frente al build obligatorio de `dotnet test` para este cambio focal.

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacionRepositoryTests|TercerosPlantillaValidacionServiceTests"
```

Estado: ejecutado correctamente en esta rama.

Resultado:

```text
Correctas! - Con error: 0, Superado: 49, Omitido: 0, Total: 49
```

Evidencia:
- `TramiteDiasVencimiento.Tests.dll (net10.0)`.
- Total: 49 pruebas focales.
- Fallos: 0.
- Duracion reportada: 507 ms.

Notas:
- La primera ejecucion en sandbox fallo por permiso al escribir `MiApp.Repository/obj/.../MiApp.Repository.dll`.
- Se reejecuto fuera del sandbox con el mismo comando y finalizo correctamente.
- Persisten warnings preexistentes de restore/vulnerabilidad NuGet y nulabilidad, sin fallos de prueba.

## Cobertura Agregada

`TercerosPlantillaValidacionRepositoryTests.SolicitaPlantillasRadicacionConReferenciaAsync_RetornaPlantillasConRelacion` valida:

- consulta inicial a `ra_script_actividades`;
- consulta de la plantilla dinamica por `Destinatario_Externo_id_Dest_Ext`;
- ausencia de filtro principal por `remit_dest_interno_id_remit_dest_int`.

## Regresion Cubierta

El caso cubre que un radicado con tercero externo se detecte aunque el id no este en la columna interna.

## E2E Real

Se agrego una prueba live opt-in en:

```text
Tools/e2e-agent/test/scrum358BloqueoEliminarTerceroRadicado.live.e2e.test.js
```

Comando de sintaxis/skip seguro:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum358BloqueoEliminarTerceroRadicado.live.e2e.test.js
```

Resultado:

```text
tests 1
skipped 1
fail 0
```

Comando live ejecutado contra API y BD reales:

```powershell
$env:RUN_SCRUM358_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum358BloqueoEliminarTerceroRadicado.live.e2e.test.js
```

Resultado:

```text
pass 1
fail 0
duration_ms 205941.8246
```

Escenario validado:

- Login JWT real contra `DocuArchi.Api`.
- Creacion de tercero real por `POST /api/PlantillaRadicado/terceros`.
- Radicacion entrante real por `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1`.
- Verificacion en BD real de `RAD_GESTION.Destinatario_Externo_id_Dest_Ext = idRegistro`.
- Intento real de `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.
- Bloqueo esperado con `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES`.
- Verificacion de persistencia: el tercero seguia existiendo despues del bloqueo.
- Cleanup de `RAD_GESTION`, `ra_registro_general_radicacion`, `ra_rad_estados_modulo_radicacion` y `destinatario_externo`.

Evidencia generada localmente:

```text
Tools/e2e-agent/reports/scrum-358-bloqueo-eliminar-tercero-radicado-live/summary.json
```

La carpeta `reports/` esta ignorada por git. La corrida registro:

```text
idScript=794
plantilla_validacion=destinatario_externo
plantilla_radicacion=RAD_GESTION
idRegistro=333
idRadicado=955
metaStatus=TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES
```

Cleanup confirmado por consulta SQL:

```text
destinatario_externo              0
RAD_GESTION                       0
ra_registro_general_radicacion    0
ra_rad_estados_modulo_radicacion  0
```
