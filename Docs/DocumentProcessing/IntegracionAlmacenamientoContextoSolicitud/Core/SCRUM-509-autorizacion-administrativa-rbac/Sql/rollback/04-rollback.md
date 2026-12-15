# Reversión condicionada — SCRUM-509

No ejecutar borrado masivo, restauración de tabla ni DROP. El incremental no crea tablas ni asigna usuarios.

1. Conservar base/actor, SHA de las copias ejecutadas, resultados ROW_COUNT y snapshots previos/posteriores. La misma fecha/actor por sí sola no demuestra propiedad de una fila.
2. Comparar estado actual del catálogo y concesiones con el snapshot posterior del cambio y su auditoría. Si hay diferencias, nuevas referencias o no puede acreditarse propiedad, detener la reversión y revisar el conflicto; no sobrescribir cambios concurrentes.
3. Revocar únicamente concesiones activas que este despliegue haya creado, mediante las APIs RBAC existentes con sus capacidades, motivo e idempotencia. No revocar relaciones preexistentes, reactivar vínculos, cambiar membresías ni borrar eventos.
4. Mantener el catálogo sin concesiones como opción conservadora. Su desactivación requiere plan específico que compruebe propiedad, estado/referencias y consumidores actuales; el script no desactiva ni elimina permisos automáticamente.
5. Revertir binarios de Services/API coordinadamente cuando corresponda. La versión antigua vuelve a exigir gd.manager.configuracion: identificar sus titulares y el efecto antes del corte, sin concederlo automáticamente.
6. Ejecutar verificaciones/03-verificacion.sql desde otra conexión y comparar datos ajenos/auditoría con su baseline. Registrar resultado y conflictos preservados.

Un ensayo del DML se realiza sobre una copia identificada con COMMIT final sustituido por ROLLBACK. ROLLBACK no revierte un COMMIT previo ni DDL de dependencias base; no hay atomicidad global entre archivos. Un error exige detener el cliente y ROLLBACK de la transacción pendiente antes de investigar o repetir.
