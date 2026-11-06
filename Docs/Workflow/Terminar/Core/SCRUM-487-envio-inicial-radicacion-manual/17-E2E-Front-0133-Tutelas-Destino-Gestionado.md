# SCRUM-487 — TUTELAS 2600456700133, destino gestionado

Fecha: 2026-11-05. El usuario autorizó crear y ejecutar la E2E de terminación y asignación de este radicado registrado desde React. Alcance RQ-02/RQ-03/RQ-05, avance parcial de la matriz 4.3. Antecedentes: [contratos](05-Contratos-Api.md), [Ruta del radicado0132](16-E2E-Front-0132-Ruta-Y-Asignacion.md) y [actividad efectiva](13-Correccion-Actividad-Virtual-Y-Bandeja.md).

## Resultado y contrato utilizado

**19 controles aprobados, cero fallidos, un único POST de terminación y asignación individual correcta a María Inés Blanco.** La política real devolvió WorkflowManagedDestination y el rótulo de destino "Maria Ines Blanco Reyes - JURIDICA". Se usó ese contrato sin seleccionar un conector manual ni alterar la configuración.

La clasificación se contrastó con MiApp.Models/Models/Radicacion/Terminar/CloseRadicationModels.cs: modalidad 2 y requiere_respuesta=1 corresponden a WorkflowManagedDestination. WorkflowManagedDestinationResolver consulta la solicitud de respuesta y resuelve su responsable, cuenta Workflow, grupo y actividad. En este caso la radicadora Gestión141 es distinta de la responsable144; WorkflowManagedResponseEvaluator permite la entrega inicial para elaborar respuesta sin simular una respuesta ya confirmada.

| HTTP real | Resultado | Duración |
|---|---|---|
| GET /api/radicacion/estados/305/politica-terminacion | 200, success=true, política gestionada y preview completo | 126 ms |
| POST /api/workflow/tareas/1119/terminaciones | 200, success=true | 264 ms |

El GET incluye el preview; no se ejecutó GET de conectores. El POST envió tokenVersion=2806, policyVersion=1.0 y managedDestinationPreviewToken recibido del servidor. No incluyó idConector. Se usaron Idempotency-Key y X-Correlation-ID; RequestId del POST: 58aadade-7a64-4966-8e1c-fba2b87ae310. La clave y token reales quedan únicamente en la intención privada, sin publicarse en estos documentos.

## Registros comprobados

| Registro | Antes | Después |
|---|---|---|
| Documento / registro general | RAD_GESTION1026, registro1199, trámite3 TUTELAS | Sin cambios |
| Estado Radicación |305, estado0, tarea1119 |305, estado2, misma tarea1119 |
| Origen Workflow |2806, actividad91, usuario137, marcador1 | Cerrado a2026-11-05 16:23:38, marcador0 |
| Sucesor Workflow | No existía |2807, actividad115 JURIDICA, usuario135 MARIA.BLANCO, abierto, Estado_Tarea0 |
| Selección y marcador del sucesor | No aplica | SelecciónNULL, finNULL, ESTADO_ACTIVIDA_MODULO_RAD0 |
| Ruta / flujo / nodo |9 / 0 / 0 |9 / 0 / 0, misma tarea1119 |
| Solicitud de respuesta |753, responsable144, tarea1119, ruta9, ESTADO_RESPUESTA0 | Fila completa sin cambios; solicitud pendiente |
| DAT_ADIC_TARCONTABILIDADCCV | Gabinete15 CORRESPO, estado_modulo_radicado1 | Conservado en1 |
| Idempotencia / auditoría Workflow | Cero registros de terminación | Una intención COMPLETED con radicacion_actualizada=true y una auditoría |

La auditoría contiene origen=managed_destination y conector=null, de acuerdo con el camino gestionado. El hash de la solicitud de respuesta completa, documento, registro general y documentos del gabinete se conservó antes/después. No se fabricó confirmación, respuesta elaborada, documento o envío físico para superar una validación.

## Asignación y Gestión de Respuesta

La solicitud753 señala a Gestión144, vinculada con Workflow135 MARIA.BLANCO. Esa cuenta activa pertenece al grupo62 y actividad115 JURIDICA en ruta9. El sucesor quedó con usuario135 y actividad115, sin selección previa. No se seleccionó ni continuó ese estado.

La consulta SQL equivalente de Gestión de Respuesta incluyó exactamente el estado2807. Se contrastaron los predicados implementados en MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxQueryBuilder.cs, BuildFilters y BuildAdvancedFilters: actividad115, usuario135, Estado_Tarea0, ESTADO_ACTIVIDA_MODULO_RAD0, DAT.estado_modulo_radicado1, Fecha_SeleccionNULL y Fecha_FinNULL. No se aplicó el filtro DAT0 de los casos de facturas.

El usuario aprobó el resultado presentado con el mensaje "aprobado". Se conserva la [aceptación del caso](Evidencias/aceptacion-usuario-front0133.json), vinculada por hash al reporte original. No se inició sesión como María ni se navegó React/WebForms desde el arnés; la aprobación no se transforma en evidencia de pasos de UI, permisos adicionales o filtros de sesión no descritos.

## Ejecución, evidencia y límites

Comando realmente ejecutado:

    node Tools/e2e-agent/run-scrum487-front0133-termination.cjs --current-test-db --execute-authorized

El arnés exige identidad y versión del objetivo, origen seleccionado, vínculo DA único, solicitud753, responsable y destino activos, equivalencia de DLL de Services/Repository y login real Gestión141/Workflow137. Solicita política/preview frescos, reconsulta los snapshots antes del POST y comprueba los registros posteriores, continuidad de respuesta, destino y consulta equivalente de bandeja.

Se ejecutó API completa en Production sobre las bases actuales DA/WF del equipo. El proceso propio habilitó RADICACION_TERMINATION_POLICY y desactivó correo externo; no cambió configuración persistida ni certifica entrega de correo o la configuración del proceso que atiende al frontend. El reporte incluye hashes de fuentes, DLL y arnés, sin representar cambios locales como un nuevo commit.

La intención privada .tmp/terminacion-0133-1119-managed-intencion.json bloquea otra ejecución. Se verificó el guard: código1 esperado, postAttempts=0, sin consultas/API y hash del reporte original conservado. No se volvió a enviar ni se realizó replay. Los bytes del arnés ejecutado se preservaron y su hash coincide con la evidencia; node --check aprobó su sintaxis.

- [HTTP, registros y 19 controles](Evidencias/e2e-front0133-terminacion-asignacion.json).
- [Arnés ejecutado](Evidencias/front0133-harness-ejecutado.cjs.txt).
- [Bloqueo de repetición](Evidencias/front0133-bloqueo-repeticion.json).

Solo se añadieron prueba, documentación, evidencia y trazabilidad local. La política documental pendiente SCRUM-489 queda fuera de aceptación; no se calificó su ausencia como regresión. No se implementó SCRUM-490, no se modificó código productivo y no se publicó, mergeó ni actualizó Jira. La matriz4.3 y revisión integral4.5 permanecen abiertas.
