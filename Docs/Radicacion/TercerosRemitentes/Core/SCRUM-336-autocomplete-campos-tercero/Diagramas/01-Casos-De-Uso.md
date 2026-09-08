# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario autenticado] --> UI[Formulario dinamico terceros]
    UI --> API[Autocomplete campo tercero]
    API --> Metadata[Validar metadata del idScript]
    API --> Datos[Consultar opciones del campo]
```
