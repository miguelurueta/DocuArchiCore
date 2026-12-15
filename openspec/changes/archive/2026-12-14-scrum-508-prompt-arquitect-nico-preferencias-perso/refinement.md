# Refinamiento SCRUM-508

Estado: diseño y especificación concretados para revisión previa a implementación. Este documento no confirma aprobación OpenSpec ni ejecución del backend.

## Sustitución del scaffolding

La propuesta genérica sobre creación de tooling Jira se reemplaza por la capacidad account-sidebar-preferences. Se sustituye el delta genérico jira-scrum-508 por un contrato funcional con 18 requisitos. Los 38 pendientes genéricos se reorganizan en 42 tareas con área, origen y verificación: dos puntos de refinamiento realizados, 40 pendientes. No había tareas completadas previas que se eliminaran.

## Trazabilidad de decisiones

| Decisión | Requisitos principales | Resultado |
|---|---|---|
| D-01 | RQ-01, RQ-07, RQ-17 | dos operaciones propias y fronteras por capa |
| D-02 | RQ-04, RQ-05, RQ-07 | binding estricto y catálogos ordinales |
| D-03 | RQ-01, RQ-02, RQ-03 | propietario directo acreditado entre módulos |
| D-04 | RQ-08, RQ-15 | tabla y FK únicas, RESTRICT y retención |
| D-05 | RQ-08, RQ-09, RQ-10, RQ-11, RQ-12, RQ-14 | creación/cambio/revisión/no cambio/overflow/atomicidad |
| D-06 | RQ-07, RQ-13, RQ-14, RQ-15 | UTC, precisión real, durabilidad y resultado incierto |
| D-07 | RQ-01, RQ-03, RQ-16 | códigos públicos, causas y diagnóstico seguro |
| D-08 | RQ-01, RQ-04, RQ-07, RQ-17 | compatibilidad de handler, binding y DI |
| D-09 | RQ-17, RQ-18 | secuencia compatible y reconstrucción final |
| D-10 | RQ-16, RQ-18 | normas, documentación propia y evidencia vigente |

## Aclaraciones sobre la exploración

- Los códigos 401/403 y el comportamiento del límite de revisión se concretan en D-07/D-05; la exploración y el prompt se conservan como antecedentes sin edición retroactiva.
- Se acredita el vínculo directo; una inversa discrepante no decide por sí sola la identidad.
- DATETIME del entorno observado no garantiza fechas diferentes para dos cambios dentro del mismo segundo. No se inventan instantes futuros para forzarlo.
- La composición real debe conservar ResultadoAutorizacionActualizacionTipologia, no sustituirlo por un handler excluyente del sidebar.
- Models ya depende de DTOs; el PR Plan y el estado siguen ese orden con dependencias explícitas y Topology template none.

## Validación prevista del refinamiento

OpenSpec estricto, contrato del estado/topología, PR Composition Strategy, enlaces, cobertura D/RQ/tareas y hashes de las fuentes revisadas. El control no acredita HTTP, MySQL, concurrencia o Production. No se activan flags de aprobación OpenSpec ni se marcan pruebas de implementación como completadas.

La revisión y prueba de código productivo, entrega local, manifiesto final y aprobación de publicación continúan pendientes según tasks.md. La tarea 1.3 verifica primero la conexión del runtime actual; no se presenta el acceso antiguo como prueba de compatibilidad del conector.

## Unidad de CI del refinamiento

La primera ejecución del PR #813, run `49127252615`, quedó bloqueada por `OPSXJ_PLAN_POST_SNAPSHOT_NOT_ALLOWLISTED` (`functional_change_after_attestation_snapshot`): intentaba reutilizar evidencia de la publicación documental después de cambiar artefactos OpenSpec. Se conserva el manifiesto histórico de PR #812 en `Docs/Architecture/PreferenciasUsuario/Publicaciones/2026-12-12-prompt-sidebar/` y se fija una unidad nueva para el refinamiento. No se cambian workflows ni allowlists.

El manifiesto de esta fase fija un snapshot de planificación y las seis dependencias backend existentes. La validación de esa unidad acredita su reconstrucción y los documentos presentes; no prueba los endpoints aún no implementados. El manifiesto final funcional debe regenerarse con los commits de implementación según la tarea 10.1.

## Secuencia verificable del 14-12-2026

La estrategia aprobada sigue siendo multi_repo_compatible_sequence y full_reconstruct final_pr_only. Se aclaran 10.1–10.3 como preparación de la candidata local: exigir dependencias ya publicadas antes de poder publicarlas producía una dependencia circular. 10.4 conserva expresamente la fijación de los siete SHA integrados y la reconstrucción remota final antes del merge de Core. No se marcan ejecutados publicación, merge, reconstrucción remota ni cierre; no se usan ForceIncompleteTasks ni dispensas de revisión.

## Correcci?n de evidencia E2E ? 14-12-2026

El usuario se?al? la ausencia de un recorrido E2E real. Se reabri? 8.7 y la revisi?n 10.3: el inventario vac?o y las pruebas HTTP focales no acreditaban login real. Se incorpor? un runner reproducible que arranca Program.cs en Production, autentica dos cuentas sint?ticas contra MySQL 5.1.37 y verifica 15 pasos, incluyendo concurrencia, aislamiento, reinicio y consulta SQL independiente. La ejecuci?n completa y su limpieza aprobaron; se conserva el primer intento fallido por detecci?n de cierre del proceso. Evidencia: Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Evidencias/E2E/resultado.json. No se ampl?a el alcance a React/navegador ni se a?aden trabajos de CI.
