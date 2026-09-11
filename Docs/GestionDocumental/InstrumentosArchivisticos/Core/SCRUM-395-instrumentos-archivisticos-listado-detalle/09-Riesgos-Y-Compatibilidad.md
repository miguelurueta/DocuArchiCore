# SCRUM-395 — Riesgos y compatibilidad

## Compatibilidad

Los endpoints y DTO son aditivos. `soloActivos` conserva valor predeterminado `true`; no se modifican contratos existentes.

## Riesgos

- Un organigrama activo incorrecto en datos limita el resultado del usuario restringido.
- Cambios en nombres de columnas legacy pueden afectar el mapeo Dapper.
- Consumidores que intenten enviar scope estarían acoplados a un parámetro inexistente.

Las mitigaciones son resolución backend, consultas parametrizadas, pruebas focales y E2E con perfiles reales.

## Rollback

Retirar el registro `AddInstrumentosArchivisticos`, controller y componentes aditivos en orden inverso API → Services → Repository → DTOs. No hay migración de base de datos ni datos que revertir.
