# Pruebas

## Pruebas Focales

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacion"
```

Resultado: passed, 42 pruebas superadas, 0 fallidas.

Build ejecutado:

```powershell
dotnet build DocuArchiCore.sln
```

Resultado: compilacion correcta, 0 errores. Persisten warnings existentes de paquetes/nulabilidad fuera del alcance.

OpenSpec ejecutado:

```powershell
openspec.cmd validate scrum-335-implementacion-api-eliminar-tercero --strict
```

Resultado: cambio valido.

Cobertura:

- Controller: falta permiso retorna `BadRequest`.
- Controller: success retorna `Ok` con `TerceroOperacionResponseDto`.
- Service: `idScript` invalido retorna `TERCEROS_ELIMINAR_VALIDATION`.
- Service: registro inexistente retorna `TERCEROS_ELIMINAR_NOT_FOUND`.
- Service: duplicidad por primary key retorna `TERCEROS_ELIMINAR_DUPLICATED_PK`.
- Service: guia de envio relacionada retorna `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO` y no ejecuta delete.
- Service: referencia en plantilla de radicacion retorna `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` y no ejecuta delete.
- Service: relacion validacion-radicacion retorna `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION` y no ejecuta delete.
- Service: success retorna `rowTom` construido antes del delete.
- Repository: `EliminarRegistroAsync` usa `QueryOptions` con tabla, alias y filtro por primary key.
- Repository: `TieneGuiasEnvioAsync` consulta `ra_guia_interna.Destinatario_Ext` con `QueryOptions`.
- Repository: `SolicitaPlantillasRadicacionConReferenciaAsync` resuelve plantillas de `ra_script_actividades` y consulta `remit_dest_interno_id_remit_dest_int`.
- Repository: `ExisteRelacionValidacionRadicacionAsync` consulta `ra_relacion_pla_validacion_pla_radicacion` por plantilla y registro.

## E2E

Ruta esperada: `Tools/e2e-agent/`.
Estado: ejecutado contra API local y base de datos real.

Comando ejecutado:

```powershell
$env:RUN_SCRUM335_LIVE_E2E='1'; node Tools/e2e-agent/test/scrum335EliminarTercero.live.e2e.test.js
```

Resultado: passed, 1 prueba superada, 0 fallidas.

Evidencia:

```text
Tools/e2e-agent/reports/scrum-335-eliminar-tercero-live/summary.json
```

Escenario validado:

- Login real con JWT.
- Descubrimiento real de `idScript=794`, plantilla `destinatario_externo` y primary key `id_dest_ext`.
- Creacion previa de tercero descartable via `POST /api/PlantillaRadicado/terceros`.
- Verificacion DB de existencia antes de eliminar.
- Eliminacion via `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.
- Verificacion DB de inexistencia despues de eliminar.
- Segundo delete sobre el mismo registro retorna `TERCEROS_ELIMINAR_NOT_FOUND`.

E2E de bloqueo por relaciones legacy: no se ejecuta contra datos reales existentes para evitar riesgo de eliminar un tercero productivo si hubiera una regresion en la regla. La cobertura de bloqueo queda en pruebas unitarias/focales verificando que el service retorna los codigos funcionales y no invoca `EliminarRegistroAsync`.
