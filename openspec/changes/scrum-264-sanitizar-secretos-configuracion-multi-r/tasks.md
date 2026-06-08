## 1. Discovery And Scope

- [x] 1.1 Confirmar que SCRUM-264 implementa Prompt 7: sanitizacion de secretos y normalizacion de configuracion multi-repo.
- [x] 1.2 Confirmar compatibilidad con SCRUM-259, SCRUM-260, SCRUM-261, SCRUM-262 y SCRUM-263.
- [x] 1.3 Confirmar que no se modificaran controllers, DTOs, models, services, repositories productivos ni `.csproj` productivos salvo evidencia estricta.
- [x] 1.4 Confirmar que CI/Codespaces enforcement obligatorio queda fuera del alcance.
- [x] 1.5 Inventariar configuracion y marcadores sensibles en `DocuArchiCore`, `DocuArchi.Api`, `Tools/jira-open`, `Tools/e2e-agent`, `Tools/iis-deploy` y repos satelite presentes.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con objetivo, alcance, no-alcance e impacto real.
- [x] 2.2 Refinar `design.md` con catalogo, fuentes, baseline, guard, doctor, reportes y riesgos.
- [x] 2.3 Refinar `specs/jira-scrum-264/spec.md` con escenarios testeables.
- [x] 2.4 Refinar `sync.md` con matriz multi-repo real.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-264-sanitizar-secretos-configuracion-multi-r --strict`.

## 3. Configuration Catalog

- [x] 3.1 Crear `openspec/context/config-catalog.json`.
- [x] 3.2 Definir `schemaVersion`, `catalogVersion` y lista `settings`.
- [x] 3.3 Inventariar claves requeridas y opcionales.
- [x] 3.4 Clasificar cada clave por `secret`, `category`, `sources`, `environmentVariable`, `exampleValue`, `description` y `owners`.
- [x] 3.5 Validar que el catalogo no contiene secretos reales ni rutas absolutas locales reales.
- [x] 3.6 Agregar pruebas de catalogo valido, invalido, clave duplicada, source invalido y example sospechoso.

## 4. Safe Templates And Ignore Policy

- [x] 4.1 Crear o actualizar templates seguros (`appsettings.Development.example.json`, `appsettings.Local.example.json`, `.env.local.template`) donde aplique.
- [x] 4.2 Asegurar placeholders y estructura equivalente sin secretos reales.
- [x] 4.3 Actualizar `.gitignore` para `.env.local`, `appsettings.Local.json` y configuracion local sensible definida.
- [x] 4.4 Validar que los templates examples parsean correctamente.
- [x] 4.5 Documentar como mapear templates a User Secrets y variables de entorno.

## 5. Secrets Baseline

- [x] 5.1 Crear `openspec/context/workspace-secrets-baseline.json` si el inventario detecta deuda historica no limpiada.
- [x] 5.2 Definir entradas con `rule`, `file`, `owner`, `reason`, `acceptedUntil` y `severity`.
- [x] 5.3 Validar baseline vigente y baseline expirada.
- [x] 5.4 Documentar deuda historica baselineada y fecha de convergencia.
- [x] 5.5 Si no se requiere baseline, documentar explicitamente la evidencia.

## 6. Workspace Guard Integration

- [x] 6.1 Extender `Tools/jira-open/workspace-guard.ps1` para secret scanning incremental.
- [x] 6.2 Soportar baseline especializado `workspace-secrets-baseline.json`.
- [x] 6.3 Bloquear secretos nuevos en `-Mode strict -ChangedOnly`.
- [x] 6.4 Mantener `advisory` como reporte no bloqueante para deuda historica.
- [x] 6.5 Redactar valores en salida humana y JSON.
- [x] 6.6 Generar `Tools/jira-open/.opsxj/reports/workspace-secret-scan-report.json`.
- [x] 6.7 Agregar pruebas de secreto nuevo, secreto baselineado vigente, baseline expirada y output redacted.

## 7. Workspace Doctor Integration

- [x] 7.1 Integrar validacion de `config-catalog.json` en `Tools/jira-open/workspace-doctor.ps1`.
- [x] 7.2 Validar claves requeridas y fuentes esperadas sin imprimir valores.
- [x] 7.3 Validar examples/templates sin secretos.
- [x] 7.4 Generar `Tools/jira-open/.opsxj/reports/workspace-config-report.json`.
- [x] 7.5 Mantener compatibilidad con FULL, PARTIAL y CATALOG_ONLY.
- [x] 7.6 Agregar pruebas de doctor/config si el entorno permite validar origenes.

## 8. NPM Scripts And Tests

- [x] 8.1 Agregar script npm `opsxj:test-config-catalog` si se crea script dedicado.
- [x] 8.2 Extender o crear pruebas en `Tools/jira-open` para catalogo, guard y doctor.
- [x] 8.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard`.
- [x] 8.4 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:test-config-catalog` si existe.
- [x] 8.5 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor`.

## 9. Documentation

- [x] 9.1 Crear `Docs/Architecture/MultiRepo/SCRUM-264-Configuration-Catalog.md`.
- [x] 9.2 Documentar catalogo, claves, fuentes, precedencia, User Secrets, env vars y Codespaces Secrets.
- [x] 9.3 Documentar baseline, guard, doctor, reportes y troubleshooting.
- [x] 9.4 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.
- [x] 9.5 Actualizar `Tools/jira-open/README.md` con comandos y flujo operativo.

## 10. Validation

- [x] 10.1 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory`.
- [x] 10.2 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly`.
- [x] 10.3 Ejecutar `npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser` si el entorno permite validar Swagger sin exponer secretos.
- [x] 10.4 Ejecutar `openspec.cmd validate scrum-264-sanitizar-secretos-configuracion-multi-r --strict`.
- [x] 10.5 Documentar que build .NET completo no aplica si solo se tocan tooling, docs, catalogos y templates.
