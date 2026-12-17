# Pruebas — resultado actual

**65 pruebas .NET aprobadas, cero fallos y cero omisiones**, con compilación de los proyectos referenciados: 22 casos del adaptador y 43 de regresión del resolutor, listado y envelope existentes. [Comando, casos, hashes, TRX y stdout](Evidencias/Adaptador/README.md). Se ajustaron los fixtures RA/WF para respetar sus combinaciones reales antes de la ejecución final.

Estas pruebas usan dobles de interfaces y cubren autorización previa al listado, campos canónicos, contexto incompleto, data null, errores legacy, cadena de excepción y cancelación. No son E2E ni certifican la ACL/coverage de la futura API. No se ejecutó SQL de aplicación ni se inició un host del nuevo endpoint. Los avisos de compilación existentes están en stdout; no se afirma una compilación sin warnings.

## Cobertura pendiente

El controller/request, D-01, serialización AppResponses real, DI modular, lectura preparada y pruebas HTTP Production siguen pendientes. La batería ERR-01..08 deberá verificar causa conocida/desconocida, sanitización antes de truncado, correlación y compatibilidad. La serialización del resultado interno solo prueba JsonIgnore y no acredita respuesta HTTP.

[Inventario E2E reutilizable](Pruebas/Inventario-E2E.md). La ejecución real futura debe conservar entradas/salidas saneadas, comandos, login y estado de tablas cuando se modifiquen. Clasificar cualquier JWT/fixture sintético. Un skipped, regex o ejemplo no acredita E2E real.
