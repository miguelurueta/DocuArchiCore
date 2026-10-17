# SCRUM-390 — Modelo de requerimientos y casos de uso

## Objetivo

Permitir que un usuario autenticado consulte, sin efectos, las transiciones configuradas para una tarea Workflow activa y propia.

## Actores

- Usuario Workflow autenticado.
- Middleware o proxy de autenticación.
- Base de datos Workflow.

## Precondiciones

- Principal con `usuarioid` y `defaulaliaswf`.
- Identidad Workflow única y positiva.
- Tarea seleccionada, abierta, activa y perteneciente al usuario efectivo.

## Flujo

1. `GetAsync` recibe sólo `idTarea`.
2. `ResolveAsync` obtiene identidad confiable.
3. `FindSelectedActiveAsync` resuelve estado, ruta y actividad persistidos.
4. Se valida el propietario antes de leer conectores.
5. `ResolveConnectorSourceAsync` selecciona Ruta o Flujo.
6. Se consultan conectores con filtros de grupo/ruta o flujo/usuario.
7. Se publica el DTO seguro y `tokenVersion` numérico igual al `StateId` activo.

## Reglas

- Lista vacía autorizada es 200.
- Identidad o configuración ambigua es 409; no se infiere una transición.
- El cliente no aporta alias, usuario, grupo, ruta, actividad ni destino.
- No se exponen prioridad, `TransitionKind` ni anexo obligatorio.
- No hay escrituras, eventos, correo, auditoría u outbox.

## Flujos alternativos y errores

| Caso | Resultado |
|---|---|
| ID no positivo | 400 |
| Contexto o propietario inválido | 403 sin consultar conectores |
| Tarea no activa | 404 |
| Fuente, fila o flags ambiguos | 409 |
| Excepción inesperada | 500 sanitizado |
| Sin conectores | 200 y lista vacía |

## Postcondiciones

La base no cambia. El cliente obtiene sólo ruta efectiva, destinos, requisitos comprobados y la versión de concurrencia `StateId`; este valor no concede autorización.

## Criterios

- Ruta, verbo, autorización, firmas y DTO coinciden con assemblies compilados.
- Ruta y Flujo conservan filtros legacy comprobados.
- Las pruebas focales y documentales pasan; cualquier E2E no ejecutado queda declarado.

## Fuera De Alcance

Terminar tarea, Final, reasignación, Radicación, escritura, idempotencia, notificaciones y configuración de un proveedor de autenticación.
