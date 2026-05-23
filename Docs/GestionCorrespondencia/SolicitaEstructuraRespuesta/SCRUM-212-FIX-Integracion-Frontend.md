# SCRUM-212 FIX - Integracion Frontend

## Resumen

- Este FIX es backend tecnico.
- No requiere cambios funcionales en frontend para consumir el endpoint.

## Compatibilidad de API

1. No cambia endpoint:
   - `GET api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={long}`
2. No cambia contrato:
   - `AppResponses<List<RaRespuestaRadicado>>`
3. No cambian codigos de estado esperados:
   - `200` para respuestas exitosas (con o sin datos).
   - `400` para validaciones/errores controlados.

## Comportamiento funcional esperado

1. Si el dato estaba consistente, comportamiento identico.
2. Si existia inconsistencia tecnica (`ID_TAREA_WF` nulo/0), backend puede recuperar automaticamente:
   - Resolver radicado por workflow.
   - Sincronizar `ID_TAREA_WF`.
   - Reconsultar.
3. Si no se puede recuperar relacion, se mantiene:
   - `success=true`
   - `message="Sin resultados"`
   - `data=[]`

## Implicacion para clientes

- El frontend no debe asumir error por `data=[]`.
- El frontend debe seguir usando el contrato existente.
- No se requiere ajuste en parsing, rutas ni autenticacion.
