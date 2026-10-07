# Casos de uso implementados

## Convención

- `[CODE]`: clase, interfaz o DTO compilado; debe resolverse mediante `diagram-contract.json`.
- `[EXTERNAL]`: actor o sistema externo; se excluye expresamente de la resolución contra código.
- `[CONCEPT]`: estado, dato persistido o decisión conceptual; se excluye expresamente de la resolución contra código.

```mermaid
flowchart LR
  FRONT[EXTERNAL: Frontend autenticado] --> INST[CODE: InstrumentosArchivisticosController]
  INST --> QUERY[CODE: IInstrumentoArchivisticoQueryService]
  QUERY --> REPO[CODE: IInstrumentoArchivisticoRepository]
  REPO --> DB[CONCEPT: tablas de instrumentos series y subseries]
  FRONT --> EDIT[CODE: GestionExpedientesCreateModelController]
  EDIT --> EDITSERVICE[CODE: IExpedienteEditModelService]
  EDITSERVICE --> WRITE[CODE: IExpedienteWriteRepository]
  WRITE --> RESPONSABLE[CONCEPT: responsable activo y univoco]
  FRONT --> CATALOG[CODE: ArchivoCatalogosController]
  CATALOG --> CATSERVICE[CODE: IExpedienteCatalogService]
  CATSERVICE --> UNIT[CODE: UnidadConservacionDto]
```

El diagrama cubre UC-01 (listar subseries), UC-04 (recuperar la selección al editar) y UC-05 (obtener tipos de unidad de conservación). UC-02 y UC-03 reutilizan el controlador de instrumentos y se detallan en [02-Modelo-De-Requerimientos.md](../02-Modelo-De-Requerimientos.md).
