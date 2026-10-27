# Operación, rollback y límites

Configuración nueva: `DocumentProcessing:StorageIntegration:Enabled` false por defecto, `BaseScopes` alias a ámbito estable, `ReconciliationBatchSize` entre 1 y 1000. No se cambió appsettings ni se activó OCR. Sin Enabled, el nuevo recorrido de almacenamiento no consulta políticas ni calcula hashes.

Antes de habilitar: esquema SCRUM-450 instalado, scope inequívoco por base, gabinete canónico, políticas/perfil/motor activos coherentes, permisos/DI y pruebas de esta fase aprobados. La política deshabilitada no crea intención/job y registra decisión en logs; esa decisión no se persiste en una tabla documental nueva. Una consulta fallida cuando la integración está habilitada no se trata como política deshabilitada silenciosamente.

El hosted existente solo reconcilia cuando el worker OCR está habilitado y tiene alias. Worker detenido no impide guardar: pendientes duran hasta reanudar o invocar reconciliador. No se implementa despacho nuevo en fase 2. Cursor en memoria se reinicia a 0 al reiniciar host, con repetición idempotente; cada tick limita una página.

Rollback operativo: deshabilitar nuevas admisiones antes de retirar código; preservar tablas, intenciones y evidencia histórica. No ejecutar el rollback SQL de SCRUM-450 con datos de esta fase. Deshabilitar el interruptor también desactiva la guardia nueva de lectura; ese rollback recupera comportamiento anterior y no acredita protección de vigencia para documentos admitidos. Antes de un rollback con datos, definir continuidad de lectura/reconciliación en operación.

Mutaciones: `ReemplazoPdfStorageReplacementExecutor` revalida después de la copia, y `StorageDeleteTransactionCoordinator` después del commit. Los hooks invalidan el conjunto cambiado o el registro borrado mediante revisión esperada. El editor HTML y sus imágenes persisten en tablas propias y no se confunden con identidad de gabinete. La guardia OCR exige vínculo al manifiesto vigente y prueba del conjunto; no genera automáticamente una intención de reemplazo. Véase [matriz y pruebas](Mutaciones-Y-Recuperacion.md). No se afirma invalidación universal de Office ni procesamiento automático de reemplazos.

La confirmación valida XML propio por existencia y el conjunto binario por hashes/tamaños. Las pruebas separan ausencia del XML propio de ausencia/fallo del índice derivado. No se añade un validador semántico universal de XML ni se cambia su contrato existente.

La activación productiva, el benchmark representativo y el despacho OCR automático pertenecen a decisiones/fases posteriores. La publicación de esta fase exige revisión y reconstrucción vigentes. El E2E usa un PDF pequeño y no acredita capacidad bajo carga; la recuperación probada reconstruye servicios/conexiones después de un fallo real del escritor, sin matar el proceso del sistema operativo ni cortar energía a MySQL.
