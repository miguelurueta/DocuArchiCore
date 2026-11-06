# SCRUM-485 — Ejecución real de terminación0128: rechazo de preparación

**Resultado posterior:** [SCRUM-487 integrado en principal y0128enviado conHTTP200](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/11-Integracion-Principal-Y-Flujo-0128.md). DA300pasó a2y se creó2797enSUPERVISOR. Este documento conserva el primer intento rechazado y sus snapshots, no el estado actual posterior al envío.

**Rectificación posterior de procedencia:** [39 — versión probada frente al worktree487](39-Rectificacion-Version-Probada-SCRUM487.md). La corrección de Prompt18 sí existe y tiene una E2E Ruta Normal pasada en otro worktree. Este POST0128 ejecutó las DLL de la carpeta principal485, distintas de487. Las conclusiones sobre guardas y preparación de este documento se limitan a esa versión ejecutada; no demuestran ausencia de implementación en todo el workspace ni fallo de la corrección487. Se conserva el resultado503 real y sus snapshots.

Fecha: 2026-11-05. Autorización: el usuario respondió «ejecutala» después de precisar que la terminación pendiente era la tarea1114 por el conector258. Se ejecutó un único POST real, sin reintentos ni cambios manuales de estado. No se implementaron correcciones de aplicación.

## Resultado observado

La terminación se intentó efectivamente, pero la API la rechazó: HTTP503, success=false, código `WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE`. La tarea no quedó terminada ni se trasladó a SUPERVISOR. Esta es una E2E ejecutada con resultado funcional fallido; no una prueba omitida ni una aceptación de terminación exitosa.

| Comprobación | Resultado |
|---|---|
| Radicado / estado Radicación | 2600496700128 /300 |
| POST real | /api/workflow/tareas/1114/terminaciones |
| Body enviado | tokenVersion2796, idConector258 |
| Idempotencia / correlación | Una clave UUID y X-Correlation-ID por la intención, preservadas en evidencia |
| Actor Gestión / Workflow | 141 /137 |
| Política y preview reconsultados | HTTP200 ambos; misma tarea, estado y conector permitido hacia SUPERVISOR |
| Respuesta POST | HTTP503, success=false, data nula |
| Código / meta.Status | WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE /preparation_unavailable |
| Mensaje funcional | La terminación no está disponible temporalmente. Intente más tarde. |
| Duración del POST | 205ms en esta ejecución |
| Radicación después | Estado300 continúa asignado0, tarea1114 |
| Workflow después | Estado2796 abierto, seleccionado, actividad91, propietario137 |
| Marcador Radicación / flujo / nodo | 1 /22 /170, iguales antes/después |
| Nuevos estados Workflow | 0 |
| Idempotencia y auditoría de terminación del objetivo | 0 antes y0 después |

Las ocho colecciones de registros objetivo DA/WF, incluidas idempotencia y auditoría Workflow, conservaron sus hashes antes/después. No se crearon otra tarea, un estado sucesor ni otro radicado. El resultado no certifica la totalidad de tablas ni otros sistemas externos.

## Qué demuestra y qué no demuestra la causa

El HTTP incluye `meta.Metadata` con Stage=validation, Operation=validate-termination, TechnicalCode igual al código público y un TechnicalDetail genérico de preparación no disponible. No identifica la guarda interna concreta ni una causa técnica original. No atribuir a ese mensaje una precisión que no tiene; el registro de esa limitación es parte del diagnóstico.

Inspección de código actual:

- `../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, `ResolveAsync`: conserva el rechazo `if (task.RadicacionActivityState != 0) return Unavailable();` tanto en la rama manual Final como en la Normal. El registro probado tiene ese marcador1. Existe, por tanto, una incompatibilidad comprobada entre el contexto inicial de Radicación y la preparación manual vigente, independientemente de que otras precondiciones puedan fallar antes.
- La rama Normal consulta previamente política de actividad, destino y requisitos; otras guardas también pueden terminar en una respuesta no disponible. Sin traza específica de esa guarda, este POST503 por sí solo no demuestra cuál de ellas se ejecutó primero. No se modificó el marcador a0 para fabricar un resultado exitoso.
- `../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, `CompleteAsync`: el fallo de preparación retorna antes del gate/transacción de ejecución; preserva el estado tipado genérico y registra un rechazo de preparación. Los snapshots observados concuerdan con ausencia de escritura de terminación sobre el objetivo.
- `../MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs`: si falta diagnóstico específico, la fábrica utiliza metadata de validación y el descriptor genérico. No se afirma cumplimiento completo de ERR-01..08 por la presencia de esos campos.

