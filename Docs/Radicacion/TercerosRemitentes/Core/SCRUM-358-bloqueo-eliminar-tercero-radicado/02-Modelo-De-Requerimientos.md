# Modelo De Requerimientos

## Objetivo Funcional

Evitar que un tercero/remitente externo usado en un radicado pueda eliminarse desde `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.

## Actores

- Usuario autenticado con permiso `ra.interna.tercero.eliminar`.
- API de Radicacion.
- Repositorio de terceros/remitentes.

## Precondiciones

- El request incluye `idRegistro` en ruta e `idScript` en body.
- El claim `defaulalias` existe.
- El usuario tiene permiso de eliminar terceros.
- `ra_script_actividades` relaciona el `idScript` con una o mas plantillas de radicacion.

## Postcondiciones

- Si existe referencia en radicacion, el tercero/remitente externo permanece en la tabla de validacion.
- Si no existe ninguna restriccion, el tercero se elimina y la API retorna `rowTom`.
- El frontend conserva la opcion del selector cuando la API bloquea.

## Reglas

Reglas de negocio:

Si una plantilla dinamica de radicacion contiene `Destinatario_Externo_id_Dest_Ext = idRegistro`, el tercero/remitente externo no puede eliminarse.

Reglas tecnicas:
- El controller no ejecuta SQL.
- El service conserva el contrato de errores existente.
- El repository usa `DapperCrudEngine` y `QueryOptions`.

## Flujos

Flujo principal:
1. El controller valida claim y permiso.
2. El service resuelve plantilla de validacion y carga el registro.
3. El repository busca guias por `ra_guia_interna.Destinatario_Ext`.
4. El repository busca radicados por `Destinatario_Externo_id_Dest_Ext`.
5. El service bloquea si hay referencias.

Flujo alterno:
- Si no hay guias, radicados ni relacion validacion-radicacion, el service ejecuta delete y retorna `rowTom`.

## Criterios De Aceptacion

- Debe bloquear aunque `remit_dest_interno_id_remit_dest_int` este nulo o tenga otro valor.
- Debe conservar el contrato `AppResponses<TerceroOperacionResponseDto>`.
- Debe conservar `rowTom` solo para eliminacion exitosa.
- No debe introducir SQL en controller.
- No debe exponer errores tecnicos crudos.

## Fuera De Alcance

- Cambiar request/response del endpoint.
- Cambiar permisos.
- Cambiar frontend.
- Crear nuevas tablas.
- Rehacer la tabla puente `ra_relacion_pla_validacion_pla_radicacion`.
