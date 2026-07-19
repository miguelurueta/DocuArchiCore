# Clases

```mermaid
classDiagram
  class AlmacenarDocumentoUseCase {
    +ApplyResolvedExpedienteFromCabinetIndex()
    -CompleteResolvedExpedienteClaseDocumentoFromTrd()
    -MergeExpediente()
  }

  class StorageContext {
    +RequestId
    +UsuarioId
    +NombreGabinete
    +Command
    +CabinetIndexResolution
  }

  class StorageExpedienteInputModel {
    +IdExpediente
    +IdClaseDocumento
    +IdTipoUnidadDocumental
  }

  class StorageTrdInputModel {
    +IdTipoDocumento
    +NombreTipoDocumento
  }

  AlmacenarDocumentoUseCase --> StorageContext
  StorageContext --> StorageExpedienteInputModel
  StorageContext --> StorageTrdInputModel
```
