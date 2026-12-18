## Base HTTP actual

111 pruebas aprobadas, 0 fallos, 0 omisiones: 40 casos HTTP nuevos en Production con persistencia doblada, 6 de composición/regresión de autorización y 65 casos previos de adaptador/regresión. [Comando, archivos y hashes](Evidencias/Base-Http/resultado.json). Build de proyectos referenciados aprobado con advertencias históricas; no se afirma cero advertencias.

E2E real separado: API completa, login real, base local existente, sin mocks ni SQL de escritura. El intento con datos del radicado 2600496700167 resolvió RA y se bloqueó al generar identidad común por BaseScopes:DA ausente. Las tres tablas seleccionadas conservan su hash antes/después. No es E2E positivo aprobado; falta configuración y cobertura real de respuesta/Workflow. Ver [ejecuciones](Evidencias/E2E-Datos-Existentes/).

# Pruebas — resultado actual

**65 pruebas .NET aprobadas, cero fallos y cero omisiones**, con compilación de los proyectos referenciados: 22 casos del adaptador y 43 de regresión del resolutor, listado y envelope existentes. [Comando, casos, hashes, TRX y stdout](Evidencias/Adaptador/README.md). Se ajustaron los fixtures RA/WF para respetar sus combinaciones reales antes de la ejecución final.

Estas pruebas usan dobles de interfaces y cubren autorización previa al listado, campos canónicos, contexto incompleto, data null, errores legacy, cadena de excepción y cancelación. No son E2E ni certifican la ACL/coverage de la futura API. No se ejecutó SQL de aplicación ni se inició un host del nuevo endpoint. Los avisos de compilación existentes están en stdout; no se afirma una compilación sin warnings.

## Cobertura pendiente

Controller/request, serialización AppResponses y DI modular están implementados y cubiertos por los casos HTTP actuales. La lectura preparada corresponde a fases posteriores; E2E positivo y revisión final siguen pendientes. La batería ERR-01..08 deberá verificar causa conocida/desconocida, sanitización antes de truncado, correlación y compatibilidad. La serialización del resultado interno solo prueba JsonIgnore y no acredita respuesta HTTP.

[Inventario E2E reutilizable](Pruebas/Inventario-E2E.md). La ejecución real futura debe conservar entradas/salidas saneadas, comandos, login y estado de tablas cuando se modifiquen. Clasificar cualquier JWT/fixture sintético. Un skipped, regex o ejemplo no acredita E2E real.
