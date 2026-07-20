# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario Radicacion] --> UI[Formulario Radicacion]
  UI --> Lista[GET listaPlantilla]
  UI --> Auto[Seleccion registro fuente]
  UI --> Asignar[POST asignar-campos]
  E2E[Tools/e2e-agent] --> Login[Login JWT]
  E2E --> DB[(MySQL QA/Local)]
  E2E --> Lista
  E2E --> Asignar
  Lista --> Metadata[Destino dinamico disabled]
  Asignar --> Campos[Campos destino soloLectura]
```
