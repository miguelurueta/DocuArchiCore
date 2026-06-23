# Casos De Uso

```mermaid
flowchart LR
  Worker[Worker o Job de Indexacion] --> Servicio[DocumentExtractionService]
  Servicio --> Indice[Indice documental historico]
  Servicio --> Storage[Storage documental legacy]
  Servicio --> Eventos[Eventos contexto historico]
```

