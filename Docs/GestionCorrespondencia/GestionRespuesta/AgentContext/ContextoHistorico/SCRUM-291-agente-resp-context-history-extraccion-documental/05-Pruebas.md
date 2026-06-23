# Pruebas

## Validaciones Ejecutadas

| Comando | Resultado | Observaciones |
|---|---|---|
| `dotnet build MiApp.Services.csproj --no-restore` | Exitoso | Compila `MiApp.Services` y dependencias. Permanecen warnings existentes del repositorio. |
| `dotnet test TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter RespuestaHistoricalDocumentExtractionServiceTests` | Exitoso | 3 pruebas superadas. Permanecen warnings existentes del proyecto de pruebas. |

## Cobertura Agregada

| Prueba | Escenario | Resultado esperado |
|---|---|---|
| `RunBatchAsync_CuandoForceNoTieneReason_RetornaErrorSinLeerIndice` | `force=true` sin `Reason`. | Respuesta fallida con `CTX_HIST_DOC_REASON_REQUIRED` y sin leer indice. |
| `RunBatchAsync_ExtraeTxtYActualizaIndiceSinExponerRuta` | TXT real en carpeta legacy. | Estado `ready`, hash calculado, 3 fragmentos, actualizacion del indice y eventos sin path fisico en respuesta. |
| `RunBatchAsync_CuandoArchivoEsImagen_DejaPendienteOcr` | TIF real en carpeta legacy. | Estado `pending_ocr`, sin insertar fragmentos. |

## Riesgos Residuales

- La lectura PDF depende de iText ya referenciado por el repo; se recomienda agregar fixture PDF real cuando exista un archivo de prueba estable.
- OCR queda fuera de alcance y debe implementarse como tarea separada.
- La limpieza/reemplazo transaccional de fragmentos previos queda limitada: para evitar duplicados, el servicio inserta fragmentos solo cuando `fragment_count` previo es cero y `Force=false`.

