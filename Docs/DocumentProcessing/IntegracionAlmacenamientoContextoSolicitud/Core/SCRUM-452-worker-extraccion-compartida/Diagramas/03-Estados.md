# Estados internos de intención

Estados existentes de SCRUM-450. Las guardias y reserva previa se amplían en SCRUM-452 sin añadir estados públicos de jobs. Parcial es disponibilidad agregada, no nuevo estado persistido de intención por inferencia.

```mermaid
stateDiagram-v2
  [*] --> waiting_physical_confirmation
  waiting_physical_confirmation --> ready: Confirmación y política activa
  waiting_physical_confirmation --> paused: Confirmación y política pausada
  ready --> paused: Pausa o deshabilitación
  paused --> ready: Reactivación elegible
  ready --> dispatched: Claim y jobs vinculados
  dispatched --> completed: Todos los archivos completos
  dispatched --> failed: Fallo clasificado
  failed --> ready: Reintento permitido
  dispatched --> obsolete: Versión reemplazada
  completed --> obsolete: Versión reemplazada
  ready --> cancelled: Cancelación segura
```
