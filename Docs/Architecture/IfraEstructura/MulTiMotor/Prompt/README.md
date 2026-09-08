# Prompts de implementación MultiMotor V2

Esta carpeta contiene prompts ejecutables en orden. Su alcance termina al habilitar V2 para nuevas implementaciones; la migración masiva de módulos legacy requiere otra serie de prompts después del gate H1.

Orden:

1. `00-Prompt-Rector-V2.md`
2. `01-Baseline-Y-Contratos.md`
3. `02-Nucleo-Executor-UoW.md`
4. `03-Proveedor-MySQL.md`
5. `04-Proveedor-SQLServer.md`
6. `05-Operacion-CI-Observabilidad.md`
7. `06-Piloto-Habilitacion-V2.md`

Cada ejecución debe respetar las decisiones, gates y trazabilidad de `Exploracion/07-Plan-Detallado-Implementacion-MultiMotor-V2.md`.

Prioridad atómica: `02-Nucleo-Executor-UoW.md` y la validación transaccional de `06-Piloto-Habilitacion-V2.md` son P0. Para crear prompts de migración después de H1, aplicar el orden definido en `Exploracion/10-Priorizacion-Prompts-Casos-Atomicos-BEGIN.md` antes de las olas generales del inventario.
