# Pruebas

## Unitarias/Focales

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DocumentProcessingOcrTextReadServiceTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~OcrArtifactServicesTests"
```

Resultado: 21 pruebas superadas, 0 fallidas, 0 omitidas.

Cobertura:

| Prueba | Escenario | Datos |
|---|---|---|
| `GetFullTextAsync_LeePlainTextDesdeRutaPortable` | Lee archivo fisico `plain_text.txt`. | Root temporal + `relative_path`. |
| `GetFullTextAsync_SinPlainText_RetornaErrorControlado` | Falta artefacto canonico. | Job OCR sin artifact. |
| `GetFullTextAsync_RelativePathEscape_RetornaErrorControlado` | Bloquea traversal. | `../escape/plain_text.txt`. |
| `GetChunksAsync_PaginaOrdenadaPorChunkIndex` | Retorna pagina ordenada. | Chunks desordenados 2,0,1. |
| `GetChunksAsync_ValidaPaginaYTamano` | Valida page y pageSize. | `page=0`, `pageSize=201`. |
| `ReconstructTextFromChunksAsync_ReconstruyeSinDuplicarOverlap` | Reconstruye sin duplicar overlap. | `0123456789` + `89ABCDE`. |
| `ReconstructTextFromChunksAsync_DetectaHuecoDeIndice` | Detecta huecos. | Indices 0 y 2. |
| `OcrDependencyInjectionTests` | DI modular. | `AddDocumentProcessing`, `AddRespuestaHistoricalContext`. |

## E2E

Comando obligatorio:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum308DocumentProcessingOcrTextRead.e2e.test.js
```

Resultado ejecutado: 1 prueba superada, 0 fallidas, 0 omitidas.

Escenario E2E:

1. Ejecuta pruebas .NET reales del servicio interno contra archivo fisico temporal.
2. Valida que el repositorio use `DapperCrudEngine + QueryOptions`, `Limit` y `Offset`.
3. Valida que no exista `GROUP_CONCAT`.
4. Valida que no se haya creado API OCR publica.
5. Escribe evidencia en `Tools/e2e-agent/reports/scrum-308-ocr-text-read/summary.json`.

Pruebas no ejecutadas: ninguna para la fase focal documentada.
