# Estados del soporte de comandos

Los futuros comandos conservan ausente/activo/inactivo, expectativa y no-op. Este soporte persiste/reproduce resultado y controla commit/rollback; SCRUM-505/506 deben comprobar las transiciones/delegabilidad de su callback antes de exponer escrituras. El diagrama no presenta esas APIs como construidas.

```mermaid
flowchart LR
  code_registro["RbacRegistroComandoRepository [code]"]
  code_unidad["RbacUnidadTrabajo [code]"]
  concept_nuevo["Key nueva y expectativa [concept]"]
  concept_replay["Resultado durable reproducido [concept]"]
  concept_conflicto["Conflicto de huella o estado [concept]"]
  concept_confirmado["Cambio y evento confirmados [concept]"]
  concept_incierto["Commit no confirmado [concept]"]
  concept_rollback["Rollback con causa preservada [concept]"]
  concept_nuevo --> code_registro
  code_registro --> concept_replay
  code_registro --> concept_conflicto
  code_registro --> code_unidad
  code_unidad --> concept_confirmado
  code_unidad --> concept_incierto
  code_unidad --> concept_rollback
```
