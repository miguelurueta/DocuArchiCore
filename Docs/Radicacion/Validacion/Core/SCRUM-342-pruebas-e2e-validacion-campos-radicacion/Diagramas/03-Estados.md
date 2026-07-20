# Estados

```mermaid
stateDiagram-v2
  [*] --> SinEjecutar
  SinEjecutar --> ConfigValidada: RUN_SCRUM342_LIVE_E2E=1
  ConfigValidada --> EscenarioDescubierto: DB responde
  EscenarioDescubierto --> Autenticado: Login OK
  Autenticado --> MetadataValidada: listaPlantilla OK
  MetadataValidada --> AsignacionValidada: POST OK
  AsignacionValidada --> NegativosValidados: IdScript invalido y sin token
  NegativosValidados --> EvidenciaGenerada
  EvidenciaGenerada --> [*]
  ConfigValidada --> Fallo: falta DB/credenciales
  EscenarioDescubierto --> Fallo: API no disponible
  MetadataValidada --> Fallo: contrato no coincide
```
