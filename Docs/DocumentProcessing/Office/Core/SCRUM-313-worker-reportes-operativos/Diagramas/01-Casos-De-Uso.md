# Casos De Uso

```mermaid
flowchart LR
    DP[Document Processing] --> Q[Encolar Office]
    W[OfficeWorkerHostedService] --> P[Procesar job Office]
    P --> R[Reflejar estado en ra_docproc_job]
    OP[Operador] --> REP[Consultar reportes internos]
    OP --> RET[Solicitar retry/cancel interno]
```
