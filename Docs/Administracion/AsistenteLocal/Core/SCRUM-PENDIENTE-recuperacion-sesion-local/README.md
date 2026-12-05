# Recuperación de sesión al recargar el asistente

Cambio: `asistente-local-recuperacion-sesion-recarga`. SCRUM pendiente de asignar. Implementación local, sin publicación ni cambios en bases de datos.

La grabación revisada muestra «Abra el enlace de inicio generado por PowerShell. El enlace se usa una sola vez» al validar después de recargar. La página retiraba correctamente el secreto inicial de la dirección, pero en la siguiente carga exigía ese secreto nuevamente. La cookie y la sesión del servidor podían seguir vigentes. Además, distintas instancias usaban el mismo nombre de cookie en localhost.

Se agregó recuperación por cookie vigente y origen exacto, cookie por puerto y espera de inicialización al validar/descargar. Una sesión vencida requiere iniciar nuevamente. Recargar recupera la autenticación; **los cambios del formulario no guardados no se restauran**. Descargue la definición JSON antes de recargar si necesita conservarla.

## Operación

1. Inicie `Tools/administracion-local/iniciar-asistente.ps1 -AbrirNavegador` con PowerShell y ExecutionPolicy Bypass según el manual previo.
2. Use la ventana abierta por el iniciador. El secreto dura 120 segundos y se consume una sola vez.
3. Con sesión vigente puede usar F5 y validar/descargar sin reutilizar ese enlace.
4. Después de 30 minutos de inactividad, al borrar cookies o reiniciar el proceso, vuelva a iniciar el asistente para obtener un enlace nuevo. Un proceso anterior conserva su código en memoria: abra una instancia nueva para recibir la corrección.

## Documentación y evidencia

- [Contrato, casos e inventario afectados](01-Contrato-Casos-Inventario.md).
- [Diagramas técnicos](02-Diagramas.md).
- [Resultados y límites](03-Pruebas-Y-Revision.md).
- [Revisión arquitectónica](../../../../../openspec/changes/asistente-local-recuperacion-sesion-recarga/architecture-review.json).
- [Antecedente: plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md).
- [Antecedente: asistente original](../SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md).

No se copia la grabación ni sus fotogramas a documentación versionable. La captura de aceptación proviene de un fixture sin conexiones ni usuarios reales. Las APIs productivas de asignación/revocación siguen diferidas a otro ticket.
