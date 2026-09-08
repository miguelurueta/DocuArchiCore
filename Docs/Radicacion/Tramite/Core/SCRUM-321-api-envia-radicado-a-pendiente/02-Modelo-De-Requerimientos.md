## Objetivo Funcional

Permitir que el frontend envie a pendiente un radicado activo de gestion documental sin ejecutar logica legacy ni alterar documentos, gabinetes o workflow.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario autenticado | Solicita enviar el radicado activo a pendiente |
| Frontend Radicacion | Invoca la API y actualiza el contexto visual solo si la respuesta es exitosa |
| Backend Radicacion | Valida claims, pertenencia, estado actual y ejecuta la transicion |

## Precondiciones

- El usuario tiene JWT valido.
- Existen claims `defaulalias` y `usuarioid`.
- `usuarioid` resuelve un usuario radicador relacionado.
- Existe plantilla default de radicacion.
- El registro existe en `ra_rad_estados_modulo_radicacion`.
- El registro pertenece al usuario radicador relacionado.
- El registro esta en `estado = 0`.

## Postcondiciones

- En success, el registro queda en `estado = 1`.
- La respuesta indica `DestinoPostRegistro = "resumen"`.
- La respuesta indica `TieneTramiteDocumentalActivoEstado0 = false`.
- No se borra documento.
- No se borra gabinete.
- No se crea workflow.
- No se exige `id_tarea_workflow`.

## Reglas De Negocio

| Regla | Resultado |
|---|---|
| `idEstadoRadicado <= 0` | Error funcional |
| Falta `defaulalias` | `400 BadRequest` |
| Falta `usuarioid` | `400 BadRequest` |
| `usuarioid` no numerico | Error funcional controlado |
| Registro no existe | Error funcional |
| Registro de otro usuario | Error funcional sin update |
| Registro `estado = 1` | Error funcional sin update |
| Registro distinto de `estado = 0` | Error funcional sin update |
| Update afecta 0 filas | Error de concurrencia |

## Criterios De Aceptacion

- Existe la ruta `POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente`.
- El controller no contiene SQL ni reglas de negocio.
- El service valida usuario, plantilla, pertenencia y estado.
- El repository usa `DapperCrudEngine` con `QueryOptions`.
- La respuesta publica incluye `requestId`, `Code` y `UserMessage` en errores.
- El frontend puede limpiar contexto documental solo con success.
