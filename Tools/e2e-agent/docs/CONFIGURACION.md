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
| `flows` | QA/dev | Definiciones declarativas opcionales; no son codigo hardcodeado | `{ "auto": { "mode": "inferred" } }` |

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

2. Ejecutar discovery seguro:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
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

3. Ejecutar probe tecnico:

```bash
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

4. Planear flow generico sin ejecutar negocio:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

5. Ejecutar flow generico no interactivo:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --no-interactive
```

6. Ejecutar flow generico permitiendo mutaciones:

```bash
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

7. Ejecutar concurrencia:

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

Los reportes quedan en:

```text
Tools/e2e-agent/reports/
```

Archivos generados:

```text
api-probe-{timestamp}.summary.json
api-probe-{timestamp}.report.html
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
