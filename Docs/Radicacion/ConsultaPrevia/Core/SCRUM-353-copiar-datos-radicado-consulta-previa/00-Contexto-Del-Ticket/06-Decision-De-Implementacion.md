# Decision De Implementacion

## Decision SCRUM-391

La protección se ubica donde corresponde: el servicio resuelve reglas funcionales y la lista blanca; el repositorio sólo realiza lectura consistente; la integridad de usuario interno reutiliza la capacidad existente. No se duplican validaciones en controller, no se exponen columnas técnicas en detalle y no se introduce una transacción de escritura.

Se implementa como API nueva dentro del controller existente de Consulta Previa para mantener cohesion con BE-01, BE-02 y BE-03.

Decision principal: no se agrega metodo nuevo al repository. El caso de uso de copia necesita leer detalle de origen y estructura de destino, capacidades ya implementadas y probadas en BE-03 y BE-01. Agregar SQL nuevo duplicaria reglas de visibilidad, canonicalizacion y detalle, aumentando deuda tecnica.

El servicio nuevo vive en `Acciones/` porque el prompt prohibe archivos `.cs` directos en `MiApp.Services/Service/Radicacion/ConsultaPrevia/` y porque la copia es una accion posterior sobre un radicado consultado.

Restriccion documentada: el request actual no incluye `tipoOrigen`; por compatibilidad con el prompt se usa `tipoDestino` tambien para cargar el origen. Si negocio requiere copiar entre tipos distintos, debe extenderse contrato con `tipoOrigen`.

