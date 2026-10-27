# Resumen

Conectar almacenamiento documental con intención durable y manifiesto confirmado, reutilizando SCRUM-450 y los motores existentes. No se crea ni ejecuta un job OCR desde HTTP; el despacho de extracción corresponde a la fase posterior.

Implementado en el checkout: interruptor deshabilitado por defecto, preparación fuera de transacción, admisión en conexión/transacción documental, confirmación verificada, recuperación por cursor en el hosted OCR existente, cancelación antes de compensación, diagnóstico público seguro y guardia de lectura OCR vigente.

Verificado con MySQL real aislado, escritor y archivos reales, recuperación con instancias/conexiones nuevas, reemplazo físico, invalidación de borrado, HTTP Production con inyección de fallos y regresión del consumidor React. Se reutilizó el E2E SCRUM-267/SCRUM-250 con login real, MySQL y PDF físico; véase [evidencia viva](E2E-Almacenamiento-Real.md). [Mutaciones y recuperación](Mutaciones-Y-Recuperacion.md) identifica cobertura y límites. La verificación funcional focal pasó 210/210; aprobación arquitectónica y reconstrucción final se registran por separado. No se activa procesamiento productivo ni se acredita un benchmark de rendimiento.
