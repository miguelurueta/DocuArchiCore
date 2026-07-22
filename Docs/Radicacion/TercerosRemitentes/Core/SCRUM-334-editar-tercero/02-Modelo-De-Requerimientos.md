# Modelo De Requerimientos

Objetivo funcional: permitir la edicion segura de un tercero/remitente ya registrado en una plantilla de validacion dinamica.

Actores:
- Usuario autenticado con `defaulalias`.
- Usuario con permiso `DocuArchiRAClaims.TerceroEditar`.
- Frontend que conserva `idRegistro` seleccionado.

Precondiciones:
- `idScript > 0`.
- `idRegistro > 0`.
- La plantilla de validacion esta activa y resuelta por `idScript`.
- La metadata de campos existe en `campos_plantilla_validacion`.

Postcondiciones:
- El registro identificado por primary key queda actualizado.
- La API retorna `rowTom.idValue` y `rowTom.texValue` reconstruidos desde el registro persistido.

Reglas de negocio:
- No se usa `texValue` como identidad.
- No se permite modificar el campo primary key.
- Campos enviados deben pertenecer a metadata.
- Campos obligatorios usan `Obligatorio_Campo`.
- Tipos, longitud y correo usan la misma validacion compartida por crear tercero.
- Duplicados de negocio excluyen el registro actual.

Fuera de alcance:
- Crear o eliminar terceros.
- Cambiar tablas fisicas.
- Consumir ASMX legacy.
