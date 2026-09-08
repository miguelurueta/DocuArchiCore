# Contratos y mapeo

`ResolvedTransitionConnector` contiene origen/destino, prioridad, `ConnectorSource`, permiso
efectivo y `ConnectorRuleSet`. Las banderas legacy se mapean a requisitos nullable; `null`
representa configuración indeterminada y bloquea con `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`.

Ruta usa `actividades_disponibles_envio`; Flujo usa
`wf_registro_conectores_actividades_envio_flujo_trabajo`. La precedencia de salida es prioridad,
luego Ruta antes de Flujo y finalmente identificador; no depende del orden incidental de MySQL.

Un `ResolvedTransitionConnector` es una descripción autorizable, no una instrucción de
persistencia. La ruta, actividad destino, sucesora y plan DA que emplea SCRUM-377 se vuelven
a resolver en servidor antes de abrir la transacción; el cliente no convierte este contrato
de preview en SQL, alias o una orden de cierre.