La corrección de preparación inicial ya está definida en [Prompt18](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md), vinculada a [SCRUM-487](https://contasoftcompany.atlassian.net/browse/SCRUM-487) por [la revisión integral previa](34-Revision-Integral-Y-Pendientes-De-Publicacion.md). El enlace identifica el trabajo documentado; esta ejecución no consultó el estado actual de Jira ni implementó ese ticket. La solución debe preparar y validar el contexto inicial y el cambio DA0→2, no solo borrar el rechazo.

La propagación de diagnóstico del comando tiene su [Prompt17](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/17-corregir-propagacion-diagnostico-errores-terminacion.md). Es distinto del Prompt Backend02/SCRUM-488 para el GET de política: modificar el GET no implementa por sí solo el POST.

## Reproducción y protección contra dobles envíos

### Diagnóstico ampliado de solo lectura, posterior al POST

El usuario pidió precisar el diagnóstico. Se consultaron metadatos del destino, actividad final, banderas del conector, grupo ordinario y estado actual, sin otro HTTP ni POST. [Evidencia de las lecturas](Evidencias/diagnostico-preparacion-tarea-1114-solo-lectura.json).

| Precondición | Resultado contrastado |
|---|---|
| Metadatos destino130 | Una fila válida, general5, USUARIORESPONSABLE, no final |
| Actividad final de ruta9 | Una fila, actividad97; conector258→130 clasifica Normal |
| Selección y versión | POST manual con258 y2796, concordante con preview fresco y estado abierto |
| Claims de alias/actor | DA/WF y Gestión141/Workflow137 contrastados antes del POST |
| Requisitos del conector evaluados antes del marcador | Autorización, firma, copia, expediente y copia total en0; correo1 es informativo y no figura en GetConfiguredRequirements |
| Grupo ordinario de130 | Existe grupo87; por USUARIORESPONSABLE se usa la rama virtual, no este grupo como prueba del receptor |
| Marcador actual del estado2796 | 1; la guarda manual Normal exige0 y devuelve Unavailable en191 |

El caso ya no se limita a señalar un503 genérico: el contraste del código y los datos identifica la incompatibilidad del marcador1 con la preparación manual Normal vigente. Política nula queda descartada por metadatos únicos; no se trata de una transición Final; selección/alias fueron verificados; un fallo de destino virtual se mapearía a ManagedDestinationUnavailable, código distinto del recibido, y un requisito incumplido tiene otro estado/diagnóstico. Esta conclusión procede de acotar condiciones y revisar los mapeos, no de una traza que exponga directamente la línea ejecutada.

La prueba existente `WorkflowTerminationPreparationResolverTests.ResolveAsync_RemainsFailClosedWhenDaPolicyIsPresentWithoutStatePlan` prepara marcador1 y espera PreparationUnavailable. Se inspeccionó; no se presenta como recién ejecutada. Confirma que la guarda corresponde a la protección actual ante un plan DA ausente. El problema no se corrige poniendo el dato en0: falta preparar el envío inicial autorizado desde Radicación, con transición DA0→2 y cierre/estado siguiente coherentes, conforme a Prompt18/SCRUM-487.

Se inspeccionaron el contrato público `CompleteWorkflowTaskRequestDto`, la frontera `WorkflowTaskTerminationsController`, preparación, servicio y las E2E existentes de terminación. El request manual únicamente contiene `tokenVersion` e `idConector`; no envía usuario destino, actividad destino, ConnectorSource ni una operación Normal/Final elegida por el cliente.

```text
node --check Tools/e2e-agent/run-workflow-termination-existing.cjs
node Tools/e2e-agent/run-workflow-termination-existing.cjs --execute-authorized --current-test-db --radicado 2600496700128 --task 1114 --connector 258
```

El arnés exige exactamente ese objetivo autorizado, reconsulta política y preview, toma una versión fresca y envía un solo POST con Idempotency-Key. Antes del envío guarda una intención local mediante creación exclusiva; si ya existe, rechaza otro lanzamiento automático y exige reconciliar. Un timeout no habilita otro POST. No se reintentó esta mutación ni se ejecutó replay para transformar el rechazo en éxito.

API completa Kestrel/Production con las bases DA/WF actuales, login real y secretos solo en memoria. El proceso efímero habilita el GET de política para su revalidación y excluye el proveedor EventLog de Windows; conserva Console y la infraestructura real del POST. No modifica configuración persistida ni relaja las guardas de preparación. El lanzador deshabilita sus trabajadores documentales y el arnés detiene únicamente su proceso propio al finalizar. La respuesta notificacion es nula y no existe resultado de transición confirmado.

## Integridad y alcance de la evidencia

DA: RAD_GESTION, ra_rad_estados_modulo_radicacion, ra_registro_general_radicacion y ra_respuesta_radicado, filtrados por este radicado. WF: INICIO_TAREAS_WORKFLOW, ESTADOS_TAREA_WORKFLOW, workflow_terminaciones_idempotencia y wf_log_workflow, filtrados por tarea1114. Se compararon todas las columnas disponibles de esos registros sin publicar contenido documental.

Resultado de las aserciones: política/preview frescos aprobados; expectativa de HTTP200 de terminación fallida; integridad DA y WF tras rechazo aprobada. Salida del proceso1, coherente con rechazo funcional y sin tratarlo como PASS. Se conservaron hashes de fuentes/binarios; identifican lo observado, sin demostrar por sí solos correspondencia completa fuente/binario.

No se ejecutó navegador, no se reparó el radicado, no se limpiaron registros del usuario ni se publicó código. Las pruebas anteriores [36 — política](36-E2E-Politica-Terminacion-Front-0128.md) y [37 — transiciones](37-E2E-Transiciones-Front-0128-Tarea-1114.md) siguen siendo consultas exitosas, no evidencia de que el comando de envío funcione.

Evidencia sanitizada: [POST real y snapshots](Evidencias/terminacion-2600496700128-tarea-1114-e2e-real.json). Estado técnico: `rejected_without_target_mutation`. La aceptación de terminación permanece pendiente.
