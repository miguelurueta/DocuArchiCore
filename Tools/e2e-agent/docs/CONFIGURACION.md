# Configuracion y comandos del agente

Esta guia cubre los dos modos de ejecucion soportados:

- Desde la raiz del repo usando `npm.cmd --prefix Tools/e2e-agent`.
- Desde la carpeta `Tools/e2e-agent` usando `npm run`.

En Windows/PowerShell se recomienda `npm.cmd` porque `npm.ps1` puede estar bloqueado por la politica de ejecucion.

## Requisitos

- Node.js disponible.
- `npm.cmd` disponible.
- `DocuArchi.Api` levantada en el ambiente objetivo.
- Usuario de prueba con acceso a la API.

Verificacion rapida:

```bash
node --version
npm.cmd --version
```

## Configuracion local

El archivo versionado es:

```text
Tools/e2e-agent/config.local.example.json
```

Copiarlo a un archivo local no versionado:

```bat
copy Tools\e2e-agent\config.local.example.json Tools\e2e-agent\config.local.json
```

Variables requeridas:

```powershell
$env:E2E_USER="usuario.prueba"
$env:E2E_PASSWORD="password"
```

## Inventario y escenarios

El inventario no usa esta configuración. Se ejecuta directamente desde la raíz y solo lee artefactos versionados:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-364" --format json
```

Para un escenario declarativo, el alias `authProfile` del archivo bajo `Tools/e2e-agent/scenarios/` debe existir en `authProfiles` de `config.local.json`. Cada alias solo sobreescribe el login base; los secretos se resuelven desde variables de entorno y no se versionan:

```json
{
  "authProfiles": {
    "contextReadOnly": {
      "body": {
        "User": "${E2E_CONTEXT_READ_USER}",
        "Password": "${E2E_CONTEXT_READ_PASSWORD}"
      }
    }
  },
  "defaults": {
    "desdeId": 1,
    "hastaId": 14
  }
}
```

Planificar un escenario no requiere este archivo:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-364-context-read-only
```

