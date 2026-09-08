# Modelo De Requerimientos

## Objetivo

Entregar a frontend los tres datos requeridos por el DELETE real, conservando compatibilidad con visualización documental.

## Actores

- Frontend de ListaDocumentosRadicados: consulta y ejecuta la acción.
- Servicio de lista: normaliza y publica el contrato.
- Endpoint de eliminación: autoriza y ejecuta o rechaza el borrado.

## Precondiciones

- El usuario autenticado aporta los claims `defaulalias` y `usuarioid`.
- La consulta tiene gabinete, campo y radicado válidos.
- Frontend envía `SourceModule` si requiere eliminar.

## Postcondiciones

- La fila mantiene `DocumentId` y publica `IdAlmacen`.
- Solo una fila con origen válido queda habilitada para eliminar.

## Reglas

1. `IdAlmacen` es el mismo `ID` entregado por repository.
2. `SourceModule` se normaliza con el catálogo de DELETE; no se deduce de datos de fila.
3. Ausencia o invalidez no hace fallar la consulta, pero establece `CanDelete=false`.
4. El DELETE vuelve a validar autorización, ownership y reglas de negocio.

## Flujo

1. Frontend envía query con `SourceModule`.
2. Service valida consulta, consulta repository y normaliza el origen.
3. Service retorna metadata y, si procede, mapeo de `eliminar_item`.
4. Frontend invoca el DELETE existente con los tres parámetros.

## Criterios

| Requisito | Resultado |
| --- | --- |
| Compatibilidad de visualización | `Meta.DocumentId` se conserva. |
| Identificador de almacenamiento | `Meta.IdAlmacen` es igual a `ID`. |
| Gabinete | `Meta.NombreGabinete` es el gabinete validado de la consulta. |
| Origen | Frontend envía `SourceModule`; backend lo normaliza. |
| Origen ausente o inválido | `CanDelete=false`, sin acción de eliminación. |
| Acción legacy | `POST .../action` no informa una eliminación ficticia. |

## Fuera De Alcance

- Crear un endpoint de eliminación nuevo.
- Inferir un módulo por gabinete, ID o tipo documental.
- Modificar la política, permisos o persistencia del DELETE existente.
