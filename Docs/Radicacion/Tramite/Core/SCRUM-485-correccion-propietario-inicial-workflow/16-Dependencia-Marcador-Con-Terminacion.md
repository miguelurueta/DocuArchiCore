# SCRUM-485 — Dependencia del marcador inicial con terminación

Estado: **decisión funcional obligatoria confirmada por el usuario: ESTADO_ACTIVIDA_MODULO_RAD=1 en el estado inicial de modalidad backend 2 mientras permanece en Radicación**. Implementación runtime pendiente; esta edición registra el requisito y no afirma que el código ya lo cumpla. Deriva del [diagnóstico real de tablas y consumidores](14-Auditoria-Tablas-Legacy-Vs-Moderno.md). La corrección de fecha de auditoría se entrega separadamente en [15-Correccion-Fecha-Auditoria-Legacy.md](15-Correccion-Fecha-Auditoria-Legacy.md).

## Contrato aprobado obligatorio y límites

| Momento | Campo | Comportamiento requerido |
|---|---|---|
| Alta de modalidad backend util_tipo_modulo_envio=2 que crea tarea Workflow | ESTADOS_TAREA_WORKFLOW.ESTADO_ACTIVIDA_MODULO_RAD | 1 mientras permanece en Radicación. No es una regla global de creación de tareas Workflow. |
| Activo o pendiente de Radicación | Mismo marcador del estado inicial | Mantener 1; enviar a pendiente no publica la tarea a la bandeja Workflow. |
| Envío inicial autorizado | ra_rad_estados_modulo_radicacion.estado | 0 a 2 exclusivamente para el contexto Radicación validado. No aplica a toda terminación Workflow. |
| Cierre del estado Workflow inicial | ESTADO_ACTIVIDA_MODULO_RAD | Motor existente escribe 0 al cerrar. |
| Estado Workflow siguiente/final | ESTADO_ACTIVIDA_MODULO_RAD | Conservar 0 preparado por el motor existente. |
| Selección moderna | FECHA_SELECCION | Conservar la decisión previa: no poner NULL para intentar resolver el filtro. |

`DAT.estado_modulo_radicado`, `ESTADO_TAREA`, `Flag_Flow` y estado DA son campos diferentes. Este contrato no cambia sus valores ni copia la configuración de respuesta al marcador del estado Workflow. El caso comprobado es tipo_tramite=1/trámite 3/modalidad 2 y actividad ENLASE 91; otras modalidades requieren evidencia propia antes de generalizar.

## Dependencia demostrada

`WorkflowTerminationPreparationResolver` aún contiene dos rechazos `task.RadicacionActivityState != 0`, para Manual Normal y Manual Final. La prueba existente `ResolveAsync_RemainsFailClosedWhenDaPolicyIsPresentWithoutStatePlan` continúa aprobada: demuestra que marcador 1 sin plan DA confiable se rechaza. **Terminación debe adaptarse al valor obligatorio 1; su limitación actual no autoriza conservar 0 como alternativa del alta.** La integración debe resolver el envío autorizado sin eliminar las validaciones de propiedad, vínculo y contexto.

El [Prompt 18 — Corregir envío inicial de Radicación en terminación manual](../../../../Architecture/Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md) ya especifica Ruta y Flujo, Normal/Final, clasificación del envío inicial, autorización y plan DA 0 a 2. Es una especificación pendiente, no evidencia de implementación. Su propio alcance excluye cambiar el alta; ese productor debe implementar aquí el valor 1 exclusivamente bajo gestión de Radicación, modalidad backend 2. La dependencia condiciona la aceptación conjunta del envío, no el valor funcional elegido.

ManagedDestination ya tiene una preparación distinta, token y reglas de respuesta. Debe verificarse su regresión con marcador inicial 1; no se le aplican requisitos manuales ni se duplica su plan.

## Traspaso concreto para la implementación de terminación

Aplicar explícitamente [AGENTS del coordinador](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No se heredan automáticamente en repos hermanos. Leer el Prompt 18 completo; este documento enlaza la dependencia, no lo sustituye ni amplía silenciosamente su alcance.

Fuentes a revisar: Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs, CompleteWorkflowTaskService.cs; Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionPreparationRepository.cs, WorkflowRadicacionTransitionRepository.cs y DapperCrudWorkflowTransitionStores.cs. La proyección actual de preparación DA contiene ID, tarea y estado; no demuestra por sí sola radicador, plantilla, modalidad ni actividad inicial. No basta invocar ResolveAsync(required:true, expectedState:0, targetState:2).

Exigir propiedad del actor, autorizaciones de plantilla/trámite, vínculo y cardinalidad, actividad/ruta, distinción entre estado pendiente 1 e histórico enviado 2 y compatibilidad de Workflow ordinario sin DA. No convertir un vínculo inválido en fallback silencioso. Reutilizar los diagnósticos, motor, stores, transacción e idempotencia existentes. Mantener contratos HTTP salvo cambio explícitamente diseñado y probado bajo ERR.

La implementación de terminación deberá tener su documentación propia identificada por el SCRUM que se le asigne, enlazando esta evidencia y el Prompt 18. No se crea un ticket ni se atribuye un identificador ficticio a esa implementación desde este documento. La evidencia de este SCRUM permanece en su carpeta y no se mueve ni se reescribe.

## Condiciones de activación y aceptación conjunta

1. Implementación de terminación con fuentes/commits identificados y revisión ERR/LEG vigente; no basta PASS de prompt-review.
2. Ruta y Flujo, Normal y Final admiten el envío inicial autorizado con marcador 1 y producen el plan DA correcto; pendientes 1, vínculos ajenos/ambiguos y token obsoleto se rechazan sin escrituras.
3. Workflow ordinario conserva su comportamiento sin actualización DA; ManagedDestination conserva su token y reglas.
4. Implementar el marcador fijo 1 al crear la tarea inicial desde Radicación, incluida la creación al recuperar un pendiente; conservar selección, propietario y demás modalidades. No introducir fallback a 0 por la compatibilidad pendiente de terminación.
5. E2E real demuestra exclusión en los predicados/bandeja ENLASE antes del envío y la transición autorizada después; comprobar estado DA, estado cerrado, estado siguiente, auditoría, rollback e idempotencia.
6. Documentar versiones y orden de integración. No liberar el productor del marcador antes del consumidor compatible ni reparar masivamente 0098/0099/0100/0101/0102.

La publicación y merge de esta corrección coordinada permanecen detenidos. Este documento no declara corregido el hallazgo ni sustituye las pruebas de la implementación dependiente.


Precisión posterior del usuario, 2026-11-03: util_tipo_modulo_envio distingue la gestión en Radicación (2, marcador 1) de la gestión en Workflow (1, marcador 0). No generalizar 1 por el mero origen documental. El alta moderna crea su tarea inmediata solo en modalidad 2; se conservan las ramas sin creación y las tareas existentes. Prompt 18 está registrado como SCRUM-487, estado Por hacer consultado en Jira. La implementación del productor y su evidencia se detallan en [20-Correcciones-Nodo-Respuesta-Y-Marcador.md](20-Correcciones-Nodo-Respuesta-Y-Marcador.md); el envío coordinado sigue pendiente.
