# Secuencia

```mermaid
sequenceDiagram
    participant C as Consumidor
    participant A as API + Correlación
    participant S as Servicio
    participant P as Preparación/Evaluador
    participant R as Repositorios
    participant D as Base de datos
    C->>A: POST + clave de intención + correlación
    A->>S: Comando interno con RequestId independiente
    S->>P: Resolver y validar
    P->>R: Consultar hechos
    R->>D: Consulta existente
    D-->>R: Resultado o causa
    R-->>P: Datos o fallo tipado con causa
    P-->>S: Preparación o rechazo con diagnóstico
    alt Rechazo previo
        S-->>A: Code + violaciones + diagnóstico seguro
        A-->>C: 409/422 o fallo técnico + Metadata + RequestId
    else Permitido
        S->>R: Transacción existente
        R->>D: Escrituras/commit o rollback
        R-->>S: Resultado o causa principal/secundaria
        S-->>A: Resultado y alarma posterior si corresponde
        A-->>C: Contrato existente + diagnóstico aditivo
    end
```
