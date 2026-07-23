# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario radicador]
  Frontend[Frontend radicacion]
  Api[API terceros/remitentes]
  Claims[Sistema de claims JWT]

  Usuario --> Frontend
  Frontend --> Api
  Api --> Claims
  Api --> Formulario[Consultar formulario]
  Api --> Autocomplete[Consultar autocomplete]
  Api --> Crear[Crear tercero]
  Api --> Editar[Editar tercero]
  Api --> Eliminar[Eliminar tercero]
```
