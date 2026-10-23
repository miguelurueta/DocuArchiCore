# Pruebas ejecutadas

Fecha de consolidación: 2026-10-23T19:58:52.385555+00:00. Resultados sanitizados: [test-results.json](evidencias/test-results.json), [live-workflow.json](evidencias/live-workflow.json). Los commits y hashes de revisión se completan antes de publicación.

| Nivel | Comando | Resultado |
|---|---|---|
| Build + Workflow/HTTP | dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~Workflow.Terminar --logger trx | 463 correctas, 0 fallos; 8 skips del sandbox separados abajo. |
| MySQL Testcontainers real | dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter FullyQualifiedName~WorkflowTerminationMySqlIntegrationTests --logger trx | 6 correctas, 0 fallos, 0 skips, fuera del sandbox con Docker disponible. |
| Helper protegido de fixture | dotnet build Tools/e2e-agent/helpers/Scrum428FixtureToken/Scrum428FixtureToken.csproj --no-restore | Compila; sólo emite tokens sobre key ring desechable validado. |
| E2E real | RUN_SCRUM428_LIVE_E2E=1; npm.cmd --prefix Tools/e2e-agent run e2e:scrum428 | 11 escenarios dentro de un test Node, API Kestrel Production, login LUZ.AGUILERA y MySQL 5.7 propios. |
| Helper React real | SCRUM428_REACT_ROOT=<checkout>; npm.cmd --prefix Tools/e2e-agent run test:scrum428:react | Lectura de primer mensaje/Code/RequestId sobre capturas, sin modificar React. |

Variables locales adicionales del runner: SCRUM428_CONFIG_CORE apunta al coordinador que conserva configuración ignorada, NODE_PATH puede reutilizar dependencias locales existentes. No versionar .env, tokens, conexiones, contraseñas ni key rings.

## Escenarios reales

| Escenario | HTTP | Comprobación |
|---|---|---|
| missing-reader | 409 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| query-failure | 500 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| normal | 200 | RequestId correlacionado; persistencia/replay según resultado. |
| normal-replay | 200 | RequestId correlacionado; persistencia/replay según resultado. |
| write-failure | 500 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| final-missing-reader | 409 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| final | 200 | RequestId correlacionado; persistencia/replay según resultado. |
| final-replay | 200 | RequestId correlacionado; persistencia/replay según resultado. |
| response-required | 409 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| response-incomplete | 409 | RequestId correlacionado; snapshot sin efectos/causa segura. |
| response-approval-pending | 409 | RequestId correlacionado; snapshot sin efectos/causa segura. |

## Separación de evidencia y límites

El host HTTP integrado ejecuta evaluador/preparación/servicio reales con repositorios y lectores controlados, autenticación de prueba y Production. Cubre unsatisfied/missing/duplicate/indeterminate, causa técnica conocida/desconocida y fallos secundarios serializados. No se presenta como lector productivo ni E2E de persistencia.

El E2E real no sustituye lectores faltantes: prueba ausencia real de lector y éxito con requisitos deshabilitados. Usa registros sintéticos, consultas antes/después y contenedor etiquetado propio, eliminado al terminar. El token de fixture se emite mediante el servicio real de Data Protection con key ring propio; no se suplanta el endpoint de preview ni se usa un token de producción.

Los ocho skips del lote focal corresponden a seis MySQL posteriormente ejecutadas y dos SQL Server reales no ejecutadas. SQL Server se verifica aquí con sesiones controladas para primario/secundario, cancelación y disposición; no se afirma integración SQL Server real. No hubo prueba de carga, navegador ni despliegue. Las advertencias de plataforma/paquetes existentes no equivalen a fallo funcional.

Límite de regresión gestionada: el fixture emite el token con el servicio real Issue/Validate y key ring propio; no recorre el GET de política/preview. El POST de terminación y sus consultas/escrituras sí atraviesan la API Production y MySQL reales. No sustituye una prueba de navegador.

## Reconstrucción final

Comando ejecutado: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/workspace-reconstruct.ps1 -RepoRoot <coordinador-SCRUM-428> -ManifestPath openspec/changes/scrum-428-terminar-tarea-workflow-corregir-pprop-e/build-manifest.json -WorkspaceRoot <workspace-propio-i428-final> -SyncMode none -NonInteractive -Output json`. Sin SkipRestore ni SkipBuild. Resultado nativo y omisiones reales: [final-reconstruction.json](evidencias/final-reconstruction.json). Los siete HEAD materializados se contrastaron con el manifiesto y los cuatro productos fusionados con los commits revisados.
