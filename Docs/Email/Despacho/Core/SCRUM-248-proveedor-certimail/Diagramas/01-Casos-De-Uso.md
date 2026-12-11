# Casos de uso del incremento

Alcance: preparacion local no conectada al Worker. Certimail sigue bloqueado.

```mermaid
flowchart TD
 concept_caller["Llamador de pruebas [concept]"]
 code_repo["RepositorioCorreo [code]"]
 concept_claim["Reclamar y guardar lote [concept]"]
 concept_conflict["Rechazar conflicto o perder reserva [concept]"]
 external_mysql["MySQL InnoDB [external]"]
 concept_caller --> code_repo
 code_repo --> concept_claim
 concept_claim --> external_mysql
 code_repo --> concept_conflict
```
