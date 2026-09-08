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
- Metadata de campos configurada para la plantilla.
- Campo primary key resoluble para la tabla dinamica.

Flujo:
1. Frontend envia `POST /api/PlantillaRadicado/terceros` con `IdScript` y `Campos`.
2. Controller valida autenticacion, `defaulalias` y permiso adicionar.
3. Service valida request base.
4. Service resuelve script, tabla dinamica, metadata y primary key.
5. Service valida whitelist de campos y bloquea envio de primary key.
6. Service valida obligatorios, tipos, longitud y correo.
7. Service normaliza valores del request.
8. Service evalua duplicidad/homonimia con `camposModificados = null`.
9. Motor de reglas carga reglas activas, valida metadata de campos de regla y consulta candidatos.
10. Si hay duplicidad bloqueante, no persiste.
11. Si hay homonimia revisable, exige confirmacion con codigo y candidatos revisados.
12. Si las reglas pasan, repository inserta con `DapperCrudEngine`.
13. Service recarga el registro creado y construye `rowTom`.
14. API retorna `AppResponses<TerceroOperacionResponseDto>`.

Postcondiciones:
- Existe un registro nuevo en la tabla dinamica de la plantilla.
- La API retorna `rowTom` para alimentar autocomplete/select del frontend.

Reglas de negocio:
- `idScript` debe ser mayor que cero.
- Los campos enviados deben existir en `campos_plantilla_validacion`.
- No se acepta envio de primary key ni `texValue` como identificador.
- Campos obligatorios configurados deben llegar con valor.
- Campos unicos se validan por `DapperCrudEngine` como defensa de persistencia.
- Antes de persistir, el motor configurable evalua reglas activas de duplicidad/homonimia.
- En creacion se evaluan todas las reglas aplicables con datos suficientes; no se filtran por campos modificados.
- Las reglas que referencian campos inexistentes en metadata retornan error de configuracion.
- La duplicidad fuerte bloquea la creacion.
- La homonimia confirmable retorna candidatos y requiere revision explicita.
- La confirmacion de homonimia es invalida sin codigo coincidente o sin candidatos revisados validos.

Criterios de aceptacion:
- Endpoint `POST /api/PlantillaRadicado/terceros` disponible.
- Controller sin SQL ni acceso directo a repository.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores incluyen `requestId`, `Code`, `UserMessage` y `meta.Status`.
- Crear tercero duplicado por identificacion o regla bloqueante retorna `TERCEROS_DUPLICIDAD_DETECTADA` o error equivalente de unicidad.
- Crear tercero con nombre empresarial homonimo retorna `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
- Confirmar homonimia con candidatos validos permite persistir y responde `TERCEROS_HOMONIMIA_CONFIRMADA`.
- Confirmar homonimia sin candidatos o con candidatos no detectados retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.

Fuera De Alcance:
- Crear o modificar tablas fisicas para terceros.
- Migrar componentes ASMX, TomSelect, jQuery o DOM legacy.
- Implementar reglas hardcodeadas por empresa, nombre comercial o tabla especifica.
- Resolver UI de edicion parcial; eso pertenece al flujo de editar tercero.

