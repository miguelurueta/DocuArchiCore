# Casos De Uso

```mermaid
flowchart LR
    U[Usuario Radicacion] --> FE[Frontend Radicacion]
    FE --> API[POST registrar-entrante]
    API --> SVC[RegistrarRadicacionEntranteService]
    SVC --> CFG[Configuracion Plantilla]
    SVC --> REP[Repository Q01-Q09]
    REP --> DB[(ra_log_respuesta_radicado)]
    CFG --> MOD[Modalidad funcional]
    SVC --> AUD[Modulo auditoria RADICACION]
```