La ejecución real sí lo requiere y queda bloqueada si faltan claims o datos de plantilla:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:run -- --scenario scrum-364-context-read-only --config config.local.json --allow-mutations
```

## De donde salen los valores

El agente no inventa credenciales ni datos de negocio. Los valores vienen de cuatro fuentes:

| Valor | Fuente | Para que se usa | Ejemplo |
| --- | --- | --- | --- |
| `baseUrl` | `launchSettings.json` de `DocuArchi.Api`, IIS Express, contenedor o ambiente QA | URL base contra la que se ejecuta login, Swagger y probes | `http://localhost:5022` |
| `openApiUrl` | Configuracion Swagger de `DocuArchi.Api` | Descargar el contrato OpenAPI y descubrir endpoints | `/swagger/v1/swagger.json` |
| `environment` | Nombre operativo definido por QA/dev | Etiquetar reportes y diferenciar local/QA/staging | `local`, `qa` |
| `auth.loginUrl` | Controller de autenticacion de `DocuArchi.Api` | Obtener JWT antes de probar endpoints protegidos | `/api/accout/ValidaUserAplicacion` |
| `auth.method` | Contrato HTTP del endpoint de login | Metodo usado para autenticarse | `POST` |
| `auth.tokenPath` | Forma de la respuesta del login | Extraer el JWT del JSON de respuesta | `data.token` |
| `auth.body.IdEmpresa` | Catalogo/BD de empresas o dato de QA | Seleccionar empresa para autenticar el usuario | `1` |
| `auth.body.IdModulo` | Catalogo/BD de modulos o dato de QA | Seleccionar modulo de ingreso y claims asociados | `1` |
| `E2E_USER` | Usuario tecnico de pruebas definido por QA/seguridad | Se inyecta en `auth.body.User` para login | `QA_GESTOR` |
| `E2E_PASSWORD` | Password del usuario tecnico de pruebas | Se inyecta en `auth.body.Password` para login | `********` |
| `probe.includeMethods` | Politica del equipo de pruebas | Define que metodos HTTP se consideran para discovery/probe | `["GET","POST","PUT","DELETE","PATCH"]` |
| `probe.allowDestructiveMethods` | Politica de seguridad del ambiente | Permite o bloquea `DELETE`; por defecto debe ser `false` | `false` |
| `probe.defaultRequiresAuth` | Politica del API | Si Swagger no marca seguridad, asumir que endpoint requiere JWT | `true` |
| `probe.timeoutMs` | Necesidad operativa del ambiente | Tiempo maximo de espera por request | `15000` |
| `probe.maxEndpoints` | Control de alcance para pruebas parciales | Limitar cantidad de endpoints ejecutados; `0` significa sin limite | `0` |
| `probe.requestDelayMs` | Control de carga accidental | Pausa entre requests para no saturar la API | `0` |
| `probe.failOnUnexpected500` | Criterio de calidad | Hace fallar el proceso si aparece un `500` inesperado | `true` |
| `probe.denylistEndpoints` | Lista definida por QA/dev | Excluir endpoints que no deben ejecutarse en probe tecnico | `["/api/admin/*"]` |
| `flow.allowMutations` | Politica de seguridad QA/dev | Permite que el motor generico ejecute `POST`, `PUT` y `PATCH` dentro de un flow | `false` |
| `flow.allowDestructiveMethods` | Politica de seguridad QA/dev | Permite `DELETE` en flows solo cuando tambien se autoriza por comando | `false` |
| `flow.defaultMode` | Convencion del agente | Define el flow por defecto cuando no se especifica otro | `auto` |
| `flow.maxSteps` | Control de alcance | Limita pasos del plan inferido para evitar ejecuciones grandes | `25` |
| `fixtures.files` | QA/dev | Mapea nombres logicos a archivos de prueba versionados o locales | `{ "smallText": "fixtures/files/small.txt" }` |
| `defaults` | QA/dev | Valores reutilizables para parametros/body cuando Swagger no basta | `{ "IdEmpresa": 1 }` |
| `requestDefaults` | Agente/QA | Valores de negocio usados para construir bodies JSON reales | `{ "NombreOriginal": "small.pdf" }` |
| `flows` | QA/dev | Definiciones declarativas opcionales; no son codigo hardcodeado | `{ "auto": { "mode": "inferred" } }` |
| `contractValidation.enabled` | QA/arquitectura | Activa validacion tecnica del contrato `AppResponses` | `true` |
| `contractValidation.requireMeta` | QA/arquitectura | Exige `meta` en respuestas JSON del API | `false` |
| `contractValidation.requireErrors` | QA/arquitectura | Exige arreglo `errors` cuando `success=false` | `false` |
| `contractValidation.appResponseShape` | QA/arquitectura | Exige `success:boolean` y `message:string` en respuestas JSON | `true` |
| `openApiCache.enabled` | Dev/QA | Evita descargar Swagger en cada corrida usando cache local | `true` |
| `openApiCache.ttlMinutes` | Dev/QA | Tiempo de vida del cache Swagger | `5` |
| `rateLimit.enabled` | Dev/QA | Activa control de requests por segundo | `true` |
| `rateLimit.requestsPerSecond` | Dev/QA | Maximo aproximado de requests por segundo | `5` |
| `rateLimit.burst` | Dev/QA | Cantidad inicial de requests sin espera | `2` |
| `circuitBreaker.enabled` | Dev/QA | Detiene ejecucion cuando hay fallas criticas consecutivas | `true` |
| `circuitBreaker.maxConsecutiveFailures` | Dev/QA | Umbral de fallas consecutivas antes de abrir circuito | `5` |

## Como obtener cada valor

### `baseUrl`

