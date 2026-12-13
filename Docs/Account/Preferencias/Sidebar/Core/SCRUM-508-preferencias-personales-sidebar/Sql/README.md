# Instalación y reversión — SCRUM-508

El script `001-crear-preferencia-sidebar.sql` es un artefacto de instalación; no se ejecuta al iniciar la API. Requiere autorización sobre el destino, respaldo vigente y verificar que `remit_dest_interno` usa InnoDB y su PK es `INT UNSIGNED`. Comprobar ausencia de la nueva tabla antes de ejecutar; si existe, contrastar su definición en lugar de ocultar diferencias con `IF NOT EXISTS`.

MySQL 5.1 no garantiza CHECK: el servicio valida catálogos y Repository controla revisiones positivas. Los códigos usan `ascii_bin`; las fechas proceden del backend en UTC con precisión de segundos. Sin backfill ni filas iniciales. La FK conserva preferencias al desactivar usuarios y bloquea el borrado/cambio físico de la PK mientras exista la preferencia.

Reversión de aplicación: volver al binario anterior y conservar tabla y filas. El binario anterior no depende de esta tabla aditiva. No se incluye DROP automático: eliminar preferencias requiere una operación destructiva separada, expresamente autorizada y con respaldo. No se ha ejecutado este script sobre la base operativa.
