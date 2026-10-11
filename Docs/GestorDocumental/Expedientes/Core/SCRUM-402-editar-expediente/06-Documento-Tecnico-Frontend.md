# Documento tecnico frontend

Objetivo frontend: cargar el modelo de edicion antes de pintar el formulario y enviar solo los campos editables por `PUT`.

Flujo recomendado:

| Paso | Accion | Endpoint | Resultado |
|---|---|---|---|
| 1 | Cargar formulario | GET edit-model | Detalle, catalogos y capabilities |
| 2 | Bloquear UI si aplica | local | Usar `capabilities.camposSoloLectura` y `razonesBloqueo` |
| 3 | Enviar cambios | PUT expediente | Confirmacion de actualizacion |
| 4 | Manejar conflicto | PUT expediente | Si `EXPEDIENTE_EDIT_CONCURRENCY`, recargar |

Valores que frontend debe conservar:
- `idExpediente` de la ruta.
- `codigoUnico` solo para mostrar.
- `rowVersion` devuelto por edit-model.

Validaciones UI recomendadas:
- nombre requerido, maximo 120.
- alias maximo 120.
- ids positivos.
- fecha final mayor o igual a inicial.
- folios mayor o igual a cero.

Manejo de errores:
- Mostrar `errors[0].UserMessage`.
- Registrar `meta.RequestId` en soporte.
- No depender de `message` como texto visible; `message` es codigo funcional.
# Actualización SCRUM-412

Edit-model conserva la subserie y la unidad asignadas en expediente.idSubSerie y expediente.idUnidadConservacion, e incluye el catálogo unidadesConservacion. La opción se compara por idTipoUnidadConservacion == expediente.idUnidadConservacion. El catálogo de subseries sí se recarga por instrumento/serie. El responsable se resuelve por identificación activa única; una ambigüedad devuelve idResponsable=null.
# Integridad de edicion

El frontend debe conservar `expediente.rowVersion` como cadena opaca y devolverla sin transformaciones en el PUT. Ante HTTP 409 con `EXPEDIENTE_EDIT_CONCURRENCY`, debe descartar el formulario obsoleto y volver a solicitar `edit-model`.

Un `idResponsable` nulo representa preservacion del responsable historico. La interfaz no debe usarlo como orden de borrado. `idOrganigrama` y `areasIniciales` proceden del contexto persistido resuelto por backend.

