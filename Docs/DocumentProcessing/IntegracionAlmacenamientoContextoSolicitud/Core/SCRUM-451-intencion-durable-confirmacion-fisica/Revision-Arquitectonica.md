# Revisión de implementación SCRUM-451

Alcance: fase 2 de la integración, sobre la API de almacenamiento existente y sus productores internos. Se inspeccionaron modelos, persistencia, admisión, coordinadores transaccional/físico, compensación, resolución de perfiles, confirmación, reconciliación, lectura OCR, hooks de mutación y composición DI. No se declara entrega del dispatcher de fase 3 ni activación productiva.

Commits satélite revisados: Models `4ad97d6fb33268c066fe70c773e78f7fe5f8af0a`, Repository `2b3a68bee01bea8b3adee04fe69aaf1a60245dae`, Services `2af14358512a8d60b2642ccc1d29e3e9164bae11`, API `906450307f101d3be7b3a1b86306679bec914230`. El commit funcional del coordinador es `c105c1fa0527e0076aa466c25788bfd3545f13c0`; el certificado final se vincula al HEAD que incluye la evidencia de cierre, con la excepción de su propio archivo de revisión permitida por el gate.

Decisiones revisadas:

- La intención se inserta mediante la conexión/transacción del documento. El repositorio no confirma, revierte ni dispone esos recursos externos. Los fallos antes del commit siguen la compensación/diagnóstico documental.
- Snapshot v2 en el campo LONGTEXT existente de SCRUM-450, sin tabla nueva, raíces absolutas ni configuración secreta. Admisión y manifiesto confirmado son conceptos separados. El verificador exige todos los archivos, hashes/tamaños, ausencia de temporales y XML propio; rechaza segmentos inseguros y reparse points.
- El cursor usa orden estable y parámetros reales del motor Dapper; la prueba inicial detectó la ausencia del bind y quedó corregida. Cada tick usa un scope nuevo y una página acotada. Repetir recuperación no duplica el manifiesto confirmado.
- Confirmación y cancelación usan estado/revisión y bloqueo de la fila. Fallo de cancelación impide destruir bytes todavía elegibles. Las excepciones secundarias se conservan separadas de la principal. Los tests de concurrencia usan InnoDB real.
- Se revalidan reemplazos PDF y borrados después de la mutación confirmada; se conserva historial. La guardia de lectura exige job vinculado al manifiesto vigente y verifica bytes/registro. La observación posterior no revierte el resultado de una mutación ya confirmada; una indisponibilidad impide servir texto cuya vigencia no se pueda probar.
- Reutilización del routing de `OcrDocumentProcessorAdapter` para perfiles PDF/image. La revisión detectó y corrigió una búsqueda incompatible por source_kind stored_document; el E2E final usa el perfil estándar PDF, no un tipo artificial necesario para guardar.
- El interruptor nuevo está deshabilitado por defecto y no se modificó appsettings. Los hosted workers siguen deshabilitados en los E2E de almacenamiento. La ejecución OCR adicional de 10050 fue una solicitud explícita independiente, con resultado low_quality; no se convierte en aprobación de calidad ni prueba del dispatcher automático.

Evidencia de errores conforme a [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md):

| ID | Comportamiento observado |
| --- | --- |
| ERR-01 | HTTP serializado conserva código y UserMessage del catálogo, significado de message, requestId y resolución HTTP existentes |
| ERR-02 | Metadata aditiva conserva Stage/Operation y publica causa controlada conocida con detalle; desconocida o resultado fallido sin excepción dejan TechnicalCode/TechnicalDetail null |
| ERR-03 | Pruebas del store ejercitan QueryResult fallido sin Cause; rollback/admisión y compensación verifican causa principal y estado secundario sin sustituirla |
| ERR-04 | Proyección por whitelist y sanitización antes de truncar; los tests Production detectan SQL, password, Bearer, rutas y sentinel si se filtran a HTTP o al logger capturado |
| ERR-05 | HTTP/log comparten requestId; se afirman usuarioId, stage, operation, errorCode, metaStatus y durationMs observable |
| ERR-06 | API/controller/use case/serializador reales se ejecutan en WebApplicationFactory con entorno Production, sin depender de consola o página de Development |
| ERR-07 | DTO de almacenamiento sin cambios; consumidor React inspeccionado y 21 pruebas aprobadas. Regresiones de almacenamiento/reemplazo/borrado y E2E mantienen HTTP 200 del guardado |
| ERR-08 | TRX final HTTP 5/5; suite focal 210/210 y posterior a la corrección de perfiles 169/169, ambas sin fallos ni omitidas. Son conjuntos solapados. MySQL y filesystem reales, E2E real y evidencia por hashes complementan los tests de fallo HTTP |

Las aserciones HTTP fueron reforzadas después de la suite 210 para exigir detalle conocido/null desconocido y todos los campos de correlación del logger; `scrum451-http-final.trx` y la suite posterior de perfiles contienen esa versión. La prueba del fallo de copia usa el escritor real y otra instancia/conexión para reanudar; no demuestra corte de energía ni terminación forzada del sistema operativo. Los límites de Office, reextracción automática y carga representativa están explícitos en la matriz de mutaciones y en operación.

La reconstrucción completa y la publicación se acreditan por sus informes y gates vigentes. La ausencia de hallazgos de implementación no autoriza saltar dependencias, CI o merge. El archivo `architecture-review.json` contiene el resultado final y las referencias verificadas por SHA-256.
