# Secuencia implementada de despacho

```mermaid
sequenceDiagram
  participant Host as Host existente
  participant Dispatch as StorageProcessingDispatcher
  participant DB as MySQL 5.1
  participant Factory as DocumentProcessing y factory
  participant Engine as Worker OCR u Office existente
  Host->>Dispatch: RunPageAsync por base y scope
  Dispatch->>DB: Claim con politica, presupuesto y UTC DB
  DB-->>Dispatch: Owner, revision y lease
  Dispatch->>Dispatch: Verificar conjunto y hashes
  Dispatch->>Factory: CreateStorageJobAsync del archivo exacto
  Factory->>DB: Transaccion unica padre, hijo y reserva
  DB-->>Factory: Misma pareja ante replay
  Dispatch->>DB: Link con fencing y liberar lease
  Host->>Engine: Procesar hijo en otro tick
  Engine->>DB: Artefactos y chunks autoritativos
  Host->>Dispatch: Reconciliar resultado
  Dispatch->>DB: Reparar proyeccion y vinculo
  Dispatch->>Dispatch: Revalidar todo el conjunto
  Dispatch->>DB: Completo o fallo parcial explicito
```
