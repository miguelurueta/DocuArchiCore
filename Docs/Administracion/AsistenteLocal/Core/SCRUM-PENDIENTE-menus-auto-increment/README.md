# Menús con ID generado por MySQL

Cambio `asistente-local-menus-auto-increment`; SCRUM pendiente de asignar. Sustituye el supuesto de reservas manuales por el DDL real aportado por el operador: `IdMenuPrincipal INT UNSIGNED AUTO_INCREMENT` y `ValueNode UNIQUE`, InnoDB/latin1. Sin modificación de bases reales, C#, API principal, CI o APIs BE-04.

Antecedentes preservados como historia: [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md), [validación de campos](../SCRUM-PENDIENTE-validacion-campos/README.md), [explicación del bloqueo anterior](../SCRUM-PENDIENTE-explicar-bloqueo-sql/README.md) y [sesión](../SCRUM-PENDIENTE-recuperacion-sesion-local/README.md). Las reservas y bloqueos documentados en esas implementaciones ya no son el procedimiento vigente para crear menús.

## Procedimiento vigente

1. Defina o cargue el módulo, sus menús/permisos y perfiles opcionales.
2. Seleccione destino, responsable y motivo. **No se solicitan IDs ni referencias de reserva.** Las asignaciones a usuarios siguen siendo opcionales y exclusivas de destinos locales de prueba habilitados.
3. Prepare la propuesta y revise jerarquía, cambios e impacto. El ID de un nodo nuevo aparece nulo en el plan porque aún no se ha ejecutado su INSERT; esto no lo convierte en borrador ni impide generar archivos.
4. Confirme lo exigido y genere los cuatro archivos. El asistente ejecuta lecturas y genera archivos; la aplicación SQL permanece a cargo del DBA.
5. El SQL omite IdMenuPrincipal en menús nuevos. MySQL genera el número. Padres, hijos y permisos se relacionan por ValueNode dentro de la transacción, insertando primero los padres.
6. El ensayo termina en ROLLBACK. Después de revisión, el DBA prepara una copia con COMMIT final y repite el archivo completo. Configure el cliente para detenerse al primer error. Verifique desde otra conexión y desde el asistente.

Un ensayo revertido puede consumir números AUTO_INCREMENT: los huecos son esperables. No se predice el siguiente ID, no se usa MAX+1 y no se fija el contador en los guards. Las filas existentes equivalentes conservan su ID; diferencias por código/ruta/jerarquía/metadatos siguen siendo conflictos, no actualizaciones automáticas.

## Archivos técnicos

- [Contrato y compatibilidad](01-Contrato-Y-Compatibilidad.md).
- [Arquitectura, casos y diagramas](02-Arquitectura-Y-Diagramas.md).
- [Inventario incremental](03-Inventario.md).
- [Pruebas, revisión y límites](04-Pruebas-Y-Limites.md).
- [Revisión ERR y arquitectónica](../../../../../openspec/changes/asistente-local-menus-auto-increment/architecture-review.json).

Se debe arrancar una instancia nueva: las funciones PS de procesos anteriores permanecen cargadas en memoria. La nueva ventana usa un enlace de inicio de un uso; no se versiona ese secreto ni paquetes/datos reales. Toda evidencia de esta carpeta es sintética/sanitizada.
