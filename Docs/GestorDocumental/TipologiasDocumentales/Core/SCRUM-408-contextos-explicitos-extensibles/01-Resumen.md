# SCRUM-408 - Contextos explicitos y extensibles

SCRUM-408 evoluciona SCRUM-393 sin cambiar los DTO ni las formas de respuesta V1/V2. El contexto enviado por el consumidor es la identidad funcional autoritativa y selecciona una estrategia registrada por DI.

Se soportan `RADICACION`, `WORKFLOW`, `GESTION_RESPUESTA`, `PRODUCCION`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION`. Los IDs de tarea o ruta sirven para resolver claves, pero nunca reclasifican el contexto solicitado.

El servicio central valida el sobre, coordina la estrategia y normaliza la respuesta; cada estrategia valida, resuelve y consulta su provider existente.
