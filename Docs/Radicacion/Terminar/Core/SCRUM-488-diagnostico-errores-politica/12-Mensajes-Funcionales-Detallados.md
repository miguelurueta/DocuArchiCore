# SCRUM-488: mensajes funcionales detallados

El usuario autorizó ampliar los mensajes de error de la consulta GET `/api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`. La fábrica existente selecciona `errors[].UserMessage` por condición y causa tipadas; el texto explica el bloqueo y orienta al usuario. Se mantienen `message`, `errors[].Message`, códigos públicos, HTTP, casing, permisos y modalidades exitosas. Sin diagnóstico reconocido se conserva el texto del catálogo.

| Condición comprobada | Mensaje para el usuario |
|---|---|
| Sin vínculo | El radicado no tiene una tarea Workflow vinculada. Solicite revisar el vínculo antes de continuar. |
| Propietario distinto | La tarea no está asignada a su usuario. Actualice la lista o consulte al responsable de la asignación. |
| Respuesta incompleta | La respuesta está incompleta. Revise que esté confirmada y tenga completos los datos requeridos antes de continuar. |
| Aprobación pendiente | La respuesta tiene una aprobación pendiente. Una vez aprobada, vuelva a consultar para continuar. |

Los textos son constantes controladas: excluyen SQL, secretos, rutas, excepciones crudas e identidad de otros usuarios. Las causas conocidas de dependencia tienen prioridad sobre el motivo funcional para evitar presentar una lectura fallida como ausencia de datos. Una solicitud sin token sigue recibiendo 401 de autenticación, sin atribuirle un mensaje producido por el controlador.

React ya prioriza `UserMessage` al mostrar el error de la política; sus seis suites se ejecutaron sin cambios de frontend: 182/182 pruebas aprobadas en [resultado](evidencias/react-mensajes.json).

Implementación Services: `50b127aeaac09523fa4dcad85927857db321182e`. Pruebas Core: `b0e3b5dfabe7905b4ad2272fd4d13ddd833bb00b`. La validación Docker se registra con hashes de fuentes y binarios, cuerpos HTTP Production, correlación y comprobación de ausencia de escrituras. Las ejecuciones anteriores de [la matriz Docker](11-Matriz-Sintetica-Docker.md) conservan su alcance histórico; no certifican por sí solas estos textos nuevos.

Aplican [ERR-01 a ERR-08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01 a LEG-08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01 a DOC-08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Este incremento conserva separada la documentación de SCRUM previos enlazada en el [resumen](01-Resumen.md).

Verificación vigente: 173/173 pruebas .NET aprobadas, incluidas 24/24 integraciones con datos sintéticos en Docker. [Tabla con cada mensaje observado](evidencias/docker-runs/scrum488matrix-4a08cd1d2c08/docker/resultados.md), [resultado y hashes](evidencias/docker-runs/scrum488matrix-4a08cd1d2c08/docker/resultados.json) y [TRX](evidencias/docker-runs/scrum488matrix-4a08cd1d2c08/docker/scrum488-docker.trx). LEG: 42 miembros revisados; DOC: 334 símbolos, cuatro diagramas y un caso de uso contrastados con el código.
