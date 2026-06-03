# SCRUM-249 Documentacion Tecnica

## Resumen

SCRUM-249 implementa una API para reemplazar paginas especificas de un PDF almacenado usando PDFs temporales anotados. El reemplazo completo existente se mantiene compatible y no cambia su contrato.

Endpoint nuevo:

```text
POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas
```

## Repositorios impactados

| Repo | Cambio |
|---|---|
| `DocuArchi.Api` | Nuevo endpoint en `ReemplazoPdfController` y registros DI en `Program.cs`. |
| `MiApp.DTOs` | Nuevos DTOs request/response para reemplazo de paginas anotadas. |
| `MiApp.Services` | Nuevo servicio de negocio y procesador PDF con iText/iText7. |
| `DocuArchiCore` | OpenSpec, pruebas focales y documentacion tecnica. |

## Arquitectura

El controller resuelve `defaulalias`, usuario, login e IP con los mismos patrones del endpoint de reemplazo completo. Luego delega a `IReemplazoPaginasPdfAnotadasService`.

El servicio de negocio:

1. Valida request, gabinete, documento, usuario y firma electronica.
2. Valida temporales completados con `IStorageLargeUploadService`.
3. Resuelve rutas temporales con `IStorageUploadPathResolver`.
4. Verifica contencion dentro del root temporal, extension `.pdf` y hash SHA-256 opcional.
5. Usa `IPdfPageReplacementService` para generar un PDF preparado.
6. Crea respaldo, reemplaza archivo final, verifica hash final y registra `logdocuarchi`.
7. Usa bloqueo logico por `{NombreGabinete}:{IdDocumento}` para evitar reemplazos concurrentes del mismo documento.

Hallazgo E2E de concurrencia y correccion aplicada:

- Dos requests paralelos a documentos distintos pasaron y registraron auditoria independiente.
- Dos requests paralelos al mismo documento expusieron una colision de respaldo cuando ambos intentaron usar `replacement-versions/{gabinete}/{idDocumento}/{yyyyMMddHHmmss}/{archivo}` en el mismo segundo.
- Correccion aplicada: la ruta de respaldo ahora usa `replacement-versions/{gabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivo}` mediante `ReplacementBackupPathBuilder`, compartido por reemplazo completo y reemplazo de paginas anotadas.

Limpieza de temporales:

- Despues de un reemplazo exitoso, el backend elimina los `usr_*` consumidos por el request.
- El PDF preparado bajo `replacement-prepared/{gabinete}/{idDocumento}/{requestId}` se elimina despues de auditoria exitosa.
- `StorageUploadCleanupHostedService` ejecuta limpieza periodica por `StorageUpload:TtlMinutes` para uploads abandonados.
- La limpieza periodica solo borra sesiones `usr_*` y PDFs preparados expirados. No borra `replacement-versions`.

Documentos complementarios:

- Requerimientos: `SCRUM-249-Requerimientos-Tecnicos.md`
- Implementacion end-to-end: `SCRUM-249-Implementacion-Detallada.md`
- Integracion frontend: `SCRUM-249-Integracion-Frontend-Reemplazo-Paginas-PDF-Anotadas.md`
- Diagramas separados: carpeta `diagramas/`

## Contrato API

Request minimo:

```json
{
  "nombreGabinete": "contabil",
  "idDocumento": 10,
  "rutaTemporalId": "usr_10_abc",
  "paginas": [
    {
      "pageNumber": 2,
      "rutaTemporalId": "usr_10_page2",
      "archivoTemporalId": "page-2.pdf",
      "contentType": "application/pdf",
      "hashSha256Esperado": null
    },
    {
      "pageNumber": 5,
      "rutaTemporalId": "usr_10_page5",
      "archivoTemporalId": "page-5.pdf",
      "contentType": "application/pdf",
      "hashSha256Esperado": null
    }
  ],
  "motivo": "ajuste grafo PDF",
  "descOp": "AGREGA GRAFO PDF"
}
```

Response:

```text
AppResponses<ReemplazarPaginasPdfAnotadasResponse?>
```

Incluye documento, gabinete, paginas reemplazadas, ruta final, ruta de respaldo, hashes, tamanos y `requestId`.

### Validacion anti-desfase

Para validar que el PDF anotado por el frontend corresponde a la misma pagina que el backend va a reemplazar, el endpoint soporta metadata anti-desfase opcional:

- `SourceDocumentHashSha256` del PDF original que visualizo el frontend.
- `SourceDocumentVersion` como campo reservado para clientes con version/ETag; la validacion actual usa hash SHA-256.
- Por pagina: `SourcePageWidth`, `SourcePageHeight`, `SourcePageRotation`.
- Opcional por pagina: `SourcePageFingerprintSha256`.

El backend compara esos valores contra el PDF fisico actual antes de preparar el reemplazo. Si el documento fue modificado entre la visualizacion y el reemplazo, o si la geometria de pagina no coincide, retorna validacion y no crea respaldo ni reemplaza archivo.

