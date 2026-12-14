# DocuArchi E2E Agent

CLI tecnico para descubrir y probar APIs de `DocuArchi.Api` desde Swagger/OpenAPI con JWT, probes seguros, planner generico de flows y reportes JSON/HTML.
Incluye validacion opcional del contrato `AppResponses`, cache de Swagger, rate limit, circuit breaker y clasificacion tecnica de dependencias descubiertas.

## Instalacion

Desde la raiz del repo:

```bash
npm.cmd --prefix Tools/e2e-agent install
```

Tambien funciona en entornos donde `npm` no este bloqueado por PowerShell:

```bash
npm --prefix Tools/e2e-agent install
```

## Configuracion

Copie el archivo de ejemplo:

```bash
copy Tools\e2e-agent\config.local.example.json Tools\e2e-agent\config.local.json
```

Defina credenciales fuera de git:

```powershell
$env:E2E_USER="usuario.prueba"
$env:E2E_PASSWORD="password"
```

`config.local.json`, `.env`, `reports/` y `.tmp/` estan ignorados por git.

## Elegir una prueba antes de crear otra

Antes de crear un runner, un flujo o una prueba de carga nueva, ejecute el inventario local. No requiere API, Swagger, `config.local.json`, usuario ni secreto:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "contexto historico" --format json
```

El inventario deriva sus hallazgos de archivos versionados: runners `*.live.e2e.test.js`, flows y escenarios declarados, capacidades de carga/concurrencia y documentación. Clasifica la evidencia como `live_e2e`, `declared_flow`, `declared_scenario`, `generic_flow`, `load`, `unit_concurrency`, `contract` o `documentation` y propone un siguiente comando. No ejecuta la recomendación ni lee archivos locales de secretos.

Ruta de decisión:

1. Si aparece `live_e2e`, reutilizar o extender ese runner específico.
2. Si aparece `declared_flow` o `generic_flow`, empezar por `flow:dry`.
3. Si se necesita semántica de permisos, claims, un `403` esperado o manipulación de body/query/header, declarar un escenario seguro.
4. Usar carga o concurrencia solo después de decidir datos y, si aplica RBAC, perfiles aislados por usuario virtual.

## Escenarios declarativos seguros

SCRUM-504 reutiliza este soporte para las consultas RBAC: `npm.cmd --prefix Tools/e2e-agent run e2e:scrum504:dry` valida los tres perfiles sin red; `e2e:scrum504 -- --config config.local.json` ejecuta login real y la matriz completa. Configuración ilustrativa en `examples/scrum504-rbac.config.example.json`; contrato, fixture, pruebas y límites en [suite SCRUM-504](../../Docs/Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac/09-E2E-Consultas-RBAC.md).

SCRUM-508 ejecuta el recorrido sobre las cuentas y tablas locales existentes con `npm.cmd --prefix Tools/e2e-agent run e2e:scrum508 -- --live --existing-data-authorized`. Requiere la tabla de preferencias instalada y la autorización de cambios en esas cuentas. Registra HTTP y filas SQL antes/después y restablece los pares visibles, conservando filas y revisiones. El comando `e2e:scrum508:isolated` conserva por separado las pruebas con cuentas/tablas sintéticas. [Resultados, instalación y reproducción](../../Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/07-Pruebas.md).

Los escenarios versionados viven en `scenarios/*.scenario.json`. Contienen objetivo, alias de perfil local, claims requeridos/prohibidos, pasos HTTP y expectativas; nunca contienen URL, usuario, contraseña, JWT ni connection string.

Validar y planificar un escenario sin configurar ni llamar a la API:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-364-context-read-only
```

Ejecutarlo contra un ambiente local autorizado:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-364-context-read-only --config config.local.json --allow-mutations
```

`scenario:run` obtiene el token mediante el perfil referenciado, verifica las precondiciones de claims antes de cualquier paso de negocio y guarda evidencia JSON/HTML sanitizada. Una mutación está denegada por defecto. Un `POST` negativo seguro requiere `--allow-mutations`; `DELETE` requiere además aprobación revisada en el escenario, `flow.allowDestructiveMethods=true` y `--allow-destructive`.

El ejemplo `scrum-364-context-read-only` modela lectura permitida y `backfill` denegado con `dryRun`; se debe completar localmente `authProfiles.contextReadOnly`, `defaults.desdeId` y `defaults.hastaId` antes de ejecutar una E2E real.

## Probe

Listar APIs descubiertas:

```bash
npm.cmd --prefix Tools/e2e-agent run list:apis
```

Filtrar listado:

```bash
npm.cmd --prefix Tools/e2e-agent run list:apis -- --target almacenamiento
npm.cmd --prefix Tools/e2e-agent run list:apis -- --dependency storage
npm.cmd --prefix Tools/e2e-agent run list:apis -- --method GET
```

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Desde la carpeta del agente:

```bash
cd Tools/e2e-agent
npm run probe -- --config config.local.json
```

## Dry run

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Dry-run autentica, lee Swagger y clasifica endpoints, pero no llama endpoints de negocio descubiertos.

Comando corto equivalente:

```bash
npm.cmd --prefix Tools/e2e-agent run probe:dry
```

Probe real tecnico con comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run probe:real
```

## Motor generico de flows

El unico paso fijo del motor es el login JWT. Despues lee Swagger/OpenAPI e intenta construir un plan generico desde rutas, tags, parametros, schemas y respuestas. No hay flows hardcodeados por controller.
El planner aplica auto-mapping generico: si un paso produce un campo en su schema de respuesta y otro paso lo pide como path/query param, el agente crea el `save` en memoria y conecta productor -> consumidor. Si el content-type requiere binario, intenta usar un fixture configurado.

El orden inferido prioriza acciones concretas de flujo: productores (`init`, `start`, `create`), carga por partes (`chunk`, `part`, `segment`), verificacion (`status`), cierre (`complete`, `finish`, `final`) y mutaciones finales. Prefijos genericos como `upload-temporal` no se tratan por si solos como paso de carga.

Planear sin ejecutar negocio:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry
```

Planear flow filtrando por API/ruta:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --dependency storage
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --method GET
```

`flow:dry` genera tambien un archivo editable de datos del flujo:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.csv
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

Ese archivo contiene `requestDefaults` y `optionalRequestDefaults`. Los opcionales quedan en `null` para que el usuario decida si los incluye.
Tambien incluye `requiredFields`, `optionalFields` y `allFields` para ver a que API pertenece cada campo, si es editable y si viene de otro paso del flujo.
Las secciones opcionales dinamicas tipo `object` o `array` quedan en `dynamicPayloadSections` y se completan en `payloadOverrides`.
El archivo recomendado para usuarios es `.inputs.xls`. Tiene una hoja `Completar` con la primera columna `Valor a diligenciar`, que es la unica que normalmente debe llenarse. Las columnas `Campo`, `Grupo`, `API`, `Requerido`, `Editable`, `Tipo`, `Formato`, `Min`, `Max`, `Enum`, `Ruta en body` y `Ayuda` sirven como guia. Las columnas finales `_kind`, `_mode`, `_itemKey` y `_source` son metadatos del importador y no deben editarse.

Generar valores de negocio desde fixtures y schemas:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:configure -- --target almacenamiento
```

Este comando actualiza `requestDefaults` en `config.local.json` sin escribir credenciales.

Ejecutar flow generico sin preguntas:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto
```

Permitir `POST`, `PUT` y `PATCH` del flow:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

Ejecutar usando el archivo editable generado por `flow:dry`:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

Antes de enviar cada request, `flow:auto` valida el contrato/input disponible desde OpenAPI: requeridos, tipos, enums, formatos basicos y limites como `minLength`, `maxLength`, `minimum` y `maximum`. Si falla esta validacion, el request no se envia y el paso queda como `client_validation_failed`. Si la API responde una regla real de negocio o validacion, se clasifica como `business_or_validation`.

Agregar campos a una seccion dinamica sin editar el JSON completo:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section CamposIndexacion --field NombreCampo=NUMERO_RADICADO --field Valor=TEST-001 --field EsObligatorio=true
```

Agregar valores requeridos/editables:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --set NombreGabinete=GD_PRODUCCION
```

Importar valores editados desde Excel/CSV:

```bash
npm.cmd --prefix Tools/e2e-agent run input:import-excel -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --excel Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
npm.cmd --prefix Tools/e2e-agent run input:import-csv -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --csv Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.csv
```

### Secuencia recomendada con inputs reutilizables

1. Generar plan, reportes y plantilla editable:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
```

2. Conservar el archivo generado:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.csv
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

3. Opcion Excel: abrir el `.inputs.xls`, llenar la primera columna `Valor a diligenciar` de las filas editables y guardar el archivo.

4. Importar el Excel editado al JSON ejecutable:

```bash
npm.cmd --prefix Tools/e2e-agent run input:import-excel -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --excel Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

5. Opcion CLI: agregar campos dinamicos tipo arreglo sin abrir Excel:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section CamposIndexacion --field NombreCampo=NUMERO_RADICADO --field Valor=TEST-001 --field EsObligatorio=true
```

6. Agregar secciones dinamicas tipo objeto por CLI:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section Expediente --mode object --field IdExpediente=123
```

7. Ajustar requeridos editables por CLI:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --set NombreGabinete=GD_PRODUCCION
```

8. Ejecutar prueba real con esa plantilla:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

9. Ejecutar pruebas negativas controladas con esa misma plantilla:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:negative -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

`flow:negative` genera variantes seguras del input para validar errores esperados: requerido faltante, tipo invalido y longitud fuera de limite cuando OpenAPI lo permite. Un caso negativo pasa si el agente lo bloquea como `client_validation_failed` o si la API responde `business_or_validation`. Falla si aparece un `unexpected_500`.

Probar upload por varios chunks:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --fixture smallPdf --chunk-size 100 --allow-mutations
```

Con un PDF real grande:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --fixture D:\ruta\archivo-grande.pdf --chunk-size 1048576 --allow-mutations
```

Cuando se usa `--chunk-size`, el agente recalcula `NombreOriginal`, `TamanoBytes`, `Extension`, `HashSha256Esperado` y `NumeroChunks` desde el fixture. Si el step tiene path param `chunkIndex`, divide el archivo y ejecuta un request por chunk antes del `complete`.

Concurrencia:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

La concurrencia de ese comando no es una afirmación de RBAC multiidentidad. Para carga con identidades aisladas use `flow:load` o `probe:load` con perfiles locales distintos:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:load -- --scenario scrum-364-context-read-only --config config.local.json --users 2 --iterations 5 --auth-per-user --allow-mutations
```

Con `--auth-per-user`, `load.authProfiles` debe contener un alias local diferente por usuario virtual. El agente hace un login por usuario virtual y no reutiliza tokens entre ellos. `scenario:load` reutiliza el scheduler, las guardas y los reportes de carga para escenarios semánticos; `flow:load` sigue disponible para flows declarados o inferidos desde OpenAPI.

## Guias tecnicas

Para evitar que este README crezca demasiado, las guias largas viven en `docs/`:

- [Configuracion y comandos](docs/CONFIGURACION.md)
- [Carga y aislamiento de identidades](docs/LOAD_TESTING.md)
- [Ejemplo real: AlmacenamientoDocumentalController](docs/ALMACENAMIENTO_DOCUMENTAL.md)

## Clasificaciones

- `passed`
- `warning`
- `client_validation_failed`
- `business_or_validation`
- `passed_negative`
- `warning_negative_not_rejected`
- `failed_negative_unexpected_500`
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
- `contract_invalid`
- `response_incomplete`
- `metadata_missing`
- `source_of_truth_inconsistent`

## Hardening SCRUM-230

Estas politicas se configuran en `config.local.json`:

- `contractValidation`: valida forma minima de `AppResponses` sin asumir reglas de negocio especificas.
- `openApiCache`: cache local con TTL para evitar descargar Swagger en cada corrida.
- `rateLimit`: limita requests por segundo para no saturar el API.
- `circuitBreaker`: corta la ejecucion si hay fallas criticas consecutivas.
- `dependencyType`: se calcula por endpoint desde ruta, tags y operationId para agrupar auth, storage, workflow, correspondence, shared, security, admin o unknown.

## Exit codes

```text
0 = passed
1 = fallas criticas de ejecucion
2 = error de config, auth inicial o swagger
3 = needs_input en modo --no-interactive
```

## Seguridad

El agente no guarda passwords, JWT completo, headers Authorization, cookies ni connection strings en reportes. `DELETE` no se ejecuta por defecto cuando `allowDestructiveMethods=false`.

## Reportes

Cada ejecucion genera JSON y HTML con resumen, endpoints/pasos, runtime, cache OpenAPI, rate limiter, circuit breaker, duraciones y recursos creados por el agente:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}-{target}/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}-{target}/api-probe-{timestamp}.report.html
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.summary.json
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.report.html
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.json
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.csv
Tools/e2e-agent/reports/api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.xls
```

## Flows de negocio

Los flows pueden ser inferidos con `--flow auto` o declarados en `config.local.json`. `almacenamiento-documental` es solo un ejemplo de flujo inferible/declarativo, no un modulo fijo del agente:

```text
init upload -> upload chunk -> status -> complete -> almacenar documento
```

## Carga ligera y concurrencia

Comandos disponibles:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
npm.cmd --prefix Tools/e2e-agent run probe:load -- --tag GestorDocumental --users 5 --iterations 10
```

Secuencia recomendada:

```text
flow:dry -> completar inputs -> flow:auto -> flow:load
```

`flow:load` reutiliza el planner generico, validacion de inputs y contrato de `flow:auto`. No existe runner hardcodeado por controller. Por defecto no ejecuta DELETE ni mutaciones sin `--allow-mutations`.

La guia completa esta en `docs/LOAD_TESTING.md`.

## SCRUM-426: diagnóstico con contexto real

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum426 -- --live
```

Requiere el workspace backend compilado, Docker con MySQL 5.7, la cuenta autorizada LUZ.AGUILERA en `.env`, `config.scrum402.local.json` y los dos fixtures de catálogo descubiertos por el ciclo SCRUM-427 en `scrum427-fixtures.local.json`. No habilitar la ejecución desde CI ni agregar credenciales a archivos versionados. Sin `--live` el launcher rechaza la ejecución; el test aislado sin su contexto explícito queda pendiente.

Reutiliza login, cliente HTTP, validación de fixtures y lector MySQL existentes. El login real emite el JWT; una segunda instancia completa de la API en Production valida ese token con el middleware y los servicios originales, sin reemplazar DI, identidad, permisos, scope, retención, Dapper ni XML. Los esquemas reales y únicamente los campos de catálogo necesarios se copian mediante lecturas a un MySQL Docker temporal. No se copian credenciales de usuarios ni expedientes históricos. Las columnas ajenas a la proyección se inicializan con defaults solo en la preparación aislada; no se afirma clonación íntegra de datos ni pruebas de otros módulos.

Comprueba 401 sin token/firma inválida, creación válida, fallos reales de lookup/consecutivo/inserción/auditoría/XML y creación posterior. Cada fallo exige HTTP 500, código público y UserMessage estables, diagnóstico de operación, RequestId compartido con el evento real, ausencia de marcadores sensibles y SQL/XML sin persistencia parcial. Los cambios que provocan fallos solo pueden ejecutarse por `docker exec` en el contenedor con el nombre y label de propiedad de la ejecución; el origen recibe SELECT/SHOW CREATE TABLE. El login conserva su comportamiento normal de sesión.

Los informes sanitizados quedan en `reports/scrum-426-expediente-diagnostics/`. El runner usa el proveedor JSON Console existente para capturar eventos de esta ejecución; el diagnóstico HTTP no depende de leer stdout. La comprobación de Production sin Console se ejecuta por separado en `CrearExpedienteDiagnosticHttpTests`. El launcher detiene sus procesos y elimina exclusivamente su contenedor temporal; conserva informes y XML propios en `.tmp` para revisión local. No ejecuta un navegador ni reproduce el incidente IIS histórico.

## SCRUM-485: propietario inicial en las bases locales de pruebas

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum485 -- --live --current-test-db
```

Usa las conexiones DA/WF configuradas en `DocuArchi.Api/appsettings.json` y sus valores locales de `appsettings.Development.json`. Inicia una API completa en Production sobre un puerto libre, con esas conexiones, el JWT configurado y los servicios originales. Reutiliza `config.scrum402.local.json`, el perfil `instrumentosManager`, las credenciales locales de `.env`, el cliente HTTP y el lector MySQL existentes. Los workers OCR/Office y el volcado documental E2E quedan desactivados en este proceso. Requiere los binarios compilados de Services/Repository coincidentes con los cargados por la API y checkouts de implementación limpios.

La ejecución exige ambos flags porque crea un radicado mediante el endpoint real en las bases actuales del equipo de pruebas. No crea contenedores ni cambia esquemas, catálogos o tareas históricas. Resuelve la plantilla y la identidad desde la configuración existente; contrasta propietario/actividad del actor y responsable de respuesta del destinatario. El request base local se indica con `SCRUM485_REQUEST_DUMP`; `SCRUM485_SOURCE_CONFIG` y `SCRUM485_DESTINATION_ID` permiten variar configuración y destinatario del fixture. Nunca son reglas de propietario de la aplicación.

Por defecto conserva el alta con su marcador único y sus IDs para ampliar pruebas. Los informes de cada ejecución quedan separados en `reports/scrum-485-owner-live/<ejecución>/`, con procedencia de commits/binarios y resultado de persistencia. El request y la configuración se guardan únicamente en `.tmp` local; no se publican credenciales, tokens ni contenido documental. `--cleanup-created` solicita limpiar exclusivamente los registros nuevos comprobados del escenario; nunca restablece consecutivos. Si un alta falla parcialmente, el informe indica revisión pendiente y no intenta borrar registros históricos ni compensar automáticamente.

El caso ejecuta HTTP y consultas reales; no incluye navegador ni acredita por sí solo terminación/envío completo. La evidencia revisada y sus límites se documentan en [SCRUM-485](../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/07-Pruebas.md).
