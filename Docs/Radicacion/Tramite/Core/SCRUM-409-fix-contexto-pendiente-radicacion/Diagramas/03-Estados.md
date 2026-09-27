# Estados

```mermaid
stateDiagram-v2
  [*] --> Solicitud
  Solicitud --> Error400: claims invalidos
  Solicitud --> Consulta: claims validos
  Consulta --> SinActivo: no hay estado=0
  Consulta --> ActivoEntrante: tipo_plantilla_radicado=1
  Consulta --> ActivoSaliente: tipo_plantilla_radicado=2
  Consulta --> ActivoNoCanonico: null/0/otro
  ActivoEntrante --> Response200: TipoPlantillaTramite=RADICACION ENTRANTE
  ActivoSaliente --> Response200: TipoPlantillaTramite=RADICACION SALIENTE
  ActivoNoCanonico --> Response200: TipoPlantillaTramite=null
  SinActivo --> Response200: ContextoDocumental=null
  Consulta --> Error500: error inesperado sanitizado
```
