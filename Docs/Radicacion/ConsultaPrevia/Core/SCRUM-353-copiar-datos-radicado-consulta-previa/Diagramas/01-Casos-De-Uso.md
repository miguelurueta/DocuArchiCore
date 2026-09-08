# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario radicacion]
  UI[React Consulta Previa]
  API[API copiar datos]
  Resolver[Resolver referencias especiales]
  Form[Formulario radicacion]

  Usuario --> UI
  UI -->|solicita preparar copia| API
  API --> Resolver
  Resolver -->|campos, advertencias y referencia opcional| UI
  UI -->|confirma y aplica valor/ID permitido| Form
  Form -->|guarda solo por flujo normal| Usuario
```

