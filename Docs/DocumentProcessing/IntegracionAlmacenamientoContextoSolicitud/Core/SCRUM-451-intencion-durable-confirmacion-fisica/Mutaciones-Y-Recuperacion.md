# Mutaciones, recuperación y límites comprobados

La admisión y confirmación de SCRUM-451 se complementan con una revalidación de versiones después de mutaciones confirmadas. El servicio compara el conjunto físico con el snapshot durable; si el contenido cambió o desapareció el registro documental, intenta marcar esa intención como `obsolete` mediante estado y revisión esperados. Un cambio concurrente de revisión impide sobrescribir el estado nuevo. No se borran manifiestos ni vínculos históricos.

| Ruta inspeccionada | Punto compartido | Tratamiento |
| --- | --- | --- |
| Reemplazo completo de PDF (`IReemplazoPdfService`) | `ReemplazoPdfStorageReplacementExecutor.ExecuteAsync` | Revalida después de sobrescribir el archivo y antes de la verificación final/auditoría; compara el conjunto completo, incluidos acompañantes |
| Reemplazo de páginas anotadas (`IReemplazoPaginasPdfAnotadasService`) | Mismo ejecutor físico | Hereda la misma revalidación; no se añade otro camino de escritura |
| Borrado documental | `StorageDeleteTransactionCoordinator.ExecuteAsync` | Revalida después de commit documental y workflow, antes de devolver resultado; el registro ausente invalida la intención |
| Editor HTML (`ServiceGuardaEditorDocument`, `ServiceFullSaveEditorDocument`) | Repositorios editor, tablas propias | Guarda HTML/contexto; su DocumentId no se trata como ID de gabinete. No modifica el conjunto físico de un documento admitido y no se inventa una identidad de almacenamiento |
| Imágenes del editor (`ServiceGuardaEditorImage`) | Repositorio de imágenes editor | Persiste bytes en su tabla propia; no sobrescribe los archivos del gabinete |
| Alta o nuevo almacenamiento de una salida del editor | Flujo de almacenamiento existente | Se rige por la admisión/confirmación inicial cuando realmente crea un documento de gabinete |
| Escrituras externas, fallo durante copia o vías sin hook fiable | Guardia compartida de `DocumentProcessingOcrTextReadService` | Para documentos admitidos, exige vínculo al manifiesto vigente y revalida registro y archivos; ante cambio, falta o imposibilidad de verificación, no entrega texto como vigente |

La observación posterior a la mutación no convierte un reemplazo o borrado ya confirmado en error HTTP. Si la revalidación falla, registra `STORAGE_PROCESSING_REVALIDATION_PENDING` sin excepción ni detalle del proveedor. La guardia de lectura sigue rechazando contenido cuya vigencia no pueda probar. El interruptor deshabilitado evita las consultas nuevas en ambos hooks. No se activa OCR ni se crea automáticamente una intención de reemplazo o un job; el despacho sigue en fase 3.

Pruebas de integración en `StorageProcessingRecoveryMySqlTests.cs`, con bases MySQL temporales del fixture SCRUM-450 y archivos reales:

- El `StorageFileWriter` real copia el primer archivo y falla al faltar el segundo. Otra instancia del servicio/repository, con conexiones nuevas, encuentra la intención persistida. No confirma mientras falta el acompañante; después de completar el conjunto y XML propio, confirma una vez y conserva un solo manifiesto ante reintento.
- La ausencia de XML propio bloquea confirmación. Un XML de índice de expediente derivado no es requisito del conjunto binario; el caso completa sin ese índice. La señal de error del índice se cubre separadamente por las pruebas existentes de fase física.
- El ejecutor real de reemplazo, con filesystem y repositorios de intención/manifiesto reales, invalida la versión cambiada. El texto del job anterior deja de ser vigente y conserva su vínculo histórico. Una nueva admisión con bytes diferentes confirma otro manifiesto; después del borrado del registro, queda obsoleta también.
- Cancelación y recuperación concurrentes nunca dejan la intención cancelada como ready; no se crea ningún job OCR.
- La prueba del coordinador de borrado comprueba que la observación ocurra después de `Commit`, conservando su resultado exitoso. Es una prueba de orden de llamadas; el cambio de estado se prueba por separado con persistencia real.

Estas pruebas reproducen una interrupción de copia y reconstruyen servicios/conexiones, sin matar un proceso del sistema operativo ni simular un corte eléctrico del servidor MySQL. No se presenta esa cobertura como prueba de hardware. Tampoco se afirma invalidación universal de Office ni versionado automático de mutaciones ajenas al inventario. Las lecturas cubiertas pertenecen al contrato OCR interno existente.
