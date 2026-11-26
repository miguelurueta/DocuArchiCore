# Estados observables

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/03-Estados.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


```mermaid
stateDiagram-v2
  [*] --> Autenticando
  Autenticando --> Rechazado401: JWT inválido
  Autenticando --> Validando: JWT válido
  Validando --> Rechazado400: entrada inválida
  Validando --> Rechazado422: scope no soportado
  Validando --> Resolviendo
  Resolviendo --> Rechazado403: sin acceso
  Resolviendo --> Rechazado404: inexistente
  Resolviendo --> Rechazado409: conflicto/mismatch
  Resolviendo --> Consultando: contexto único
  Consultando --> Error500: infraestructura/excepción
  Consultando --> EvaluandoCapacidades: cero o más filas
  EvaluandoCapacidades --> Exito200
```
