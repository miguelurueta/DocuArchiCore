# Estados del request

Todos los nodos son `CONCEPT:` y, por convención, no se resuelven contra código.

```mermaid
stateDiagram-v2
  [*] --> Autorizando: CONCEPT: middleware Authorize
  Autorizando --> Rechazado401: CONCEPT: identidad no autenticada
  Autorizando --> Validando: CONCEPT: autenticado
  Validando --> Rechazado400: CONCEPT: request o campo invalido
  Validando --> Consultando: CONCEPT: policy y provider resueltos
  Consultando --> ConDatos: CONCEPT: Values.Count mayor que cero
  Consultando --> Vacio: CONCEPT: Values.Count igual a cero
  Consultando --> Error500: CONCEPT: repository o inesperado
  Consultando --> Cancelado: CONCEPT: OperationCanceledException relanzada
  ConDatos --> [*]: CONCEPT: HTTP 200 status ok
  Vacio --> [*]: CONCEPT: HTTP 200 status empty
  Rechazado400 --> [*]: CONCEPT: HTTP 400
  Rechazado401 --> [*]: CONCEPT: HTTP 401
  Error500 --> [*]: CONCEPT: HTTP 500
  Cancelado --> [*]: CONCEPT: pipeline ASP.NET
```
