## 1. Discovery and Alignment

- [ ] 1.1 Revisar `Docs/Architecture/AgentePruebasE2E/README.md` y `01-PROMPT-MVP-Probe-Tecnico.md`.
- [ ] 1.2 Confirmar que el alcance de SCRUM-229 es solo MVP tecnico sin BD, concurrencia ni flujos reales complejos.
- [ ] 1.3 Confirmar que el script debe residir en `Tools/e2e-agent`.
- [ ] 1.4 Validar que Node.js y `npm.cmd` estan disponibles en el entorno Windows.

## 2. Tool Scaffold

- [ ] 2.1 Crear `Tools/e2e-agent/package.json`.
- [ ] 2.2 Crear `Tools/e2e-agent/README.md`.
- [ ] 2.3 Crear `Tools/e2e-agent/.gitignore` ignorando `reports/`, `.tmp/`, `.env` y archivos locales sensibles.
- [ ] 2.4 Crear `Tools/e2e-agent/config.local.example.json`.
- [ ] 2.5 Crear estructura `src/` con `cli.js`, `config.js`, `auth.js`, `openapi.js`, `payloadFactory.js`, `probeRunner.js`, `httpClient.js`, `reporter.js`, `masking.js`, `utils.js`.

## 3. Configuration and CLI

- [ ] 3.1 Implementar parser CLI con `probe`, `--config` y `--dry-run`.
- [ ] 3.2 Implementar carga de config JSON.
- [ ] 3.3 Resolver variables `${E2E_USER}` y `${E2E_PASSWORD}` desde ambiente.
- [ ] 3.4 Validar runtime config: `baseUrl`, `openApiUrl`, `loginUrl`, `tokenPath`, `includeMethods`, metodos HTTP y `timeoutMs`.
- [ ] 3.5 Implementar exit code `2` para errores de config/auth inicial/swagger.

## 4. Security and Masking

- [ ] 4.1 Implementar `masking.js`.
- [ ] 4.2 Enmascarar password, JWT, Authorization, Cookie, Set-Cookie y connection strings.
- [ ] 4.3 Asegurar que reportes y logs no persisten body real de login ni JWT completo.
- [ ] 4.4 Verificar que `DELETE` no se ejecuta por defecto con `allowDestructiveMethods=false`.

## 5. Authentication

- [ ] 5.1 Implementar login con axios contra `auth.loginUrl`.
- [ ] 5.2 Resolver JWT usando `auth.tokenPath`.
- [ ] 5.3 Guardar token solo en memoria.
- [ ] 5.4 Clasificar token faltante como `auth_failed`.
- [ ] 5.5 Terminar con exit code `2` si el login inicial no permite continuar.

## 6. OpenAPI Discovery

- [ ] 6.1 Leer Swagger desde `{baseUrl}{openApiUrl}`.
- [ ] 6.2 Extraer paths, methods, operationId, tags, security, params, requestBody, content types y responses.
- [ ] 6.3 Detectar auth por security OpenAPI.
- [ ] 6.4 Aplicar `defaultRequiresAuth=true` cuando Swagger no indique seguridad, exceptuando auth/swagger endpoints.
- [ ] 6.5 Implementar allowlist/denylist basicas.

## 7. Payload and Parameter Generation

- [ ] 7.1 Implementar `payloadFactory.js` para schemas JSON.
- [ ] 7.2 Generar valores default por tipo.
- [ ] 7.3 Implementar valores especiales para `NombreOriginal`, `Extension`, `TamanoBytes`, `NumeroChunks`, `IdEmpresa`, `IdModulo`, `UsuarioId`.
- [ ] 7.4 Generar path params (`id`, `idAlmacen`, `*Id`, `guid`, `requestId`, string).
- [ ] 7.5 Generar required query params y omitir optional query params.
- [ ] 7.6 Clasificar `missing_path_param` y `missing_required_schema`.

## 8. Probe Runner

- [ ] 8.1 Implementar `--dry-run`: login + swagger + discovery + reporte, sin ejecutar endpoints descubiertos.
- [ ] 8.2 Implementar caso sin token para endpoints protegidos.
- [ ] 8.3 Implementar caso con token valido.
- [ ] 8.4 Implementar caso body vacio para `POST`, `PUT`, `PATCH` JSON.
- [ ] 8.5 Clasificar `multipart/form-data` y `application/octet-stream` como `unsupported_content_type`.
- [ ] 8.6 Clasificar `DELETE` como `not_executable/destructive_method_disabled` por defecto.
- [ ] 8.7 Implementar `requestDelayMs`, `timeoutMs` y `maxEndpoints`.

## 9. Result Classification and Exit Codes

- [ ] 9.1 Implementar clasificaciones: `passed`, `warning`, `business_or_validation`, `auth_failed`, `unexpected_500`, `not_executable`, `swagger_error`, `missing_path_param`, `unsupported_content_type`, `missing_required_schema`.
- [ ] 9.2 Clasificar `400/404/409` con `success=false` o `errors` como `business_or_validation`.
- [ ] 9.3 Clasificar `500` con token como `unexpected_500`.
- [ ] 9.4 Implementar exit code `1` para fallas criticas de ejecucion.
- [ ] 9.5 Implementar exit code `0` cuando no haya fallas criticas.

## 10. Reporting

- [ ] 10.1 Generar `reports/api-probe-{timestamp}.summary.json`.
- [ ] 10.2 Generar `reports/api-probe-{timestamp}.report.html`.
- [ ] 10.3 Incluir `runId`, `environment`, `baseUrl`, `startedAt`, `finishedAt`, `status`, `summary`, `auth`, `endpoints`, `failures`, `warnings`.
- [ ] 10.4 Incluir tabla de endpoints, filtros por estado, errores criticos y metricas en HTML.
- [ ] 10.5 Asegurar que los reportes aplican masking.

## 11. Tests

- [ ] 11.1 Agregar pruebas con `node:test` para validacion de config.
- [ ] 11.2 Agregar pruebas para masking.
- [ ] 11.3 Agregar pruebas para payloadFactory.
- [ ] 11.4 Agregar pruebas para clasificacion de resultados.
- [ ] 11.5 Agregar pruebas para bloqueo de `DELETE` por defecto.
- [ ] 11.6 Agregar prueba de dry-run usando fixture OpenAPI local o mocks.

## 12. Documentation and Validation

- [ ] 12.1 Documentar comandos con `npm` y `npm.cmd`.
- [ ] 12.2 Documentar configuracion local y variables `E2E_USER`/`E2E_PASSWORD`.
- [ ] 12.3 Documentar dry-run, clasificaciones, exit codes y seguridad.
- [ ] 12.4 Documentar guia futura de flujo `almacenamiento-documental` sin implementarlo.
- [ ] 12.5 Ejecutar pruebas del agente.
- [ ] 12.6 Ejecutar `openspec.cmd validate scrum-229-agente-pruebas-e2e`.
