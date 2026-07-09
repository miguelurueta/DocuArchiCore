# Casos de uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> A[Solicitar rotulo PDF]
    A --> B[Validar claims]
    B --> C[Resolver datos reales del radicado]
    C --> D[Generar PDF en memoria]
    D --> E[Imprimir o descargar desde frontend]
```

