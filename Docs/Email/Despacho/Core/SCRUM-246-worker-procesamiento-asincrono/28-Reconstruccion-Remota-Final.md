# Reconstrucción final desde GitHub

Se completa la tarea 8.3 con versiones inmutables de los siete repositorios, descargadas de sus remotos oficiales y sin superponer código del entorno de trabajo. El conjunto es una integración de PR en borrador, no una versión fusionada ni desplegada.

- Restauración de la solución con `--locked-mode --configfile NuGet.config`: aprobada.
- Compilación Release de los siete proyectos: cero errores; conserva advertencias existentes.
- Regresión Email con MySQL 8.0.45 temporal: 263 aprobadas, 2 pruebas externas omitidas, 0 fallos.
- Herramienta operativa y servidor E2E HTTP: compilan con cero errores.
- Documentación contra código compilado: 60 aprobadas, 0 fallos. Estas comprobaciones se superponen parcialmente con otras suites; no sumar como cobertura independiente.
- Pruebas Node de diagramas: 28 aprobadas, 0 fallos.
- OpenSpec estricto: aprobado.
- Los archivos de código versionados conservan su contenido. Se retiró la unidad temporal usada para evitar límites de longitud de Windows.

El primer intento tuvo seis fallos por faltar `jsdom` y las dependencias del validador en la copia limpia. Se corrigió el orden del ensayo instalando desde package-lock antes de las pruebas; el resultado inicial se conserva en los logs privados. PowerShell también requirió capturar avisos nativos de npm sin tratarlos como fallos: el éxito se decide por su código de salida.

[Manifiesto](../../../../../openspec/changes/archive/2026-11-18-scrum-246-envio-correo-decide-llama-proveedor-emai/build-manifest.json), [plan](../../../../../openspec/changes/archive/2026-11-18-scrum-246-envio-correo-decide-llama-proveedor-emai/validation-plan.json), [resumen y SHA](Evidencias/reconstruction-remote/summary.json), [materialización real](Evidencias/reconstruction-remote/materialization.json).

## Pendientes reales: 58 completas y 5 pendientes

| Tarea | Condición para completarla |
|---|---|
| 8.4 Publicación formal | Resolver el bloqueo financiero de Actions, obtener CI aprobada y pasar los gates reales. Los borradores no equivalen a publicación formal. |
| 8.5 Entrega/cierre | Fusionar con checks aprobados y cerrar criterios; todavía no corresponde Jira Done ni archivar. |
| 9.10 Operación de adjuntos | Verificar ruta compartida y permisos de las identidades definitivas de API/Worker, disponibilidad del scanner y decisión de retención antes de activar fuera del ensayo. En pruebas se mantiene RetainAllDuringTests sin borrado automático. |
| 10.4 Esquema de destino | Confirmar inventario completo de consumidores y validar la migración exclusivamente Email en el destino final. Los fixtures locales no certifican otro destino. |
| 10.7 Orden de despliegue | Desplegar y verificar todos los consumidores compatibles antes de habilitar productores con adjuntos. |

El último job inspeccionado de GitHub ejecutó cero pasos: pagos fallidos o límite de gasto de la cuenta. [Anotación original](Evidencias/reconstruction-remote/ci-current-annotations.json). La regresión local no sustituye esa aprobación.

No se enviaron correos durante esta reconstrucción. La confirmación del usuario sobre recepción/apertura de la prueba HTTP anterior sigue pendiente; el proveedor reportó Succeeded. No se infiere recepción desde ese estado. Certimail sigue en SCRUM-248.
