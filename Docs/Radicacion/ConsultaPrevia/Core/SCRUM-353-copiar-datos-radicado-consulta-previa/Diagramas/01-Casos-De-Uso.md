# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario radicacion]
  UI[React Consulta Previa]
  API[API copiar datos]
  Form[Formulario radicacion]

  Usuario --> UI
  UI -->|solicita preparar copia| API
  API -->|campos y advertencias| UI
  UI -->|confirma sobrescritura| Form
  Form -->|guarda solo por flujo normal| Usuario
```

