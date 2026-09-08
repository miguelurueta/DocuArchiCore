# Estados y recuperación
```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Rechazada: identidad, reglas, token o gate
  Validando --> EnTransaccion: preparación válida
  EnTransaccion --> Confirmada: Commit WF y DA
  EnTransaccion --> SinEfecto: Rollback o cancelación
  Confirmada --> Confirmada: replay misma intención
  Confirmada --> Conflicto: misma clave, hash distinto
  Rechazada --> [*]
  SinEfecto --> [*]
  Confirmada --> [*]
  Conflicto --> [*]
```
