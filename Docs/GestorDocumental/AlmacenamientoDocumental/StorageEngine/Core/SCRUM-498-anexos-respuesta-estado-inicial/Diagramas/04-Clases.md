# Clases, contratos y datos consumidos

Las relaciones dibujadas están respaldadas por interfaces y dependencia de constructor. Los modelos se muestran como tipos de datos de firmas; sus propiedades y validaciones funcionales están en el inventario. No se atribuye al validador una dependencia de constructor sobre los modelos ni se inventan clases para las decisiones.

```mermaid
classDiagram
    class code_validador["StorageAnexoRespuestaValidator [code]"]
    class code_ivalidador["IStorageAnexoRespuestaValidator [code]"]
    class code_fabrica["StorageAnexoRespuestaErrorFactory [code]"]
    class code_ifabrica["IStorageAnexoRespuestaErrorFactory [code]"]
    class code_padre["StorageAnexoRespuestaParentValidationRow [code]"]
    class code_schema["StorageAnexoRespuestaSchemaColumnRow [code]"]
    class code_input["StorageAnexoRespuestaInputModel [code]"]
    class code_error["StorageError [code]"]
    class code_fase["StoragePhase [code]"]
    code_validador ..|> code_ivalidador
    code_fabrica ..|> code_ifabrica
    code_validador --> code_ifabrica
```
