# Modelo de requerimientos

## Corrección diferencial SCRUM-423

- `edit-model` debe exponer `identificacionResponsable` nullable junto al nombre histórico.
- `idResponsable = null` conserva ambos valores; un ID positivo sólo reemplaza con datos activos y únicos resueltos por backend.
- La respuesta exitosa del PUT no puede depender de una lectura posterior al commit.
- La corrección no cambia `create-model`, creación, detalle general, estado, autorregistro, permisos ni ciclos contextualizados.

Objetivo funcional: permitir que frontend cargue un formulario de edicion de expediente y envie una actualizacion valida sin mezclar consulta y escritura.

Actores:
- Usuario autenticado con permiso de gestion documental.
- Administrador de gestion documental.
- API DocuArchi.

Precondiciones:
- El usuario tiene claim `defaulalias`.
- El usuario tiene contexto de empresa y usuario gestion.
- El expediente existe.

Postcondiciones:
- El expediente queda actualizado en `expediente_archivo`.
- Se registra log en `ra_log_expediente`.
- No se regenera `CODIGO_UNICO`.

Reglas de negocio:
- Sin permiso `GA_EDITA_EXPEDIENTES` o `GA_MANAGER_GESTION`, la edicion falla.
- Auto-registro bloquea edicion.
- Estado no editable bloquea edicion.
- Propiedad legacy bloquea produccion documental de otro usuario salvo administrador.
- Cambio de instrumento, serie, subserie o fecha recalcula retencion.
- Referencias archivisticas deben existir y estar activas.

Flujo principal:
1. GET `edit-model` revalida autenticación, permiso, estado, autorregistro y propiedad.
2. Frontend conserva el `rowVersion` opaco y presenta catálogo/contexto.
3. PUT revalida las reglas, resuelve referencias y responsable desde backend.
4. Repository ejecuta UPDATE condicional y log dentro de una transacción.
5. Commit exitoso retorna el resultado conocido; conflicto o error no deja log de éxito huérfano.

Flujos alternos:
- Estado cerrado, autorregistro o propiedad incompatible fallan antes de escribir.
- Responsable positivo no resoluble retorna 422; responsable nulo conserva el histórico.
- Versión vencida retorna 409 y obliga a recargar.

Criterios de aceptación:
- `edit-model` expone identificación histórica sin cambiar el detalle general.
- Sólo estado funcional 1 y sin autorregistro permite edición.
- UPDATE y log son atómicos; la respuesta no depende de una lectura posterior al commit.
- Creación, rutas, permisos, esquema y ciclos contextualizados permanecen sin cambios.

Fuera de alcance:
- Consumo de ASMX legacy.
- Uso de Session legacy.
- Regeneracion de codigo unico.
- Devolver XML o contenido documental.
