# Pruebas ejecutadas

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación local verificada; publicación y despliegue no acreditados por estas pruebas.

Fecha: 2026-10-22 UTC. .NET SDK 10.0.302, Node 24, Docker/MySQL 5.7. Se usó un workspace aislado de siete clones para preservar cambios concurrentes. El HEAD inicial Core fue 95d8839a; las pruebas incluyen cambios locales no publicados. Los SHA funcionales revisados se ligarán al architecture-review antes del merge.

| Nivel / requisito | Comando focal (desde Core aislado, rutas relativas ajustadas) | Resultado y evidencia |
|---|---|---|
| Unidad/contrato RQ01–07 | dotnet test tests/TramiteDiasVencimiento.Tests --filter FullyQualifiedName~ExpedienteDetail (primera ejecución, antes de incorporar MySqlTests) | 64 PASS; dobles explícitos para Repository/identidad; JSON MVC real Production sin Console |
| MySQL real RQ01–05/08 | dotnet test tests/TramiteDiasVencimiento.Tests --filter FullyQualifiedName~ExpedienteDetailMySql | 3 PASS; Testcontainers y Dapper reales; 31 campos, null, RA, versión; fallos 1054 de consulta/relación |
| Regresión Core RQ06/08 | dotnet test --filter FullyQualifiedName~ExpedientesApiTests\|FullyQualifiedName~ExpedienteEdit\|FullyQualifiedName~CrearExpedienteTests\|FullyQualifiedName~CrearExpedienteDiagnosticTests\|FullyQualifiedName~InstrumentoArchivisticoRetencion | 106 PASS |
| Services edición RQ04/05/08 | dotnet test ../MiApp.Services/tests/MiApp.Services.Tests --filter FullyQualifiedName~ExpedienteEdit | 19 PASS |
| API contrato/DI RQ06 | dotnet test ../DocuArchi.Api/tests/DocuArchi.Api.Tests --filter FullyQualifiedName~GestionExpedientesApiContractTests | 15 PASS |
| E2E completo RQ01–08 | node Tools/e2e-agent/run-scrum429-real.cjs --live | 12 escenarios PASS; JWT real, API completa Production, MySQL real; sin dobles DI |
| React función real RQ03/07/08 | node Tools/e2e-agent/verify-scrum429-react.cjs | 7 comprobaciones PASS; sin navegador ni escritura React |

Total .NET: 207 PASS, 0 FAIL, 0 SKIP en cinco ejecuciones distintas. [Nombres, resultados y hashes TRX](evidencias/implementacion/dotnet-results.json). Compilación aislada: 0 errores, 545 advertencias; no se corrigen advertencias ajenas. Reconstrucción nativa FULL/WARN con build y ApiValidation PASS; advertencias de higiene/doctor/guard se conservan [en el reporte](evidencias/implementacion/workspace-reconstruction.json).

E2E: datos sintéticos persistidos completos y nullable, estado cero, RA=7/TIPO=99, organigrama ambiguo, JWT ausente/inválido, ID inválido/inexistente, errores SQL reales de columna en consulta y relación, búsqueda/selección y éxito tras restaurar fallos. [Salida HTTP y comprobaciones](evidencias/implementacion/live-detail.json). Todos los snapshots aislados de filas/fechas/auditoría y hash del XML existente permanecieron iguales. En origen solo SELECT: 468 expedientes, 971 auditorías y secuencia 665 antes/después. Login puede registrar su actividad de sesión; no se afirma ausencia de ese efecto.

Los E2E no son una reproducción del registro histórico del incidente, un recorrido visual ni una certificación IIS. Los fallos se inducen únicamente en Docker desechable y se restauran. La regresión de escritura 427/394 se registra por separado cuando termine; no se atribuye su resultado a estas 12 lecturas.

Preparación: primer compile del fixture requirió importar IDbConnectionFactory; el primer fixture MySQL se ajustó para reutilizar la fábrica existente SCRUM-427. No se cuentan esos intentos como PASS. Primera regresión completa de escritura: ruta XML temporal no disponible (XML_BASE_PATH_NOT_FOUND); se repite con ruta corta, sin cambio de producto.

## Regresión completa real adicional

`node Tools/e2e-agent/run-scrum429-regression-real.cjs --live` ejecutó las suites existentes SCRUM-427 y SCRUM-394 con la implementación actual. Resultado: 11 escenarios de ciclo, 84 requests y nueve expedientes creados/consultados/editados únicamente en Docker; selección/GET completo contra SQL también PASS. Cero skips. [Resumen](evidencias/implementacion/live-lifecycle.json), [filas reales sintéticas antes/después](evidencias/implementacion/live-lifecycle-snapshots.jsonl), [selección](evidencias/implementacion/live-selection.json), [origen intacto](evidencias/implementacion/regression-environment.json).

Segundo intento de preparación detectó charset de metadatos con nombres de columna con ñ en el cliente heredado. Se fijó CharSet=utf8 en la conexión aislada; no se renombraron columnas ni se cambió el helper o producto. El tercer intento pasó ambos runners. La ruta XML corta también pertenece exclusivamente al entorno de prueba.

La aserción obsoleta de SCRUM-402 se actualizó tras inspección; no se ejecutó su suite completa, que conserva otras suposiciones históricas sobre renombrado. Las regresiones efectivamente ejecutadas son SCRUM-427/394 y las suites .NET de edición; no se atribuye un PASS a SCRUM-402.
