# SCRUM-493 — Anexar expediente y relacionar radicados

Estado: esquema real, checkouts aislados, compilación development y baseline HTTP completados; 10 de 42 tareas. Contexto interno y lecturas de acciones implementados en checkouts aislados; escrituras y aceptación final pendientes.

El cambio corregirá los dos POST existentes de Consulta Previa para adoptar la resolución compartida de [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md), complementando las lecturas de [SCRUM-492](../SCRUM-492-consultas-consulta-previa/01-Resumen.md). La documentación de acciones original se conserva en [el prompt de Consulta Previa](../../ConsultaPrevia/PROMPT-BE-06-ANEXAR-EXPEDIENTE-RELACIONAR-RADICADOS.md).

Rutas: `POST /api/radicacion/consulta-previa/anexar-expediente` y `POST /api/radicacion/consulta-previa/relacionar`. Se conservan contratos, confirmación, modos agrega/remplaza y permisos. No se implementa React ni la corrección de copiar-datos de SCRUM-494.

[Inspección de fuentes](Evidencias/inspeccion-fuentes-planificacion.json), [plan trazado](Evidencias/mapa-tareas-planificacion.json) y [traspaso explícito](Traspaso-Implementacion.md). Los hallazgos estáticos son tabla fija, actualización por consecutivo, duplicados fuera de transacción y rollback silencioso. Se deben contrastar esquema y persistencia real antes de acreditar su corrección.

La [compilación de siete repositorios](Evidencias/checkpoint-development-baseline.json) terminó con exitCode=0. El [baseline HTTP](Evidencias/baseline-http.json) acredita login real, API completa Production y 21 respuestas con Confirmar=false; el contraste SQL anterior/posterior es idéntico. Las pruebas actuales reproducen HTTP 400 al usar destino saliente en ambas acciones; no certifican que ese defecto esté corregido. El host propio quedó detenido y su puerto cerrado.

El [esquema observado](02-Esquema-Baseline.md) y [las pruebas](05-Pruebas.md) distinguen evidencia ejecutada de pendientes. Está preparado el [alcance delimitado de fixtures](Plan-E2E.md), con 14 comandos INSERT parametrizados y limpieza por propiedad completa. Su creación y las pruebas de escritura esperan autorización explícita; hasta este checkpoint no se ha insertado, actualizado ni eliminado ningún documento.

Las [pruebas controladas de lectura](Evidencias/pruebas-lecturas-controladas.json) aprobaron 74 casos: 17 nuevos de identidad y 57 de regresión. Se conservan los DTOs públicos. Las transacciones y la proyección segura de errores de acciones siguen pendientes; no publicar ni aceptar esta unidad parcial como corrección completa.

El [preview con la unidad de lecturas](Evidencias/preview-lecturas-resueltas.json), ejecutado después del nuevo checkpoint development, obtuvo 21 respuestas reales válidas sin escrituras. Los destinos salientes pasaron de 400 a 200 en ambos endpoints y los otros 19 casos conservaron status, success, códigos y estructura serializada. Las confirmaciones siguen fuera de este resultado.

El alcance de fixtures fue aprobado explícitamente. La implementación transaccional y las fronteras seguras están integradas en checkouts propios y aprobaron [110 pruebas controladas](Evidencias/pruebas-http-production-controladas.json). Las confirmaciones reales y la limpieza aún deben ejecutarse; architecture-review permanece pending.

La [E2E real de ambas acciones](Evidencias/e2e-real-propiedad-aprobada.json) aprobó 18 verificaciones con login real/API completa Production/MySQL existente: anexo en ambas direcciones, repetición, validación/401, agrega, duplicado, dos confirmaciones concurrentes y remplaza con múltiples padres, familias de tipos y conservación de otro hijo. Se eliminaron los 14 fixtures y sus 5 vínculos; el oráculo final coincide exactamente con el anterior y se detuvo el host. La inyección de fallos/cancelación/intercalado sobre MySQL propio y las revisiones finales siguen pendientes.
