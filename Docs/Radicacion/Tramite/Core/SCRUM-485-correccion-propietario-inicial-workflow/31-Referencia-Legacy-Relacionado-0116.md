# Referencia del legado: radicación relacionada2600576700116

Referencia suministrada por el usuario mediante captura del módulo legado y consecutivo **2600576700116**. Su lectura inicial fue de solo lectura, anterior a la implementación de RQ-27. Actualización: la E2E moderna corregida2600576700118 está documentada en [32 — implementación y comparación](32-Implementacion-Y-E2E-Radicacion-Relacionada.md). Este documento conserva los datos originales del legado. Antecedente: [plan de tareas29.1..29.15](30-Plan-Radicacion-Relacionada-Y-E2E-Real.md).

## Relación efectivamente guardada

| Dato | Valor comprobado |
|---|---|
| Nuevo radicado padre | 2600576700116 |
| Documento padre / plantilla | 1009 / 67 |
| `Tipo_radicado_plantilla` | 3, relacionado |
| Relación registrada | ID_RELACION1 |
| Radicado hijo existente | 2600576700082 |
| Documento hijo real / plantilla | 975 / 67 |
| Documento hijo almacenado en la relación legacy | 0 |
| Plantilla padre / hijo en la relación | 67 / 67 |

Hay exactamente una relación; contiene el consecutivo completo del padre y el hijo seleccionado. Confirma la orientación encontrada en código: padre=nueva radicación, hijo=radicación existente. La representación histórica del hijo0 se conserva en la referencia; la futura implementación debe resolver su identidad real sin modificar esta fila.

## Parámetros persistidos frente a la captura

| Parámetro | Captura aportada | Base de datos del116 |
|---|---|---|
| Trámite | DERECHOS DE PETECION | **TUTELAS, ID3** |
| Fecha documental | 2026-10-29 | 2026-10-29 |
| Vencimiento | 2026-11-17 | **2026-11-04** en documento y solicitud de respuesta |
| Folios | 1 | 1 |
| Relacionado | 2600576700082 | 2600576700082 |

El usuario aclaró posteriormente: «despues tome tutela». Por ello la captura precede a su selección final de TUTELAS. El trámite3 configura un día de vencimiento; no se atribuye la diferencia exacta de fechas a una función sin inspección adicional. Para comparar entradas idénticas, el arnés usa los parámetros persistidos del caso y declara las diferencias respecto de la captura; no mezcla la entrada DERECHOS DE PETECION con la referencia guardada como TUTELAS.

El resto de los valores completos del documento y sus campos se conservaron en una instantánea privada para construir la entrada comparable. No se copian contenido documental ni datos personales a esta evidencia pública.

## Tablas e identidades vinculadas

| Tabla / grupo | Filas del padre | Datos relevantes |
|---|---|---|
| RAD_GESTION | 1 | Documento1009, trámite3, relacionado3, expediente0, flujo0, Flag_Flow7, radicador27 |
| ra_registro_general_radicacion | 1 | Identidad documental y consecutivo coincidentes |
| ra_entr_relacion_radicados | 1 | Padre0116 → hijo0082, con documento hijo0 legacy |
| ra_respuesta_radicado | 1 | Solicitud746, ID_TAREA_WF0 e ID_RUTA_WF0 |
| ra_log_respuesta_radicado | 1 | Auditoría inicial de la solicitud |
| ra_rad_estados_modulo_radicacion | 1 | Estado289, **pendiente1**, tarea1103 |
| INICIO_TAREAS_WORKFLOW | 1 | Tarea1103, ruta9 |
| ESTADOS_TAREA_WORKFLOW | 1 | Propietario Workflow137, actividad91, marcador1, selecciónNULL, flujo/nodo0 |
| DAT_ADIC_TARCONTABILIDADCCV | 1 | Consecutivo2600576700116 |

La configuración comprobada del trámite es tipo_tramite1, habilitado, util_tipo_modulo_envio2, requiere_respuesta1, obliga_exp_radicado0, ruta9 y gabinete15. Estos datos no se confunden con relacionado3.

La solicitud legacy746 sin identidad Workflow, el estado DA ya pendiente y la selección WorkflowNULL son **observaciones de esta referencia**, no instrucciones para alterar la implementación moderna aceptada. En la comparación futura deben distinguirse los cambios de ciclo de vida y las diferencias modernas ya acordadas; no exigir igualdad indiscriminada ni reparar el legado para obtenerla.

## Evidencia y trabajo restante

[Resultado sanitizado de la lectura](Evidencias/referencia-legacy-relacionado-0116.json): cardinalidades, seis columnas, IDs, configuración, hashes privados y procedencia de la captura. Se conservaron las instantáneas completas en `.tmp/scrum485-relacionado-legacy-0116`, sin conexiones ni tokens en la evidencia pública. Las consultas no modificaron el padre, el hijo, sus tareas ni los contadores.

La lectura original de la referencia no acreditaba implementación. Posteriormente se implementó RQ-27 y se comparó el nuevo2600576700118 con0116, conservando esta referencia intacta. El fixture0117 con entrada reconstruida incorrectamente se mantuvo como evidencia y pasó a pendiente por autorización del usuario. La aceptación automática está documentada en32; la aprobación posterior del usuario del resultado0118 se registra por separado en32, sin atribuir una observación de pantalla no descrita. Los cinco pendientes globales conservan su estado explícito.
