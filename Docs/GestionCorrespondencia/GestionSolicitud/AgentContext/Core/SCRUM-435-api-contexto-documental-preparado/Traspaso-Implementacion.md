# Traspaso SCRUM-435

Rutas y decisiones vinculantes en [design.md](../../../../../../openspec/changes/scrum-435-agente-redactor-respuesta-api/design.md). Baselines y fuentes inventariadas en [inspección](Evidencias/Exploracion/inspeccion-inicial.json).

Aplicar explícitamente [AGENTS.md](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08 y radiografia-v1](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) en los repos hermanos; las instrucciones de Core no se heredan allí.

Métodos afectados en español descriptivo y XML con parámetros/retornos reales; revisión semántica por miembro/hash. Contrato existente: preservar consumidores, estados HTTP y códigos. Antes de aprobar, probar HTTP serializado, causa conocida/desconocida, resultados fallidos sin excepción, sanitización antes de truncar, correlación/logs seguros y Production; registrar ocho evidencias con commits revisados en architecture-review.json.apiErrorReview. Ningún PASS textual ni compilación sustituye estas pruebas. No registrar secretos o contenido documental. No cambiar configuraciones locales del usuario.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: integrar el lector preparado en el POST de solicitud preservando consumidores, message, Code y HTTP previos. Se exige la evidencia runtime ERR-01..08 descrita arriba, con ocho entradas en apiErrorReview antes de publicar.
