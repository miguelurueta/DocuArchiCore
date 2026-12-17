# Refinamiento e implementación parcial — SCRUM-431

PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/817. Documentación propia: `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental`.

## Estado actual

4/43 tareas completas. D-03/D-07 permiten la entrega independiente del adaptador de Services con ContextoDocumentalRequest interno y paginación. Commit local `4f9b052d763df2fdf6f438bf56e3bb85626bcac5`, sin publicación satélite. 65 pruebas aprobadas: 22 del adaptador y 43 de regresión, cero fallos/omisiones. [Evidencia real y límites](../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/Adaptador/README.md), [normas transportadas](../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Traspaso-Services.md).

D-01 sigue pendiente de respuesta: aceptar solo radicado/Workflow acreditados o también idSolicitud aislado con su relación persistida. No se congeló el request HTTP ni se registró controller/DI. El lector común verifica originales; el resolver histórico SourceRef tampoco acredita una entrega de solicitud. No se declararon terminadas esas dependencias.

## Alcance de revisión

LEG: cuatro miembros revisados semánticamente y verificados con la herramienta local; evidencia en `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/Adaptador`. La revisión global architecture-review.json permanece pending, incluida apiErrorReview ERR-01..08 HTTP Production y E2E. El resultado de pruebas con dobles no acredita una API ni base real.

Las tres tareas iniciales completadas se conservaron. Se añadió y completó 4.9 con una sola responsabilidad y verificación principal; las otras 39 permanecen pendientes. El inventario inicial de 24 archivos se mantiene como histórico, no se reescriben sus hashes como si incluyeran este código posterior.

Contexto transversal regenerado previamente: openspec/context/multi-repo-context.md. Aplicar OPSXJ_BACKEND_RULES y DOC/LEG/ERR del coordinador explícitamente en cada traspaso hermano. No se ejecutó CI ni se publicaron/mergearon fuentes funcionales satélite.
