# Diagrama de Estados Delete

```mermaid
stateDiagram-v2
    [*] --> Recibido
    Recibido --> RechazadoValidation: request inválido
    Recibido --> EvaluandoRestricciones

    EvaluandoRestricciones --> BloqueadoNotFound: DELETE_NOT_FOUND
    EvaluandoRestricciones --> BloqueadoForbidden: DELETE_FORBIDDEN_OWNER
    EvaluandoRestricciones --> BloqueadoBusiness: DEL-BIZ-* / DELETE_*
    EvaluandoRestricciones --> AprobadoRestricciones: CanDelete=true

    AprobadoRestricciones --> EjecutandoDB
    EjecutandoDB --> FalloDB: DELETE_DB_*
    EjecutandoDB --> CommitDB

    CommitDB --> EjecutandoFS
    EjecutandoFS --> ExitoTotal: DELETE_OK
    EjecutandoFS --> FalloFisico: DELETE_PHYSICAL_* / DEL-FS-*

    FalloFisico --> CompensacionPersistida: DEL-FS-COMPENSATION-PERSISTED
    FalloFisico --> CompensacionFallida: DEL-FS-COMPENSATION-FAILED

    RechazadoValidation --> [*]
    BloqueadoNotFound --> [*]
    BloqueadoForbidden --> [*]
    BloqueadoBusiness --> [*]
    FalloDB --> [*]
    ExitoTotal --> [*]
    CompensacionPersistida --> [*]
    CompensacionFallida --> [*]
```
