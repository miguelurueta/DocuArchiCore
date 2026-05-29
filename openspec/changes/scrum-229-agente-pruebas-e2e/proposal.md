## Why

Las APIs de `DocuArchi.Api` ya usan JWT, Swagger/OpenAPI y contratos de respuesta comunes, pero las pruebas E2E siguen dependiendo de ejecucion manual, Postman o conocimiento puntual de cada flujo. Se requiere un primer agente tecnico que permita descubrir endpoints, autenticar, ejecutar probes seguros y producir evidencia repetible sin escribir colecciones manuales por controller.

## What Changes

- Crear un CLI Node.js en `Tools/e2e-agent`.
- Leer configuracion local y variables de entorno.
- Autenticarse contra `POST /api/accout/ValidaUserAplicacion`.
- Obtener JWT desde `data.token` y reutilizarlo solo en memoria.
- Leer Swagger/OpenAPI desde `/swagger/v1/swagger.json`.
- Descubrir endpoints, metodos, parametros, schemas, content types y seguridad.
- Generar payloads minimos desde schemas OpenAPI.
- Ejecutar probes tecnicos no destructivos:
  - sin token para endpoints protegidos,
  - con token valido,
  - body vacio para metodos con body.
- Clasificar resultados y endpoints no ejecutables.
- Generar reportes JSON y HTML.
- Implementar `--dry-run` para discovery sin ejecutar endpoints de negocio.
- Enmascarar passwords, JWT, cookies, Authorization y connection strings.

## Scope refinement

El MVP tecnico ya fue implementado. Para alinear el entregable con `Docs/Architecture/AgentePruebasE2E/README.md`, el cambio se extiende con una fase incremental que agrega:

- Motor generico de ejecucion `e2e-agent` compatible con `--flow`, sin hardcodear controllers.
- JWT como unico paso fijo obligatorio.
- Planner generico que usa Swagger/OpenAPI, nombres de rutas, parametros, request/response schemas y config para inferir pasos.
- Definiciones de flujo configurables en JSON/YAML cuando la inferencia no sea suficiente.
- Fixtures genericos de archivos pequenos para endpoints que declaren carga binaria.
- Reporte extendido con `flow`, `steps`, `createdResources`, `businessRuleValidations`, `concurrency`, `failures`, `warnings` y `recommendations`.
- Matriz de reglas no destructiva generada desde metadata/config, inicialmente documentada para controllers criticos.
- Concurrencia basica sobre endpoints o flows genericos configurados.

## Out of Scope

- Integracion directa con BD con connection strings reales.
- IA real embebida en runtime del script.
- Deduccion semantica perfecta de todos los controllers sin apoyo de configuracion.
- Flujos especificos hardcodeados como requisito base del agente.
- Cleanup destructivo automatico sin autorizacion explicita.
- Ejecucion de `DELETE` real sobre datos no creados por el agente.
- Uso de Postman/Newman como motor principal.

## Capabilities

### New Capabilities

- `jira-scrum-229`: Agente tecnico de pruebas E2E para discovery/probe de APIs.

### Modified Capabilities

- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-229
- OpenSpec change path: `openspec/changes/scrum-229-agente-pruebas-e2e/`
- Implementacion destino: `Tools/e2e-agent/`
- Documentacion de referencia: `Docs/Architecture/AgentePruebasE2E/`
- Runtime requerido: Node.js con `npm.cmd` soportado en Windows.
