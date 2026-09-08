# Cambios tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactModels.cs` | Modelos internos | Tipar artefactos, PDF/A, retencion y manifiesto | Datos del job, paths internos, perfil | Objetos internos | Servicio interno |
| `MiApp.Services` | `Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactServices.cs` | Servicios | Registrar artefactos, validar PDF/A basico, resolver delivery y retencion | Requests internos | Resultados internos | Servicio interno |
| `MiApp.Repository` | `Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs` | Repository | Listar artefactos por job | `ocrJobId`, `defaultDbAlias` | `IReadOnlyList<OcrArtifact>` | Persistencia |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registrar interfaces OCR de artefactos | `IServiceCollection` | Servicios scoped | Composicion |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/OcrArtifactServicesTests.cs` | Tests | Cubrir politicas, retencion y registro de artefacto | Datos en memoria y archivo temporal | Tests xUnit | Pruebas focales |
| `DocuArchiCore` | `Tools/e2e-agent/test/scrum305OcrArtifacts.e2e.test.js` | E2E | Validar codigo real, DI, repositorio, tests focales y evidencia PDF/A | Repo local | Test Node | E2E tecnico |

## Repository

Nombre: `IOcrArtifactRepository.ListByJobAsync`

Ruta: `MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs`

Firma:

```csharp
Task<IReadOnlyList<OcrArtifact>> ListByJobAsync(long ocrJobId, string defaultDbAlias);
```

Tabla: `ra_ocr_artifact`

Columnas leidas: `id`, `ocr_job_id`, `artifact_type`, `artifact_path`, `artifact_hash`, `size_bytes`, `mime_type`, `retention_policy`, `created_at`.

Filtro: `ocr_job_id = @ocrJobId`.

Orden: `created_at ASC`, `id ASC`.

Mecanismo obligatorio: `DapperCrudEngine + QueryOptions`.

## Servicios

Los servicios viven en `MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/` para no mezclar responsabilidades con configuracion, motor OCR, Office ni worker.

No se agrega SQL en services. No se agrega controller. No se modifica `Program.cs`.
