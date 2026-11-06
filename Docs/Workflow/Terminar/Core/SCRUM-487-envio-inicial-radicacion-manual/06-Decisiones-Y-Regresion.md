# SCRUM-487 — Decisiones, contratos y límites

D-01: el primer estado seleccionado debe ser el único historial antes del envío. La primera lectura consulta únicamente ID, tarea y estado DA sin JOIN ni filtro de estado; ausencia real o actividad posterior válida no exigen nuevas tablas de autorización. Solo un origen inicial activo realiza la lectura ampliada de plantilla/identidad/permisos y compara el vínculo entre ambas lecturas. Un error no se interpreta como ausencia.

D-02: snapshot interno, relectura bloqueada y una sola transacción. MySQL usa Serializable únicamente en el plan inicial manual. SQL Server conserva sesión y usa UPDLOCK/HOLDLOCK. El gate exige las cinco tablas adicionales de contexto transaccionales solo cuando corresponde.

D-03: Normal y Final comparten preparación; se preservan destino, requisitos y forma Final. Marcadores se escriben en 0 por los stores existentes; no se adelantan en GET.

D-04: causas técnicas aditivas, allowlist, Production y correlación mediante infraestructura existente. Ver catálogo 05. El consumidor React inspeccionado mantiene cuerpo manual tokenVersion/idConector, Idempotency-Key y parsing actual de errores; no se requieren cambios de request ni nuevos IDs de cliente.

D-05: nombres/XML revisados por miembro, excepciones de compatibilidad individuales y documentación local sin cambios CI.

Riesgo observado en el entorno: MySQL Community 5.1.37 y tabla DA sin índice por id_tarea_workflow (solo PK y claves por plantilla/tipo). Una consulta serializable por tarea puede proteger un rango amplio. No se ejecutó DDL de negocio ni se modificaron variables globales. La contención sobre la tabla compartida y una posible migración de índice requieren evaluación antes de publicar; las pruebas de concurrencia actuales usan esquemas propios y no certifican carga del entorno compartido.

No existe una garantía absoluta de cero regresión. La evidencia local acredita los escenarios ejecutados; SQL Server físico y las E2E de negocio pendientes se enumeran en 09.

D-07: separar actividad operativa y nodo virtual; acreditar la diferencia al resolver conectores y reusar el plan validado dentro de la transacci?n. E2E0129 verifica recepci?n y continuidad; no reparar0128 autom?ticamente. Ver13/14.
