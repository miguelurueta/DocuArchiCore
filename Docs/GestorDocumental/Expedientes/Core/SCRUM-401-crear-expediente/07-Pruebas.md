# Pruebas y evidencia

Seguimiento de observabilidad: [SCRUM-426: discovery y plan](../SCRUM-426-expediente-corregir-control-error/SCRUM-426-Discovery-Y-Plan.md). El inventario y la preparación de pruebas allí registrados no modifican los resultados históricos de esta página ni acreditan una nueva corrida.

Seguimiento del lookup de subserie: [SCRUM-427: corrección y evidencia](../SCRUM-427-correccion-subserie-expediente/01-Diagnostico-Y-Validacion.md). Distingue la regresión SQL aislada de los nuevos E2E pendientes; no modifica los resultados históricos de esta página.

## dotnet build

`dotnet build DocuArchi.Api.csproj --no-restore -p:OutDir=.tmp\scrum401-build\out\`

Resultado: PASS, cero errores. Advertencia basal `NU1903` de `Microsoft.OpenApi 2.3.0`, fuera del alcance funcional.

## dotnet test

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Scrum401DocumentationContractTests|FullyQualifiedName~CrearExpedienteTests|FullyQualifiedName~InstrumentoArchivisticoRetencionTests" --verbosity:minimal -p:OutDir=.tmp\scrum401-tests\out\`

Resultado 2026-09-18: 24 superadas, 0 fallidas, 0 omitidas. Incluye Controller, DI, contratos, permiso, retención, `FOR UPDATE`, commit, rollback, compensación, log, XML y documentación estructural.

## E2E live

`powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum401-real.ps1 -Port 5010 -TimeoutSeconds 300`

Resultado: 1 escenario live superado; creación real `idExpediente=586`, `codigoUnico=2600000604`, consecutivo `604`; 56 validaciones reales rechazadas sin insertar filas (`rejectedRows=0`); log e XML comprobados.

## Evidencia

`Tools/e2e-agent/reports/scrum-401-crear-expediente-live/summary.json`. Contiene request/response sanitizados, matriz de validaciones y verificación persistida.

La prueba documental valida existencia y correspondencia estructural, pero no demuestra por sí sola fidelidad conductual completa ni cobertura universal de casos de uso.

## Implementación relacionada: SCRUM-426

El detalle de diagnóstico seguro se documenta en su [carpeta propia](../SCRUM-426-expediente-corregir-control-error/07-Pruebas.md).
