# Estados

```mermaid
stateDiagram-v2
    [*] --> accepted
    accepted --> running
    running --> completed
    running --> failed
    running --> partial
    accepted --> rejected
    partial --> retry_failed
    failed --> retry_failed
    retry_failed --> running
    completed --> [*]
    rejected --> [*]
```
