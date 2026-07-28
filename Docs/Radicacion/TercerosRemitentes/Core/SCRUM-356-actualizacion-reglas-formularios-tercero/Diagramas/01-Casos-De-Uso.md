# Casos De Uso

```mermaid
flowchart LR
    FE[Frontend radicacion] --> API[Formulario terceros]
    API --> META[Metadata campos]
    API --> DTO[Campos con MaxLength y ValidaCapitalText]
    DTO --> FE
```
