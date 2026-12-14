# Riesgos y compatibilidad — SCRUM-508

Compatibilidad: dos operaciones nuevas y una tabla aditiva, sin migración general. Binding/JSON/autorización se limitan al sidebar; el descriptor previo de tipologías y el resto de operaciones se conservan con pruebas. La precisión DATETIME de segundos permite fechas iguales en cambios consecutivos: solo revision gobierna concurrencia.

Riesgos: vínculos históricos ausentes o ambiguos se rechazan; no se reparan ni se elige una inversa. El bloqueo del padre serializa primeras creaciones y modificaciones, con transacciones cortas y sin reintentos ciegos. Commit incierto requiere GET y nunca acredita que nada persistió. La FK RESTRICT bloquea el borrado físico de propietarios con preferencias: no hay eliminación implícita.

MySQL 5.1.37 se probó con conector 9.5.0 en esquemas autorizados. El fixture ejecuta CREATE separadamente por el comportamiento histórico del batch DDL con FK; el script productivo contiene una sola tabla. Los nombres de esquema y limpieza se validan estrictamente.

Rollback: revertir aplicación conserva tabla y filas; no se distribuye DROP automático. Véase [instalación/reversión](Sql/README.md). Entrega local y reconstrucción deben preservar configuración y cambios ajenos. La evidencia de refinamiento o de otro SCRUM no sustituye la unidad final; publicación/cierre se mantienen pendientes hasta completar sus gates.
