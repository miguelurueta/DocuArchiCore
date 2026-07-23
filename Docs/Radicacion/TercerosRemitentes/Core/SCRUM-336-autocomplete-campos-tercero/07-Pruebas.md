# Pruebas

## Ejecutadas

Build:

```powershell
dotnet build DocuArchiCore.sln
```

Evidencia:

```text
Compilacion correcta. 0 errores, 11 advertencias preexistentes/reportadas.
```

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacion"
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 48, Omitido: 0, Total: 48
```

Evidencia: salida de `dotnet test` con 48 pruebas superadas en `TramiteDiasVencimiento.Tests.dll`.

E2E live preparado:

```powershell
npm.cmd test -- test\scrum336TercerosAutocomplete.live.e2e.test.js
```

Resultado en este entorno:

```text
tests 1, pass 0, fail 0, skipped 1
Motivo: set RUN_SCRUM336_LIVE_E2E=1 y DB real para ejecutar
```

El caso live queda en `Tools/e2e-agent/test/scrum336TercerosAutocomplete.live.e2e.test.js` y, cuando se habilita, descubre metadata real, autentica contra la API, llama `POST /api/PlantillaRadicado/terceros/campos/autocomplete`, valida `AppResponses<List<TerceroCampoAutocompleteOptionDto>>` y escribe evidencia en `Tools/e2e-agent/reports/scrum-336-terceros-autocomplete-live/summary.json`.

## Cobertura

- Controller valida claim faltante para autocomplete.
- Controller retorna `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`.
- Service rechaza campo inexistente.
- Service rechaza campo sin `tipo_iteractua_campo`.
- Service retorna opciones cuando metadata habilita autocomplete.
- Repository construye `QueryOptions` con tabla/campo validados, `RawSelect`, `RawConditions`, `RawParameters`, `OrderByFields` y `Limit`.
- E2E live preparado para campo autocomplete exitoso contra backend/auth/BD reales.

## No Ejecutadas

E2E live contra API real no se ejecuto completamente en esta iteracion porque no estan cargadas las credenciales `E2E_USER` y `E2E_PASSWORD` ni la bandera `RUN_SCRUM336_LIVE_E2E=1`. La cobertura automatizada focal valida contrato, seguridad de claim, metadata y query options.
