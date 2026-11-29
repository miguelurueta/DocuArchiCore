# Correcciones observadas en ejecución

| Hallazgo | Corrección | Verificación final |
|---|---|---|
| El dispatcher persiste ocr/office; la consulta solo reconocía OCR/OFFICE | Normalizar exclusivamente la selección de tablas fijas, sin aceptar SQL del cliente | SQL con valores de CreateAsync y E2E de texto/búsqueda en los tres formatos |
| Retry de una intención completada devolvía conflicto de revisión aun con revisión actual | Separar revisión/lease incompatibles de estado no recuperable | SQL específico y409 STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE por HTTP real |
| Retry aceptado volvía a ready, pero el enlace exige dispatched y lease vigente | Al adquirir trabajo con jobs confirmados, recuperar dispatched mediante las transiciones existentes; conservar fence, IDs e historial | SQL registra el enlace bajo el claim recuperado; E2E obtiene timeout real y el mismo hijo termina ready en intento2 sin cambiar snapshot |
| El sandbox bloqueaba CIM del helper de fallo | Ejecutar con autorización para consultar solo el hijo del host de prueba | Suspensión acotada y recuperación reales; bases/almacenamiento propios eliminados |
| El runner solicitaba resume con su gate aún apagado | Activar el host antes de la reanudación efectiva; conservar la variante que permanece pausada | Checkpoint con skippedCount=1 tras reinicio; backfill terminado sin jobs duplicados |

Los resultados anteriores de diagnóstico permanecen locales bajo .tmp/scrum453. El resultado vigente es [E2E/resultado.json](E2E/resultado.json); los fallos previos no se presentan como aprobaciones del código anterior.
