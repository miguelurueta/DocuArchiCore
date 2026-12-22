-- Ejecutado una vez por autorización explícita del usuario; no es una migración general.
UPDATE ra_respuesta_radicado
SET ID_TAREA_WF = 803
WHERE ID_RESPUESTA_RADICADO = 586
  AND RADICADO = '2200466700090'
  AND ID_RUTA_WF = 9
  AND ID_TAREA_WF = 139
LIMIT 1;
