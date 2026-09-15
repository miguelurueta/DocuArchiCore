# Impacto frontend

No aplica implementar UI ni clientes nuevos: el alcance es un servicio interno. No se crearon endpoints ni rutas HTTP para habilitar pruebas.

Cuando un ticket de API exponga el despacho, debera documentar request/response y codigos HTTP en Swagger/OpenAPI, conservar AppResponses y diferenciar aceptacion persistente, publicacion confirmada y entrega efectiva. Mostrar UserMessage seguro y requestId; no mostrar excepciones tecnicas.

PartialSuccess esta disponible como metadata del servicio; su integracion visual pertenece al consumidor futuro. No mostrar una solicitud idempotente como correo entregado ni reintentar con claves nuevas ante un resultado incierto de publicacion.
