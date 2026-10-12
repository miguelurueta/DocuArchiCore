# Documento tecnico frontend

Objetivo frontend: cargar el modelo de edicion antes de pintar el formulario y enviar solo los campos editables por `PUT`.

Seguridad y permisos: enviar Bearer token; no enviar usuario, alias, propietario, estado ni permisos. Backend los obtiene de claims/persistencia y puede responder 403 aunque una precarga anterior fuera exitosa.

## Tabla de flujo

| Paso | Acción UI | Endpoint | Entrada | Salida | Alimenta a | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Abrir edición | GET `/{id}/edit-model` | ID de ruta | expediente, catálogos, capabilities | formulario y PUT | loading/read-only/error |
| 2 | Conservar versión | local | `rowVersion` | token opaco sin transformar | PUT | formulario listo |
| 3 | Guardar | PUT `/{id}` | campos editables + versión | `actualizado`, ID y código | confirmación | saving/success/conflict |
| 4 | Recuperar conflicto | GET `/{id}/edit-model` | mismo ID | modelo vigente | nuevo formulario | reload |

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

## Campos diferenciales

| Campo | Tipo | Requerido | Fuente | Regla | Uso UI |
|---|---|---|---|---|---|
| `rowVersion` | string opaco | Sí en PUT | `edit-model` | reenviar exacto; no interpretar | oculto/estado de formulario |
| `idResponsable` | int nullable | No | `edit-model`/selección | null preserva histórico | selector |
| `nombreResponsable` | string nullable | Sólo response | persistencia/backend | nunca usar como autorización | texto visible |
| `identificacionResponsable` | string nullable | Sólo response | persistencia/backend | aditivo edit-only | texto visible |

## Response y ejemplos

Response success conserva `AppResponses<T>` y `meta.RequestId`; el PUT retorna `idExpediente`, `codigoUnico` y `actualizado=true`. Response error conserva `success=false`, código funcional en `message`/`errors[].Code` y `errors[].UserMessage` seguro. Ejemplo recuperable: HTTP 409 `EXPEDIENTE_EDIT_CONCURRENCY`; ejemplo de validación: HTTP 422 `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID`.

## Estados UI

- loading inicial durante GET;
- listo editable o sólo lectura según capabilities;
- saving durante PUT;
- success confirmado;
- validación inline para 400/422;
- sin permisos para 403;
- conflicto recuperable para 409 con recarga;
- error técnico para 500 mostrando `UserMessage` y `requestId`, nunca detalles internos.

## Checklist de integración

- [ ] Conservar `rowVersion` como string opaco.
- [ ] No enviar estado, usuario, alias, propietario ni permisos.
- [ ] Mostrar nombre e identificación histórica aunque `idResponsable` sea null.
- [ ] Recargar ante concurrencia 409.
- [ ] Mantener identidad de ciclo `(idInstrumento, idCiclo)` y contexto de tipo.
- [ ] No modificar create-model/POST como parte de SCRUM-423.
# Actualización SCRUM-412

Edit-model conserva la subserie y la unidad asignadas en expediente.idSubSerie y expediente.idUnidadConservacion, e incluye el catálogo unidadesConservacion. La opción se compara por idTipoUnidadConservacion == expediente.idUnidadConservacion. El catálogo de subseries sí se recarga por instrumento/serie. El responsable se resuelve por identificación activa única; una ambigüedad devuelve idResponsable=null.
# Integridad de edicion

El frontend debe conservar `expediente.rowVersion` como cadena opaca y devolverla sin transformaciones en el PUT. Ante HTTP 409 con `EXPEDIENTE_EDIT_CONCURRENCY`, debe descartar el formulario obsoleto y volver a solicitar `edit-model`.

Un `idResponsable` nulo representa preservacion del responsable historico. La interfaz no debe usarlo como orden de borrado. `idOrganigrama` y `areasIniciales` proceden del contexto persistido resuelto por backend.

SCRUM-423 agrega `expediente.identificacionResponsable` como campo nullable y aditivo de `edit-model`. La UI puede mostrarlo junto con `nombreResponsable`, incluso cuando `idResponsable` sea `null`. No debe inferir, reemplazar ni borrar esos valores. Si envía un ID positivo inexistente, inactivo o ambiguo, recibirá HTTP 422 con `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID`.

No hay cambios frontend en creación ni en la identidad de ciclos: cada opción se sigue identificando por `(idInstrumento, idCiclo)` y conserva `idTipoInstrumento` y `tipoInstrumento`.

