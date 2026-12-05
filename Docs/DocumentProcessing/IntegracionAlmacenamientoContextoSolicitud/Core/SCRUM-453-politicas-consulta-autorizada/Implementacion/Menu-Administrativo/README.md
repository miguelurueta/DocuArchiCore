# Registro del menú OCR y acceso individual opcional

Este procedimiento conserva la ruta de SCRUM-453. **Actualización del 4 de diciembre de 2026:** el SQL manual se alinea al asistente; el detalle y la evidencia nueva pertenecen al [ajuste independiente](../../../../../../Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente/README.md).

## Archivos y resultado

- [00: prevalidación y apertura de transacción](../../../../../../Architecture/Administracion/Sql/00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql).
- [02: creación exclusiva del menú OCR](../../../../../../Architecture/Administracion/Sql/02-admin-menu-procesamiento-documental-ocr.sql).
- [04: consultas de verificación](../../../../../../Architecture/Administracion/Sql/04-admin-menu-procesamiento-documental-ocr-verificacion.sql).
- [03: asignación opcional de perfil existente elegido](../../../../../../Architecture/Administracion/Sql/03-admin-menu-asignacion-usuario.sql).
- [Base previa, sin cambios](../../../../../../Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql).
- [Manual detallado actualizado](../../../../../../Architecture/Administracion/Core/MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md).

```text
Administrador                         ADM-PR-00, existente
├── Otras opciones                    conservan su orden
└── Procesamiento documental          ADM-PDOC-01, orden 10
    └── OCR de almacenamiento         ADM-PDOC-OCR-01, orden 10
```

02 agrega un permiso `ADM_OCR_ALMACENAMIENTO_CONSULTA` y dos vínculos menú–permiso, además de los dos nodos. AUTO_INCREMENT asigna los IDs nuevos; padres y relaciones se resuelven por códigos únicos. Conserva equivalentes y su auditoría. No reserva IDs, no crea perfiles, no asigna usuarios ni cambia Histórico/Terceros. Tampoco requiere que esas opciones existan.

## Preparar, ensayar y aplicar

1. Confirmar destino por el alias de sesión y revisar motor/esquema, claves, tipos/FK y capacidades. Usar conexión DBA dedicada, sin transacción previa ni cambios administrativos concurrentes, con parada al primer error.
2. Respaldar las filas afectadas que ya existan y registrar referencia/hashes. Resolver el responsable en `remit_dest_interno` del destino.
3. Completar base y responsable **en 00**; ejecutar y exigir `precondiciones_ok = 1`. Si falla, ejecutar ROLLBACK y detenerse. 00 deja la transacción abierta y no crea filas.
4. Ejecutar 02 completo **en la misma conexión**. El ROLLBACK final revierte el ensayo. Ejecutar 02 aislado o después de consumir la habilitación no crea registros.
5. Para aplicar tras revisión, preparar copia de 02 con COMMIT final y repetir **00 y 02 completos**. Un COMMIT aislado después del ensayo no persiste lo revertido.
6. Ejecutar 04 desde otra conexión al destino confirmado: dos nodos, un permiso y dos vínculos activos. No interpretar filas antiguas como prueba de una prevalidación correcta.

Las comparaciones funcionales y controles de esquema quedan en 00. La marca de versión/base/operador asegura el recorrido de la pareja, no autentica al DBA ni sustituye un fingerprint completo de estado o control de concurrencia. Para planes ligados al snapshot del destino, usar el asistente actual.

## Perfil y usuario: decisiones separadas

Para preparar perfil, usar el asistente: catálogo OCR, elegir crear/conservar o reutilizar perfil, completar sus datos y pulsar **Incluir perfil**. La plantilla OCR incluye solamente `ADM_MENU_VER` y `ADM_OCR_ALMACENAMIENTO_CONSULTA`. **No incluir perfil** sigue siendo válido para preparar solo navegación.

03 no instala perfiles. Para una asignación individual de prueba local exige completar `@menu_codigo_perfil` con un perfil existente activo y con ambos permisos mínimos activos. Si concede otros permisos, exige revisión y confirmación explícita de ese alcance. Ensayar/aplicar por separado; conservar auditoría y no reactivar una relación revocada sin opción explícita. No se retiran los permisos de otros perfiles del usuario.

Cerrar sesión e iniciar una nueva en Gestión Documental después de aplicar accesos. Verificar por separado token, menú, ruta React y autorización de APIs. La navegación OCR no concede las APIs de almacenamiento ni instala la pantalla. Las APIs productivas de administración RBAC permanecen en su propuesta/ticket independiente.

## Pruebas, límites e historia

La entrada [verificar-sql-menu.mjs](verificar-sql-menu.mjs) se conserva y deriva a la prueba actual. Comando alternativo desde el repositorio:

```powershell
node Tools/administracion-local/tests/sql-ocr-alineado.mjs
```

Usa únicamente la imagen MySQL local ya existente y un contenedor sintético propio, sin red/puertos/volúmenes de aplicación. Comprueba creación, rollback, equivalencia al catálogo, conflictos, perfiles opcionales, asignación revisada y árbol con la función React existente. El reporte actual se guarda en la carpeta propia del ajuste y no sobrescribe `Evidencias/verificacion-sql-menu.json` de SCRUM-453.

Las evidencias de esta carpeta describen la versión anterior: reservas de IDs, perfil fijo y cuatro permisos. No certifican el SQL actual. El historial Git conserva el procedimiento anterior. La aceptación nueva no acredita DDL/datos reales, MySQL 5.1 ejecutado ni E2E de login/API/pantallas. No hay cambios C#/HTTP ni CI, y no se ejecuta SQL sobre bases de aplicación.

## Reversión

Ensayos: ROLLBACK revierte filas aunque AUTO_INCREMENT pueda consumir números. Tras COMMIT, preparar reversión revisada según respaldo, sin borrar registros compartidos. 00/02 no modifican órdenes ajenos. Para retirar una asignación, actuar solo sobre la relación individual autorizada, conservando fechas/responsable/motivo; no desactivar globalmente el permiso o perfil. El token anterior no cambia automáticamente.
