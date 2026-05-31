# Ejemplo real: AlmacenamientoDocumentalController

Controller de referencia:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\AlmacenamientoDocumental\AlmacenamientoDocumentalController.cs
```

Base route:

```http
/api/gestor-documental/almacenamiento
```

Base URL local:

```text
http://localhost:5022
```

Este controller usa `[Authorize]`, por lo que requiere JWT.

Claims relevantes que debe traer el token:

```text
usuarioid
defaulalias
usuario/login, si aplica
```

## Endpoints del flujo

```http
POST   /api/gestor-documental/almacenamiento/upload-temporal/init
PUT    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST   /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
DELETE /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}
POST   /api/gestor-documental/almacenamiento
```

El flujo real esperado es:

```text
login -> init upload -> upload chunk(s) -> status -> complete -> almacenar documento
```

## Como probar este controller con el comando actual

El comando implementado en el MVP es `probe`. Este comando hace una prueba tecnica automatica sobre lo publicado en Swagger:

```text
login -> leer Swagger -> descubrir endpoints -> clasificar endpoints -> ejecutar probes seguros -> generar reportes
```

Desde la raiz del repo:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json --dry-run
```

Desde la carpeta del agente:

```powershell
cd Tools/e2e-agent
npm.cmd run probe -- --config config.local.json --dry-run
```

Este modo `--dry-run` si autentica, lee Swagger y descubre los endpoints de `AlmacenamientoDocumentalController`, pero no ejecuta requests de negocio. Es el primer comando recomendado para validar que:

```text
la API esta arriba
el login devuelve data.token
Swagger responde
los endpoints aparecen publicados
el agente clasifica cuales puede o no puede ejecutar
```

Para ejecutar el probe tecnico sin `dry-run`:

```powershell
npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json
```

Resultado esperado para este controller en el MVP:

```text
POST /upload-temporal/init puede ejecutarse si el payload minimo generado es aceptado
PUT /chunk/{chunkIndex} se clasifica como unsupported_content_type por application/octet-stream
DELETE /upload-temporal/{rutaTemporalId}/{archivoTemporalId} no se ejecuta por destructive_method_disabled
POST /almacenamiento puede responder validation/business si faltan datos reales del ambiente
```

Los reportes quedan en:

```text
Tools/e2e-agent/reports/api-probe-{timestamp}-almacenamiento/api-probe-{timestamp}.summary.json
Tools/e2e-agent/reports/api-probe-{timestamp}-almacenamiento/api-probe-{timestamp}.report.html
```

Si se quiere probar solo descubrimiento y evitar que el probe intente endpoints de almacenamiento antes de tener fixtures reales, usar `--dry-run` o agregar temporalmente un `denylistEndpoints` en `config.local.json`:

```json
{
  "probe": {
    "denylistEndpoints": [
      "/api/gestor-documental/almacenamiento",
      "/api/gestor-documental/almacenamiento/upload-temporal/*"
    ]
  }
}
```

Importante: el motor `e2e-agent --flow auto` no contiene un flujo fijo de almacenamiento. Puede planear candidatos desde Swagger y reportar datos faltantes; para ejecutar pasos mutantes se debe habilitar `--allow-mutations` y/o declarar mappings seguros en `config.local.json`.

Comando generico para planear sin ejecutar negocio:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run
```

Comando generico para ejecutar un plan permitido por politica:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --allow-mutations --no-interactive
```

El flujo documentado abajo sigue siendo la referencia funcional real para validar si el plan inferido o declarado corresponde al comportamiento esperado del controller.

## 1. Login

Endpoint:

```http
POST http://localhost:5022/api/accout/ValidaUserAplicacion
```

Body:

```json
{
  "IdEmpresa": 1,
  "IdModulo": 1,
  "User": "usuario.prueba",
  "Password": "password"
}
```

PowerShell:

```powershell
$baseUrl = "http://localhost:5022"

$loginBody = @{
  IdEmpresa = 1
  IdModulo = 1
  User = $env:E2E_USER
  Password = $env:E2E_PASSWORD
} | ConvertTo-Json

$login = Invoke-RestMethod `
  -Method Post `
  -Uri "$baseUrl/api/accout/ValidaUserAplicacion" `
  -ContentType "application/json" `
  -Body $loginBody

$token = $login.data.token
```

Validar:

```powershell
if (-not $token) { throw "Login no devolvio data.token" }
```

Headers comunes:

```powershell
$headers = @{
  Authorization = "Bearer $token"
}
```

