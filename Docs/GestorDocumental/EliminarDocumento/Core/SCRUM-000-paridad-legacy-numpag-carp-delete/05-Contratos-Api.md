# Contratos API

No hubo cambios de controller/API.

El ajuste es interno del StorageEngine delete en `StorageDeleteTransactionCoordinator`. El contrato HTTP permanece igual: mismo endpoint existente de eliminacion, mismo request, misma respuesta `AppResponses<T>` y mismos codigos de error publicos.

El cambio esperado para consumidores es comportamental: una eliminacion que antes podia responder 409 por `DELETE_DB_INCONSISTENT_STATE` causado por `NUMPAG_CARP` ahora continua si las demas mutaciones reales de delete son validas.

