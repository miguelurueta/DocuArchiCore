# Casos De Uso

```mermaid
flowchart LR
    QA[QA Backend] --> CT[Validar contrato ubicacion]
    QA --> ST[Validar service ubicacion]
    QA --> DG[Bloquear deuda legacy]
    CT --> API[TercerosPlantillaValidacionController]
    ST --> SVC[TercerosPlantillaUbicacionService]
    DG --> SRC[Codigo productivo moderno]
```
