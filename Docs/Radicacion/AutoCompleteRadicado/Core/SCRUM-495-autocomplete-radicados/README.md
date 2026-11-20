# SCRUM-495 — Autocomplete de radicados

SCRUM-495 está cerrado: seis PR integrados, archivo [#789](https://github.com/miguelurueta/DocuArchiCore/pull/789) verificado en `origin/main`, entrega final de siete repositorios con compilación aprobada y Jira **Finalizado**. Las 67 tareas están completas y los seis repositorios quedaron PRIVATE. Véase [la evidencia de cierre](Evidencias/cierre-flujo.json).

Documentación técnica de `POST /api/radicacion/radicados/autocomplete`, organizada por componente y SCRUM según el [estándar de APIs](../../../../Architecture/Core/Skills/backend-architecture-review-skill-draft.md). Implementación, entrega development y aceptación E2E por frontera backend acreditadas; revisión global y publicación pendientes.

| Documento | Contenido |
|---|---|
| [01 — Resumen](01-Resumen.md) | Objetivo, alcance, repositorios y estado comprobado. |
| [02 — Modelo de requerimientos](02-Modelo-De-Requerimientos.md) | Actores, reglas, casos de uso y aceptación. |
| [03 — Cambios técnicos](03-Cambios-Tecnicos.md) | Tabla por repositorio, responsabilidades, dependencias y acceso a datos. |
| [04 — Funciones](04-Funciones.md) | Inventario Roslyn completo con firmas, parámetros, retornos y atributos. |
| [05 — Contratos API](05-Contratos-Api.md) | HTTP, autenticación, request, respuesta, errores y ejemplos. |
| [06 — Documento técnico frontend](06-Documento-Tecnico-Frontend.md) | Integración y capturas reales sanitizadas; implementación React separada. |
| [07 — Pruebas](07-Pruebas.md) | 67 pruebas controladas, 225 regresiones, 30 casos reales de entrada/salida y 5 de cambio de usuario aprobados; tooling verificado por separado. |
| [08 — Observabilidad](08-Observabilidad.md) | Correlación, diagnóstico seguro, logs y límites operativos. |
| [09 — Riesgos y compatibilidad](09-Riesgos-Y-Compatibilidad.md) | Aislamiento entre contextos, coste y límites; configuración saliente corregida con autorización. |
| [10 — Inventario técnico](10-Inventario-Tecnico.md) | Mapa de fuentes, modelos, campos y conjunto revisado. |

Diagramas independientes: [casos de uso](Diagramas/01-Casos-De-Uso.md), [secuencia](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md) y [clases](Diagramas/04-Clases.md).

Antecedentes: [componente SCRUM-55](../../SCRUM-55-Diagramas.md), [prompt BE-05](../../../../Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md) y [resolver compartido SCRUM-491](../../../../Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md). SCRUM-496 aporta la selección operativa; SCRUM-492/493/494 son antecedentes de compatibilidad, con documentación y evidencias propias. Este ticket no modifica React.

Seguimiento: [tareas OpenSpec](../../../../../openspec/changes/archive/2026-11-19-scrum-495-prompt-be-05-api-nueva-de-autocomplete-c/tasks.md), [traspaso de implementación](Traspaso-Implementacion.md), [convención de nombres](Convencion-Nombres.md), [plan E2E](Plan-E2E.md) y [ajuste saliente autorizado y ejecutado](Plan-Ajuste-Saliente.md).

La evidencia histórica se conserva con sus hashes y rutas originales. La [trazabilidad de reubicación](Evidencias/reubicacion-documental.json) permite resolver esas rutas; no convierte ejecuciones anteriores en pruebas nuevas. La consistencia documental local se informa separada de la aceptación funcional.

La [preparación local de publicación](Preparacion-Publicacion.md) conserva los seis borradores y la fotografía de sus dependencias al prepararlos. La aceptación de 8.5 se completó después; antes de publicar se deben renovar los vínculos al conjunto final y completar la revisión global. Las tareas terminales siguen pendientes.

El [E2E de 8.5](E2E-8.5-Cambio-Contexto.md) incorpora el runner A→B→A, configuración y comandos. Permite la misma empresa/fuente y documentos compartidos según la habilitación existente. La ejecución real pasó con el [perfil B existente](Evidencias/perfil-b-e2e-8.5.json); su construcción y pruebas controladas mantienen evidencia separada.

## Revalidación después de integrar main

Las bases actuales se integraron sin conflictos y sin cambiar los archivos propios del autocomplete. El conjunto renovado aprobó 67 pruebas focales, 225 regresiones, DOC de 79 símbolos, LEG, reconstrucción completa, Swagger y 35 casos reales (30 de entrada/salida y cinco de cambio de usuario). Los snapshots documentales permanecieron iguales y los hosts propios se cerraron. El broker de correo se desactivó solo para estos hosts de prueba.

Las fuentes y resultados actuales constan en [la actualización de bases](Evidencias/actualizacion-bases-main.json) y [la revalidación real](Evidencias/revalidacion-bases-runtime.json). Los resultados anteriores y sus hashes se conservan con sus unidades originales; esta revalidación no certifica CI ni entrega final.

## Integración de satélites y manifiesto de CI

Los cinco PR satélite se integraron por dependencia con CI satisfactorio: DTOs, Models, Repository, Services y API. [Las ejecuciones y asociaciones reales](Evidencias/integracion-satelites.json) conservan los estados observados y commits de merge. [El manifiesto](../../../../../openspec/changes/archive/2026-11-19-scrum-495-prompt-be-05-api-nueva-de-autocomplete-c/build-manifest.json) fija los siete repositorios del conjunto. [La comparación por árbol](Evidencias/manifiesto-integracion.json) acredita que los satélites integrados conservan las fuentes validadas localmente. El CI del coordinador, su merge, la entrega final, el archivo y Jira mantienen sus propios controles pendientes al registrar esta evidencia.
