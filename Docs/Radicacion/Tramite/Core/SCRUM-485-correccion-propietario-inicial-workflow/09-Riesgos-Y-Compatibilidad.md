# Riesgos y compatibilidad — SCRUM-485

Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


Analisis de regresion de politica modalidad 3: simulacion aislada aprobada, 214 comprobaciones/144 combinaciones/nueve escenarios MySQL; la aplicacion no fue modificada. Baseline actual: 58 PASS y un fallo de host por Azure.Communication.Email ausente. No se certifica cero regresion ni el parche futuro. [Alcance, riesgos y condiciones](23-Revision-Regresion-Politica-Soporte-Sin-Respuesta.md).


E2E adicional modalidad 3, 2026-11-03: legacy 2600456700110 frente a moderno 2600456700111, sin tarea Workflow y con respuesta/auditoria. Resultado: 28 comprobaciones aprobadas, una fallida por Flag_Flow 7 frente a 2. Referencia 0110 paso de activo a pendiente mediante la API como preparacion explicita; nuevo 0111 queda activo. No se declara paridad completa ni se reparan los datos. [Hallazgo, preparacion y limites](22-E2E-Soporte-Documental-Legacy-0110.md).


Actualización vigente 2026-11-03: nodo inicial corregido en alta y pendientes; respuesta opcional validada desde backend; marcador 1 limitado a gestión de Radicación, modalidad 2. Resultado: 212 focales, 18 MySQL local y 21 comprobaciones E2E reales aprobadas; radicado nuevo 2600466700107, tarea 1098. Inventario: 371 símbolos; LEG: 60 miembros. [Detalle, evidencia y límites](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). SCRUM-487 y la matriz restante conservan la aceptación integral pendiente. Las ejecuciones anteriores que siguen abajo son antecedentes, no la verificación de esta retoma.


- La transacción de Radicación confirma antes de crear Workflow. Adelantar validaciones no establece atomicidad distribuida. Un fallo de persistencia posterior puede dejar alta parcial; no se incorporan compensaciones improvisadas.
- Las lecturas de configuración y la escritura no forman una transacción de bloqueo común entre aliases. Se comprueba coherencia antes del alta, sin prometer impedir cambios concurrentes posteriores de esa configuración.
- El usuario específico de flujo es distinto del propietario normal. Cero se conserva; un valor contradictorio se rechaza antes de escribir. La corrección no rediseña el modelo de fases ni intercambia identificadores de actividad de grupo y actividad de flujo.
- Se conserva la configuración canónica backend y la autorización posterior. Una tarea nueva con propietario correcto todavía puede no ser ejecutable por respuesta, selección, aprobación, conectores, token o topología; no atribuir esos fallos automáticamente al propietario.
- No se reasignan tareas existentes ni se reparan 968, 1070 o 1071. La reutilización no autoriza cambiar al propietario ni crear otra tarea para eludir controles.
- La modalidad sin Workflow no adquiere consultas ni requisitos nuevos por esta corrección. Se conservan las validaciones previas ajenas al alcance.
- API y DTOs no cambian. El diagnóstico focal es aditivo y limitado a ramas afectadas; los errores históricos de otras operaciones no se migran de forma general.
- La consulta real se verificó con MySQL 5.7 aislado. La evidencia no certifica otros motores/versiones ni el esquema desplegado en un entorno no revisado.
- Publicación requiere commits finales revisados, LEG/DOC/ERR y aceptación ejecutada. El E2E del alta pasó en las bases locales actuales; no acredita los flujos posteriores de envío/terminación. No se modifica CI ni se interpreta una validación estructural como demostración completa del negocio.

El usuario autorizó ejecutar el E2E sobre las bases existentes del equipo de pruebas y conservar el alta para otros escenarios. La nueva ejecución escribe únicamente mediante el endpoint real; no modifica esquemas, catálogos ni tareas históricas. Los intentos previos y sus fallos permanecen documentados.

## Ampliación implementada — 2026-11-02

- El bloqueo estable serializa por plantilla y el consecutivo existente conserva su contención previa. La garantía coordina los caminos API modificados; los escritores legacy intactos no participan. No se añadió restricción única de base ni migración histórica.
- MySQL local probado: 5.1.37-community, InnoDB. El resultado anterior de 5.7 corresponde al alcance original y no sustituye este ensayo. Los fixtures focales no equivalen al DDL completo de negocio.
- El orden inicial de bloqueos produjo deadlock 1213 entre contextos distintos; se corrigió tomando Q01 antes de plantilla en alta y ReadCommitted en toma. Los casos repetidos de contextos distintos pasan; no se afirma imposibilidad universal de deadlocks.
- DA confirma antes de Workflow y antes de confirmar el vínculo DA posterior. Un fallo puede dejar alta parcial; no hay reparación ni compensación distribuida automática.
- El nuevo rechazo por activo puede impedir registrar a usuarios con activos históricos. La consulta de precondiciones del 2026-11-01 no encontró activos para el caso elegido, pero debe repetirse antes de E2E. No se repararon registros anteriores.
- La firma pública, TipoRadicado moderno, selección inicial y propietario se conservan; las fachadas Build y métodos públicos sin Async tienen excepciones LEG por miembro. Los constructores anteriores siguen presentes; las escrituras de toma requieren una fábrica DA válida.
- PLACA es un campo dinámico independiente de interna/externa, conforme a la aclaración del usuario. Se retira el supuesto defecto de modalidad deducido de los indicadores de metadata. Estado y obligatoriedad se verifican como para cualquier campo dinámico; no se introduce una condición nueva por TipoRadicado.
- Pendientes explícitos: comparación de tablas reales, perfiles restantes con el usuario y aceptación E2E de la ampliación. No se confunde la evidencia DOC/LEG/ERR focal con aprobación integral ni se reanuda publicación.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.