Para ambiente local, revisar:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Properties\launchSettings.json
```

En ese archivo, `applicationUrl` suele indicar puertos HTTP/HTTPS. Para el API actual se espera:

```text
http://localhost:5022
```

Si la API corre en IIS, Docker o QA, usar la URL publicada del ambiente:

```text
https://qa.midominio.com
```

### `openApiUrl`

Sale de Swagger. En local se valida abriendo:

```text
http://localhost:5022/swagger/v1/swagger.json
```

Si responde JSON con `paths`, el valor correcto en config es:

```json
"openApiUrl": "/swagger/v1/swagger.json"
```

### `auth.loginUrl`

Sale del controller de cuenta de `DocuArchi.Api`.

Ruta actual:

```http
POST /api/accout/ValidaUserAplicacion
```

Nota: `accout` esta escrito asi en el controller actual. No corregirlo en config salvo que la API cambie.

### `IdEmpresa`

Debe ser un ID real de empresa para la que el usuario puede autenticarse.

Fuentes posibles:

- Swagger/manual QA.
- Base de datos/catalogo de empresas.
- Respuesta de endpoints de estructura de empresa si estan disponibles.
- Datos entregados por el responsable funcional.

Si `IdEmpresa` no corresponde al usuario, el login puede fallar o generar claims no utiles para los endpoints protegidos.

### `IdModulo`

Debe ser un ID real de modulo habilitado para la empresa y usuario.

Fuentes posibles:

- Catalogo de modulos.
- Endpoint de modulos por empresa.
- Datos entregados por QA/funcional.

Este valor importa porque el login puede construir claims/permisos diferentes segun el modulo.

### `E2E_USER` y `E2E_PASSWORD`

Son credenciales de un usuario tecnico de pruebas.

Recomendaciones:

- Usar usuario dedicado de QA, no usuario personal.
- No escribir el password en `config.local.example.json`.
- No commitear `.env`.
- Rotar credenciales si se comparten fuera del equipo.

Ejemplo por sesion de PowerShell:

```powershell
$env:E2E_USER="QA_GESTOR"
$env:E2E_PASSWORD="********"
```

Ejemplo con `.env` local no versionado:

```text
E2E_USER=QA_GESTOR
E2E_PASSWORD=********
```

### `tokenPath`

Indica donde esta el JWT dentro de la respuesta JSON del login.

Si el login responde:

```json
{
  "success": true,
  "data": {
    "token": "eyJ..."
  }
}
```

Entonces:

```json
"tokenPath": "data.token"
```

Si el contrato cambia, actualizar este path sin tocar el codigo del agente.

### `denylistEndpoints`

Usar cuando un endpoint no debe ejecutarse en probe automatico.

Ejemplos:

```json
"denylistEndpoints": [
  "/api/admin/*",
  "/api/jobs/*",
  "/api/internal/*"
]
```

Tambien se recomienda denylist temporal para endpoints que:

- disparen procesos largos,
- envien correos,
- creen datos sensibles,
- dependan de integraciones externas,
- no sean seguros para prueba tecnica automatizada.

No versionar:

```text
config.local.json
.env
JWT
passwords
connection strings
reports/
.tmp/
```

## Estructura minima de config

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
  "contractValidation": {
    "enabled": true,
    "requireMeta": false,
    "requireErrors": false,
    "appResponseShape": true
  },
  "openApiCache": {
    "enabled": true,
    "ttlMinutes": 5
  },
  "rateLimit": {
    "enabled": true,
    "requestsPerSecond": 5,
    "burst": 2
  },
  "circuitBreaker": {
    "enabled": true,
    "maxConsecutiveFailures": 5
  }
}
```

Nota: la ruta actual de login es `/api/accout/ValidaUserAplicacion`; `accout` esta escrito asi en la API.

## Opcion A: ejecutar desde la raiz del repo

Ubicacion esperada:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
```

1. Instalar dependencias:

```bash
npm.cmd --prefix Tools/e2e-agent install
```

2. Listar APIs disponibles:

```bash
npm.cmd --prefix Tools/e2e-agent run list:apis
```

Filtros utiles:

```bash
npm.cmd --prefix Tools/e2e-agent run list:apis -- --target almacenamiento
npm.cmd --prefix Tools/e2e-agent run list:apis -- --dependency storage
npm.cmd --prefix Tools/e2e-agent run list:apis -- --method GET
```

3. Ejecutar discovery seguro:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run probe:dry
```

Dry-run hace:

```text
login
lectura de Swagger
descubrimiento de endpoints
clasificacion de endpoints
reporte JSON/HTML
```

Dry-run no hace:

```text
requests de negocio a endpoints descubiertos
uploads
deletes
mutaciones reales intencionales
```

4. Ejecutar probe tecnico:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run probe:real
```

5. Planear flow generico sin ejecutar negocio:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry
```

Planear flow filtrado:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --dependency storage
```

Ademas del reporte JSON/HTML, `flow:dry` genera:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json
```

Este archivo es la plantilla editable del flujo. Contiene:

```json
{
  "requestDefaults": {
    "NombreGabinete": "small.pdf",
    "NombreDocumento": "small.pdf",
    "IdDocumento": "DOC-1"
  },
  "optionalRequestDefaults": {
    "Expediente": null,
    "Trd": null,
    "Workflow": null,
    "FullText": null
  },
  "payloadOverrides": {
    "CamposIndexacion": null,
    "Expediente": null
  }
}
```

Los valores `null` no se envian. Para incluir un opcional, el usuario lo completa y ejecuta el flow real con `--input-file`.
Las secciones `object` o `array` que son dinamicas quedan en `dynamicPayloadSections` y deben llenarse en `payloadOverrides`.

