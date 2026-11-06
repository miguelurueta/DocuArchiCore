# Revisión incremental y preparación de publicación de SCRUM-485

Continuidad del coordinador tras la confirmación del usuario de que30.8–30.11 fueron realizadas por otro agente. Se conserva la restricción de no trabajar React aquí y la trazabilidad de [47](47-Matriz-Negativa-Backend-RQ28.md). Esta revisión distingue el cierre técnico de la matriz, la revisión del alcance backend y la integración final previa a publicar.

## Cierre técnico de30.13

La tarea consiste en ejecutar y registrar la matriz real una a una: Nuevo, Anexo, Relacionado y ambos. Los cuatro informes conservan una sola alta autorizada por caso, sus IDs reales, entrada identificada por hash, modalidad y vínculos persistidos, resultados y verificaciones posteriores de DA/WF. Las tres autorizaciones individuales posteriores y las cuatro intenciones completadas se enlazan en el [acta técnica](Evidencias/rq28-cierre-tecnico-matriz.json). No se repiten altas ni se cambia ningún estado de negocio.

Los siete rechazos adicionales y el rechazo previo de expediente obligatorio conservan contadores y referencias. El inactivo tiene además comprobación HTTP Production/MySQL aislada; su variante sobre datos de negocio actuales sigue no ejecutada. Las omisiones permanecen explícitas.

Se cierra30.13 como **ejecución técnica de la matriz**, con la aceptación manual separada. Los informes originales que indican aceptación pendiente no se reescriben ni se convierten en aprobación humana. Los envíos a pendiente atribuidos al usuario siguen siendo acciones observadas, no certificación de interfaz. El cierre funcional/integrado permanece en20.5, incluida la trazabilidad del trabajo frontend externo; no se acredita navegador por estas pruebas API.

## Validación aislada del alcance backend

Se materializaron siete clones locales bajo `.tmp/s485iso-1793963781545`, a los HEAD identificados en el [reporte de integración](Evidencias/rq28-integracion-aislada.json). Se superpusieron los27 archivos productivos del inventario SCRUM-485 y27 archivos de prueba asociados; de ellos hubo cambios efectivos en16 archivos Repository,9 Services y26 de pruebas del coordinador.

Se excluyeron los cambios locales de Workflow/Terminar de SCRUM-487, el diagnóstico temporal de `RadicationCompletionPolicyController` y la configuración local de la API. Se conservó la estructura de repositorios hermanos y las propiedades comunes del workspace original. No se cambiaron ramas ni índices de los checkouts originales.

| Verificación | Resultado |
|---|---|
| Restore de solución y proyecto de pruebas | Locked mode con NuGet.config; ambos aprobados |
| Build Release de la solución | Aprobado, cero errores; advertencias registradas |
| Suite focal Release |312aprobadas, cero fallos, una omitida;313resultados |
| SQL local | Fixtures propios habilitados mediante conexión privada; sin filas de negocio |
| Omisión | Test de Tomar pendiente que requiere Docker, no ejecutado |
| LEG del diff aislado |93miembros aprobados, cero hallazgos |

No se suman esos93miembros a los132 del checkout combinado: son alcances diferentes. Tampoco se suman las312pruebas a las suites anteriores como casos únicos. El filtro excluyó explícitamente la integración Docker antigua de propietario; la omisión adicional de Tomar pendiente se conserva como tal.

## Checkpoints locales de código revisados

| Repositorio | Commit local | Alcance |
|---|---|---|
| MiApp.Repository |`afa21edae0d92f4720dfa5f9962f7c1ff4516209` |16archivos productivos |
| MiApp.Services |`e93e8e0b630556d54ab650d37e7fee67c8e73fbc` |9archivos productivos |
| DocuArchiCore |`0cf02699fc0d5bf6474fd2ffe0abbd0376ee840c` |26archivos de pruebas |

Son commits de la rama local `scrum-485-validacion-aislada` en esos clones. Se crearon después de las comprobaciones, verificando que conservan los mismos bytes fuente del snapshot probado. No se afirma que los binarios anteriores incorporen sus nuevas etiquetas Git. Se conservan parches reproducibles y hashes en el reporte. El checkpoint del coordinador contiene pruebas, no todo el paquete documental de publicación.

Esta evidencia completa la revisión incremental backend30.16 sobre un alcance y commits concretos. La revisión global continúa pendiente: no es aprobación de publicación, merge o comportamiento universal. Los requisitos ERR conservan su código/prueba y se vinculan al resultado focal fresco; la aceptación frontend externa permanece atribuida a la confirmación del usuario.

## Dependencia de integración y publicación

La aceptación técnica local del marcador1 con SCRUM-487 ya está verificada en la evidencia de22.4. Por tanto, el antiguo hallazgo «SCRUM487 por hacer/marcador1 no aceptado» es histórico. Lo pendiente es vincular la versión compatible del consumidor a commits/PR que puedan integrarse junto al productor; los cambios Workflow/Terminar presentes en el checkout están fuera de estos checkpoints de SCRUM-485.

La consulta de GitHub confirmó que la [PR759](https://github.com/miguelurueta/DocuArchiCore/pull/759) está abierta y contiene únicamente siete artefactos OpenSpec iniciales. La búsqueda de `SCRUM-485` en los satélites y de `SCRUM-487` en coordinador/Services/Repository no identificó PRs. Esto describe esas búsquedas y no prueba ausencia de código compatible en todas las refs remotas.

Antes de cerrar20.5 y levantar la detención: resolver esa procedencia compatible de SCRUM-487, incorporar los checkpoints y artefactos a las ramas/PR reales, cerrar la aceptación funcional y producir evidencia del contexto final. La evidencia cacheada de SCRUM-451 no valida SCRUM-485 y no se reutiliza como aprobación. La preparación aislada no sustituye el manifiesto/validación final de publicación.

Quedan20.5,10.5 y10.6. No se publicaron PRs, se ejecutaron merges o escrituras Jira, ni se modificó React.
