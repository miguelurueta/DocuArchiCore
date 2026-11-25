# Coordinación y recuperación SQL/XML

La rama sin expediente legítimo omite archivos y conserva las comprobaciones SQL. El XML solo cambia la tipología del nodo documental existente; no se agregan documentos, índices o inventarios. Antes del commit se aplican los reemplazos preparados. Después de un fallo, una conexión independiente acredita el resultado; una excepción de commit no prueba rollback. La restauración compara hashes y no pisa un escritor externo. Reinicio, dos documentos que comparten XML y conflictos físicos se verificaron con MySQL/archivos desechables en [25](../25-Ventanas-Fallo-Reinicio-Y-Concurrencia.md); esos resultados no son una E2E real supervisada.

```mermaid
flowchart TD
    code_coordinador["CoordinadorActualizacionTipologia [code]"]
    concept_lectura["Lectura preliminar revertida y cerrada [concept]"]
    code_recuperador["RecuperadorActualizacionTipologia [code]"]
    concept_bloqueos["Bloquear archivos requeridos y revalidar SQL [concept]"]
    concept_material["Preparar material con hashes y estado anterior destino [concept]"]
    concept_sql["Escribir SQL y auditoría en transacción [concept]"]
    concept_xml["Reemplazar XML existente [concept]"]
    concept_commit["Solicitar commit [concept]"]
    concept_acreditar["Nueva conexión acredita SQL y auditoría [concept]"]
    concept_confirmada["Confirmada conserva destino [concept]"]
    concept_anterior["NoConfirmada restaura solo material acreditado [concept]"]
    concept_pendiente["Indeterminada o contradicción conserva pendiente [concept]"]
    concept_final["Cerrar material tras concordancia [concept]"]
    code_coordinador --> concept_lectura
    concept_lectura --> code_recuperador
    code_recuperador --> concept_bloqueos
    concept_bloqueos --> concept_material
    concept_material --> concept_sql
    concept_sql --> concept_xml
    concept_xml --> concept_commit
    concept_commit --> concept_acreditar
    concept_acreditar --> concept_confirmada
    concept_acreditar --> concept_anterior
    concept_acreditar --> concept_pendiente
    concept_confirmada --> concept_final
    concept_anterior --> concept_final
```
