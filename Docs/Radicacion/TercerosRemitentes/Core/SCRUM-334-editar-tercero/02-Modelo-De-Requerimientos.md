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

Flujo:
1. Frontend abre modo edicion con `idRegistro` y `idScript`.
2. Usuario modifica uno o mas campos.
3. Frontend ejecuta `PUT /api/PlantillaRadicado/terceros/{idRegistro}`.
4. Backend resuelve plantilla, metadata, primary key y registro actual.
5. Backend valida campos enviados y calcula valores efectivos.
6. Backend detecta campos realmente modificados.
7. Backend evalua solo reglas que intersectan esos campos.
8. Backend persiste solo campos modificados y retorna `rowTom`.

Postcondiciones:
- El registro identificado por primary key queda actualizado cuando existen cambios reales.
- Si el payload no cambia ningun valor efectivo, la operacion es idempotente y no ejecuta update fisico.
- La API retorna `rowTom.idValue` y `rowTom.texValue` reconstruidos desde el registro persistido.

Reglas de negocio:
- No se usa `texValue` como identidad.
- No se permite modificar el campo primary key.
- Campos enviados deben pertenecer a metadata.
- Campos obligatorios usan `Obligatorio_Campo`, pero en edicion se validan contra la union del registro actual y los campos enviados.
- Tipos, longitud y correo usan la misma validacion compartida por crear tercero.
- Duplicados de negocio excluyen el registro actual.
- Duplicidad y homonimia se evaluan solo para reglas que intersectan los campos realmente modificados.
- Si una regla intersecta, la evaluacion usa valores efectivos completos, no solo el campo modificado. Ejemplo: si cambia `Nombre_Remitente`, la regla puede comparar nombre normalizado junto con los otros campos que tenga configurados.
- La confirmacion de homonimia exige codigo de regla y candidatos revisados; no se acepta confirmacion vacia.

Criterios de aceptacion:
- Editar solo municipio debe responder 200 si municipio no participa en reglas de duplicidad/homonimia.
- Editar solo correo debe responder 200 si correo no participa en reglas de duplicidad/homonimia.
- Enviar formulario completo sin cambios debe responder 200 y no persistir cambios.
- Cambiar identificacion a una ya existente debe bloquear con `TERCEROS_DUPLICIDAD_DETECTADA`.
- Cambiar nombre empresarial a homonimo de otro tercero debe responder `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
- Confirmar homonimia sin candidatos revisados debe responder `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
- Confirmar homonimia con codigo y candidatos detectados debe permitir persistir y responder `TERCEROS_HOMONIMIA_CONFIRMADA`.

Fuera de alcance:
- Crear o eliminar terceros.
- Cambiar tablas fisicas.
- Consumir ASMX legacy.
