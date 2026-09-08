# Casos de Uso

```mermaid
flowchart LR
    Worker[Worker / proceso admin] --> Repo[Repositorios contexto historico]
    Repo --> ContextIndex[ra_context_history_context_index]
    Repo --> DocumentIndex[ra_context_history_document_index]
    Repo --> Fragments[ra_context_history_document_fragment]
    Repo --> Events[ra_context_history_context_events]
    Repo --> Operations[ra_context_history_index_operation]
    Repo --> Checkpoints[ra_context_history_context_checkpoint]
    Api[API contexto historico] --> ReadRepo[Read repository]
    ReadRepo --> ContextIndex
    ReadRepo --> DocumentIndex
```