## 2. Inicializar upload temporal

Endpoint:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/init
```

Body:

```json
{
  "NombreOriginal": "small.pdf",
  "TamanoBytes": 1024,
  "Extension": ".pdf",
  "HashSha256Esperado": null,
  "NumeroChunks": 1
}
```

PowerShell:

```powershell
$filePath = "D:\temp\small.pdf"
$fileInfo = Get-Item $filePath

$initBody = @{
  NombreOriginal = $fileInfo.Name
  TamanoBytes = $fileInfo.Length
  Extension = $fileInfo.Extension
  HashSha256Esperado = $null
  NumeroChunks = 1
} | ConvertTo-Json

$init = Invoke-RestMethod `
  -Method Post `
  -Uri "$baseUrl/api/gestor-documental/almacenamiento/upload-temporal/init" `
  -Headers $headers `
  -ContentType "application/json" `
  -Body $initBody

$rutaTemporalId = $init.data.RutaTemporalId
$archivoTemporalId = $init.data.ArchivoTemporalId
$chunkSizeBytes = $init.data.ChunkSizeBytes
```

Validar:

```powershell
if (-not $rutaTemporalId) { throw "Init no devolvio RutaTemporalId" }
if (-not $archivoTemporalId) { throw "Init no devolvio ArchivoTemporalId" }
```

## 3. Subir chunk

Endpoint:

```http
PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/0
```

Content-Type:

```text
application/octet-stream
```

Header obligatorio:

```text
X-Total-Chunks: 1
```

PowerShell:

```powershell
$chunkHeaders = @{
  Authorization = "Bearer $token"
  "X-Total-Chunks" = "1"
}

$bytes = [System.IO.File]::ReadAllBytes($filePath)

$chunk = Invoke-RestMethod `
  -Method Put `
  -Uri "$baseUrl/api/gestor-documental/almacenamiento/upload-temporal/$rutaTemporalId/$archivoTemporalId/chunk/0" `
  -Headers $chunkHeaders `
  -ContentType "application/octet-stream" `
  -Body $bytes
```

Validar:

```powershell
if ($chunk.success -ne $true) { throw "Chunk upload fallo" }
```

## 4. Consultar status

Endpoint:

```http
GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
```

PowerShell:

```powershell
$status = Invoke-RestMethod `
  -Method Get `
  -Uri "$baseUrl/api/gestor-documental/almacenamiento/upload-temporal/$rutaTemporalId/$archivoTemporalId/status" `
  -Headers $headers
```

Validar:

```powershell
$status.data
```

Campos esperados:

```text
Estado
ChunksRecibidos
ChunksPendientes
TamanoRecibidoBytes
```

## 5. Completar upload temporal

Endpoint:

```http
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
```

PowerShell:

```powershell
$complete = Invoke-RestMethod `
  -Method Post `
  -Uri "$baseUrl/api/gestor-documental/almacenamiento/upload-temporal/$rutaTemporalId/$archivoTemporalId/complete" `
  -Headers $headers
