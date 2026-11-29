# Rollback conservador

Deshabilitar las rutas administrativas nuevas o volver al binario anterior; conservar el registro de comandos, auditoría y datos de extracción. Esta migración no activa OCR ni altera las tablas previas.

No se entrega DROP automático: aunque la tabla esté vacía, verificar primero las operaciones en curso y las referencias de backfill/retención. Si la aplicación anterior no conoce los comandos nuevos, no declarar recuperados los retry aceptados hasta comprobar su transición y el dispatcher existente. Conservar backup y evidencia de operación antes de una eliminación manual explícitamente autorizada.

Las pruebas crean bases propias con nombre único y eliminan exclusivamente esas bases en finally. Esa limpieza no es el procedimiento de rollback productivo.
