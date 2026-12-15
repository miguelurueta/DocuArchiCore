# Incremental SQL — SCRUM-509

Solo registra tres capacidades de procesamiento y permite preparar concesiones explícitas a perfiles existentes. No crea tablas, perfiles, usuarios, menús ni membresías. ADM_OCR_ALMACENAMIENTO_CONSULTA sigue siendo exclusivamente visibilidad de menú.

1. Revisar 00-prevalidacion.sql y contrastar la base real con la referencia administrativa de Evidencias/Refinamiento del cambio OpenSpec. IF NOT EXISTS no demuestra compatibilidad; no reinstalar los 21 SQL ni sus consolidados para agregar permisos.
2. Seleccionar las dependencias del manifiesto y configurar una copia por ambiente: base esperada/actor activo; nunca usar un usuario real predeterminado. Validar base, esquema/índices/FK, versión, charset y metadatos antes de escribir.
3. Ejecutar seguridad/01-registrar-permisos.sql completo en conexión dedicada, con parada al primer error y sin --force. El DML termina en COMMIT. Ante error: detenerse, ROLLBACK y revisar; no continuar los demás archivos.
4. Concesiones excluidas del plan por defecto. Configurar perfiles/02-asignaciones-explicitas.sql solo después de autorizar perfil, capacidades individuales y confirmación=1. Alternativamente usar las APIs RBAC con auditoría; el DML de instalación no prueba su protocolo. No copiar la asignación de visibilidad del perfil ADMINISTRADOR como concesión de APIs.
5. Ensayar una copia con cierre ROLLBACK; conservar SHA y resultados separados de la aplicación COMMIT. Verificar persistencia desde otra conexión y ejecutar verificaciones/03-verificacion.sql. DDL/COMMIT por bloque impiden prometer atomicidad global.
6. Seguir rollback/04-rollback.md solo con propiedad/estado acreditados. Conservar auditoría y cambios concurrentes.

manifiesto.json declara orden, dependencias externas, propiedad y SHA256. inventario.json identifica las tres capacidades. Estos archivos describen el incremental, no el inventario completo de la base ni una aplicación ejecutada. No ejecutar scripts por glob ni combinar instalación individual y consolidada.
