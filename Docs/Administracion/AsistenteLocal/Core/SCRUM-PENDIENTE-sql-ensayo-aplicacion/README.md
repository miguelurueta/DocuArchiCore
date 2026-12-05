# Ensayo y aplicación definitiva

Extensión del mismo asistente HTML/PowerShell, aprobada para eliminar la edición manual de ROLLBACK/COMMIT. [Tareas15 / D-13 / RQ-37..39](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). Antecedentes: [prevalidación separada](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md), [perfiles independientes](../SCRUM-PENDIENTE-perfiles-independientes/README.md), [UX](../SCRUM-PENDIENTE-ux-permisos-perfil/README.md) y [selección pendiente](../SCRUM-PENDIENTE-seleccion-permisos-sin-preparar/README.md). Sus evidencias se conservan como históricas; esta carpeta registra solo la ampliación de archivos SQL.

## Qué ejecutar

| Intención | Pareja del mismo paquete, completa y en la misma conexión | Resultado |
|---|---|---|
| Ensayar |00-prevalidacion.sql →02-ensayo.sql | ROLLBACK revierte |
| Guardar definitivamente |00-prevalidacion.sql →02-aplicacion.sql | COMMIT guarda |

Elegir solo una alternativa por prevalidación. Para aplicar después de ensayar, repetir00 y luego ejecutar02-aplicacion.sql. **No editar los archivos ni agregar COMMIT después de un ROLLBACK.** Usar conexión DBA dedicada y cliente que se detiene ante el primer error. Solo continuar con precondiciones_ok=1; ante0/error, detener y ROLLBACK sin continuar hasta COMMIT. No se promete atomicidad si el cliente ignora errores. Después ejecutar03-verificacion.sql desde otra conexión y verificar mediante la herramienta.

El paquete ahora contiene seis archivos:00-prevalidacion.sql,01-resumen.html,02-ensayo.sql,02-aplicacion.sql,03-verificacion.sql y manifiesto.json. La versión de plantilla del manifiesto es3. Se generan ambos modos desde el mismo DML tipado, referencias, estado esperado y eventos; no se sustituye texto SQL para convertirlos. El asistente **solo consulta y genera archivos**. Descargar aplicación definitiva no aplica cambios por HTTP.

Todos los recorridos muestran las dos alternativas: perfiles, plantillas y herramientas locales. Paquetes antiguos son inmutables: no reciben el archivo nuevo retroactivamente; generar una propuesta/paquete nuevo. Los IDs previos de descarga siguen admitidos; un archivo no listado en el paquete responde404.

## Documentación y evidencia

- [Contrato e inventario](04-Funciones-Y-Contrato.md).
- [Casos y diagramas](02-Casos-Y-Diagramas.md).
- [Pruebas y límites](05-Pruebas.md).
- [Revisión local con hashes](evidencias/revision-local.json).
- [Ayuda de usuario](../../../../../Tools/administracion-local/ayuda-perfiles.html#archivos).

No se añaden tablas, APIs de producto ni dependencias del operador. Auditoría de permisos sigue requiriendo adm_rbac_evento compatible provisionada por el DBA según el incremento anterior; esta ampliación no la instala. JWT emitidos no se revocan por descargar/aplicar SQL. Pruebas MySQL5.7 Docker sintético, no bases de usuario ni certificación de MySQL5.1/login/React/OCR. Sin C#, CI/publicación/merge.
