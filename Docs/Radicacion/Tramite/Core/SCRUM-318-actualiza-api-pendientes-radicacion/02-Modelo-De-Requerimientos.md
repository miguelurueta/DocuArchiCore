# Modelo de requerimientos

## Objetivo Funcional

Permitir que frontend cargue pendientes de radicacion en una tabla AppTable con datos suficientes para mostrar tramite, conservar id de tarea workflow y conocer el total filtrado.

## Actores

- Usuario autenticado de radicacion.
- Frontend React/AppTable.
- API DocuArchi.
- Base de datos del alias `defaulalias`.

## Precondiciones

- El usuario tiene JWT valido.
- El JWT incluye `usuarioid`.
- El JWT incluye `defaulalias`.
- Existe relacion entre usuario de gestion y usuario radicador.
- Existe plantilla default de radicacion.

## Postcondiciones

- El frontend recibe `DynamicUiTableDto`.
- La tabla contiene columnas visibles y ocultas requeridas.
- La accion de fila contiene payload suficiente para abrir asignacion.
- No se modifica ningun estado de radicado.

## Reglas De Negocio

- `estado = 1` significa pendiente y se lista.
- `estado = 0` queda fuera del listado de pendientes.
- El frontend no envia ids de usuario ni alias en el body.
- El alias y usuario vienen de claims.
- GET conserva compatibilidad.
- POST habilita paginacion, busqueda simple y ordenamiento server-side basico.

## Casos De Uso

| Caso | Descripcion |
|---|---|
| Consultar pendientes compatible | El frontend o consumidor existente invoca GET y recibe tabla completa compatible. |
| Consultar pendientes paginado | AppTable invoca POST con `Page`, `PageSize`, `Search`, `SortField`, `SortDir`. |
| Buscar radicado | AppTable envia `Search` y recibe filas filtradas o tabla vacia valida. |
| Preparar asignacion | La UI toma el payload de `asignacion-tarea` para abrir modal o evento cliente. |

## Flujos Alternos

- Sin usuario radicador relacionado: respuesta funcional sin resultados o validacion segun el dato resuelto.
- Sin plantilla default: respuesta funcional sin resultados.
- Sin filas POST: tabla vacia con columnas, acciones y `Pagination.Total = 0`.
- Claims invalidos: error sanitizado con `requestId`.

## Criterios De Aceptacion

- GET existente no se elimina.
- POST usa `DynamicUiTableQueryRequestDto`.
- `Pagination.Total` se calcula con count real para POST.
- `id_tarea_workflow` y `tramite` existen en columnas y filas.
- La accion de fila incluye `id_estado_radicado`, `id_tarea_workflow`, `consecutivo_radicado`.
- No hay SQL con valores concatenados.
- No hay consumo legacy.

## Fuera De Alcance

- Cambiar estado 1 a 0.
- Tomar o enviar pendiente.
- Contador liviano independiente.
- SearchType avanzado.
- StructuredFilters.
- Integracion frontend.

