# Estados

```mermaid
stateDiagram-v2
    [*] --> accepted
    accepted --> running
    running --> completed
    running --> failed
    accepted --> rejected
    running --> cancelled
```

Estados esperados para `operation_status`: `accepted`, `running`, `completed`, `failed`, `rejected`, `cancelled`.

