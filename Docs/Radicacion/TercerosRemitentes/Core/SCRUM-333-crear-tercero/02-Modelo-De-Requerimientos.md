# Modelo De Requerimientos

Objetivo funcional: permitir crear terceros/remitentes desde frontend moderno sin consumir el ASMX legacy.

Actores:
- Usuario autenticado de radicacion.
- Frontend de radicacion simplificada.
- API DocuArchi.

Precondiciones:
- JWT valido.
- Claim `defaulalias` presente.
- Permiso `ra.interna.tercero.adicionar` presente.
- `idScript` activo y relacionado con una plantilla de validacion activa.

Postcondiciones:
- Existe un registro nuevo en la tabla dinamica de la plantilla.
- La API retorna `rowTom` para alimentar autocomplete/select del frontend.

Reglas de negocio:
- `idScript` debe ser mayor que cero.
- Los campos enviados deben existir en `campos_plantilla_validacion`.
- No se acepta envio de primary key ni `texValue` como identificador.
- Campos obligatorios configurados deben llegar con valor.
- Campos unicos se validan por `DapperCrudEngine`.

Criterios de aceptacion:
- Endpoint `POST /api/PlantillaRadicado/terceros` disponible.
- Controller sin SQL ni acceso directo a repository.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores incluyen `requestId`, `Code`, `UserMessage` y `meta.Status`.

