# Modelo De Requerimientos

## Objetivo Funcional

Permitir que frontend obtenga la estructura de formulario de tercero/remitente desde backend sin depender del flujo legacy ASMX ni de HTML generado en servidor.

## Actores

- Usuario autenticado de radicacion.
- Frontend de radicacion.
- API DocuArchi.
- Base de datos de radicacion asociada al claim `defaulalias`.

## Precondiciones

- El usuario tiene token JWT valido.
- El token contiene claim `defaulalias`.
- Existe `ra_script_actividades.Id_Script` activo.
- El script esta relacionado con una plantilla en `relacion_script_plantilla`.
- La plantilla tiene campos en `campos_plantilla_validacion`.

## Postcondiciones

- Frontend recibe campos renderizables con metadata de control, visibilidad, obligatoriedad, primary key y valores cuando aplica.
- No se expone HTML legacy, ids DOM, jQuery, TomSelect ni `data.d`.

## Reglas De Negocio

- `IdScript` debe ser mayor que cero.
- `Modo` debe ser `crear` o `editar`.
- En modo `editar`, `IdRegistro` es obligatorio y mayor que cero.
- La plantilla de validacion se resuelve por `IdScript` mediante `relacion_script_plantilla`; no se debe fijar `plantilla_validacion_id_plantilla_validacion` en codigo ni en pruebas.
- `Campos[]` debe incluir solo metadata de campos con `campos_plantilla_validacion.Visible_Campo = 1` para la plantilla resuelta.
- `Visible_Campo_pqr` no gobierna la lista de campos retornada por este endpoint.
- `CampoPrimaryKey` se retorna como metadata tecnica del formulario, aunque el campo fisico de primary key no sea visible y no este incluido en `Campos[]`.
- La busqueda por primary key debe retornar exactamente una fila.
- Si no hay script, plantilla, campos o registro, se retorna error funcional controlado.

## Casos De Uso

- Cargar formulario para crear tercero.
- Cargar formulario para editar tercero existente.
- Rechazar request invalido.
- Rechazar claim faltante.
- Rechazar registro inexistente o duplicado.

## Fuera De Alcance

- Guardar tercero.
- Eliminar tercero.
- Migrar jQuery, TomSelect, modales o HTML legacy.
- Cambiar tablas o estructura fisica de base de datos.
- Definir permisos granulares persistidos para tercero.

## Criterios De Aceptacion

- El endpoint `POST /api/PlantillaRadicado/terceros/formulario` existe y usa `[Authorize]`.
- La respuesta exitosa usa `AppResponses<TerceroFormularioResponseDto>`.
- Modo `crear` retorna metadata de campos.
- Modo `editar` retorna metadata y valores del registro.
- `Campos[]` retorna exactamente la cantidad de campos visibles configurados en `campos_plantilla_validacion.Visible_Campo = 1` para la plantilla resuelta por `IdScript`.
- La primary key se informa en `CampoPrimaryKey` y no debe forzar que el campo oculto aparezca dentro de `Campos[]`.
- `IdScript <= 0` retorna `TERCEROS_FORMULARIO_VALIDATION`.
- Falta de `defaulalias` retorna `TERCEROS_FORMULARIO_CLAIM_REQUIRED`.
- Registro inexistente retorna `TERCEROS_FORMULARIO_NOT_FOUND`.
- Primary key duplicada retorna `TERCEROS_FORMULARIO_DUPLICATED_PK`.
- La documentacion y E2E real quedan en rutas canonicas.
