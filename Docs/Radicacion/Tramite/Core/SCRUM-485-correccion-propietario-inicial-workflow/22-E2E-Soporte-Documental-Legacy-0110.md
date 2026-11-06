# SCRUM-485 — E2E de soporte documental DEMANDAS frente al legado 0110

Actualización posterior aprobada e implementada: [24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md). Este análisis y sus resultados se conservan como antecedente; la evidencia vigente usa nueva alta 2600456700112 y política real corregida.


Fecha: 2026-11-03. Caso de la matriz 19.4 solicitado por el usuario con referencia `2600456700110` y la imagen `Solo-soporte-documental.png`. Continúa las pruebas [con flujo](20-Correcciones-Nodo-Respuesta-Y-Marcador.md) y [por ruta](21-E2E-Ruta-Sin-Flujo-Legacy-0108.md). **Resultado: 28 comprobaciones aprobadas y una fallida; no se declara paridad completa.** No hubo corrección de código productivo en esta ejecución.

## Configuración y parámetros comprobados

| Dato | Valor |
|---|---|
| Trámite / plantilla | 6 — DEMANDAS / 67 — RAD_GESTION |
| tipo_tramite / estado_tipo_documento | 1 / 1 |
| util_tipo_modulo_envio | 3, soporte documental sin gestión Workflow |
| requiere_respuesta / activo_modulo_respuesta | 1 / 1 |
| Gabinete configurado | 15 — CORRESPO |
| Flujo configurado en tipo_doc_entrante | 19; no determina creación de tarea en modalidad 3 |
| Formulario y documento legacy | Flujo vacío/0, fecha documental 2026-11-01, vencimiento 2026-11-10, 20 folios |

La entrada equivalente se construyó leyendo el registro legacy, incluido el asunto completo que la imagen muestra truncado. Se contrastaron los valores visibles de trámite, fechas, folios, anexos, población y medio de recepción. Remitente, destinatario, área y demás campos proceden de esa misma captura. Se conservaron TipoRadicado moderno obligatorio y PLACA del fixture previo como diferencias declaradas, independientes entre sí.

Comportamiento implementado y observado: modalidad 3 evita crear tarea Workflow, pero la política actual no anula requiere_respuesta=1. Por eso la ejecución generó una solicitud de respuesta y su auditoría, además de documento, registro general y estado DA. Esto describe el código/configuración, no aprueba la regla de negocio: la aclaración posterior del usuario sobre ausencia de respuesta se registra al final y requiere distinguir solicitud de respuesta final.

## Preparación explícita del activo

La referencia estaba activa: estado DA **284**, estado **0**, tarea **0**. El control de un activo por radicador/plantilla impedía otra alta equivalente. El comando autorizado incluyó expresamente la preparación mediante la API existente:

```powershell
node Tools/e2e-agent/run-scrum485-support.cjs --live --current-test-db --release-reference-to-pending
```

Secuencia real:

1. POST equivalente con 0110 activo: HTTP **400**, `RADICACION_REGISTRO_ACTIVE_EXISTS`. Referencia intacta y sin nuevo id_Radicado.
2. POST `/api/radicacion/pendientes/284/enviar-pendiente`: HTTP **200**. Se cambió exclusivamente el estado de 0110 de **0 a 1**; no se ejecutó SQL directo de reparación.
3. POST de alta equivalente: HTTP **200**, success=true.

La comparación de los ocho grupos demuestra que la preparación solo cambió el campo estado del registro DA. La captura anterior a la preparación y la posterior quedan separadas. Después de esa preparación, el hash de la referencia volvió a ser idéntico al finalizar la prueba. **No se afirma que 0110 permaneció sin cambios desde el inicio: ahora está pendiente por esta acción documentada.**

## Resultado persistido y contraste

| Dato | Legado 0110 | Moderno 0111 |
|---|---|---|
| Consecutivo | 2600456700110 | 2600456700111 |
| id_Radicado | Leído de la referencia | 1004 |
| Estado DA | 284, ahora pendiente 1 | 285, activo 0 |
| Respuesta | 742 | 743 |
| Tarea Workflow en DA | 0 | 0 |
| Cabecera/estado/datos dinámicos Workflow | Sin filas asociadas | Sin filas asociadas |
| Solicitud de respuesta y auditoría | Una de cada una | Una de cada una |
| RAD_GESTION.Flag_Flow | **7** | **2** |

