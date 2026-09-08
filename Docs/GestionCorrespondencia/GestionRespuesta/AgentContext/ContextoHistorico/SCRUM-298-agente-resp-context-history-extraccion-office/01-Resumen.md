# SCRUM-298 - Extraccion Office Contexto Historico

## Objetivo

Extender el pipeline de extraccion documental historica para que documentos Office comunes aporten contexto real al agente sin cambiar el endpoint administrativo existente.

## Alcance

- `.docx`: extraccion textual directa leyendo XML interno del paquete Office.
- `.xlsx`: extraccion textual de valores de celdas con ClosedXML existente.
- `.doc`: conversion temporal opcional via LibreOffice/soffice headless cuando este explicitamente configurado.
- Estados terminales existentes: `ready`, `pending_ocr`, `unsupported`, `failed`, `skipped`, `skipped_duplicate`.
- Limpieza de fragmentos cuando el documento no termina `ready`.

## Fuera De Alcance

- OCR real.
- Instalacion de LibreOffice desde codigo.
- Microsoft Office Interop, COM, macros, links externos u objetos embebidos.
- Cambios de contrato HTTP del agente o de `extraer-documentos`.
- Nuevas tablas.

## Repos Impactados

| Repo | Alcance |
|---|---|
| `MiApp.Services` | Lector Office, conversor LibreOffice configurable y conexion con extractor existente. |
| `DocuArchi.Api` | Registro DI y opciones `ContextoHistorico:DocumentExtraction:Office`. |
| `DocuArchiCore` | Tests focales, OpenSpec y documentacion tecnica. |

## Validacion

- `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`: PASS.
- `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalDocumentExtractionServiceTests|RespuestaHistoricalContextDependencyInjectionTests"`: PASS, 7/7.