```

Validar:

```powershell
if ($complete.success -ne $true) { throw "Complete upload fallo" }
```

## 6. Almacenar documento

Endpoint:

```http
POST /api/gestor-documental/almacenamiento
```

Body ejemplo:

```json
{
  "NombreGabinete": "GAB_PRUEBAS",
  "RutaTemporalId": "{{rutaTemporalId}}",
  "NombreDocumento": "Documento E2E Storage",
  "RequestId": "e2e-storage-20260528-001",
  "Documentos": [
    {
      "IdDocumento": "doc-e2e-001",
      "ArchivoTemporalId": "{{archivoTemporalId}}",
      "NombreOriginal": "small.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "CamposIndexacion": [
    {
      "NombreCampo": "Asunto",
      "Valor": "Prueba E2E automatizada",
      "EsObligatorio": true
    }
  ],
  "Inventario": {
    "IdUsuarioGestion": 141,
    "IdEmpresa": 1,
    "Radicado": null,
    "FechaElaboracion": "2026-05-28",
    "SegundoNombreDocumento": "Prueba E2E"
  },
  "Trd": null,
  "Expediente": null,
  "Workflow": null,
  "FullText": "Documento creado por prueba E2E automatizada",
  "NumeroPaginasDeclaradas": 1
}
```

PowerShell:

```powershell
$requestId = "e2e-storage-" + (Get-Date -Format "yyyyMMddHHmmss")

$storeBody = @{
  NombreGabinete = "GAB_PRUEBAS"
  RutaTemporalId = $rutaTemporalId
  NombreDocumento = "Documento E2E Storage"
  RequestId = $requestId
  Documentos = @(
    @{
      IdDocumento = "doc-e2e-001"
      ArchivoTemporalId = $archivoTemporalId
      NombreOriginal = $fileInfo.Name
      Extension = $fileInfo.Extension
      NumeroPaginas = 1
    }
  )
  CamposIndexacion = @(
    @{
      NombreCampo = "Asunto"
      Valor = "Prueba E2E automatizada"
      EsObligatorio = $true
    }
  )
  Inventario = @{
    IdUsuarioGestion = 141
    IdEmpresa = 1
    Radicado = $null
    FechaElaboracion = (Get-Date -Format "yyyy-MM-dd")
    SegundoNombreDocumento = "Prueba E2E"
  }
  Trd = $null
  Expediente = $null
  Workflow = $null
  FullText = "Documento creado por prueba E2E automatizada"
  NumeroPaginasDeclaradas = 1
} | ConvertTo-Json -Depth 10

$store = Invoke-RestMethod `
  -Method Post `
  -Uri "$baseUrl/api/gestor-documental/almacenamiento" `
  -Headers $headers `
  -ContentType "application/json" `
  -Body $storeBody
```

Validar:

```powershell
if ($store.success -ne $true) {
  $store | ConvertTo-Json -Depth 10
  throw "AlmacenarDocumento fallo"
}
```

## Datos que deben ser reales

Estos valores no se pueden inventar para una prueba E2E real:

```text
IdEmpresa
IdModulo
User
Password
NombreGabinete
IdUsuarioGestion
Claims del JWT: usuarioid, defaulalias
Feature flag StorageEngineV2 activo
```

Si alguno no corresponde al ambiente, el endpoint puede responder `400`, `403`, `409` o `500` segun la capa que falle.

## Alcance del agente generico

El agente ejecuta pruebas tecnicas automaticas y puede planear flows genericos por Swagger. No tiene un modulo hardcodeado para este controller. Si el plan queda incompleto, reporta `needs_input` porque:

```text
application/octet-stream esta clasificado como unsupported_content_type
pueden faltar fixtures binarios reales para el ambiente
no hay consulta de BD para resolver NombreGabinete/IdUsuarioGestion
no hay cleanup automatico
```

El agente si puede:

```text
descubrir estos endpoints desde Swagger
validar JWT
clasificar endpoints protegidos
planear steps candidatos
marcar datos faltantes como needs_input
validar tipos/requeridos/limites OpenAPI antes de enviar
usar fixtures declarados
generar reportes tecnicos y E2E extendidos
```

Si el archivo de inputs contiene un tipo incorrecto, un requerido faltante o un valor que no cumple el contrato OpenAPI, `flow:auto` no envia el request y reporta `client_validation_failed`. Si el contrato pasa pero el backend rechaza el caso por una regla real de gabinete, expediente, TRD, permisos o campos dinamicos, el reporte queda como `business_or_validation`.

Para simular errores controlados sobre el mismo flujo real:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:negative -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-almacenamiento/api-e2e-auto-{timestamp}.inputs.json --allow-mutations
```

El comando genera casos negativos desde la metadata del input y del Swagger. Para almacenamiento puede probar, segun el contrato disponible, requerido faltante, tipo invalido o longitud fuera de limite. El resultado esperado es `passed_negative` cuando el agente bloquea el request como `client_validation_failed` o cuando la API responde `business_or_validation`.

Para probar un PDF en varios chunks:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-almacenamiento/api-e2e-auto-{timestamp}.inputs.json --fixture D:\ruta\archivo-grande.pdf --chunk-size 1048576 --allow-mutations
```

Para simular varios chunks usando el fixture pequeño:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-{timestamp}-almacenamiento/api-e2e-auto-{timestamp}.inputs.json --fixture smallPdf --chunk-size 100 --allow-mutations
```

El agente usa el mismo `rutaTemporalId` y `archivoTemporalId`, envia `chunkIndex` consecutivos y solo despues continua con `complete`. Los metadatos de archivo se recalculan desde el fixture para evitar inconsistencias entre `NumeroChunks`, tamano y hash.

Para que el agente ejecute este flujo de punta a punta se deben aportar datos reales seguros en config, permitir mutaciones, declarar fixtures y definir una politica de cleanup controlada si aplica.
