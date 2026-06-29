# SCRUM-300 - Servicio OCR Modelo DTOs

## Objetivo

Implementar la base auditable `ra_ocr_*` para configuracion OCR interna, modelos de persistencia, DTOs internos, repositorios y resolver de configuracion con fallback a `RespuestaHistoricalOcrOptions`.

## Alcance

- Tablas `ra_ocr_engine_config`, `ra_ocr_profile_config`, `ra_ocr_job` y `ra_ocr_artifact`.
- Resolver interno `IOcrConfigurationResolver`.
- Repositorios `IOcrConfigurationRepository`, `IOcrJobRepository` e `IOcrArtifactRepository`.
- DTOs internos para resolver configuracion y preparar jobs.
- DI modular en `RespuestaHistoricalContextServiceCollectionExtensions`.

## Fuera De Alcance

- No se crea API publica OCR.
- No se ejecuta OCR real.
- No se modifica Office Extraction.
- No se reemplazan paths de binarios en appsettings/env como unica fuente segura.

## Repos Impactados

| Repo | Cambio |
|---|---|
| `MiApp.Models` | Modelos de persistencia OCR. |
| `MiApp.DTOs` | DTOs internos de resolucion/configuracion. |
| `MiApp.Repository` | Repositorios DapperCrudEngine + QueryOptions. |
| `MiApp.Services` | Resolver y snapshot auditable. |
| `DocuArchi.Api` | DI modular. |
| `DocuArchiCore` | Tests, OpenSpec, SQL y documentacion. |

## Ruta SQL

- `Docs/DocumentProcessing/Ocr/Core/SCRUM-300-servicio-ocr-modelo-dtos/Sql/001-ra-ocr-configuracion.sql`
- `Docs/DocumentProcessing/Ocr/Core/SCRUM-300-servicio-ocr-modelo-dtos/Sql/rollback-001-ra-ocr-configuracion.sql`
