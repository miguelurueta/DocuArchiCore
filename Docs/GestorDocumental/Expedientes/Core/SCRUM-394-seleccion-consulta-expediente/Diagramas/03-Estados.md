# Estados
```mermaid
stateDiagram-v2
 [*] --> Solicitado
 Solicitado --> Autorizado: JWT válido
 Solicitado --> Rechazado: 401/403
 Autorizado --> Encontrado
 Autorizado --> NoEncontrado
 Encontrado --> Seleccionable: activo
 Encontrado --> NoSeleccionable: inactivo
```
