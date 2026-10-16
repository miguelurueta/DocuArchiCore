# Clases y dependencias

`Controller → IExpedienteCreateModelService / IExpedienteService / ICrearExpedienteUseCase`

`Services → IInstrumentoArchivisticoRepository / IExpedienteRepository / IExpedienteWriteRepository`

`AuthorizationScope` expresa permisos; `InitialExpedienteContext` expresa defaults personales. DTOs transportan catálogos, tuplas y textos; Repository conoce MySQL; WriteRepository controla transacción; XML permanece como efecto compensable.

```mermaid
classDiagram
    class GestionExpedientesCreateModelController
    class ExpedienteCreateModelService
    class ExpedienteService
    class CrearExpedienteUseCase
    class InstrumentoArchivisticoRepository
    class ExpedienteRepository
    class ExpedienteWriteRepository
    class AuthorizationScope
    class InitialExpedienteContext
    class ExpedienteCreateModelDto
    class CrearExpedienteRequestDto
    GestionExpedientesCreateModelController --> ExpedienteCreateModelService
    GestionExpedientesCreateModelController --> ExpedienteService
    GestionExpedientesCreateModelController --> CrearExpedienteUseCase
    ExpedienteCreateModelService --> AuthorizationScope
    ExpedienteCreateModelService --> InitialExpedienteContext
    ExpedienteCreateModelService --> InstrumentoArchivisticoRepository
    ExpedienteCreateModelService --> ExpedienteCreateModelDto
    ExpedienteService --> ExpedienteRepository
    CrearExpedienteUseCase --> CrearExpedienteRequestDto
    CrearExpedienteUseCase --> ExpedienteWriteRepository
```
