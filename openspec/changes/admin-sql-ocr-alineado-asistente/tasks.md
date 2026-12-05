## 1. SQL acotado

- [x] 1.1 [M] Separar prevalidación, creación y verificación OCR con AUTO_INCREMENT y bloqueo de conflictos. Área: Docs/Architecture/Administracion/Sql/00*,02*,04*. Origen: D-01,D-02,RQ-01,RQ-02,RQ-03. Verificación: prueba Docker de mínimos, ensayo, repetición y conflictos.
- [x] 1.2 [S] Adaptar asignación individual a perfil existente elegido y alcance revisado. Área: Sql/03-admin-menu-asignacion-usuario.sql. Origen: D-03,RQ-04. Verificación: pruebas de omisión, extras, inactivos y reactivación.

## 2. Aceptación y documentación

- [x] 2.1 [M] Actualizar prueba SQL aislada y conservar evidencia anterior. Área: verificar-sql-menu.mjs y carpeta propia de evidencias. Origen: D-04,RQ-01..04. Verificación: todos los casos pasan en MySQL Docker local y se elimina solo el contenedor propio.
- [x] 2.2 [M] Actualizar manual/procedimiento y documentar contratos, inventario, cuatro vistas y casos propios. Área: Docs/Architecture/Administracion y Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente. Origen: D-05,RQ-01..04. Verificación: enlaces e instrucciones contrastados con SQL actual y evidencia de hashes vigente.
