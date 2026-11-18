# Refinamiento SCRUM-495

Fecha: 2026-11-18. Estado: plan local listo para implementar; sin aprobación de comportamiento ni publicación remota de este refinamiento.

Se sustituyó el esqueleto genérico por el contrato de Prompt BE-05: endpoint nuevo de sugerencias por consecutivo, contexto documental, configuración operativa y errores completos. La inspección de 25 fuentes y siete checkouts está en `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/inspeccion-fuentes-planificacion.json`. Se conserva el estado inicial de los artefactos en `Evidencias/Inicio` de esa carpeta.

El usuario pidió comprobar nombres genéricos antes de continuar. LEG v1 cubre métodos/interfaces/constructores, pero no la nomenclatura de tipos y propiedades por separado; tampoco una regex demuestra que ProcesarDatosAsync describa una responsabilidad. El plan exige revisión semántica LEG por miembro/hash y revisión manual adicional de clases/interfaces/servicios/repositorios/modelos/DTO/propiedades, con manifiesto independiente y nombres de dominio propuestos. No se ha modificado el validador global ni se ordena renombrar código histórico.

El plan contiene 14 decisiones D-01..14, 14 requisitos RQ-01..14 y 67 tareas: 23 S, 44 M. Sólo tres tareas de inspección/refinamiento están completas; las otras 64, incluyendo implementación, E2E y cierre, siguen pendientes. El orden compatible de PR se ajusta a ProjectReference real: DTOs → Models → Repository → Services → API → Core. El parser nativo OPSXJ debe reconocer seis filas, final_integration/full_reconstruct en Core y política final_pr_only; no se sustituye por un texto libre.

Antes de implementar, tareas 2.1..2.4 acreditan columnas de contexto, candidatos reales, compatibilidad con detalle y checkouts aislados desde bases actuales sin alterar cambios ajenos. La evidencia anterior de SCRUM-491/496/492/493/494 es antecedente, no PASS nuevo. La falta de datos, la ambigüedad que impida abrir detalle o el coste no acreditado no se ocultan como éxito.

La E2E prevista usa login real y API completa con MySQL local y oráculo SQL independiente. Pruebas de configuraciones inválidas y dependencia caída se ejecutarán de forma controlada, sin corromper la base compartida. No se reutilizan autorizaciones antiguas de fixtures. React sólo lectura, integración/prompt separados, sin afirmar prueba visual; no Docker.

Validación de este refinamiento: OpenSpec estricto, referencias de contexto, formato/cobertura de tareas, consistencia de grafo y parser de composición, hashes de fuentes, preservación de estados satélite y enlaces locales. Resultados sanitizados en `Evidencias/validacion-planificacion.json`, `Evidencias/composicion-planificacion.json` y `Evidencias/validacion-cli-planificacion.json`. Los estados ERR/LEG/DOC/runtime en architecture-review siguen pendientes; estas comprobaciones del plan no los aprueban.
