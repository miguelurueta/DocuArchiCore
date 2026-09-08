# Contratos API

No hay cambios de controller, ruta HTTP, request, response, DTO publico, Swagger ni `AppResponses<T>`.

El ajuste es interno de StorageEngine/configuracion. Los consumidores del endpoint de almacenamiento siguen enviando el mismo payload y reciben el mismo contrato. Si en el futuro se expone administracion de esta politica por API, queda fuera de alcance de SCRUM-331 y debe documentarse como contrato nuevo.

## Errores

El guardrail de carpeta maxima lanza `StorageTransactionException` con mensaje funcional sanitizado cuando la reserva intentaria producir una carpeta superior a `MaxNumeroCarpeta`. No se agregan detalles tecnicos, rutas fisicas, SQL ni contenido documental al mensaje visible.
