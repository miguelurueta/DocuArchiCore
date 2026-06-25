# Diagrama De Casos De Uso

```mermaid
flowchart LR
  Operador[Operador tecnico autorizado]
  Soporte[Soporte operativo]
  API[API Contexto Historico]
  Estado[Consultar estado documental]
  Extraer[Ejecutar extraccion documental]
  Reintentar[Reintentar fallidos]
  Eventos[Consultar eventos y SQL]
  Agente[Agente de contexto historico]
  Fragmentos[Consumir fragmentos ready]

  Operador --> Estado
  Operador --> Extraer
  Operador --> Reintentar
  Soporte --> Estado
  Soporte --> Eventos
  Estado --> API
  Extraer --> API
  Reintentar --> API
  API --> Fragmentos
  Agente --> Fragmentos
```

## Actores

| Actor | Uso |
|---|---|
| Operador tecnico autorizado | Ejecuta operaciones acotadas. |
| Soporte operativo | Diagnostica estados, eventos y fallidos. |
| Agente | Consume fragmentos `ready`; no ejecuta extraccion. |
