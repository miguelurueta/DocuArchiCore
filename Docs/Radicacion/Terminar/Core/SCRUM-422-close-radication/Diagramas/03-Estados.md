# Estados

```mermaid
stateDiagram-v2
  [*] --> Abierto
  Abierto --> Cerrado: commit atómico 0 a 2
  Abierto --> Abierto: rollback confirmado
  Cerrado --> Cerrado: replay compatible sin escritura
```

RESERVED y COMPLETED pertenecen a idempotencia. RESERVED no debe sobrevivir al rollback; no se recicla una reserva huérfana. Un commit incierto requiere resolver replay para conocer el resultado durable.
