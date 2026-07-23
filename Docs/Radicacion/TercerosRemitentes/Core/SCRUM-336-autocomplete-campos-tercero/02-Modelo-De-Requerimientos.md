# Modelo De Requerimientos

## Objetivo Funcional

Permitir que el frontend consulte opciones para campos dinamicos de tercero/remitente cuando la metadata backend indique que el campo soporta autocomplete.

## Actores

- Usuario autenticado con sesion valida.
- Frontend de radicacion que renderiza formulario dinamico de terceros.
- Backend de radicacion.

## Precondiciones

- El usuario tiene claim `defaulalias`.
- `idScript` corresponde a script activo relacionado con plantilla de validacion activa.
- `nombreCampo` pertenece a la metadata del `idScript`.
- El campo tiene `tipo_iteractua_campo > 0`.

## Postcondiciones

- La API retorna opciones limitadas para el campo solicitado o lista vacia.
- No se modifica ningun registro de tercero.
- No se exponen tabla, SQL ni estructura interna de persistencia.

## Reglas

- No aceptar tabla ni columna libre desde frontend.
- No usar DTO legacy `rowTomSelect`.
- No retornar campos extra fuera de `idValue` y `texValue`.
- No consultar ASMX.
- No construir HTML en backend.
- Limitar resultados.

## Flujos

Flujo principal:
1. Frontend envia `idScript`, `nombreCampo`, `textoBuscado`.
2. Controller valida `defaulalias`.
3. Service resuelve script y metadata.
4. Service confirma que el campo pertenece al script y aplica para autocomplete.
5. Repository consulta valores distintos con busqueda por prefijo.
6. API retorna `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`.

Flujos alternos:
- Campo inexistente: `TERCEROS_AUTOCOMPLETE_FIELD_NOT_ALLOWED`.
- Campo sin fuente autocomplete: `TERCEROS_AUTOCOMPLETE_NOT_APPLICABLE`.
- Sin resultados: success con lista vacia.

## Criterios De Aceptacion

- Existe `POST /api/PlantillaRadicado/terceros/campos/autocomplete`.
- El contrato usa `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`.
- Cada opcion expone solo `idValue` y `texValue`.
- El campo se valida contra metadata backend.
- Repository usa `DapperCrudEngine` y `QueryOptions`.

## Fuera De Alcance

- Crear o modificar tablas.
- Cambiar `autoCompleteTercero` legacy.
- Consumir ASMX.
- Implementar cambios frontend en este repo.
