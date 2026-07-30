# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario Radicacion] --> CP[Consulta Previa]
    CP --> AE[Anexar expediente]
    CP --> RR[Relacionar radicados]
    AE --> Dry[Validar sin persistir]
    AE --> Confirm[Confirmar y persistir]
    RR --> Dup[Evitar duplicado]
    RR --> Replace[Remplazar relacion]
```

