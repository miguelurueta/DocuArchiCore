# Matriz multi-motor y activación

`TerminarTarea` ejecuta la política Normal por defecto. Los nombres de actividad no
habilitan Automática, Final ni Reasignación; esas operaciones quedan para contratos
futuros independientes. Sólo `USUARIORESPONSABLE` y
`USUARIORESPONSABLERADICADOR` cambian la resolución server-side del destino dentro de
Normal.

| Motor objetivo | Proveedor .NET | Dominio local permitido | Estado de escritura |
|---|---|---|---|
| MySQL 5.1 | `MySql.Data` 9.5.0 | WF y Radicación en el mismo servidor y puerto; pueden ser bases distintas accesibles por una conexión. | G-01/G-04 demostradas; fixture 3/3 aprobada. |
| SQL Server 2022 | `Microsoft.Data.SqlClient` 6.1.3 | WF y Radicación en la misma instancia y base; pueden usar namespaces confiables distintos. | G-01/G-04 demostradas; fixture integral 1/1 aprobada. |
| PostgreSQL | Ninguno aprobado | No definido. | No soportado; la configuración se rechaza. |

La selección exige `DbEngine=mysql` o `DbEngine=sqlserver`. Un valor ausente, ambiguo
o diferente se rechaza durante la composición; no existe proveedor predeterminado.

## Responsabilidades

- El dialecto encapsula identificadores, locks/CAS, identidad generada y lectura de
  metadata propia del motor.
- La UoW entrega exactamente una `IDbConnection` y una `IDbTransaction` a todos los
  stores de WF, DA, auditoría e idempotencia.
- `AtomicRequired` rechaza dominios diferentes, capacidades ausentes o contratos D-05
  incompletos antes de abrir la UoW. No hace segundo commit, compensación ni fallback
  eventual.

## Evidencia requerida por motor

G-01 demostró commit y rollback conjunto de WF/Radicación con una conexión. G-04
demostró reserva durable, replay compatible y concurrencia. La batería conjunta del
2026-09-05 aprobó 4/4 y quedó en
`TestResults/SCRUM-377-MultiEngine/scrum377-multiengine.trx`.
