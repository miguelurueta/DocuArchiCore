# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario autenticado] --> UI[Frontend Radicacion]
  UI --> Crear[Cargar formulario crear tercero]
  UI --> Editar[Cargar formulario editar tercero]
  Crear --> API[POST /api/PlantillaRadicado/terceros/formulario]
  Editar --> API
  API --> Metadata[Resolver metadata de campos]
  API --> Valores[Resolver valores actuales si editar]
  API --> Respuesta[AppResponses formulario]
```