Ejemplo generico:

```json
{
  "payloadOverrides": {
    "CamposIndexacion": [
      {
        "NombreCampo": "NUMERO_RADICADO",
        "Valor": "TEST-001",
        "EsObligatorio": true
      }
    ],
    "Expediente": {
      "IdExpediente": 123
    }
  }
}
```

Tambien contiene `allFields`, que lista todos los campos detectados con:

- API/paso al que pertenece.
- ruta del campo dentro del body.
- tipo.
- requerido/opcional.
- editable/no editable.
- fuente: `input_file_or_config`, `flow_output` u `optional_user_decision`.

Configurar valores de negocio inferidos desde fixtures:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:configure -- --target almacenamiento
```

El comando inspecciona los request bodies del flow, toma metadatos del fixture configurado y actualiza `requestDefaults` en `config.local.json`. No escribe usuario, password ni JWT.

6. Ejecutar flow generico no interactivo:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

Comando corto:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto
```

7. Ejecutar flow generico permitiendo mutaciones:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

Con archivo editable de inputs:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

Antes de enviar cada step real, `flow:auto` valida el request armado contra Swagger/OpenAPI y contra el input resuelto.

Valida cuando el contrato lo expone:

- campos requeridos.
- parametros path/query requeridos.
- tipos `string`, `integer`, `number`, `boolean`, `array` y `object`.
- `enum`.
- formatos basicos `date`, `date-time`, `uuid` y `email`.
- `minLength` y `maxLength`.
- `minimum` y `maximum`.
- objetos/arreglos anidados.

Si el agente detecta el error antes de enviar, clasifica el step como:

```text
client_validation_failed
```

En ese caso no llama a la API. Si la API recibe el request y responde `400`, `409` o `422` por una regla real del backend, el resultado sigue siendo:

```text
business_or_validation
```

Para no editar archivos grandes manualmente, se puede agregar un item dinamico:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section CamposIndexacion --field NombreCampo=NUMERO_RADICADO --field Valor=TEST-001 --field EsObligatorio=true
```

Para una seccion objeto:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section Expediente --mode object --field IdExpediente=123
```

Para cambiar un requerido editable:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --set NombreGabinete=GD_PRODUCCION
```

Para trabajar con Excel, `flow:dry` tambien genera un archivo `.xls` editable. Abra el archivo, llene solo la primera columna `Valor a diligenciar` en las filas que necesite usar y guardelo nuevamente:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

Despues importe el Excel al JSON que consume `flow:auto`:

```bash
npm.cmd --prefix Tools/e2e-agent run input:import-excel -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --excel Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

Columnas principales del Excel:

| Columna | Uso |
| --- | --- |
| `Valor a diligenciar` | Primera columna y unica que normalmente debe editar el usuario. |
| `Campo` | Nombre del campo que se enviara al API. |
| `Grupo` | Seccion destino. Para dinamicos suele ser el nombre del objeto/arreglo del body. |
| `API` | API/paso al que pertenece el campo. |
| `Requerido` | Indica si el contrato OpenAPI lo marca como requerido. |
| `Editable` | `false` cuando el valor lo produce otra API del flujo y no debe editarse. |
| `Tipo` | Tipo esperado para convertir el valor: `string`, `integer`, `number`, `boolean`, `object` o `array`. |
| `Formato` | Formato OpenAPI cuando existe, por ejemplo `date`, `date-time`, `uuid` o `email`. |
| `Min` | Minimo OpenAPI cuando existe: `minLength` para textos o `minimum` para numeros. |
| `Max` | Maximo OpenAPI cuando existe: `maxLength` para textos o `maximum` para numeros. |
| `Enum` | Valores permitidos cuando el contrato define `enum`. |
| `Ruta en body` | Ruta del campo dentro del body. |
| `Ayuda` | Guia corta para saber si debe llenarse u omitirse. |
| `_kind`, `_mode`, `_itemKey`, `_source` | Metadatos internos del importador; no editarlos. |

### Secuencia completa recomendada

