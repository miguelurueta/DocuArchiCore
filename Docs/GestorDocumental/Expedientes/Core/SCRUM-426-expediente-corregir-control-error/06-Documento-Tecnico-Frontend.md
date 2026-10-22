# Integración frontend — Crear expediente — SCRUM-426

Se ejecutaron las funciones reales de `src/shared/api/appResponseError.ts` y `src/modules/gestionExpedientes/utils/gestionExpedientesError.ts`, compiladas en memoria sin modificar React, contra cuatro respuestas HTTP capturadas: lookup conocido, causa desconocida, limpieza secundaria y lookup MySQL 5.7. Para cada una se comparó el mismo JSON con y sin Metadata: mensaje, código público, RequestId, tipo y status permanecen iguales; el código técnico no se muestra como notificación.

[frontend-compatibility.json](evidencias/scrum426/frontend-compatibility.json) contiene resultados y hashes de los archivos inspeccionados. `errors[].UserMessage` sigue siendo la fuente funcional. Metadata es visible en Network → Response; no se añadió `console.error` automático ni se ejecutó un recorrido visual en navegador. Las discrepancias previas de validación del nombre en React permanecen fuera de este cambio.
