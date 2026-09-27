# Casos De Uso

```mermaid
flowchart LR
  FE[ACTOR: Frontend Radicacion]
  API[CODE: GET estado-activo]
  CU1((Consultar activo))
  CU2((Obtener direccion canonica))
  CU3((Preparar Tipologias V2))

  FE --> CU1
  CU1 --> API
  API --> CU2
  FE --> CU3
```

Convencion: `ACTOR:` identifica actor externo; `CODE:` identifica componente implementado.
