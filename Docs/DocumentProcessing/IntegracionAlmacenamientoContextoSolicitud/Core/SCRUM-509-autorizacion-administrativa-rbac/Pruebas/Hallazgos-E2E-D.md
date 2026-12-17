# Limitaciones observadas en E2E-D y delimitación de alcance — SCRUM-509

Fecha: 2026-12-17. El E2E-A ya está aprobado: [6 escenarios, 98 HTTP y restauración](../Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md). Este documento conserva hallazgos reales del entorno y del contrato existente. Ampliar el backfill queda fuera de SCRUM-509 por aclaración expresa del usuario.

## Datos y dependencias observados

| Comprobación real | Resultado |
| --- | --- |
| CORRESPO | 1.691 documentos; IDs 6982 a 10079. |
| Originales 10075/10076 | Cada PDF tiene 861 páginas y 869.209.903 bytes. Quedan excluidos del ensayo pequeño. |
| Originales 10077/10078/10079 | Una página cada uno; PDF y XML presentes. Se conservaron tamaño y SHA256 sin modificar archivos. |
| Procedencia | 10075 contiene un marcador de prueba en sus metadatos; 10077 figura como WF-01 en una consulta histórica de SCRUM-503. La presencia de archivos y la ausencia de marcadores en los otros PDFs no certifican por sí solas origen de negocio. |
| Intenciones de esos cinco IDs | Cero. |
| Intenciones almacenadas | Cinco, todas de scopes históricos scrum451-e2e, para otros documentos. No se presentan como datos de negocio. |
| Operaciones administrativas durables | Falta ra_docproc_storage_admin_operation, cuyo DDL canónico pertenece a SCRUM-453. Su instalación requiere alcance separado; el E2E-A autorizado excluye DDL. |
| Motores | OcrMyPdfLocal y TesseractLocal activos; perfiles PDF/imagen presentes. No se ejecutaron proveedores sobre los originales durante este preflight. |

[Consultas y resultados actuales](../Evidencias/Preflight/E2ED-20261217/diagnostico.json), [archivos originales y hashes](../Evidencias/Preflight/E2ED-20261217/archivos-originales.json), [metadatos de candidatos](../Evidencias/Preflight/E2ED-20261217/candidatos.json) y [perfiles/jobs](../Evidencias/Preflight/E2ED-20261217/motores-perfiles-y-jobs.json). Las rutas físicas y configuración privada no se publican.

## El contrato actual no selecciona un intervalo de documentos

`StartStorageProcessingBackfillRequestDto` expone gabinete, idempotencyKey y batchSize. No expone límites inicial/final ni una lista de IDs. El atributo de deserialización rechaza miembros no declarados.

`StorageProcessingBackfillRepository.RegistrarBackfillEnTransaccionAsync` obtiene `MaximumDocumentId`, fija `UpperDocumentId` y crea un checkpoint inicial sin un límite inferior solicitado. `StorageProcessingStore.DocumentPage` consulta IDs mayores al checkpoint y menores o iguales al máximo, ordenados y paginados. Por tanto, batchSize=1 significa una fila por página; el recorrido sigue incluyendo el gabinete completo.

Fuentes efectivamente inspeccionadas, conservadas con SHA256:

- [DTO](../Evidencias/Preflight/E2ED-20261217/Fuentes/StorageProcessingOperationDtos.cs.txt), clase StartStorageProcessingBackfillRequestDto.
- [Registro de backfill](../Evidencias/Preflight/E2ED-20261217/Fuentes/StorageProcessingBackfillRepository.cs.txt), RegistrarBackfillEnTransaccionAsync.
- [Máximo y paginación](../Evidencias/Preflight/E2ED-20261217/Fuentes/StorageProcessingStore.cs.txt), MaximumDocumentId/DocumentPage.

El plan de SCRUM-509 exige un máximo de cinco IDs autorizados, no fabricar estados y conservar el contrato existente. Iniciar el backfill actual podría admitir los 1.691 documentos, incluidos los dos PDF grandes. No se lanzó ese comando ni se modificaron checkpoints mediante SQL para simular un intervalo.

## Delimitación confirmada

Aclaración del usuario: ampliar/acotar el contrato de backfill no forma parte de SCRUM-509. La propuesta de exigir una tarea Jira de backfill acotado como dependencia de este ticket queda retirada. Se valida la migración de permisos con el contrato existente; las limitaciones del entorno y los casos no aptos se registran con su resultado real, sin convertirlos en funcionalidades nuevas ni declararlos aprobados.

La selección limitada era una condición operativa del ensayo propuesto, no una funcionalidad solicitada para esta implementación. La ausencia de un selector se conserva como dato del contrato vigente; no se exige añadirlo para avanzar SCRUM-509.

La tabla de SCRUM-453 ausente y la falta de intenciones aptas siguen siendo condiciones reales de determinados casos de procesamiento. Se registran por caso y deben evaluarse al revisar la aceptación, preservando la separación entre las pruebas ya ejecutadas y las no ejecutadas. Esta rectificación no acredita extracción, retry, backfill ni resume sobre documentos de negocio.
## Resultados existentes posteriores a la prueba — 2026-12-17

E2E-D de PROTOCOLO ejecutado: política/pausa, backfill/replay/reinicio/resume, timeout nativo/retry y lectura ready/ACL sobre 5009. El backfill completó el recorrido con uno procesado y tres fallos de formato en conjuntos .00000. Es una limitación del preparador existente, fuera de la migración de permisos; no se amplía el contrato ni se crea una dependencia Jira. La evidencia registra el resultado parcial por documento, sin afirmar extracción de los cuatro.

El worker OCR selecciona trabajos por alias DA. La ventana autorizada y los controles de colas evitaron trabajar sobre filas ajenas: las huellas agregadas de las 29 tablas previas coincidieron. Este resultado no transforma la selección por alias en aislamiento permanente por scope. La tabla creada por el usuario conserva TABLE_COMMENT vacío, documentado sin ALTER. La política propia fue restaurada y los derivados/auditorías se conservaron.
