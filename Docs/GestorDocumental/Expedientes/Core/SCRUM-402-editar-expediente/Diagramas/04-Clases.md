# Clases

```mermaid
classDiagram
    class GestionExpedientesCreateModelController
    class IExpedienteEditModelService
    class ExpedienteEditModelService
    class IEditarExpedienteUseCase
    class EditarExpedienteUseCase
    class IExpedienteWriteRepository
    class ExpedienteWriteRepository
    class ExpedienteEditModelDto
    class ExpedienteEditDetalleDto
    class ExpedienteResponsibleLookup
    class EditarExpedienteRequestDto
    class EditarExpedienteResponseDto

    GestionExpedientesCreateModelController --> IExpedienteEditModelService
    GestionExpedientesCreateModelController --> IEditarExpedienteUseCase
    ExpedienteEditModelService ..|> IExpedienteEditModelService
    EditarExpedienteUseCase ..|> IEditarExpedienteUseCase
    ExpedienteWriteRepository ..|> IExpedienteWriteRepository
    ExpedienteEditModelService --> IExpedienteWriteRepository
    EditarExpedienteUseCase --> IExpedienteWriteRepository
    IExpedienteEditModelService --> ExpedienteEditModelDto
    ExpedienteEditModelDto --> ExpedienteEditDetalleDto
    ExpedienteWriteRepository --> ExpedienteResponsibleLookup
    IEditarExpedienteUseCase --> EditarExpedienteRequestDto
    IEditarExpedienteUseCase --> EditarExpedienteResponseDto
```
