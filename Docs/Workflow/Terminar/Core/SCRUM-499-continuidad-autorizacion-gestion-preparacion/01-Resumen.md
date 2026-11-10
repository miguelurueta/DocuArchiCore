# SCRUM-499 — continuidad de autorización Gestión / Preparación

Corrección implementada sobre el lector de Preparación. El responsable operativo se valida mediante ID_REMIT_DEST_INT, identidad Gestión habilitada, permiso, empresa, área y asignación Workflow vigente. id_usuario_gestion_propietario no concede acceso por sí solo. Por decisión posterior D-08, las nuevas altas lo inicializan con el mismo destinatario de ID_REMIT_DEST_INT y conservan al autor en Q07.

Antecedentes: [SCRUM-418](../SCRUM-418-terminar-tarea-completar-gestion/01-Resumen.md) y [SCRUM-472](../../../../GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/01-Resumen.md). Sus resultados históricos se conservan; la evidencia nueva pertenece a esta carpeta.

## Estado comprobado

- La prueba inicial reproduce PREPARACION_FORBIDDEN con responsable B y propietario A distintos.
- La corrección pasa 605 pruebas focales/regresiones; una prueba opcional de contenedor SQL Server permanece omitida.
- La revisión inicial de legibilidad cubrió 10 miembros; la ampliación vigente cubre 16, con excepciones de firmas compatibles justificadas por miembro.
- E2E-01..05 pasaron con API completa Production, MySQL real aislado y cinco logins sintéticos reales: entrega A a B, acceso de B, rechazo A/C, caso coincidente, repetición/replay y negativos. Evidencias/04-E2E-Real.json registra HTTP, correlación, snapshots y hashes.
- La validación documental local vigente contrasta 100 símbolos, cuatro diagramas y tres casos de uso; no certifica cobertura UI ni comportamiento fuera del alcance.

El usuario confirmó después la validación manual exitosa del radicado 2600456700156 desde radicación y envío a Gestión, con resultado todo OK. La tarea 4.8 queda aceptada por reporte del usuario en Evidencias/17-Validacion-Manual-Usuario.json; no se presenta como captura HTTP ni como correlación del fallo histórico. La revisión arquitectónica local final está aprobada; publicación, dependencias y CI remotos permanecen pendientes. El usuario autorizó corregir el plan dentro de SCRUM-499: Repository, Services y API figuran ahora como implementación, con snapshot inicial y revisión trazable. Este ajuste no aprueba la prueba manual ni la publicación. El archivo y cierre requieren los merges correspondientes.

## Entregables

- [Cambios](02-Cambios-Tecnicos.md), [casos de uso](02-Modelo-De-Requerimientos.md), [traspasos](03-Traspaso-Repos.md), [funciones](04-Funciones.md).
- [Pruebas](05-Pruebas.md), [contratos HTTP](05-Contratos-Api.md), [frontend](06-Documento-Tecnico-Frontend.md), Diagramas/ y Evidencias/.
- Refinamiento y tareas: openspec/changes/scrum-499-corregir-continuidad-de-autorizacion-del/.

## Ajuste de Radicación solicitado por el usuario

Implementado en [carpeta propia de Radicación](../../../../Radicacion/Tramite/Core/SCRUM-499-responsable-inicial-respuesta/01-Resumen.md). Evidencias/09-Pruebas-Alta.json registra 308 pruebas aprobadas sin omisiones, incluida la escritura SQL real aislada; Evidencias/10-Revision-Legibilidad-Ampliada.json registra 14 miembros revisados. La E2E anterior no cubría el alta HTTP; la ampliación aprobada se registra en Evidencias/14-E2E-Desde-Alta-Real.json. La aceptación manual posterior del usuario consta en la evidencia 17.

## Correcciones 2.8/2.9 y verificación vigente

IdPropietario se conserva y se obtiene de ID_REMIT_DEST_INT tanto en Contexto como en la huella. No se cambia la columna física ni se muta el contexto recibido. La referencia canónica anterior se conserva si ambos IDs ya coincidían. Evidencias/11-Pruebas-Proyeccion.json registra 317 pruebas aprobadas sin omisiones, con HTTP Production y SQL real aislado; Evidencias/12-Revision-Legibilidad-Proyeccion.json registra 16 miembros revisados. La cobertura documental vigente de este alcance es 100 símbolos, cuatro diagramas y tres casos de uso; los reportes anteriores conservan su alcance histórico. La E2E completa desde el alta HTTP pasó con cinco escenarios y limpieza acreditada; la aceptación manual posterior del usuario consta en la evidencia 17.

La E2E adicional desde alta real está aprobada: ver [evidencia 14](Evidencias/14-E2E-Desde-Alta-Real.json). Radicado exclusivamente sintético 269002900100001, eliminado con sus dos esquemas al cerrar la prueba.
