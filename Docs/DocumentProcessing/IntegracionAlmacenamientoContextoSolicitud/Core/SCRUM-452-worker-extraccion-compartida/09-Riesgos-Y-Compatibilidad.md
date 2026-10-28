# Riesgos, compatibilidad y operaci?n

Prerrequisitos: esquema SCRUM-450/451 y las tres tablas SCRUM-452, configuraci?n OCR/Office activa, herramientas instaladas y almacenamiento compartido accesible desde todos los workers. El usuario inform? aplicado el SQL; no se inspeccion? su base de aplicaci?n. Las pruebas propias usan MySQL 5.1.37 aislado.

La integraci?n y Dispatch.Enabled permanecen desactivados por defecto. No se modifica appsettings ni se activa OCR productivo. La habilitaci?n requiere configuraci?n expl?cita de BaseScopes por alias y pol?tica base/gabinete, adem?s del host/proveedor correspondientes. Dispatch: BatchSize=10, LeaseSeconds=120, MaxConcurrentDocuments=1, MaxTransientAttempts=5 y MaxBackoffSeconds=300. Los l?mites tienen validaci?n. Un perfil OCR generic compatible es necesario cuando el conjunto incluye formatos Office.

Pausar o deshabilitar impide crear hijos nuevos y permite reconciliar los ya encolados. Reactivar no crea una operaci?n de backfill. Start/Resume de backfill requiere el permiso administrativo existente; no hay endpoint nuevo en esta fase. Las p?ginas usan un l?mite superior capturado y no OFFSET. Para cambios de perfil, proveedor/binarios o sem?ntica de extracci?n, conservar la identidad anterior y generar una nueva versi?n de extracci?n expl?cita; no reinterpretar snapshots ni reutilizar resultados de una pol?tica incompatible. storage-files-v1 es la versi?n de extractor actual y debe incrementarse expl?citamente al cambiar esa sem?ntica.

Las fuentes verificadas se conservan bajo .docproc-input en el mismo root compartido; planificar capacidad y retenci?n junto con artefactos. No hay purga autom?tica. Los resultados completados se revalidan al leer; el selector del worker atiende trabajo elegible y no barre permanentemente todos los completados. Un artefacto perdido no provoca clones silenciosos; un backfill informa extracci?n existente no disponible. La operaci?n expl?cita de reintento pertenece a fase 4.

Rollback operativo: desactivar Dispatch y esperar/cancelar el host de forma cooperativa; conservar tablas, jobs, originales, checkpoints y evidencia. No borrar tablas con datos ni revertir la unicidad can?nica. El SQL es aditivo y no necesita un procedimiento de rollback. No hay merge ni despliegue impl?citos.

Compatibilidad: POST y creaci?n s?ncrona hist?rica se mantienen; GET conserva HTTP/message/Code y a?ade diagn?stico seguro. No hay cambio de DTO p?blico ni de unicidad global de operation_id. El archivo .csproj.user de API ten?a cambios previos y se preserva.
