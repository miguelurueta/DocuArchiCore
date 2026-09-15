# Estados observables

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
