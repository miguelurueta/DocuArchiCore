# Casos de uso

```mermaid
flowchart LR
  U["EXT: Usuario autenticado"] --> C["CODE: InstrumentosArchivisticosController"]
  C --> S["CODE: IInstrumentoArchivisticoCicloService"]
  S --> R["CODE: IInstrumentoArchivisticoCicloRepository"]
  R --> DB["EXT: MySQL empresarial"]
```

Trazabilidad: controller, interfaz de servicio e interfaz de repositorio inventariados en `04-Inventario-Tecnico.md`.
