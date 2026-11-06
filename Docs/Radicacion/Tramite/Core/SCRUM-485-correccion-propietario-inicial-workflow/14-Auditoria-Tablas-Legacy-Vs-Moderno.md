# SCRUM-485 — Auditoría de registros contra el legado

Lectura de solo consulta: 2026-11-02T23:11:51.779Z; comprobación adicional de relaciones y filtros: 2026-11-02T23:15:01.442Z. Se compararon **2600456700100 del módulo viejo** y **2600456700101/0102 del nuevo**, con 171 columnas de ocho tablas principales por cada alta moderna. Se comprobaron además once tablas auxiliares mediante conteos por identificador o consecutivo. No se crearon altas ni se modificaron datos en esta auditoría.

**Dictamen: los vínculos y datos principales quedan coherentes, pero no todos los registros son funcionalmente equivalentes al legado. Se confirman dos problemas de compatibilidad.** El resultado de las 37 aserciones E2E originales permanece intacto; esas aserciones no cubrían la elegibilidad de la bandeja ENLASE ni la proyección legacy de fecha de auditoría. Complementa [13-E2E-Real-Comparacion-Legacy.md](13-E2E-Real-Comparacion-Legacy.md).

## Identificadores y estado actual

| Radicado | Registro | General | Respuesta | Estado DA | Auditoría | Tarea | Estado WF | Datos WF | Estado DA actual |
|---|---|---|---|---|---|---|---|---|---|
| 2600456700100 | 993 | 1166 | 738 | 274 | 3676 | 1091 | 2762 | 872 | 1 |
| 2600456700101 | 994 | 1167 | 739 | 275 | 3677 | 1092 | 2763 | 873 | 1 |
| 2600456700102 | 995 | 1168 | 740 | 276 | 3678 | 1093 | 2764 | 874 | 0 |

Hay exactamente una fila por tabla principal y registro, sin duplicados en ese alcance. Los dos pendientes 0100/0101 tienen estado DA 1 y 0102 tiene estado DA 0. No se compara la situación pendiente del histórico con la situación activa del segundo como si fueran el mismo momento. El hash de las ocho tablas de 0100 sigue coincidiendo con el obtenido antes/después de la E2E anterior.

## Resultado tabla por tabla

| Tabla | Columnas | Verificación y resultado |
|---|---|---|
| RAD_GESTION | 41 | Trámite, remitente, destinatario, asunto, anexos, folios, área y campos comunes coinciden con legacy. Fecha documental 2026-11-01 y vencimiento 2026-11-03 conservados. Flag_Flow 7. TipoRadicado INTERNA/2 y PLACA son diferencias de entrada declaradas, independientes entre sí. id_tipo_flujo_workflow queda NULL frente a 0; el lector legacy inspeccionado lo normaliza, sin demostrar equivalencia SQL universal. |
| ra_registro_general_radicacion | 7 | Vínculo al registro propio y consecutivos correctos; plantilla 67 y Flag_Flow 0. Las diferencias son los identificadores propios de cada alta. |
| ra_respuesta_radicado | 59 | Remitente externo como DESTINATARIO, responsable interno 144, requiere_respuesta, asunto y vencimiento coinciden. El nombre responsable solo presenta formato de espacios/mayúsculas. La nueva completa ruta 9, tarea 1092/1093 y actor Gestión 141; legacy deja estos tres campos NULL. TipoRadicado moderno 2 guardado. |
| ra_rad_estados_modulo_radicacion | 12 | Radicador 27, plantilla/registro y tarea propios correctos. 0101 pendiente 1 y 0102 activo 0. Ausencia de error representada como texto vacío frente a NULL. |
| ra_log_respuesta_radicado | 12 | Una auditoría por respuesta, actor 141, operación y CAMPOS con consecutivo/plantilla correctos. Fecha operativa reconstruible, **pero HORA_REGISTRO solo tiene hora en la nueva y el consumidor legacy lo utiliza como fecha completa**. |
| INICIO_TAREAS_WORKFLOW | 5 | Una cabecera por tarea, ruta 9 y fecha del alta propia coherentes. |
| ESTADOS_TAREA_WORKFLOW | 18 | Propietario Workflow 137, actividad 91, ruta 9 y datos de flujo coinciden. Selección inicial moderna conservada y duración 0 frente a NULL en legacy. **Marcador de Radicación 0 frente a 1 afecta al filtro ENLASE**. |
| DAT_ADIC_TARCONTABILIDADCCV | 17 | Consecutivo real, vínculo a tarea, gabinete y datos comunes correctos. estado_modulo_radicado=1 y FLUJO_TRABAJO_WF=0 en los tres; no confundir este marcador con el de ESTADOS_TAREA_WORKFLOW. |

Once tablas auxiliares revisadas: ra_entr_relacion_radicados, ra_relacion_radicados_respuestas, ra_registro_pqr, ra_anexos_respuesta, ra_log_radicados, ra_relacion_radicado_externo_expediente, ra_cierre_radicacion_auditoria, wf_log_estados_workflow, wf_log_workflow, tarea_pendiente y wf_gestion_tarea_usuario. Todas tienen cero filas vinculadas a estos casos, tanto en legacy como en los nuevos. No se declara una omisión por ese cero: el caso es alta nueva, sin relaciones, PQR, expediente, cierre ni gestión posterior. El catálogo actual del trámite 3 confirma tipo_tramite=1, util_tipo_modulo_envio=2, requiere_respuesta=1, activo_modulo_respuesta=1, tipo_activo_pqr=0 y obliga_exp_radicado=0.

