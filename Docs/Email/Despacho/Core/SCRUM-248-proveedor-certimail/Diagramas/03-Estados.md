# Estados locales; sin transiciones de entrega

Alcance: preparacion local no conectada al Worker. Certimail sigue bloqueado.

```mermaid
flowchart TD
 concept_ready["EN_COLA PUBLICADO REINTENTO PUBLICANDO [concept]"]
 concept_sending["ENVIANDO intento mas uno [concept]"]
 concept_pending["Evidencias PENDIENTE [concept]"]
 concept_rollback["Estado previo y cero inserciones del lote [concept]"]
 concept_uncertain["ENVIANDO o ENVIO_INCIERTO preexistente [concept]"]
 concept_ready --> concept_sending
 concept_sending --> concept_pending
 concept_ready --> concept_rollback
```
