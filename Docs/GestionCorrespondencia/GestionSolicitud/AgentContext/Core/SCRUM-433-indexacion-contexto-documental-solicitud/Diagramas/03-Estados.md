# 03-Estados

Alcance: coordinación interna de SCRUM-433. Los colaboradores compartidos externos conservan su clase/método real y se enlazan con documentación previa; no se afirma expandir cada instrucción de esos módulos. Decisiones completas y errores en Flujo-Tecnico-Operacion.txt.

```mermaid
stateDiagram-v2
state "pending [concept]" as concept_pending
state "processing [concept]" as concept_processing
state "paused [concept]" as concept_paused
state "excluded [concept]" as concept_excluded
state "ready [concept]" as concept_ready
state "partial [concept]" as concept_partial
state "failed [concept]" as concept_failed
state "unsupported [concept]" as concept_unsupported
state "stale [concept]" as concept_stale
[*] --> concept_pending
concept_pending --> concept_processing: nueva reconciliacion, job activo
concept_pending --> concept_excluded: sin resultado y politica apagada
concept_pending --> concept_paused: demanda detenida
concept_processing --> concept_ready: conjunto confirmado completo
concept_processing --> concept_partial: cobertura incompleta
concept_processing --> concept_failed: fallo confirmado
concept_processing --> concept_unsupported: formato no soportado
concept_ready --> concept_stale: nueva reconciliacion, documento ausente
concept_paused --> concept_processing: nueva reconciliacion, job reanudado
note right of concept_stale
Cada cambio requiere otra invocacion del indexador.
Hosts existentes integrados. Notificaciones de productores pertenecen a454; aceptación de invalidaciones reales pendiente.
end note
```
