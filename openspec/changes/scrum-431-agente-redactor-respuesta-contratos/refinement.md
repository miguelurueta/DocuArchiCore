# Refinamiento — SCRUM-431

Continuación autorizada por el usuario después del arranque no interactivo. PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/817.

La documentación propia queda en `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental`. Antecedentes y fuentes se enlazan allí; no se acumula esta entrega en SCRUM-430/450. [Inventario estático y commits](../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/Refinamiento/inventario-estatico.json), [requerimientos en refinamiento](../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/02-Modelo-De-Requerimientos.md), [inventario de pruebas](../../../Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Pruebas/Inventario-E2E.md).

D-01 pendiente de información del responsable: admitir solo radicado/contexto Workflow acreditados o también idSolicitud aislado con relación persistida. Se presentó la pregunta durante la continuación; no se interpreta silencio como aceptación. El diseño y las 42 tareas genéricas siguen pendientes de concretar; ningún desarrollo, build o E2E se marca completado.

Se localizaron consulta legacy, resolutores RA/WF, envelope común, identidad canónica y lectores. El lector actual verifica originales durante la vigencia; no se declara compatible con la restricción online del prompt. El resolver histórico de SourceRef no acredita solicitud. Las dependencias incompletas se conservan como tales.

Normas de implementación: openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC), REGLA-LEGIBILIDAD-METODOS.md (LEG) y REGLA-DIAGNOSTICO-ERRORES-API.md (ERR); trasladar enlaces a cada repo hermano. Contexto transversal: openspec/context/multi-repo-context.md; regenerado con el generador existente; la salida quedó en .tmp/scrum431-context-refresh.log.

Verificaciones completadas: 2.4 clasifica la entrega como API nueva por su ruta propia; 2.5 concreta y crea la carpeta técnica del SCRUM; 3.2 mantiene la referencia expresa a OPSXJ_BACKEND_RULES en propuesta/diseño. Las otras 39 tareas permanecen pendientes; la descomposición atómica se conserva pendiente de D-01.
