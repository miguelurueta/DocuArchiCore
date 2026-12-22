# Causa del 404 del contexto multipágina

Actualización posterior autorizada: la respuesta 586 ya tiene **ID_TAREA_WF=803**. El diagnóstico siguiente conserva la evidencia anterior, cuando el campo contenía 139.

Diagnóstico contrastado con código y consultas SELECT sobre las mismas conexiones Production DA/WF utilizadas por el runner. No se ejecutó DDL/DML ni se cambió el código productivo. Fecha UTC de lectura: 2026-12-20T01:33:23.694Z.

## Respuesta 586 — 404 confirmado

[Diagrama textual detallado del recorrido fallido](Diagramas/Flujo-Detallado-Fallo-404-Respuesta-586.txt): entrada real, frontera HTTP, controller, servicios, consulta exacta, bifurcaciones, propagación del error y efecto sobre el runner. Distingue el intento histórico de la actualización posterior a tarea 803.

Entrada real: POST /api/GestionCorrespondencia/solicitudes/contexto-documental con {"idRespuestaRadicado":586}, login normal actor 136. Respuesta real: HTTP 404, GD_DOCUMENT_CONTEXT_NOT_FOUND, Stage=context.

| Dato consultado | Resultado real |
|---|---|
| ra_respuesta_radicado, ID_RESPUESTA_RADICADO=586 | Existe; RADICADO=2200466700090, ID_RUTA_WF=9, ID_TAREA_WF=139, GABINETE e ID_IMAGEN null. |
| CORRESPO, ID=9666 | Existe; ENLASE=2200466700090, PAG=4. |
| rutas_workflow, id_Ruta=9 | Existe: CONTABILIDADCCV. |
| estados_tarea_workflow, Inicio_Tareas_Workflow_id_Tarea=139 | 0 filas, incluso sin filtros operativos. |
| DAT_ADIC_TARCONTABILIDADCCV, INICIO_TAREAS_WORKFLOW_ID_TAREA=139 | 0 filas. |
| Consulta de ResolveWorkflowTaskAsync con joins y filtros reales | 0 filas. |

Recorrido exacto:

```text
SolicitudDocumentalContextService.ConsultarContextoSolicitudAsync
 -> ResolverRespuestaAutorizadaAsync: fila y responsable acreditados
 -> ResolverGabineteRespuestaAsync: hay ruta/tarea => WORKFLOW
 -> ContextoDocumentalRadicadoService.ResolveAsync
 -> WorkflowContextResolver.ResolveAsync
 -> ContextoDocumentalRepository.ResolveWorkflowTaskAsync
    ruta 9 existe; tarea 139 no produce filas
    tasks.Length == 0 => ContextoDocumentalQueryStatus.NotFound
 -> ContextoDocumentalRadicadoService: NotFound => HTTP 404 / GD_DOCUMENT_CONTEXT_NOT_FOUND
 -> ResolverGabineteRespuestaAsync propaga el rechazo
 -> SolicitudDocumentalContextErrorResponseFactory conserva código y estado
```

El contraste por RADICADO encuentra la tarea real **803**, no 139. El valor 139 coincide con Relacion_Workflow del usuario Gestión 136, pero esa coincidencia no demuestra qué proceso histórico escribió el valor incorrecto en ID_TAREA_WF. La fila de estado de tarea 803 para el usuario Workflow 139 tiene Fecha_Seleccion y Fecha_Fin=2022-10-25 18:39:07; la fila abierta pertenece a actividad 97, con id_usuario=null. Por eso sustituir automáticamente 139 por 803 tampoco acredita acceso operativo: el resolutor conserva controles de actividad, estado y asignación directa. El caso aprobado de una página usa tarea 1142, cuya fila del usuario139 está abierta y sin selección/fin.

La referencia persistida a tarea 139 no se puede resolver en el WF configurado. La lectura no permite afirmar quién la escribió ni si existió antes en otra base. La existencia del PDF y su OCR no acredita por sí sola un contexto Workflow ni sustituye autorización vigente.

## Corrección del diagnóstico anterior — respuesta 710

El intento alternativo fue **HTTP 403 / GD_DOCUMENT_CONTEXT_FORBIDDEN**, no 404. La descripción general del runner REAL_CONTEXT_NOT_AUTHORIZED no distinguía ambos casos.

La fila 710 existe y carece de gabinete/referencias WF; el servicio elige Radicación. ra_rad_estados_modulo_radicacion contiene su radicado 2600466700062 con id_usuario_radicado=27. El actor Gestión 136 acredita IdUsuarioRadicador=30. La consulta filtrada por ese actor devuelve 0 filas; la consulta de existencia sin actor encuentra el radicado y ResolveRadicacionAsync devuelve Forbidden. Se conserva la restricción de acceso.

## Evidencia y consecuencia

[Consultas y filas reales](Evidencias/Diagnostico-404/consultas-contexto.json), [contraste de referencias y actor](Evidencias/Diagnostico-404/contraste-referencias.json), [rechazos HTTP originales](Evidencias/Diagnostico-404/rechazos-http-reales.json), [resultado y hashes de fuentes](Evidencias/Diagnostico-404/resultado.json).

Para acreditar el E2E multipágina del índice se necesita un contexto real resoluble y autorizado. Cambiar referencias de negocio o añadir un fallback para históricos requiere identificar la fuente correcta y revisar las reglas de autorización/contrato; este diagnóstico no modifica datos ni omite validaciones para hacer pasar la prueba. El estado de la tarea 9.13 sigue siendo implementación verificada con aceptación multipágina del índice pendiente.

## Actualización aplicada por instrucción del usuario

Se ejecutó la corrección puntual 139 → 803 en la respuesta 586, verificando ruta 9, radicado 2200466700090 y la relación real con la tarea 803. Se confirmó una fila afectada dentro de transacción y se releyó después del commit. No se modificaron estados/asignaciones Workflow; no se declara nueva ejecución HTTP ni E2E por esta actualización.

[Entrada autorizada](Evidencias/Correccion-Referencia-WF-586/2026-12-20T01-41-33-304Z/entrada.json), [antes/después y commit](Evidencias/Correccion-Referencia-WF-586/2026-12-20T01-41-33-304Z/resultado.json), [SQL exacto](Evidencias/Correccion-Referencia-WF-586/2026-12-20T01-41-33-304Z/actualizacion.sql).