No se define comparacion pixel a pixel como regla base porque distintos motores de render, DPI y antialiasing pueden producir diferencias visuales irrelevantes. La validacion por hash/version y metadata/fingerprint es mas estable para el flujo de grafo/anotacion.

## Procesamiento PDF

La implementacion usa iText/iText7 para abrir PDFs reales, contar paginas y copiar paginas hacia un documento preparado.

Paquetes:

| Paquete | Version |
|---|---|
| `itext` | `9.6.0` |
| `itext.bouncy-castle-adapter` | `9.6.0` |

Decision tecnica:

- El endpoint actual de reemplazo completo no procesa paginas PDF; reemplaza el archivo completo.
- SCRUM-249 si requiere manipulacion real de paginas.
- Por esa razon se agrego iText/iText7 al proyecto que implementa el procesamiento.
- No se usa QuestPDF para importar/copiar paginas.
- No se rasterizan paginas.
- No se manipulan bytes PDF con strings o regex.
- Si el PDF original esta protegido, `OriginalPdfPassword` se usa solo en memoria con `ReaderProperties.SetPassword`.
- Si `OriginalPdfPassword` llega valido, el PDF preparado/final se escribe cifrado con `WriterProperties.SetStandardEncryption` usando esa misma clave transitoria.
- Cada pagina reemplazada conserva el tamaño/orientacion de la pagina original; el contenido anotado se ajusta dentro de esa caja aunque el temporal tenga otro tamaño.

Restriccion funcional:

- Cada PDF temporal anotado debe contener exactamente una pagina.
- El upload temporal publico actual crea un `RutaTemporalId` por archivo. Para soportar reemplazo multipagina atomico desde UI sin refactorizar ese store, cada item de `Paginas` lleva su propio `RutaTemporalId`; el campo raiz se conserva como fallback compatible.
- `OriginalPdfPassword` no aplica a temporales y no se persiste.
- El re-cifrado conserva la proteccion funcional por password, pero no garantiza conservar byte a byte el diccionario de cifrado, owner password ni permisos exactos originales.

## Auditoria

`DescOp` por defecto:

```text
AGREGA GRAFO PDF
```

`logdocuarchi.CAMPOS` registra:

- modo `REEMPLAZO_PAGINAS_PDF_ANOTADAS`
- paginas reemplazadas
- ids temporales
- ruta preparada
- ruta de respaldo
- hashes anterior y nuevo
- tamanos
- total de paginas
- `requestId`
- `passwordOriginalSuministrado` como booleano, nunca el valor de la contrasena.
- `pdfFinalReencriptado` como booleano, nunca el valor de la contrasena.

Si ocurre falla de auditoria despues del reemplazo fisico, el servicio registra log critico con fase y `requestId`.

## Seguridad

Controles implementados:

- `defaulalias` obligatorio.
- Usuario actual obligatorio.
- Documento firmado bloqueado.
- Ruta temporal contenida dentro del root permitido.
- Extension `.pdf` obligatoria.
- Hash SHA-256 opcional.
- Paginas mayores a cero, sin duplicados y dentro del rango del PDF original.
- Anti-desfase: hash del PDF renderizado y metadata/fingerprint de pagina contra el PDF fisico actual cuando esos valores llegan en el request.
- No se registran bytes PDF, credenciales, tokens ni contenido del documento.
- No se registra ni persiste `OriginalPdfPassword`; si falta o es invalido para un PDF protegido, se devuelve validacion en `originalPdfPassword`.
- `logdocuarchi.CAMPOS` conserva JSON tecnico e incluye `resumenUsuario` y `xmlResumen` como representaciones derivadas para soporte.

## Pruebas

Comando focal ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "PdfPageReplacementServiceTests|ReemplazoPdfControllerTests" --no-restore
```

Resultado:

```text
16 passed, 0 failed, 0 skipped
```

Cobertura agregada:

- Controller: exito, alias faltante, usuario invalido y falla de servicio.
- PDF: una pagina, multiples paginas, paginas no modificadas, fuera de rango, duplicados, PDF corrupto, PDF temporal multipagina, portrait y landscape, conservacion de tamaño/orientacion original y re-cifrado de salida con password transitorio.

## E2E

La evidencia E2E real debe ejecutarse con:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target reemplazopdf --allow-mutations
```

Estado actual:

```text
blocked/skipped
```

Motivo:

- Falta URL de API activa.
- Faltan credenciales E2E.
- Falta fixture de documento PDF real no firmado en storage/BD.
- Faltan fixtures de PDFs anotados de una pagina para upload temporal.

Cuando existan esos datos, la evidencia debe guardarse en esta carpeta o en el path de reportes SCRUM-249.

## Validacion OpenSpec

Comando ejecutado:

```powershell
openspec.cmd validate scrum-249-implementacion-api-actualiza-paginas-pdf
```

Resultado:

```text
Change 'scrum-249-implementacion-api-actualiza-paginas-pdf' is valid
```

Nota: el comando reporto falla de flush de PostHog por red, pero termino con exit code 0 y la validacion del cambio fue correcta.
