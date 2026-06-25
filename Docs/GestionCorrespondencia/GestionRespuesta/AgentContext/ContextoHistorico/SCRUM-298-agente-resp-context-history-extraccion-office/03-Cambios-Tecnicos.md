# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Services` | `.../DocumentExtraction/Office` | `IRespuestaHistoricalOfficeTextExtractor` | Extrae texto Office controlado | archivo, extension, operacion, limites | texto o error funcional | Servicio |
| `MiApp.Services` | `.../DocumentExtraction/Office` | `IRespuestaHistoricalLegacyDocConverter` | Convierte `.doc` legacy con LibreOffice opt-in | path, operationId, artifact root | `.docx` temporal o error | Integracion local |
| `MiApp.Services` | `.../DocumentExtraction` | `RespuestaHistoricalDocumentExtractionService` | Invoca Office extractor para `.doc`, `.docx`, `.xlsx` | stableSourceId, opciones | estado terminal y fragmentos | Pipeline existente |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | `AddRespuestaHistoricalContext` | Registra opciones y servicios Office | IConfiguration | DI scoped | Composicion |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests` | Tests focales | Verifica `.docx`, `.doc` sin converter y DI | fixtures locales | PASS/FAIL | Pruebas |

## Configuracion

```json
{
  "ContextoHistorico": {
    "DocumentExtraction": {
      "Office": {
        "EnableDocxExtraction": true,
        "EnableXlsxExtraction": true,
        "EnableLegacyDocConversion": false,
        "LibreOfficeExecutablePath": "",
        "ArtifactsRoot": "",
        "ConversionTimeoutSeconds": 60,
        "MaxConvertedFileBytes": 10485760,
        "CleanupArtifacts": true
      }
    }
  }
}
```

## Persistencia

No se agregan tablas. Se reutilizan:

- `ra_context_history_document_index`
- `ra_context_history_document_fragment`
- `ra_context_history_context_events`
- `ra_context_history_index_operation`

## Seguridad

- No usa COM ni Interop.
- `.docx` se lee desde ZIP/XML.
- `.xlsx` se lee con ClosedXML y limites.
- `.doc` usa `ProcessStartInfo.ArgumentList`, `UseShellExecute=false` y timeout.
