# Secuencia de ValidateParent

El consumidor ya leyó el padre con bloqueo dentro de la transacción existente. Las flechas muestran las firmas C# completas del contrato local, no un nuevo request HTTP. La fábrica reutiliza catálogo y sanitizador aportados como contexto; los pasos posteriores de duplicado, inserción y commit quedan fuera de esta frontera.

```mermaid
sequenceDiagram
    participant external_consumidor as Consumidor transaccional [external]
    participant code_validador as StorageAnexoRespuestaValidator [code]
    participant code_fabrica as StorageAnexoRespuestaErrorFactory [code]
    external_consumidor->>code_validador: ValidateParent(parent: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaParentValidationRow?): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError?
    alt Padre inexistente
    code_validador->>code_fabrica: ToStorageError(code: string, technicalDetail: string? = null, phase: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums.StoragePhase = StoragePhase.Validation): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError
    code_validador-->>external_consumidor: StorageError NOT_FOUND [concept]
    else ID no positivo o estado o aprobacion negativos
    code_validador->>code_validador: DescribirRestriccionDelPadre(parent: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaParentValidationRow): string
    code_validador->>code_fabrica: ToStorageError(code: string, technicalDetail: string? = null, phase: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums.StoragePhase = StoragePhase.Validation): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError
    code_validador-->>external_consumidor: StorageError INACTIVE y detalle de restriccion [concept]
    else Padre elegible incluido estado inicial 0
    code_validador-->>external_consumidor: null sin modificar ni formalizar al padre [concept]
    end
```

La rama elegible también conserva estados null y positivos si no hay otra restricción. El rechazo se devuelve al consumidor; el validador no decide por sí mismo un HTTP ni ejecuta rollback.
