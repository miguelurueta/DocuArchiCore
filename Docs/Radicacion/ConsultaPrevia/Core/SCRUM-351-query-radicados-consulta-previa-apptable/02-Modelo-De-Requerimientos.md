# Modelo De Requerimientos

## Objetivo Funcional

Permitir que el frontend de radicacion consulte radicados previos con paginacion server-side y renderice resultados en AppTable sin adaptadores de dominio fragiles ni dependencia WebForms.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario autenticado de radicacion | Ejecuta la busqueda desde el flujo de radicacion. |
| Frontend React/AppTable | Envia filtros canonicos y consume `DynamicUiTableDto`. |
| API DocuArchi | Valida claims, request y contrato HTTP. |
| Servicios ConsultaPrevia | Validan estructura BE-01, filtros, sort y construyen tabla UI. |
| Repository ConsultaPrevia | Consulta radicados con `DapperCrudEngine` y `QueryOptions`. |
| Base de datos | Provee metadata de plantilla y filas de radicados. |

## Precondiciones

- JWT valido.
- Claims `defaulalias` y `usuarioid` disponibles.
- `idPlantilla > 0`.
- `tipo` en `entrante|saliente`.
- BE-01 entrega estructura de campos visible/consultable.

## Postcondiciones

- No cambia el estado de ningun radicado.
- No se persiste informacion nueva.
- El frontend recibe `AppResponses<DynamicUiTableDto>`.
- El payload contiene columnas, filas, paginacion, sorting, acciones de celda y menu actions.
- Los errores retornan codigo funcional, `requestId` y mensaje sanitizado.

## Reglas De Negocio

- El frontend envia `nombreCanonico`; no envia tabla, columna, alias, SQL ni `where`.
- Los filtros y sort se validan contra estructura BE-01 para la plantilla/tipo.
- Campos invisibles o no consultables no pueden usarse como filtros ni sort.
- `page >= 1`.
- `pageSize` debe estar dentro del limite configurado del request o el maximo backend.
- `operador` solo permite `contains`, `equals` y `range`.
- `range` requiere fechas validas y `desde <= hasta`.
- Si no hay resultados se retorna `success=true`, `rows=[]`, columnas, acciones y `pagination.total=0`.
- La columna `acciones` y las cuatro `menuActions` se retornan siempre.

## Flujo Principal

1. Frontend envia `POST /api/radicacion/consulta-previa/query`.
2. Controller valida claims `defaulalias` y `usuarioid`.
3. Fachada `ConsultaPreviaRadicadoService` delega a `ConsultaPreviaRadicadoQueryService`.
4. QueryService obtiene estructura BE-01.
5. QueryService construye whitelist dinamica de campos.
6. QueryService normaliza filtros, sort y paginacion.
7. Repository consulta filas y total con `QueryOptions`.
8. QueryService arma `DynamicUiTableDto`.
9. Controller retorna HTTP segun `AppResponses`.

## Flujos Alternos

| Escenario | Resultado |
|---|---|
| Request null | `400`, `CONSULTA_PREVIA_QUERY_REQUEST_INVALIDO`. |
| `idPlantilla <= 0` | `400`, `CONSULTA_PREVIA_QUERY_ID_PLANTILLA_INVALIDO`. |
| `tipo` invalido | `400`, `CONSULTA_PREVIA_QUERY_TIPO_INVALIDO`. |
| Campo no permitido | `400`, `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO`. |
| Operador invalido | `400`, `CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO`. |
| Fecha invalida | `400`, `CONSULTA_PREVIA_QUERY_FECHA_INVALIDA`. |
| PageSize invalido | `400`, `CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO`. |
| Sort no permitido | `400`, `CONSULTA_PREVIA_QUERY_SORT_INVALIDO`. |
| Error repository | `500`, `CONSULTA_PREVIA_QUERY_REPOSITORY_ERROR`. |

## Fuera De Alcance

- Detalle vertical del radicado.
- Documentos del radicado.
- Copiar datos al formulario.
- Anexar a expediente.
- Relacionar radicados.
- Migrar `GridView`, `UpdatePanel`, `Hidden`, `Button_*`, `REE_*`, `FindControl` o postbacks.

