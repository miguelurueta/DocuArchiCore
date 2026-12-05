# Reversión aplicada de la ejecución OCR

Preparación y ejecución operativa autorizada por el usuario tras el [incidente de collations](../SCRUM-PENDIENTE-sql-collations/README.md). No modifica el generador, contratos HTTP, C# ni CI. Tras confirmación explícita del usuario se ejecutó la reversión de los seis registros en la base real. SCRUM definitivo pendiente; documentación separada del incidente original.

Se inspeccionaron las seis filas guardadas y sus referencias: permiso8, menús900004/900005, dos enlaces menú–permiso y una concesión al perfil1 ADMINISTRADOR. Las columnas de auditoría de las filas que las poseen coinciden con la ejecución. No se observaron nuevas concesiones, hijos, eventos de auditoría, accesos directos o roles de menú que reutilicen esos registros. Los cuatro motores afectados son InnoDB.

Los archivos del operador contienen datos reales y se conservan **solo en la carpeta privada ignorada por Git**:

- [Snapshot previo de las seis filas](../../../../../.tmp/reversion-menu-ocr/estado-previo.json).
- [Ensayo de reversión, termina en ROLLBACK](../../../../../.tmp/reversion-menu-ocr/02-reversion-ensayo.sql).
- [Aplicación de reversión, termina en COMMIT; requiere autorización](../../../../../.tmp/reversion-menu-ocr/02-reversion-aplicacion.sql).
- [Consultas posteriores](../../../../../.tmp/reversion-menu-ocr/03-verificacion.sql).
- [Revisión, hashes y resultados](../../../../../.tmp/reversion-menu-ocr/revision.json).

El SQL exige que las seis filas sigan coincidiendo con el snapshot, sus referencias con lo inspeccionado y las tablas con InnoDB. Bloquea cambios posteriores o reutilización del permiso. Toma locks sobre las seis filas y elimina primero relaciones, luego el menú hijo, el padre nuevo y el permiso nuevo. Conserva el perfil ADMINISTRADOR, usuarios/asignaciones, raíz del menú y permisos previos. No reinicia AUTO_INCREMENT ni elimina eventos históricos.

Se exige archivo completo, conexión dedicada, ventana sin cambios concurrentes y cliente que detiene al primer error. Si hay error: detenerse y ROLLBACK en esa misma conexión. Un ROLLBACK posterior no revierte un COMMIT anterior. No se promete aislamiento absoluto frente a otros cambios del DBA ni invalidación inmediata de tokens ya emitidos.

Verificación ejecutada: seis casos Docker MySQL5.7 sin red/puertos (ensayo, aplicación, repetición, fila modificada, permiso reutilizado, hijos/historial posteriores). Se preservan los datos preexistentes del fixture. Durante la preparación, la guarda exacta del SQL fue evaluada con **solo SELECT** en la base real y devolvió1; en esa fase no se ejecutaron DELETE ni locks del archivo. El primer control de lectura excedió15s; se compactó la lectura de metadatos y la comprobación final terminó en14.416ms con timeout QA60s. Esto no modifica los límites del asistente.

Fuentes de preparación temporal: `.tmp/inspeccionar-reversion-ocr.ps1`, `.tmp/preparar-reversion-ocr.py`, `.tmp/probar-reversion-ocr.mjs` y `.tmp/validar-guarda-reversion-ocr.ps1`. Se conserva copia previa y hashes antes de solicitar autorización para ejecutar. No se declara cumplimiento automático de DOC/Roslyn ni se reutiliza el PASS del producto para acreditar este SQL operativo.

## Resultado de ejecución autorizada

El usuario confirmó aplicar la reversión. Se ejecutó el SQL aprobado (SHA2560d3d94a3d789fdf12253192eea49a0eb52583fb7e55e31cd9509df764a2b721d) con cliente sin force, sin reconexión automática, parada al primer error y COMMIT final. ExitCode0 y ningún error. Una conexión nueva verificó menús2→0, permiso1→0, enlaces menú2→0 y concesión1→0. Las huellas de perfil ADMINISTRADOR, raíz, concesiones/permisos previos y conteos ajenos coinciden antes/después. Se conservan la copia inicial y snapshots de ejecución. No se reinició AUTO_INCREMENT.

[Resultado privado de ejecución](../../../../../.tmp/reversion-menu-ocr/ejecucion-real.json). Fecha de finalización UTC: 2026-12-05T18:49:19.2898290Z.
