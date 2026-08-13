# Agente de pruebas E2E para DocuArchi.Api

## Objetivo

Definir y mantener un agente de pruebas para `DocuArchi.Api` capaz de:

- Autenticarse con JWT.
- Descubrir APIs desde Swagger/OpenAPI.
- Ejecutar probes tecnicos seguros.
- Planear flows genericos sin hardcodear controllers.
- Ejecutar flows declarativos cuando Swagger no sea suficiente.
- Usar fixtures genericos de archivos.
- Ejecutar concurrencia basica.
- Generar reportes JSON y HTML trazables.

Principio central:

```text
JWT fijo -> Swagger discovery -> planner generico -> ejecucion segura
```

Desde SCRUM-373, la selección inicia con inventario local y puede usar escenarios declarativos de autorización. El orquestador de tickets solo solicita esta exploración; la fuente de verdad y los comandos siguen en `Tools/e2e-agent/`.

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "<modulo-o-ticket>" --format json
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario <id>
```

La carga con JWT compartido no equivale a una E2E RBAC multiidentidad. Esa afirmación solo es válida al usar perfiles locales distintos con `--auth-per-user`.

El agente no debe depender de un flujo fijo como `almacenamiento-documental` o `eliminar-documento`. Esos casos pueden ser detectados, documentados o declarados por configuracion, pero no son pasos obligatorios hardcodeados.

## Estado actual SCRUM-229

Implementado en:

```text
Tools/e2e-agent
```

Estado:

```text
Probe tecnico: implementado
Motor generico e2e-agent: implementado
Planner auto por Swagger: implementado
Flows declarativos por config: implementado
Fixtures genericos: implementado
Concurrencia basica: implementada
Reportes extendidos: implementados
BD directa: fuera de alcance actual
IA externa runtime: fuera de alcance actual
Flows hardcodeados por controller: no aplica
```

## Modos de interaccion

### Probe tecnico

Modo generico para validar contrato tecnico de APIs vivas:

1. Lee configuracion.
2. Hace login.
3. Reutiliza JWT.
4. Lee Swagger.
5. Descubre endpoints.
6. Ejecuta probes seguros.
7. Clasifica resultados.
8. Genera reportes.

Este modo prueba autenticacion, status HTTP, payload minimo, body vacio y errores inesperados. No garantiza negocio completo.

### Motor generico de flows

Modo para planear o ejecutar secuencias de endpoints:

1. Hace login con JWT.
2. Lee Swagger.
3. Descubre endpoints.
4. Agrupa endpoints por tags, prefijos, operationId, parametros y schemas.
5. Construye un plan generico.
6. Reporta `needs_input` si faltan datos.
7. Ejecuta solo pasos permitidos por politica.
8. Registra steps, recursos, reglas y recomendaciones.

El unico paso fijo es JWT. Todo lo demas viene de Swagger o configuracion.

### Flows declarativos

Cuando la inferencia no basta, un flow puede definirse en `config.local.json`:

```json
{
  "flows": {
    "mi-flow": {
      "mode": "declared",
      "steps": [
        {
          "name": "crear",
          "method": "POST",
          "path": "/api/recurso",
          "bodyFrom": "schema",
          "save": {
            "id": "data.id"
          }
        },
        {
          "name": "consultar",
          "method": "GET",
          "path": "/api/recurso/{{id}}"
        }
      ]
    }
  }
}
```

Esto no crea codigo especifico por controller. Solo orienta al motor generico.

## Comandos

Instalacion:

```powershell
npm.cmd --prefix Tools/e2e-agent install
```

Probe tecnico:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Probe tecnico dry-run:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Planear flow generico sin ejecutar negocio:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Ejecutar flow generico no interactivo:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

Ejecutar flow generico permitiendo `POST`, `PUT` y `PATCH`:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

Ejecutar concurrencia:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

## Configuracion

Archivo versionado:

```text
Tools/e2e-agent/config.local.example.json
```

Archivo local no versionado:

```text
Tools/e2e-agent/config.local.json
```

Variables requeridas:

```powershell
$env:E2E_USER="usuario.prueba"
$env:E2E_PASSWORD="password"
```

Configuracion base:

```json
{
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "tokenPath": "data.token",
    "body": {
      "IdEmpresa": 1,
      "IdModulo": 1,
      "User": "${E2E_USER}",
      "Password": "${E2E_PASSWORD}"
    }
  },
  "probe": {
    "includeMethods": ["GET", "POST", "PUT", "DELETE", "PATCH"],
    "allowDestructiveMethods": false,
    "defaultRequiresAuth": true,
    "timeoutMs": 15000,
    "maxEndpoints": 0,
    "requestDelayMs": 0,
    "failOnUnexpected500": true,
    "denylistEndpoints": []
  },
  "flow": {
    "allowMutations": false,
    "allowDestructiveMethods": false,
    "defaultMode": "auto",
    "maxSteps": 25,
    "stopOnFailure": true,
    "requestDelayMs": 0
  },
  "fixtures": {
    "files": {
      "smallText": "fixtures/files/small.txt",
      "smallPdf": "fixtures/files/small.pdf"
    }
  },
  "defaults": {
    "IdEmpresa": 1,
    "IdModulo": 1
  },
  "flows": {
    "auto": {
      "mode": "inferred"
    }
  },
  "businessRules": []
}
```

## Capacidades

Implementadas:

- Descubrimiento de endpoints desde Swagger/OpenAPI.
- Login JWT y reutilizacion de `Authorization: Bearer`.
- Deteccion de endpoints protegidos.
- Payloads basicos desde schemas.
- Path/query params generados.
- `dry-run`.
- Allowlist/denylist.
- Bloqueo de `DELETE` por defecto.
- Clasificacion de content types no soportados.
- Planner generico `--flow auto`.
- Flows declarativos por config.
- Fixtures genericos con metadata y SHA256.
- Matrices declarativas de reglas de negocio.
- Concurrencia basica.
- Reporte JSON/HTML tecnico y E2E.
- Masking de secretos.

Fuera del alcance actual:

- Conexion directa obligatoria a BD.
- IA externa ejecutandose dentro del script.
- Deduccion perfecta de todo flujo sin configuracion.
- Flujos hardcodeados por controller.
- Cleanup destructivo automatico.
- Ejecucion destructiva en production.

## Clasificaciones

Clasificaciones tecnicas y E2E:

- `passed`
- `warning`
- `business_or_validation`
- `auth_failed`
- `unexpected_500`
- `not_executable`
- `swagger_error`
- `missing_path_param`
- `unsupported_content_type`
- `missing_required_schema`
- `needs_input`
- `blocked_by_policy`
- `fixture_missing`

## Politicas de seguridad

Por defecto:

```text
allowMutations=false
allowDestructiveMethods=false
```

Reglas:

- `POST`, `PUT` y `PATCH` en flows requieren `--allow-mutations` o config equivalente.
- `DELETE` requiere `--allow-destructive` y `flow.allowDestructiveMethods=true`.
- En `production` no se deben ejecutar mutaciones ni destructivos.
- No se guarda JWT completo.
- No se guardan passwords.
- No se guardan connection strings.
- No se guarda contenido completo de fixtures.
- `config.local.json`, `.env`, `.tmp/` y `reports/` no se versionan.

## Reportes

Probe tecnico:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}.report.html
```

