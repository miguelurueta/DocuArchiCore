# SCRUM-487 — Corrección virtual y E2E de recepción/continuidad

Fecha: 2026-11-05. Decisión D-07, requisito RQ-06 y tareas6.1..6.7/6.3a. Antecedentes: [diagnóstico de bandeja](13-Correccion-Actividad-Virtual-Y-Bandeja.md), [integración principal](11-Integracion-Principal-Y-Flujo-0128.md) y [revisión anterior](12-Revision-Local-Integracion.md).

## Resultado real

Trámite298 FACTURA CONTRATACION SERVICIO; radicado **2600466700129**, estado DA301, tarea **1115**. Se utilizó Luz Aguilera como radicadora y responsable para realizar ambos pasos con login/JWT reales Gestión141/Workflow137. El tipo y flujo configurados se consultaron, sin DDL ni cambios de configuración de negocio.

| Paso | Estado Workflow | Actividad operativa | Propietario | Flujo / nodo | Resultado |
|---|---:|---:|---:|---|---|
| Alta real | 2798 | 91 | 137 | 22 / 170 | Creado por API, luego cerrado por el primer envío exitoso |
| Recepción del virtual SUPERVISOR | 2799 | 91 | 137 | 22 / 179 | Selección nula al recibir; consulta equivalente de bandeja incluye2799 |
| Continuación por conector272 | 2800 | 92 AUXILIARCONTABLE | NULL | 22 / 172 | Abierto y selección nula; asignación a actividad, grupo45 AUXILIARCONTA, sin receptor individual |

El primer envío usa conector258. El responsable tiene actividad91 aunque el nodo SUPERVISOR configure130. El estado recibido conserva91 y el nodo179, y el GET posterior ofrece272 desde ese nodo. Ambos POST respondieron200; DA301 quedó en2. Existen tres estados de la misma tarea y dos intenciones COMPLETED; solo la primera actualiza Radicación.

La E2E no navegó la UI. Antes del segundo GET/POST se preparó explícitamente Fecha_Seleccion=Fecha_Inicio sobre2799, con UPDATE parametrizado limitado a tarea1115, usuario137, actividad91, flujo22/nodo179, abierto, marcador0 y selección ausente. El repositorio actual no ofrece endpoint moderno de selección. Esta preparación de fixture no se presenta como selección por API ni como aceptación visual.

La consulta equivalente de bandeja comprobó actividad/usuario, abierto, Estado_Tarea0, ESTADO_ACTIVIDA_MODULO_RAD0 y DAT.estado_modulo_radicado0. El receptor de esta E2E tiene actividad ENLASE; se usó además el predicado DAT0, que también se cumplía. No se afirma una ejecución del código WebForms ni reproducción de todos los filtros de sesión/fecha/límite de una pantalla concreta.

## Cambios productivos

Rutas relativas a cada repositorio; el inventario completo y las firmas están en [04](04-Funciones.md).

| Repositorio / archivo | Función o componente | Corrección |
|---|---|---|
| MiApp.Services / Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs | ResolveAsync | Guarda actividad efectiva del responsable en Ruta/Flujo. En Flujo conserva el conector configurado para requisitos; Ruta conserva su contexto anterior. |
| MiApp.Services / Service/Workflow/Terminar/TransitionConnectorResolver.cs | ResolveSelectionAsync | Mantiene contexto operativo para versión/bloqueo; acredita diferencias virtuales y contrasta conectores contra la actividad del nodo configurado. |
| MiApp.Services / Service/Workflow/Terminar/ValidadorActividadVirtualOrigenWorkflow.cs | ValidarOrigenVirtualAsync | Reutiliza política y relaciones persistidas; exige propietario, grupo, actividad y ruta coherentes. Ordinario, ausente, ambiguo o inconsistente se rechaza. |
| MiApp.Services / Service/Workflow/Terminar/CompleteWorkflowTaskService.cs | EjecutarTerminacionEnTransaccionAsync | Reutiliza MatchesTrustedSuccessorPlan bajo bloqueo; admite exclusivamente la diferencia virtual del plan acreditado y conserva propietario, versión, cierre, rollback y atomicidad. Renombrado privado desde ExecuteInTransactionAsync, con XML completo. |
| DocuArchi.Api / Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs | AddWorkflowTerminar | Registro scoped del validador. Construcciones antiguas sin esa dependencia rechazan discrepancias. |

