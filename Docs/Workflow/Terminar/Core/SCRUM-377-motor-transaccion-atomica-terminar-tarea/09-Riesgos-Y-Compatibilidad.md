# Riesgos y compatibilidad

| Riesgo | Protección / estado |
|---|---|
| WF y DA en instancias distintas | G-01 rechaza antes de mutar; no hay fallback eventual. |
| D-05 ausente o sin índice único | La compuerta responde indisponible antes de la UoW. |
| Doble clic, retry o carrera | Clave única, hash, lock y CAS; falta validación integrada de fixture. |
| Preparación de tarea no aprobada | Adaptador fail-closed 503; activación bloqueada. |
| Semántica legacy | El legado sólo aporta evidencia; no se invoca, porta ni comparte transacción. |
| Final, automático o reasignación | Fuera de alcance; se rechazan/controlan sin cerrar accidentalmente. |

La compatibilidad requiere que cada ambiente configure aliases lógicos y que la compuerta
verifique el esquema efectivo. Nunca se codifican nombres de base de datos del ambiente.

## Rollback

Ante cualquier fallo posterior a la reserva, lock, cierre, sucesora, DA, auditoría o
idempotencia final, la UoW intenta `ROLLBACK` sobre la misma transacción antes de liberar
la conexión. La garantía fue probada con dobles; la demostración física G-01/G-04 continúa
pendiente de una fixture descartable autorizada. No existe compensación eventual ni un
segundo commit entre WF y DA.
