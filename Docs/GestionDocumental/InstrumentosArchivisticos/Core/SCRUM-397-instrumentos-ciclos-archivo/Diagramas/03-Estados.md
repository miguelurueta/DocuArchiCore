# Estados de respuesta

```mermaid
stateDiagram-v2
  [*] --> Autenticacion
  Autenticacion --> Unauthorized: sin token 401
  Autenticacion --> Validacion: autenticado
  Validacion --> BadRequest: id inválido 400
  Validacion --> Resolucion: id válido
  Resolucion --> NotFound: inexistente 404
  Resolucion --> Consulta: existente
  Consulta --> Success: filas o vacío 200
  Consulta --> Failure: infraestructura 500
```