1. Generar el plan y la plantilla reusable:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
```

El comando crea:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.summary.json
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.report.html
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.csv
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

2. Revisar la plantilla `.inputs.json` o abrir `.inputs.xls` en Excel:

```json
{
  "requestDefaults": {},
  "requiredFields": [],
  "payloadOverrides": {},
  "dynamicPayloadSections": [],
  "allFields": []
}
```

3. Opcion Excel: llenar la primera columna `Valor a diligenciar` del `.inputs.xls` y guardar.

4. Importar los valores de Excel al JSON ejecutable:

```bash
npm.cmd --prefix Tools/e2e-agent run input:import-excel -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --excel Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.xls
```

5. Opcion CLI: completar requeridos editables:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --set NombreGabinete=GD_PRODUCCION
```

6. Completar campos dinamicos tipo arreglo por CLI:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section CamposIndexacion --field NombreCampo=NUMERO_RADICADO --field Valor=TEST-001 --field EsObligatorio=true
```

7. Completar campos dinamicos tipo objeto por CLI:

```bash
npm.cmd --prefix Tools/e2e-agent run input:add -- --file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --section Expediente --mode object --field IdExpediente=123
```

8. Repetir `input:add` o editar/importar Excel tantas veces como campos dinamicos necesite la prueba.

9. Ejecutar el flow real con la plantilla:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

10. Ejecutar pruebas negativas controladas:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:negative -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

`flow:negative` reutiliza el plan generico y el mismo archivo de inputs. Genera variantes seguras para verificar que la API y el agente manejen errores de forma controlada:

- remueve un requerido editable.
- cambia el tipo de un campo.
- excede longitud maxima si OpenAPI expone `maxLength`.

Interpretacion:

| Resultado | Significado |
| --- | --- |
| `passed_negative` | El error fue rechazado correctamente por el agente o por la API. |
| `client_validation_failed` | El agente detecto el error antes de enviar el request. |
| `business_or_validation` | La API recibio el request y respondio validacion/regla funcional. |
| `warning_negative_not_rejected` | El caso negativo no fue rechazado; revisar si el contrato es laxo o falta regla. |
| `failed_negative_unexpected_500` | La API respondio `500`; debe revisarse como error tecnico. |

11. Probar upload por varios chunks:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --fixture smallPdf --chunk-size 100 --allow-mutations
```

Para un PDF grande real:

```bash
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.inputs.json --fixture D:\ruta\archivo-grande.pdf --chunk-size 1048576 --allow-mutations
```

`--fixture` puede ser una clave de `config.local.json > fixtures.files` o una ruta absoluta/local. `--chunk-size` esta en bytes. Cuando se informa, el agente recalcula:

- `NombreOriginal`.
- `TamanoBytes`.
- `Extension`.
- `HashSha256Esperado`.
- `NumeroChunks`.

Si el step binario tiene path param `chunkIndex`, el runner divide el archivo y envia varios chunks con el mismo `rutaTemporalId` y `archivoTemporalId`. Luego continua con `status`, `complete` y el almacenamiento final.

12. Revisar evidencia:

```text
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.summary.json
Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-{target}/api-e2e-auto-{timestamp}.report.html
```

