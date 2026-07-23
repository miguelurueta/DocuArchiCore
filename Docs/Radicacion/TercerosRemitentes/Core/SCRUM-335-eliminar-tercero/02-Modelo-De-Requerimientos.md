# Modelo De Requerimientos

## Objetivo Funcional

Permitir que el frontend elimine el tercero/remitente seleccionado y reciba datos suficientes para removerlo del selector.

## Actores

- Usuario autenticado de Radicacion.
- API DocuArchi.
- Servicio de terceros de plantilla de validacion.
- Repositorio de plantilla dinamica.

## Precondiciones

- Token con claim `defaulalias`.
- Permiso `ra.interna.tercero.eliminar`.
- `idRegistro > 0`.
- Body con `idScript > 0`.
- Script activo asociado a plantilla de validacion activa.

## Postcondiciones

- Si la eliminacion es exitosa, el registro deja de existir en la plantilla de validacion resuelta.
- La respuesta exitosa retorna `rowTom.idValue` para que frontend remueva la opcion del selector.
- Si existe una restriccion de integridad legacy, el registro permanece intacto y la API retorna error funcional controlado.
- Si ocurre error tecnico controlado o inesperado, no se expone SQL, rutas, stack traces ni secretos al cliente.

## Reglas De Negocio

- La eliminacion se hace por primary key resuelta, no por texto visible.
- El registro se consulta antes de eliminar.
- Si no existe registro se retorna error funcional.
- Si la busqueda por primary key devuelve mas de una fila se retorna error funcional.
- Si existen guias de envio en `ra_guia_interna.Destinatario_Ext`, no se elimina.
- Si existen referencias en plantillas de radicacion resueltas desde `ra_script_actividades`, no se elimina.
- Si existe relacion en `ra_relacion_pla_validacion_pla_radicacion`, no se elimina.
- No se exponen SQL, rutas, stack traces, tokens ni connection strings.

## Flujo

1. El frontend envia `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` con body `{ "idScript": 794 }`.
2. El controller valida autenticacion, claim `defaulalias` y permiso `ra.interna.tercero.eliminar`.
3. El service valida entrada, resuelve script, plantilla de validacion y primary key dinamica.
4. El service consulta el registro actual y exige que exista exactamente una fila.
5. El service valida restricciones legacy: guias de envio, plantillas de radicacion relacionadas y relacion validacion-radicacion.
6. Si no hay bloqueos, el repository ejecuta delete con `DapperCrudEngine.DeleteAsync<object>` y `QueryOptions`.
7. La API retorna `AppResponses<TerceroOperacionResponseDto>` con `rowTom` construido antes de eliminar.

## Fuera De Alcance

- No migrar UI legacy jQuery, TomSelect ni ASMX.
- No cambiar estructura fisica de tablas ni metadata existente.
- No eliminar por nombre visible, documento o texto de selector.
- No modificar endpoints de formulario, crear o editar terceros fuera de lo necesario para compartir contratos.
- No crear un modelo persistente nuevo para tablas dinamicas.

## Criterios De Aceptacion

- El endpoint retorna `200 OK` con `rowTom.idValue`.
- Rechaza claim ausente y permiso insuficiente con `400`.
- Rechaza `idRegistro` o `idScript` invalidos.
- Usa `DapperCrudEngine.DeleteAsync<object>` con `QueryOptions`.
- Mantiene controller sin SQL ni acceso directo a repository.