Se contrastaron ocho grupos de tablas: RAD_GESTION, ra_registro_general_radicacion, ra_respuesta_radicado, ra_rad_estados_modulo_radicacion, ra_log_respuesta_radicado, INICIO_TAREAS_WORKFLOW, ESTADOS_TAREA_WORKFLOW y DAT_ADIC_TARCONTABILIDADCCV. Ambos tienen cardinalidades **1/1/1/1/1/0/0/0**; se compararon **131 columnas presentes**.

Las tablas Workflow se consultaron realmente por relación documental, sin sustituir sus consultas por arreglos vacíos. Sus conteos globales también permanecieron iguales antes y después del alta: cabeceras 819, estados 2595, datos dinámicos de la ruta 803. No se asigna un marcador de estado Workflow a una tarea inexistente.

Pasaron los controles de fechas/documento, vencimiento, folios, identidades, indicador de respuesta requerida, enlaces DA/respuesta/auditoría, fecha completa de auditoría, ausencia de vínculo Workflow y ausencia de nuevas filas Workflow. Los nuevos identificadores y fechas operativas se distinguen de los errores. El estado de referencia pendiente frente al nuevo activo es una diferencia de preparación explícita.

## Hallazgo confirmado: Flag_Flow no llega a 7 en modalidad 3

La comprobación `TEMPLATE_FLAG_MATCHES_LEGACY` falló: legacy **7**, moderno **2**. Las demás 28 comprobaciones pasaron. El reporte original conserva `failed_functional_checks`; HTTP 200 no equivale a paridad completa.

Origen contrastado:

