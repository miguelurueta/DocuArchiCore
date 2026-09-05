# Modelo de requerimientos

## Actores y objetivo

Un usuario autenticado termina una tarea activa por una transición `Normal`.
El servidor determina tarea, permiso, conector, ruta y efecto DA.
El cliente no puede enviar esos valores ni escoger una ruta de persistencia.

## Reglas verificables

| Id | Regla |
|---|---|
| RQ-01 | Requiere autenticación, `IdUsuarioWorkflow`, ruta, token e `Idempotency-Key`. |
| RQ-03 | Cierre, sucesora, DA, auditoría e idempotencia se confirman o revierten juntos. |
| RQ-04 | Un reintento compatible devuelve el resultado canónico; otro hash se rechaza. |
| RQ-05 | Los errores son seguros: no contienen SQL, secretos ni mensajes internos. |
| RQ-06 | Si WF y DA no comparten topología comprobada, no se inicia escritura. |

## Precondiciones y postcondiciones

Requiere tarea activa, token vigente, permiso, conector Normal único, reglas válidas,
preparación disponible y G-01/G-04 habilitados. Tras éxito hay una tarea cerrada,
como máximo una sucesora, el cambio DA aplicable, auditoría y resultado idempotente.
Cualquier fallo deja todos esos efectos sin confirmar.

## Flujo principal y alternos

El cliente obtiene un preview de lectura, confirma una única selección y reusa la misma
clave ante un reintento de red. El servidor valida identidad, preparación, conector,
reglas y topología antes de abrir la UoW. Dentro de ella reserva idempotencia, bloquea y
cierra la tarea, crea sucesora, actualiza DA cuando procede, audita y confirma el
resultado canónico. Un hash distinto devuelve 409; una compuerta no elegible o una
preparación ausente devuelve 503 sin escritura.

## Criterios de aceptación

- El request no puede elegir usuario, alias, ruta, destino, esquema ni modo de consistencia.
- Todas las mutaciones de una terminación aceptada comparten una conexión y transacción.
- Replay compatible devuelve el resultado persistido; una intención incompatible no muta.
- Los errores públicos incluyen código, `UserMessage` y `requestId` sin SQL ni secretos.

## Fuera de alcance

Finalización `Final`, automática no gestionada, reasignación, scripts legacy, eventos,
outbox, correo y fallback eventual. La habilitación de otros motores y la preparación
real de la tarea se controlan por las tareas abiertas de este cambio.
