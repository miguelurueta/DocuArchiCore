# Secuencia técnica

`Cliente → create-model → Controller → Service → Repository → MySQL → envelope`

`Cliente → áreas → instrumentos(contexto) → ciclos + series → subseries`

`Cliente → autocomplete(opcional) → sugerencias`

`Cliente → POST → Controller → UseCase(revalida) → Repository(FOR UPDATE+insert+log) → XML → commit → 201`

Decisión inválida: request `400`; alcance `403`; no visible `404`; incompatibilidad `422`; fallo transaccional `500` con rollback/compensación.

```mermaid
sequenceDiagram
    actor UI as Cliente
    participant C as Controller
    participant S as Service/UseCase
    participant R as Repository
    participant DB as MySQL
    participant X as Índice XML
    UI->>C: GET create-model / catálogos dependientes
    C->>S: JWT + tenant + parámetros
    S->>R: scope + tuplas autorizadas
    R->>DB: QueryOptions parametrizado
    DB-->>R: filas visibles
    R-->>S: modelos internos
    S-->>C: DTO/envelope + RequestId
    C-->>UI: 200/403/404
    UI->>C: POST expediente
    C->>S: request + identidad autenticada
    S->>R: revalidar jerarquía
    alt clasificación válida
        R->>DB: FOR UPDATE + expediente + consecutivo + log
        R->>X: crear XML
        R->>DB: commit
        C-->>UI: 201
    else inválida o fallo
        R->>DB: rollback
        R->>X: compensar si aplica
        C-->>UI: 400/403/404/422/500
    end
```