- Legacy, `radicador/ClassRadicador.vb`, Registra_Radicacion_entrante: la rama común de modalidades 2 y 3 llama a Actualiza_estado_flow_radicado con **7**, incluso cuando id_tarea_workflow es cero.
- MiApp.Repository, `Repositorio/Radicador/Tramite/ValoresInternosAltaRadicacion.cs`, ObtenerMarcadorInicialPlantilla: prepara **2** para modalidades 2 y 3.
- MiApp.Services, `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, RegistrarRadicacionEntranteAsync: crea la tarea solo en modalidad 2; confirma el vínculo posterior solo si obtuvo una tarea positiva.
- MiApp.Repository, `Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs`, ConfirmarMarcadorPlantillaVinculadaAsync: el ajuste posterior de plantilla forma parte del vínculo Workflow y se limita a modalidad 2.

En modalidad 3 no se ejecuta esa confirmación posterior y el documento conserva el **2** inicial. El contraste actual aporta la evidencia que faltaba a la matriz de marcadores de modalidad 3; los antecedentes que solo probaron su valor inicial no certificaban esta paridad final.

Corrección acotada a diseñar/aprobar: confirmar la preparación documental de modalidad 3 sin depender de crear una tarea Workflow, conservando respuesta/auditoría, estado DA, exclusión y rollback. No generalizar 7 a otras modalidades ni simular un vínculo Workflow para conseguirlo. Esta prueba no implementa esa corrección ni modifica 0111.

## Otras diferencias y límites de la revisión

| Campo | Legado | Moderno | Clasificación |
|---|---|---|---|
| RAD_GESTION.id_tipo_flujo_workflow | 0 | NULL | Diferencia de representación ya observada en ruta. Los lectores revisados normalizan NULL a cero; no se certifican todos los consumidores. |
| ra_respuesta_radicado.id_usuario_gestion_propietario | NULL | 141 | Diferencia moderna preexistente, documentada ya en el caso [13](13-E2E-Real-Comparacion-Legacy.md). El builder usa idUsuarioGestion con candidatos ID_USER e id_usuario_gestion_propietario. No se debe interpretar automáticamente como campo de auditoría equivalente. |

La segunda diferencia requiere conservar su semántica explícita: PreparacionRespuestaRepository proyecta ese campo como IdPropietario, y PreparacionRespuestaService prefiere un propietario positivo sobre IdResponsable al autorizar. El legado lo actualiza en Responder_a_la_solicitud. Esto demuestra un consumidor relevante para revisar la compatibilidad, **no un HTTP 403 observado en esta prueba**. Aquí no se ejecutó Gestión de Respuesta, que además exige contexto de tarea/ruta; no se diagnostica su funcionamiento completo a partir de un alta sin tarea.

El responsable interno de respuesta se conservó en ID_REMIT_DEST_INT **144**, separado del actor Gestión **141** y del radicador **27**. No se alteraron políticas para ocultar estas diferencias.

La prueba cubre el **alta**, no la carga de un archivo ni el cierre de soporte documental. No se ejecutó terminación, ni se creó una tarea para consultar conectores. La matriz general, la revisión integral y la publicación de SCRUM-485 siguen pendientes. Al finalizar la ejecución, el 0111 quedó activo y el 0110 pendiente por la preparación documentada; el estado posterior se registra en la aclaración siguiente.

Evidencias: `Evidencias/e2e-real-soporte-0110-vs-0111-2026-11-03.json` conserva el resultado original; `Evidencias/analisis-soporte-0110-vs-0111-2026-11-03.json` identifica hallazgos, preparación y fuentes. Payloads y capturas completas permanecen privados bajo .tmp. No hubo cambios de aplicación, publicación ni merge.

## Aclaración posterior: solicitud frente a respuesta final

El usuario informó que envió el registro a pendiente y precisó: «para este tipo tramite ademas de que no genera flujo workflow tampoco genera respuesta radicado». La lectura posterior confirma ambos estados DA en 1: 0110 y 0111, sin tarea Workflow.

La base actual conserva requiere_respuesta=1 y activo_modulo_respuesta=1 para DEMANDAS 6. Hay dos filas de solicitud: ID_RESPUESTA_RADICADO 742 para 0110 y 743 para 0111, con su auditoría. Ambas tienen ESTADO_RESPUESTA=0, sin fecha, consecutivo ni documento de respuesta final. No confundir la existencia de la solicitud con la generación de una respuesta efectivamente emitida.

RegistroRadicacionPolicyService.Evaluate activa Q06/Q07 por requiere_respuesta=1 sin excluir modalidad 3. El legado consulta igualmente requiere_respuesta mediante Class_tipo_doc_entrante.Retorna_tipo_respuesta_tramite_radicado antes de preparar el INSERT de ra_respuesta_radicado. Que ambos productores creen la solicitud no demuestra que cumplan la regla de negocio indicada por el usuario.

Se solicitó precisar si la regla prohíbe también la fila inicial en ra_respuesta_radicado o únicamente la respuesta/documento final. Hasta resolver esa distinción, la expectativa de generar solicitud en la E2E queda pendiente de aceptación funcional; los PASS anteriores solo acreditan el comportamiento observado. No se modificó configuración, política ni registros de respuesta en esta revisión. La lectura actual se conserva en `Evidencias/contraste-solicitud-vs-respuesta-final-2026-11-03.json`.

## Regla confirmada y recomendación arquitectónica

El usuario confirmó que tampoco debe crearse la fila inicial de ra_respuesta_radicado: este tipo de soporte no genera tarea Workflow para tramitar la respuesta. Queda resuelta la distinción anterior. La presencia de solicitudes 742/743 y sus auditorías no cumple la regla esperada, aunque reproduzca la configuración y ambos repositorios. Se conservan los registros y reportes originales.

Recomendación pendiente de decisión e implementación: util_tipo_modulo_envio=3 debe resolver generación efectiva de solicitud=false y auditoría de solicitud=false, incluso con requiere_respuesta=1. Conservar la configuración original para diagnóstico y registrar una advertencia técnica correlacionada por la combinación incompatible. El alta de soporte válido puede continuar sin tarea ni solicitud; no bloquearla por ese indicador residual.

El cierre ya prioriza modalidad 3: MiApp.Models, Models/Radicacion/Terminar/CloseRadicationModels.cs, RadicationCompletionPolicyRules.Evaluate devuelve CloseRadication independientemente de RequiereRespuesta. El alta no aplica esa prioridad en RegistroRadicacionPolicyService.Evaluate. No sustituir la regla por idTareaWorkflow==0: modalidad 2 todavía carece de tarea antes de crearla y modalidad 1 conserva su recorrido separado. Mantener las políticas de las otras modalidades.

Un control administrativo futuro puede impedir guardar nuevas combinaciones incompatibles; no se implementa aquí ni autoriza actualizar tipo_doc_entrante durante el alta. La propuesta excluye solo la solicitud de respuesta y su auditoría: conserva la auditoría general de Radicación y la corrección pendiente de Flag_Flow.

La siguiente E2E debe comprobar documento/general/estado DA presentes y cero solicitudes, auditorías de solicitud y tareas Workflow. Los conteos anteriores demuestran el comportamiento a corregir. Esta actualización no modifica aplicación, configuración ni registros de negocio.
