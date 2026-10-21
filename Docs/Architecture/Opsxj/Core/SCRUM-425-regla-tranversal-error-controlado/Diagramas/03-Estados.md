# Estados
```mermaid
stateDiagram-v2
  [*] --> Lectura
  Lectura --> ErrorEntrada: inválida
  Lectura --> Alcance: válida
  Alcance --> Evaluacion: aplica
  Alcance --> Manual: ambiguo
  Alcance --> Historicas: incidental
  Evaluacion --> Reporte
  Manual --> Reporte
  Historicas --> Reporte
  Reporte --> Fallo: BLOCKER
  Reporte --> SinBloqueantes: sin BLOCKER
```
SinBloqueantes puede conservar MAJOR. No es un estado de validación runtime.
