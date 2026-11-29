# Riesgos, compatibilidad y entrega

La tabla administrativa es aditiva y MySQL5.1/InnoDB. No ejecutar un DROP automático como rollback ni borrar operaciones con evidencia histórica. Desplegar productores antes que consumidores según el DAG Models/DTOs → Repository → Services → API → Core. La migración debe aplicarse mediante el proceso de despliegue; ejecutar tests sobre fixtures no certifica la base de aplicación.

Preservar contratos de jobs, guardado documental, enlaces y snapshots existentes. La nueva pausa no exige perfil/motor válidos, permite detener procesamiento y conserva el resto de configuración. Desactivar OCR no borra texto ni revoca permisos de lectura.

Presupuestos configurables en `DocumentProcessing:StorageIntegration:Query`: MaxDocuments=200, MaxChunks=10000, MaxVerificationBytes=67108864 y TimeoutSeconds=15. Los máximos admitidos son999 documentos,10000 fragmentos y120 segundos. El timeout es cooperativo: no promete un deadline absoluto para todas las operaciones del proveedor SQL. Exceso produce400 sin totales/páginas parciales. No hay medición de capacidad productiva aprobada hasta registrar la prueba propia.

La autorización genérica cubre metadatos activos, precedencia persistida grupo/usuario y existencia documental. ACL adicionales de cada origen deben componerse antes de contar/paginar; esta API no las concede. La revalidación detecta revocaciones durante la petición sin prometer una transacción distribuida entre permisos, SQL y sistema de archivos.

Trabajar en checkouts principales, sin worktree nuevo. Conservar cambios locales del usuario y configuración de API/Visual Studio. Los siete repos permanecen privados durante implementación; la autorización existente limita la ventana pública a CI/merge final y exige restaurar privacidad. No publicar ni archivar con E2E/ERR/LEG/DOC pendientes.
