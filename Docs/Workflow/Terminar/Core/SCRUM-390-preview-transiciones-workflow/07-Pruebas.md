# SCRUM-390 — Pruebas y evidencia

## Ejecutado

### Corrección de host público — 2026-10-08

| Comando | Resultado |
|---|---|
| `dotnet build DocuArchi.Api.csproj --verbosity minimal -clp:ErrorsOnly` | Exit 0; 0 errores; 535 advertencias preexistentes. |
| `dotnet build DocuArchiCore.csproj --no-restore --verbosity minimal -clp:ErrorsOnly` | Exit 0; 0 errores; 1 advertencia. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~WorkflowTerminarDependencyInjectionTests|FullyQualifiedName~Scrum390DocumentationContractTests" --verbosity minimal -clp:ErrorsOnly` | Exit 0; 38 superadas, 0 fallidas, 0 omitidas; 841 ms. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/Validate-OpenSpecContextReference.ps1 -ChangeName fix-scrum-390-workflow-preview-public-api` | Exit 0; referencias multi-repo y sección `Context Reference` válidas. |
| `openspec.cmd validate fix-scrum-390-workflow-preview-public-api --strict` | Exit 0; cambio válido. |

`WorkflowPreviewHostingTests` hospeda la aplicación compilada `DocuArchi.Api` dentro del proceso de pruebas. `SwaggerWorkflow_PublishesPreviewGetFromDocuArchiApi` comprobó que `/swagger/workflow/swagger.json` contiene el GET `/api/workflow/tareas/{idTarea}/transiciones`; `PreviewGet_WithoutAuthentication_Returns401` realizó una solicitud sin credenciales y obtuvo 401. Se removieron únicamente los `IHostedService` durante esta prueba para impedir trabajos de fondo; no se sustituyeron routing, autenticación, autorización, controllers ni Swagger.

La inspección final encontró una sola definición compilable de `WorkflowTransitionPreviewController`, bajo `DocuArchi.Api`, y ninguna configuración YARP/reverse proxy o `HttpClient` dirigida a Core. La prueba contractual también resuelve ambos assemblies y exige que el nombre anterior no exista en `DocuArchiCore`.

### Evidencia original de SCRUM-390

| Comando | Resultado |
|---|---|
| `dotnet build DocuArchiCore.csproj --no-restore --verbosity minimal -clp:ErrorsOnly` | Exit 0; 0 errores; 187 advertencias preexistentes. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview" --verbosity minimal -clp:ErrorsOnly` | Exit 0; 21 superadas, 0 fallidas, 0 omitidas; 246 ms (ejecución previa a añadir el caso concurrente). |
| `dotnet test ... --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~Scrum390DocumentationContractTests"` | Exit 0; 24 superadas, 0 fallidas, 0 omitidas; 193 ms (antes del caso concurrente). |
| Mismo filtro, ejecución final con `TwentyConcurrentReaders` | Exit 0; 25 superadas, 0 fallidas, 0 omitidas; 213 ms. |
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-390 workflow preview transiciones" --format json` | Exit 0; 0 hallazgos; `specificCoverageFound=false`. |
| `$env:RUN_SCRUM390_LIVE_E2E='1'; $env:E2E_BASE_URL='http://localhost:5022'; $env:SCRUM390_LOAD_USERS='20'; $env:SCRUM390_LOAD_ITERATIONS='5'; npm.cmd --prefix Tools/e2e-agent run e2e:scrum390` | Exit 0; 1 E2E live superada, 0 fallidas; 269,5 s. |

Las pruebas focales cubren QueryOptions, allowlist, cancelación previa, 400/403/404/409/500, Ruta, Flujo, lista vacía, token opaco, mapeo, sanitización, atributos HTTP y DI scoped. El caso `TwentyConcurrentReaders` lanza 20 consultas simultáneas y comprueba aislamiento de `idTarea` y `tokenVersion`; usa dobles de repositorio, no MySQL real.

## E2E live y concurrencia

Se ejecutó `scrum390WorkflowPreview.live.e2e.test.js` contra Kestrel real, autenticación JWT real y MySQL real. Pasaron `401` sin token, `400` para identificador inválido, `404` para tarea inexistente, `403` para tarea de otro propietario y `200` para Ruta y Flujo. Las dos respuestas exitosas incluyeron una transición real y un `tokenVersion` opaco de 64 caracteres.

Los datos existentes no tenían una tarea propia del usuario E2E que además tuviera conectores: Ruta tenía 1 tarea propia y 0 conector aplicable; Flujo tenía 1 tarea propia y 0 conector aplicable. La prueba reutiliza el patrón de fixture técnico y cleanup de los E2E Workflow existentes: clonó temporalmente dos tareas aisladas (una Ruta y una Flujo), ejecutó el endpoint y eliminó exactamente sus filas dinámicas, estados y cabeceras. Los conteos globales regresaron a la línea base. El endpoint permaneció de solo lectura: durante las solicitudes no cambiaron los conteos de `inicio_tareas_workflow`, `estados_tarea_workflow`, `actividades_disponibles_envio` ni `wf_registro_conectores_actividades_envio_flujo_trabajo`, y tampoco cambiaron los estados de las tareas seleccionadas.

La carga fue de 20 usuarios virtuales, 5 solicitudes por usuario y 100 solicitudes totales sobre el preview Ruta: 100 respuestas `200`, 0 fallos, mínimo 6 ms, promedio 21 ms, p50 19 ms, p95 41 ms, p99 47 ms y máximo 48 ms. La evidencia sanitizada está en [Evidencias/e2e-live-summary.json](Evidencias/e2e-live-summary.json).

La ejecución E2E original compuso temporalmente `DocuArchi.Api`; la corrección posterior hace permanente esa topología: el controller y su DI residen ahora en la API pública y Core no publica ni redirige la operación.

La prueba automática de diagramas valida existencia, sintaxis Mermaid y correspondencia estructural de símbolos compilados. No demuestra por sí sola fidelidad conductual completa ni cobertura de todos los casos de uso.
