# Casos De Uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> FE[Frontend Radicacion]
    FE --> API[GET plantilla-default]
    API --> SVC[PlantillaRadicacionDefaultService]
    SVC --> REP[ISystemPlantillaRadicadoR]
    REP --> DB[(system_plantilla_radicado)]
    FE --> VD[POST validacion-dinamica]
```

