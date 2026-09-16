# Pruebas

## dotnet build

`dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore` — Resultado: aprobado, 0 errores; advertencia NU1903 conocida.

## dotnet test

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Autocomplete|FullyQualifiedName~Scrum406AutocompleteDocumentationContractTests" --no-restore` — Resultado: 70 aprobadas, 0 fallidas, 0 omitidas.

## Contrato automático de documentación

Comando ejecutado el 2026-09-16:

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Debug --no-restore --filter "FullyQualifiedName~Scrum406AutocompleteDocumentationContractTests" --verbosity minimal`

Resultado real: 4 aprobadas, 0 fallidas, 0 omitidas. La primera ejecución Release no llegó a ejecutar pruebas porque `MiApp.DTOs.dll` estaba bloqueado para escritura; la repetición Debug compiló y ejecutó correctamente. Se mantuvo la advertencia preexistente NU1903 de `Microsoft.OpenApi 2.3.0`.

La prueba usa el inventario explícito `Diagramas/diagram-contract.json`: falla por diagrama ausente, bloque Mermaid no cerrado/gramática no soportada, archivo fuente ausente, tipo inexistente, owner incorrecto, sobrecarga inexistente o ambigua, parámetros/retorno/nulabilidad divergentes, propiedad DTO divergente o ruta/verbo/autorización del endpoint alterados. Los elementos `EXTERNAL:` y `CONCEPT:` se excluyen deliberadamente de la resolución.

Límite: esta verificación acredita existencia y correspondencia estructural contra assemblies compilados; no demuestra por sí sola fidelidad completa del comportamiento ni cobertura de todos los casos de uso.

## E2E

`RUN_SCRUM406_ALL_FIELDS_LIVE_E2E=1 node --test Tools/e2e-agent/test/scrum406TodosCamposFijos.live.e2e.test.js`.

Resultado: 1 aprobada, 0 fallidas, 0 omitidas. Nueve recorridos positivos; fecha negativa esperada. Semilla remitente EMS → EMSA.

## Evidencia

`Tools/e2e-agent/reports/scrum-406-todos-campos-fijos/summary.json` y `Tools/e2e-agent/reports/scrum-406-remitente-ems/contract-output.json`.
