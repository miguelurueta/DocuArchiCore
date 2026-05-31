# Carga ligera y concurrencia E2E

Esta guia describe los comandos `flow:load` y `probe:load` del agente E2E.

## Objetivo

Ejecutar concurrencia controlada sobre APIs descubiertas por Swagger sin crear runners especificos por controller.

Regla base:

```text
JWT -> Swagger discovery -> planner generico -> input data -> scheduler concurrente -> metricas -> reporte
```

## Comandos

Dry-run de flujo:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
```

Prueba real de flujo con insumo generado por `flow:dry`:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\api-e2e-auto-...\api-e2e-auto-....inputs.json --users 3 --iterations 5 --allow-mutations
```

Probe tecnico concurrente:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe:load -- --tag GestorDocumental --users 5 --iterations 10
```

Desde la carpeta del agente:

```powershell
cd Tools/e2e-agent
npm run flow:load -- --target almacenamiento --dry-run
npm run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
npm run probe:load -- --tag GestorDocumental --users 5 --iterations 10
```

## Secuencia recomendada

1. Generar/validar insumos:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
```

2. Completar el `*.inputs.json`, `*.inputs.csv` o `*.inputs.xls`.

3. Probar una ejecucion real individual:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file reports\...\inputs.json --allow-mutations
```

4. Ejecutar carga ligera:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 5 --iterations 10 --allow-mutations
```

## Opciones principales

- `--target <text>`: filtra por ruta u operationId.
- `--tag <text>`: filtra por tag de Swagger.
- `--path <text>`: filtra por texto de ruta.
- `--operation-id <text>`: filtra por operationId.
- `--users <number>`: usuarios virtuales concurrentes.
- `--iterations <number>`: iteraciones por usuario virtual.
- `--ramp-up <seconds>`: distribuye el inicio de usuarios virtuales.
- `--request-delay-ms <number>`: espera entre iteraciones.
- `--max-failures <number>`: detiene al superar fallos criticos.
- `--stop-on-error`: detiene al primer fallo critico.
- `--allow-mutations`: permite POST/PUT/PATCH.
- `--allow-destructive-methods`: permite destructivos si la politica tambien lo permite.
- `--force`: permite superar limites locales de carga.
- `--dry-run`: planifica y genera reporte sin ejecutar requests de negocio.

## Seguridad

Por defecto:

- No ejecuta DELETE.
- No ejecuta mutaciones sin `--allow-mutations`.
- No guarda JWT completo.
- No guarda password.
- No guarda body real de login.
- No expone headers sensibles.

`--force` solo supera limites locales de usuarios/iteraciones. No activa destructivos.

## Placeholders por iteracion

El `input-file` puede usar placeholders:

```json
{
  "requestDefaults": {
    "requestId": "e2e-{{runId}}-{{virtualUserId}}-{{iteration}}",
    "nombreDocumento": "Documento {{virtualUserId}} {{iteration}}",
    "radicado": "{{randomNumber}}"
  }
}
```

Soportados:

- `{{runId}}`
- `{{timestamp}}`
- `{{virtualUserId}}`
- `{{iteration}}`
- `{{sequence}}`
- `{{uuid}}`
- `{{randomNumber}}`
- `{{requestId}}`

## Reportes

Cada corrida crea una carpeta:

```text
Tools/e2e-agent/reports/api-e2e-load-{timestamp}-{target}/
```

Archivos:

- `*.summary.json`
- `*.report.html`
- `*.metrics.json`
- `*.errors.json`
- `*.plan.json` en dry-run de `flow:load`
- `*.inputs.json`, `*.inputs.csv`, `*.inputs.xls` en dry-run de `flow:load`

## Interpretacion rapida

- `passed`: ejecucion tecnica correcta.
- `business_or_validation`: la API respondio regla funcional esperada como 400/409/422.
- `unexpected_500`: fallo tecnico critico.
- `timeout`: timeout del request.
- `network_error`: error de red o API no disponible.
- `rate_limited`: respuesta 429.
- `load_guard_blocked`: el agente bloqueo la prueba por limites de seguridad.

Percentiles:

- `p50Ms`: latencia mediana.
- `p90Ms`: 90% de requests estuvieron por debajo de este tiempo.
- `p95Ms`: indicador recomendado para revisar degradacion.
- `p99Ms`: cola alta de latencia.

## Salida esperada

Ejemplo de resumen:

```json
{
  "mode": "flow:load",
  "target": "almacenamiento",
  "load": {
    "users": 5,
    "iterations": 10,
    "allowMutations": true,
    "allowDestructiveMethods": false
  },
  "summary": {
    "totalRequests": 50,
    "passed": 48,
    "failed": 0,
    "businessOrValidation": 2,
    "p95Ms": 950,
    "throughputPerSecond": 3.8,
    "errorRate": 0
  }
}
```
