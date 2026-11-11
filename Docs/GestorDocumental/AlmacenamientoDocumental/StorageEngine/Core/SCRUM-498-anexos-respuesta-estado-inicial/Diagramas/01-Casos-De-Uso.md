# Casos de uso del alcance de elegibilidad

El actor representa al consumidor del validador, externo al inventario acotado. El recorrido completo HTTP y el control transaccional están contrastados como contexto en los documentos técnicos; no se declara auditoría semántica de esos componentes.

```mermaid
flowchart TD
    external_consumidor["Consumidor transaccional [external]"]
    code_validador["StorageAnexoRespuestaValidator [code]"]
    concept_uc01["UC-ANEXO-01 Admitir padre en preparación [concept]"]
    concept_uc02["UC-ANEXO-02 Rechazar restricción independiente [concept]"]
    concept_uc03["UC-ANEXO-03 Validar payload opcional [concept]"]
    concept_uc04["UC-ANEXO-04 Contrastar esquema de relación [concept]"]
    external_consumidor --> code_validador
    code_validador --> concept_uc01
    code_validador --> concept_uc02
    code_validador --> concept_uc03
    code_validador --> concept_uc04
```
