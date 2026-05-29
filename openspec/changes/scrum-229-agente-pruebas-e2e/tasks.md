## 1. Discovery and Alignment

- [x] 1.1 Revisar `Docs/Architecture/AgentePruebasE2E/README.md` y `01-PROMPT-MVP-Probe-Tecnico.md`.
- [x] 1.2 Confirmar alcance inicial MVP tecnico y refinamiento posterior a motor generico sin BD directa obligatoria.
- [x] 1.3 Confirmar que el script debe residir en `Tools/e2e-agent`.
- [x] 1.4 Validar que Node.js y `npm.cmd` estan disponibles en el entorno Windows.

## 2. Tool Scaffold

- [x] 2.1 Crear `Tools/e2e-agent/package.json`.
- [x] 2.2 Crear `Tools/e2e-agent/README.md`.
- [x] 2.3 Crear `Tools/e2e-agent/.gitignore` ignorando `reports/`, `.tmp/`, `.env` y archivos locales sensibles.
- [x] 2.4 Crear `Tools/e2e-agent/config.local.example.json`.
- [x] 2.5 Crear estructura `src/` con `cli.js`, `config.js`, `auth.js`, `openapi.js`, `payloadFactory.js`, `probeRunner.js`, `httpClient.js`, `reporter.js`, `masking.js`, `utils.js`.

## 3. Configuration and CLI

- [x] 3.1 Implementar parser CLI con `probe`, `--config` y `--dry-run`.
- [x] 3.2 Implementar carga de config JSON.
- [x] 3.3 Resolver variables `${E2E_USER}` y `${E2E_PASSWORD}` desde ambiente.
- [x] 3.4 Validar runtime config: `baseUrl`, `openApiUrl`, `loginUrl`, `tokenPath`, `includeMethods`, metodos HTTP y `timeoutMs`.
- [x] 3.5 Implementar exit code `2` para errores de config/auth inicial/swagger.

## 4. Security and Masking

- [x] 4.1 Implementar `masking.js`.
- [x] 4.2 Enmascarar password, JWT, Authorization, Cookie, Set-Cookie y connection strings.
- [x] 4.3 Asegurar que reportes y logs no persisten body real de login ni JWT completo.
- [x] 4.4 Verificar que `DELETE` no se ejecuta por defecto con `allowDestructiveMethods=false`.

## 5. Authentication

- [x] 5.1 Implementar login con axios contra `auth.loginUrl`.
- [x] 5.2 Resolver JWT usando `auth.tokenPath`.
- [x] 5.3 Guardar token solo en memoria.
- [x] 5.4 Clasificar token faltante como `auth_failed`.
- [x] 5.5 Terminar con exit code `2` si el login inicial no permite continuar.

## 6. OpenAPI Discovery

- [x] 6.1 Leer Swagger desde `{baseUrl}{openApiUrl}`.
- [x] 6.2 Extraer paths, methods, operationId, tags, security, params, requestBody, content types y responses.
- [x] 6.3 Detectar auth por security OpenAPI.
- [x] 6.4 Aplicar `defaultRequiresAuth=true` cuando Swagger no indique seguridad, exceptuando auth/swagger endpoints.
- [x] 6.5 Implementar allowlist/denylist basicas.

## 7. Payload and Parameter Generation

- [x] 7.1 Implementar `payloadFactory.js` para schemas JSON.
- [x] 7.2 Generar valores default por tipo.
- [x] 7.3 Implementar valores especiales para `NombreOriginal`, `Extension`, `TamanoBytes`, `NumeroChunks`, `IdEmpresa`, `IdModulo`, `UsuarioId`.
- [x] 7.4 Generar path params (`id`, `idAlmacen`, `*Id`, `guid`, `requestId`, string).
- [x] 7.5 Generar required query params y omitir optional query params.
- [x] 7.6 Clasificar `missing_path_param` y `missing_required_schema`.

## 8. Probe Runner

- [x] 8.1 Implementar `--dry-run`: login + swagger + discovery + reporte, sin ejecutar endpoints descubiertos.
- [x] 8.2 Implementar caso sin token para endpoints protegidos.
- [x] 8.3 Implementar caso con token valido.
- [x] 8.4 Implementar caso body vacio para `POST`, `PUT`, `PATCH` JSON.
- [x] 8.5 Clasificar `multipart/form-data` y `application/octet-stream` como `unsupported_content_type`.
- [x] 8.6 Clasificar `DELETE` como `not_executable/destructive_method_disabled` por defecto.
- [x] 8.7 Implementar `requestDelayMs`, `timeoutMs` y `maxEndpoints`.

## 9. Result Classification and Exit Codes