13. Ejecutar concurrencia:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --concurrency 20 --duration 30s --no-interactive
```

## Opcion B: ejecutar desde la carpeta del agente

1. Entrar a la carpeta:

```bash
cd Tools/e2e-agent
```

2. Instalar dependencias:

```bash
npm.cmd install
```

3. Crear config local:

```bat
copy config.local.example.json config.local.json
```

4. Ejecutar dry-run:

```bash
npm.cmd run probe -- --config config.local.json --dry-run
```

5. Ejecutar probe tecnico:

```bash
npm.cmd run probe -- --config config.local.json
```

Tambien puede usarse `npm run` si PowerShell permite ejecutar `npm`:

```bash
npm run probe -- --config config.local.json
```

## Reportes

Los reportes quedan agrupados por corrida:

```text
Tools/e2e-agent/reports/{runId}/
```

Archivos generados:

```text
api-probe-{timestamp}-{target}/api-probe-{timestamp}.summary.json
api-probe-{timestamp}-{target}/api-probe-{timestamp}.report.html
api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.summary.json
api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.report.html
api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.json
api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.csv
api-e2e-{flow}-{timestamp}-{target}/api-e2e-{flow}-{timestamp}.inputs.xls
```

Cada reporte incluye una seccion `runtime`:

```json
{
  "openApiCache": { "status": "hit" },
  "rateLimit": {
    "enabled": true,
    "requestsPerSecond": 5,
    "throttledRequests": 10,
    "delayedRequests": 8
  },
  "circuitBreaker": {
    "enabled": true,
    "opened": false,
    "criticalFailures": 0
  },
  "durations": {
    "authMs": 120,
    "swaggerDiscoveryMs": 80,
    "plannerMs": 5,
    "flowExecutionMs": 900
  }
}
```

Los endpoints descubiertos tambien incluyen `dependencyType` para lectura tecnica:

```text
auth | storage | workflow | correspondence | shared | security | admin | unknown
```

## Exit codes

```text
0 = ejecucion sin fallas criticas
1 = fallas criticas de ejecucion, por ejemplo unexpected_500 o auth_failed
2 = error de configuracion, login inicial o Swagger
```

## Flujo recomendado

1. Ejecutar `--dry-run`.
2. Revisar endpoints descubiertos.
3. Ajustar `denylistEndpoints` si hay endpoints que no deben probarse.
4. Ejecutar probe tecnico completo.
5. Revisar HTML para lectura humana.
6. Conservar JSON como evidencia automatizable.

## Auto-mapping de flows

El comando `flow:dry` no usa reglas fijas por controller. El agente intenta conectar pasos con reglas genericas:

- si un response schema produce un campo y otro endpoint lo pide como path/query param, crea un mapping productor -> consumidor;
- si detecta `init`, `start` o `create`, lo prioriza como paso productor;
- si detecta un segmento concreto `chunk`, `part` o `segment`, lo ubica despues del productor;
- si detecta `status`, lo usa como verificacion;
- si detecta `complete`, `finish` o `final`, lo ubica despues de la carga;
- si solo detecta un prefijo generico como `upload-temporal`, no lo toma como accion de carga por si solo;
- si detecta `DELETE`, lo deja como cleanup/destructivo y no se ejecuta salvo habilitacion explicita;
- si detecta `application/octet-stream` o `multipart/form-data`, intenta usar un fixture configurado.

La consola muestra `Auto mappings` cuando pudo conectar campos automaticamente. Si quedan `Missing inputs`, esos datos deben venir de `defaults`, de un flow declarado o de un fixture.

## Configuracion de carga ligera

La seccion `load` controla `flow:load` y `probe:load`:

```json
{
  "load": {
    "defaultUsers": 3,
    "defaultIterations": 5,
    "maxUsersWithoutForce": 20,
    "maxIterationsWithoutForce": 100,
    "defaultRampUpSeconds": 0,
    "defaultRequestDelayMs": 0,
  "authPerUser": false,
  "authProfiles": [],
    "stopOnError": false,
    "maxFailures": 0,
    "allowMutations": false,
    "allowDestructiveMethods": false,
    "failOnUnexpected500": true,
    "failOnTimeout": true,
    "timeoutMs": 30000
  }
}
```

- `defaultUsers`: usuarios virtuales si no se envia `--users`.
- `defaultIterations`: iteraciones por usuario virtual si no se envia `--iterations`.
- `maxUsersWithoutForce`: limite local de usuarios sin `--force`.
- `maxIterationsWithoutForce`: limite local de iteraciones sin `--force`.
- `defaultRampUpSeconds`: ventana de inicio progresivo de usuarios.
- `defaultRequestDelayMs`: pausa entre iteraciones por usuario virtual.
- `authPerUser`: cuando es `true` y se usa `--auth-per-user`, hace un login aislado por usuario virtual.
- `authProfiles`: aliases locales, distintos y suficientes para los usuarios virtuales; no son usuarios ni secretos en el archivo versionado.
- `stopOnError`: detiene ante el primer fallo critico.
- `maxFailures`: detiene cuando se alcanza el numero de fallos criticos.
- `allowMutations`: permite mutaciones no destructivas en carga ligera.
- `allowDestructiveMethods`: permite metodos destructivos si tambien estan autorizados por el comando.
- `timeoutMs`: timeout sugerido para carga ligera.

Comandos:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 3 --iterations 5 --allow-mutations
npm.cmd --prefix Tools/e2e-agent run probe:load -- --tag GestorDocumental --users 5 --iterations 10
```

Ejemplo multiidentidad, solo contra ambiente autorizado:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target contexto-historico --users 2 --iterations 5 --auth-per-user
```

Si los aliases configurados son menos que `--users`, la guarda falla antes de hacer solicitudes de negocio.

Para ejecutar el mismo patrón sobre un escenario RBAC, se conserva la semántica de sus claims y expectativas:

```powershell
npm.cmd --prefix Tools/e2e-agent run scenario:load -- --scenario scrum-364-context-read-only --config config.local.json --users 2 --iterations 5 --auth-per-user --allow-mutations
```