No se añadieron endpoints, DTOs, parámetros cliente ni tablas. No se modificaron los filtros del legado ni React. Las normas transportadas a hermanos y la aplicabilidad ERR/LEG/DOC constan en13 y08.

## Rechazo intermedio y reconciliación

El alta inicial respondió200; política y preview también200. El primer POST258 respondió409: la comparación interna del motor aún exigía actividad del conector130 frente a la efectiva91. La reconciliación comprobó un único estado2798 abierto, DA301 en0 y ausencia de sucesor, auditoría e idempotencia.

Después del ajuste transaccional y la regresión final se releyeron esos registros y se exigió igualdad con el snapshot reconciliado. Se retomó la intención con la misma clave y cuerpo, token2798/conector258. No se repitió el alta. El segundo envío272 es otra intención sobre el estado2799, no un reintento del primero.

Se conserva el rechazo en [intento1](Evidencias/e2e-actividad-virtual-intento1-409.json), la [reconciliación](Evidencias/virtual-reconciliacion-409.json), el [resultado exitoso](Evidencias/e2e-actividad-virtual-continuidad.json) y los bytes del [arnés ejecutado](Evidencias/virtual-harness-ejecutado.cjs.txt). La intención privada conserva las claves y evita otra ejecución accidental; los JSON documentales no contienen JWT, conexiones ni claves reales.

La preparación de payload de alta no utilizada por el arnés reanudado se identificó separadamente; el hash de entrada documentado corresponde al registro real del intento1. Esto no altera los cuerpos de terminación efectivamente enviados ni los resultados.

## Regresión y límites

| Grupo | Resultado |
|---|---:|
| Workflow, incluidos HTTP Production, origen virtual, motor y DI | 530 aprobadas |
| MySQL físico local, esquemas sintéticos propios y sin Docker | 31 aprobadas |
| Regresión focal de alta/toma/expediente/relacionados/fechas | 253 aprobadas |
| Total de casos únicos, sin sumar ejecuciones anteriores repetidas | **814 aprobadas** |

Resultados y comandos: [resumen](Evidencias/virtual-correccion-resumen.json), [Workflow final](Evidencias/virtual-pruebas-workflow-final.json), [MySQL](Evidencias/virtual-pruebas-mysql.json) y [Radicación](Evidencias/virtual-pruebas-radicacion.json). Las253 de Radicación se ejecutaron antes del último ajuste del motor de terminación; Workflow530 y MySQL31 corresponden a la revisión productiva final.

Se probaron ambos tipos virtuales mediante pruebas automatizadas, además de actor/grupo/actividad/ruta/nodo inválidos, fallo de consulta, cancelación y rechazo ordinario. La E2E nueva corresponde a USUARIORESPONSABLE. USUARIORESPONSABLERADICADOR no tiene una nueva E2E de negocio en esta entrega.

El host fue Kestrel/Production con las bases DA/WF actuales y autenticación real. Política habilitada y EventLog/dispatch de correo deshabilitados exclusivamente en el proceso propio; trabajadores documentales deshabilitados por el lanzador existente. No se acredita entrega de correo. El proceso propio se detuvo.

Se conservaron27archivos locales ajenos mediante hashes. El radicado0128/tarea1114/estado2797 permaneció intacto: **su actividad incorrecta no se repara automáticamente con este cambio**. Su corrección de datos exige otra operación controlada; no se repite su POST confirmado.

La revisión general continúa pendiente: seis variantes iniciales globales, SQL Server físico, contención, aceptación UI y publicación. La validación LEG global contra origin/main también conserva hallazgos ajenos; el alcance propio se revisa separadamente. GET transiciones conserva su diagnóstico histórico genérico: esta ampliación comprueba compatibilidad200/409, no certifica una migración completa de su contrato de error ni implementa SCRUM-488.