- [x] 9.1 Implementar clasificaciones: `passed`, `warning`, `business_or_validation`, `auth_failed`, `unexpected_500`, `not_executable`, `swagger_error`, `missing_path_param`, `unsupported_content_type`, `missing_required_schema`.
- [x] 9.2 Clasificar `400/404/409` con `success=false` o `errors` como `business_or_validation`.
- [x] 9.3 Clasificar `500` con token como `unexpected_500`.
- [x] 9.4 Implementar exit code `1` para fallas criticas de ejecucion.
- [x] 9.5 Implementar exit code `0` cuando no haya fallas criticas.

## 10. Reporting

- [x] 10.1 Generar `reports/api-probe-{timestamp}.summary.json`.
- [x] 10.2 Generar `reports/api-probe-{timestamp}.report.html`.
- [x] 10.3 Incluir `runId`, `environment`, `baseUrl`, `startedAt`, `finishedAt`, `status`, `summary`, `auth`, `endpoints`, `failures`, `warnings`.
- [x] 10.4 Incluir tabla de endpoints, filtros por estado, errores criticos y metricas en HTML.
- [x] 10.5 Asegurar que los reportes aplican masking.

## 11. Tests

- [x] 11.1 Agregar pruebas con `node:test` para validacion de config.
- [x] 11.2 Agregar pruebas para masking.
- [x] 11.3 Agregar pruebas para payloadFactory.
- [x] 11.4 Agregar pruebas para clasificacion de resultados.
- [x] 11.5 Agregar pruebas para bloqueo de `DELETE` por defecto.
- [x] 11.6 Agregar prueba de dry-run usando fixture OpenAPI local o mocks.

## 12. Documentation and Validation

- [x] 12.1 Documentar comandos con `npm` y `npm.cmd`.
- [x] 12.2 Documentar configuracion local y variables `E2E_USER`/`E2E_PASSWORD`.
- [x] 12.3 Documentar dry-run, clasificaciones, exit codes y seguridad.
- [x] 12.4 Documentar almacenamiento como ejemplo de flow inferible/declarativo, no como flow hardcodeado.
- [x] 12.5 Ejecutar pruebas del agente.
- [x] 12.6 Ejecutar `openspec.cmd validate scrum-229-agente-pruebas-e2e`.

## 13. Scope Refinement to Full Requirement Model

- [x] 13.1 Refinar `proposal.md` para dejar claro el alcance extendido posterior al MVP tecnico.
- [x] 13.2 Refinar `design.md` con comandos `e2e-agent`, flows, fixtures, concurrencia y reportes extendidos.
- [x] 13.3 Refinar `spec.md` con requisitos de flow automatico, almacenamiento, fixtures, matriz de reglas y concurrencia.

## 14. Generic Flow Command and Planner

- [x] 14.1 Agregar script `e2e-agent` y opciones CLI `--flow`, `--env`, `--no-interactive`, `--concurrency`, `--duration`.
- [x] 14.2 Implementar `flowPlanner.js` para inferir flow candidates desde Swagger/OpenAPI.
- [x] 14.3 Implementar `flowRegistry.js` para cargar flows declarativos opcionales desde config.
- [x] 14.4 Implementar `flowRunner.js` generico para ejecutar planes, mapear outputs a inputs y respetar politicas de mutacion.
- [x] 14.5 Registrar recursos creados, pasos ejecutados y campos faltantes sin hardcodear controllers.

## 15. Fixtures, Rules and Concurrency

- [x] 15.1 Agregar soporte de fixtures genericos bajo `Tools/e2e-agent/fixtures/files`.
- [x] 15.2 Implementar calculo de metadata de fixture y SHA256.
- [x] 15.3 Implementar soporte de matrices declarativas no destructivas por endpoint.
- [x] 15.4 Implementar runner de concurrencia basica para probes o flows genericos.
- [x] 15.5 Calcular metricas: total, exitosos, fallidos, error rate, RPS, promedio, p50, p90, p95, p99 y max.

## 16. Extended Reporting and Docs

- [x] 16.1 Extender reporte JSON con `flow`, `context`, `createdResources`, `steps`, `businessRuleValidations`, `concurrency`, `recommendations`.
- [x] 16.2 Extender reporte HTML para mostrar steps, reglas y concurrencia.
- [x] 16.3 Actualizar `config.local.example.json` con seccion generica opcional de `flows`, politicas de mutacion y fixtures.
- [x] 16.4 Actualizar README y docs de configuracion/almacenamiento explicando que almacenamiento es ejemplo inferible/configurable, no flujo fijo.
- [x] 16.5 Agregar pruebas unitarias para flow bloqueado, metadata fixture, reglas y concurrencia.
- [x] 16.6 Ejecutar pruebas y validacion OpenSpec.