## Hallazgo 1 — marcador inicial y actividad ENLASE

La actividad real 91 es ENLASE. En ClassListandoTareas.Listar_tareas_workflow, líneas 782..787, esa actividad omite el filtro dinámico estado_modulo_radicado=0. Los filtros de tareas de usuario/en espera sí exigen ESTADO_ACTIVIDA_MODULO_RAD=0 y no exigen selección nula en la rama del propietario. El legado crea el estado con marcador 1 (ClassRadicador.vb:1835); la nueva orquestación pasa 0 (RegistrarRadicacionEntranteService.cs:1342), que el repositorio guarda sin cambiar (RegistroRadicadoTareaWorkflowRepository.cs:168).

| Tarea / radicado | Marcador estado WF | Selección | Marcador DAT | Cumple predicados base WF legacy | Cumple predicados base correspondencia moderna |
|---|---|---|---|---|---|
| 1091 / 2600456700100 | 1 | NULL | 1 | No | No |
| 1092 / 2600456700101 | 0 | Con fecha | 1 | Sí | No |
| 1093 / 2600456700102 | 0 | Con fecha | 1 | Sí | No |

La consulta de solo lectura confirmó esos predicados con los registros reales. No se ejecutó la UI ni el endpoint completo de bandeja; los filtros de autorización, límite y rango de fechas del contexto pueden restringir adicionalmente los resultados. **La diferencia elimina la exclusión que el legado aplicaba a estas tareas mientras siguen en Radicación**, incluso en 0101 que está pendiente. Es un problema funcional preexistente del alta moderna que la ampliación conservó, no una nueva regresión atribuida sin evidencia a las ocho correcciones. La aserción E2E MARKERS_INITIAL_COMPLETE exigía explícitamente ese cero; demostraba el valor persistido, pero no que la regla fuera compatible con la bandeja legacy. Una prueba de corrección debe contrastar la exclusión de Radicación en ese consumidor y no repetir solamente el literal del productor.

Correspondencia moderna y correspondencia legacy exigen además Fecha_Seleccion IS NULL: los nuevos estados quedan fuera de esa lista por la selección moderna, no por un marcador 1. No afirmar que aparecen en ambas bandejas. La fecha de selección moderna fue una decisión previa para la terminación y se conserva en este diagnóstico. Un eventual ajuste del marcador necesita coordinarse con WorkflowTerminationPreparationResolver, que todavía rechaza RadicacionActivityState distinto de cero; no se debe cambiar el literal globalmente ni tocar históricos.

## Hallazgo 2 — fecha de auditoría incompleta para el consumidor legacy

El esquema actual permite texto en HORA_REGISTRO. El legado guarda fecha y hora completas; RegistroLogRespuestalBuilder.cs:128 genera únicamente HH:mm:ss. DATE_TRANS contiene la fecha y el instante se puede reconstruir, como hizo el arnés anterior. Sin embargo, Class_ra_log_respuesta_radicado.vb:115 y :313 seleccionan HORA_REGISTRO directamente como FECHA o FECHA_REGISTRO; no reconstruyen DATE_TRANS más hora.

| Respuesta / radicado | Proyección real HORA_REGISTRO AS FECHA_REGISTRO |
|---|---|
| 738 / 2600456700100 | 2026-11-01 10:53:46 |
| 739 / 2600456700101 | 17:53:50 |
| 740 / 2600456700102 | 17:54:44 |

La proyección del consumidor devuelve solo hora en las dos altas nuevas. No se ha perdido la fecha en toda la base: DATE_TRANS y CAMPOS la conservan. Sí existe una incompatibilidad concreta en el valor que devuelve ese listado. El formato de hora sola ya existía antes de la ampliación; clasificarlo como diferencia técnica de otro evento fue insuficiente. La corrección futura debe preservar el instante compartido completo en el campo que esos consumidores usan como fecha, con pruebas de dicha proyección.

## Evidencia y límites

Se aprobaron 27 comprobaciones nuevas de integridad/coherencia; no se presentan como aprobación de los dos hallazgos funcionales. [Reporte sanitizado completo](Evidencias/auditoria-tablas-legacy-vs-moderno-2026-11-02.json) incluye el inventario de 171 columnas por cada registro moderno, clasificación de cada comparación, identidades, conteos auxiliares, predicados ejecutados, proyección de auditoría y hashes de fuentes. Los valores documentales se omiten y el snapshot completo queda privado en .tmp. Comandos de lectura ejecutados: node .tmp/scrum485-implementation/auditar-registros-actuales.cjs; node .tmp/scrum485-implementation/auditar-relaciones-y-filtros.cjs y su repetición --filters-only, que incluye expresamente la selección nula exigida en correspondencia.

Este resultado certifica la comparación de estos tres radicados en el alcance enumerado, no todas las configuraciones ni todos los datos de la base. No se ejecutaron más altas, envíos, terminaciones ni cambios de registros históricos. Publicación y merge siguen detenidos y la revisión integral continúa abierta por estos hallazgos.
