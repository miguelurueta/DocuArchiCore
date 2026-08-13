# Comandos operativos

## Descubrimiento local

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "contexto historico" --format json
```

Resultado: JSON local con fuentes, clasificación y recomendación. No abre red ni requiere `config.local.json`.

## Escenario declarativo

```powershell
# Validar y mostrar plan sin API ni configuración local.
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-364-context-read-only

# Ejecutar solamente contra ambiente autorizado.
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-364-context-read-only --config config.local.json --allow-mutations
```

Resultado real: evidencia JSON/HTML sanitizada bajo `Tools/e2e-agent/reports/`. Un código de salida `3` indica bloqueo de política o precondición, no una E2E aprobada.

## Flow genérico y runner vivo

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target contexto-historico
node --test Tools/e2e-agent/test/scrum364RbacContextHistory.live.e2e.test.js
```

El segundo comando solo ejecuta una E2E viva si se habilitan las variables que el runner declara; no sustituirlo por mocks y no inventar usuarios o permisos.

## Carga por identidad

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:load -- --scenario scrum-364-context-read-only --config config.local.json --users 2 --iterations 5 --auth-per-user --allow-mutations
```

Precondición: `load.authProfiles` contiene dos aliases locales distintos. El reporte incluye alias por usuario virtual y no contiene tokens. Sin `--auth-per-user`, la corrida usa el JWT compartido de la sesión y solo es carga técnica. Para flows genéricos o declarados sin semántica de escenario, use `flow:load` con la misma política de perfiles.

## Validación local

```powershell
node --test Tools/e2e-agent/test/e2eInventory.test.js Tools/e2e-agent/test/scenarioSchema.test.js Tools/e2e-agent/test/scenarioRunner.test.js Tools/e2e-agent/test/config.test.js Tools/e2e-agent/test/load.test.js Tools/e2e-agent/test/concurrencyRunner.test.js
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
openspec.cmd validate scrum-373-e2e-configurable --strict
```
