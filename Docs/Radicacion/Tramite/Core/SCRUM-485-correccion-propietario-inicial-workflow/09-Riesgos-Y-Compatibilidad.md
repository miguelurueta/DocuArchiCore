# Riesgos y compatibilidad — SCRUM-485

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
