# Secuencia

```mermaid
sequenceDiagram
    participant Worker
    participant OperationRepo
    participant ContextRepo
    participant DocumentRepo
    participant EventRepo
    Worker->>OperationRepo: InsertAsync(operation)
    Worker->>ContextRepo: InsertAsync(context)
    Worker->>DocumentRepo: InsertAsync(document)
    Worker->>DocumentRepo: InsertFragmentAsync(fragment)
    Worker->>EventRepo: InsertAsync(event)
```

