# Clases
```mermaid
classDiagram
 IExpedienteService <|.. ExpedienteService
 IExpedienteRepository <|.. ExpedienteRepository
 ExpedienteService --> IExpedienteRepository
 BusquedaExpedientesController --> IExpedienteService
 DetalleExpedientesController --> IExpedienteService
 SeleccionExpedientesController --> IExpedienteService
 CapacidadesExpedientesController --> IExpedienteService
 ExpedienteRepository --> QueryOptions
```
