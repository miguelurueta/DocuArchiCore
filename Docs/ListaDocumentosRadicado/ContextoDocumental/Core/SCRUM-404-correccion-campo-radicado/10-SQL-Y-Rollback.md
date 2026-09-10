# SQL y rollback

## Consulta de metadata

La comprobación física debe filtrar por gabinete y por `CAMPO = 'ENLASE'`. `CAMPO_RADICADO=1` puede seguir usándose para descubrir el índice funcional, pero queda prohibido usar su valor como campo de relación documental.

La implementación usa consultas parametrizadas mediante la abstracción de repositorio; no concatena radicado, gabinete ni campo. No se requiere script DDL/DML.

## Rollback operativo

Restaurar artefactos en orden Core → Services → Repository → Models y ejecutar smoke GET→POST. No hay datos que revertir. Si un gabinete carece de ENLASE, se corrige su configuración por el proceso de gobierno de metadata; no se degrada la aplicación a un allowlist de índices.
