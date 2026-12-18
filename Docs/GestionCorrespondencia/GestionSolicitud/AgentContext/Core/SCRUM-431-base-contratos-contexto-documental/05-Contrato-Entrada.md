# Entrada de contexto documental — decisión de identidad

Estado: decisión de contrato confirmada por el usuario e implementada en la base HTTP; ver 05-Contratos-Api.md y los 49 casos HTTP de Evidencias/Continuacion-Final. El contrato público de esta base está cerrado; los JSON reales se enlazan desde 07-Pruebas.md.

El usuario acepta `idRespuestaRadicado`, pero no obligatorio. La referencia corresponde exclusivamente a `ra_respuesta_radicado.ID_RESPUESTA_RADICADO`. Se conservarán los recorridos válidos de Radicación y Workflow; esa tabla es una fuente adicional y no un requisito universal.

| Situación | Comportamiento implementado |
|---|---|
| Campo omitido o null | Resolver con las otras referencias válidas del contexto; la omisión por sí sola no causa rechazo. |
| Campo informado | Validar valor positivo, existencia, autorización y coherencia con radicado y referencias Workflow que se informen. |
| Referencia inválida, no autorizada o discordante | Rechazar de forma controlada; no ocultar el fallo escogiendo otro registro. |
| Varias filas candidatas por radicado | Aplicar una regla inequívoca y acreditada o devolver ambigüedad; no seleccionar arbitrariamente. |

No se equipara este identificador a `ID_TAREA_WF`, a un id de aprobación ni a un `idSolicitud` genérico. Se debe conservar su rango sin truncamiento según el esquema contrastado. Una entrada que informe solo este identificador infiere GESTION_RESPUESTA y aplica la misma resolución y autorización, sin conceder acceso por la clave.

Se deben cubrir ausencia, null, identificador válido, valor inválido, inexistencia, denegación, discordancia y ambigüedad, junto con regresión de los recorridos RA/WF sin el campo. Se aplican [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): los códigos, estados y diagnósticos se contrastarán con el contrato real y se comprobarán en respuesta HTTP serializada y Production. No se atribuye cumplimiento a esta lista de escenarios.

El [flujo técnico textual](Diagramas/Flujo-Tecnico-Operacion.txt) refleja esta decisión en el código final de la base, incluida la resolución acreditada de gabinete cuando las referencias documentales son null. Las pruebas históricas del adaptador no cubren este nuevo campo; los casos HTTP actuales sí comprueban ausencia, null, presencia y rechazo.
