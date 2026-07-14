# Documento Tecnico Frontend

No hay cambio frontend.

No se agrega endpoint, payload, campo, header, feature flag visible, estado UI ni nuevo contrato JSON. El comportamiento configurable ocurre en backend durante la reserva de identidad del StorageEngine.

Frontend debe continuar usando el flujo actual de almacenamiento documental. Si el backend rechaza una reserva por limite de carpeta, la respuesta seguira el manejo de errores existente del flujo de almacenamiento.
