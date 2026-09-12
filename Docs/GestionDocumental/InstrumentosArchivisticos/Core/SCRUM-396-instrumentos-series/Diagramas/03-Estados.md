# Estados de respuesta

```mermaid
stateDiagram-v2
  [*] --> Autenticado
  Autenticado --> IdInvalido: id menor o igual a cero
  Autenticado --> Scope: id positivo
  Scope --> Prohibido: restringido sin áreas
  Scope --> Instrumento: alcance resuelto
  Instrumento --> NoEncontrado: inexistente o invisible
  Instrumento --> Consulta: visible
  Consulta --> Vacio: cero coincidencias
  Consulta --> ConDatos: una o más coincidencias
  Consulta --> Fallo: infraestructura
  IdInvalido --> [*]
  Prohibido --> [*]
  NoEncontrado --> [*]
  Vacio --> [*]
  ConDatos --> [*]
  Fallo --> [*]
```

Estados conceptuales: 400, 403, 404, 200 vacío, 200 con datos y 500 respectivamente.