Motor E2E:

```text
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}.summary.json
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}.report.html
```

El reporte E2E incluye:

- `runId`
- `flow`
- `mode`
- `environment`
- `baseUrl`
- `summary`
- `auth`
- `context`
- `plannedSteps`
- `executedSteps`
- `missingInputs`
- `createdResources`
- `businessRuleValidations`
- `concurrency`
- `failures`
- `warnings`
- `recommendations`

## Concurrencia

El runner de concurrencia ejecuta el plan generico o declarado con workers paralelos y calcula:

- `vus`
- `durationSeconds`
- `iterations`
- `totalRequests`
- `successfulRequests`
- `failedRequests`
- `errorRate`
- `requestsPerSecond`
- `avgDurationMs`
- `p50DurationMs`
- `p90DurationMs`
- `p95DurationMs`
- `p99DurationMs`
- `maxDurationMs`
- `httpStatus`
- `errorsByEndpoint`
- `thresholds`

Thresholds actuales:

- `errorRateBelow1Percent`
- `p95Below1000Ms`
- `noUnexpected500`

## Ejemplo: almacenamiento documental

Almacenamiento documental no es un modulo fijo del agente. Es un caso que puede ser:

- inferido por `--flow auto`, si Swagger expone suficientes relaciones;
- declarado en config si faltan mappings;
- documentado como guia funcional.

Endpoints relacionados:

```text
POST /api/gestor-documental/almacenamiento/upload-temporal/init
PUT  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
POST /api/gestor-documental/almacenamiento
```

Si faltan datos como `NombreGabinete`, el agente debe reportar:

```json
{
  "status": "needs_input",
  "missingInputs": [
    {
      "field": "NombreGabinete",
      "recommendation": "Agregar defaults.NombreGabinete o declarar un flow"
    }
  ]
}
```

## Ejemplo: eliminar documento

Eliminar documento debe tratarse como endpoint destructivo. Por defecto:

- Se descubre.
- Se documentan reglas declarativas.
- Se reporta matriz de reglas como `not_executed` si no hay datos seguros.
- No se ejecuta `DELETE`.

Solo se puede ejecutar con autorizaciones explicitas y datos creados/marcados como seguros.

## Documentos relacionados

- [01-PROMPT-MVP-Probe-Tecnico.md](01-PROMPT-MVP-Probe-Tecnico.md)
- [02-PROMPT-Motor-Generico-Flows.md](02-PROMPT-Motor-Generico-Flows.md)
- [Tools/e2e-agent/README.md](../../../Tools/e2e-agent/README.md)
- [Configuracion del agente](../../../Tools/e2e-agent/docs/CONFIGURACION.md)
- [Guia almacenamiento documental](../../../Tools/e2e-agent/docs/ALMACENAMIENTO_DOCUMENTAL.md)

## Criterios de aceptacion actuales

- `probe` tecnico funciona.
- `probe --dry-run` funciona.
- `e2e-agent --flow auto --dry-run` funciona.
- JWT es el unico paso fijo.
- No hay flows hardcodeados por controller.
- Planner generico produce plan o `needs_input`.
- Flows declarativos funcionan.
- Mutaciones y destructivos estan bloqueados por defecto.
- Fixtures genericos funcionan.
- Concurrencia genera metricas.
- Reportes JSON/HTML se generan.
- Secretos se enmascaran.
- Tests del agente pasan.
- OpenSpec valida.
