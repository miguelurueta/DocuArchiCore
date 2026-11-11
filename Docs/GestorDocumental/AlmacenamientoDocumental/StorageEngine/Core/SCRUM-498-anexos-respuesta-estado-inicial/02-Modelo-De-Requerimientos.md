# Casos de uso del validador

Estos casos documentan la frontera del componente. Autenticación y transacción son responsabilidad de sus consumidores. Las firmas siguientes proceden de Roslyn y el inventario local.

## UC-ANEXO-01

**Actores:** Consumidor transaccional de StorageEngine y usuario autenticado resuelto por la frontera existente.

**Precondiciones:** Padre leído con bloqueo, identificador positivo y aprobación null, cero o positiva; payload validado por el consumidor.

**Flujo principal:** ValidateParent devuelve null para estado inicial cero y el consumidor puede continuar sus controles de duplicado e inserción dentro de la transacción existente.

**Alternativas:** Los estados de respuesta null y positivos mantienen la compatibilidad; no se exige documento definitivo, formalización ni radicado saliente para este predicado.

**Errores:** Una restricción independiente conserva el rechazo y se detalla en UC-ANEXO-02; la elegibilidad no evita errores posteriores de almacenamiento.

**Resultado:** El objeto padre conserva identificador y estados; la validación no escribe ni formaliza. El commit y la persistencia física corresponden al consumidor.

Firmas vinculadas:

- `ValidateParent(parent: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaParentValidationRow?): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError?`.

## UC-ANEXO-02

**Actores:** Consumidor transaccional que evalúa un padre ausente o con restricción independiente.

**Precondiciones:** Se ejecuta la validación del padre antes de insertar la relación de anexo.

**Flujo principal:** Padre ausente produce NOT_FOUND; identificador no positivo, estado negativo o aprobación negativa producen INACTIVE con detalle controlado de la restricción efectiva.

**Alternativas:** Con estado cero o null y aprobación negativa se describe la aprobación; un estado negativo no se identifica automáticamente como anulación.

**Errores:** La fábrica conserva el código y sanitiza el detalle. El validador no fija HTTP; H-01 se caracteriza por separado en la frontera.

**Resultado:** Se devuelve StorageError al consumidor sin modificar el padre; las verificaciones de rollback real y HTTP Production siguen en fase 6.

Firmas vinculadas:

- `ValidateParent(parent: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaParentValidationRow?): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError?`.
- `DescribirRestriccionDelPadre(parent: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaParentValidationRow): string`.
- `ToStorageError(code: string, technicalDetail: string? = null, phase: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums.StoragePhase = StoragePhase.Validation): MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError`.

## UC-ANEXO-03

**Actores:** Consumidor del validador de payload con la identidad documental ya reservada y el nombre de archivo resuelto.

**Precondiciones:** El bloque de anexo puede ser null; si está informado, el consumidor aporta ID de almacenamiento, gabinete y nombre de archivo.

**Flujo principal:** ValidatePayload comprueba ID de respuesta y de almacenamiento positivos, gabinete requerido hasta diez caracteres y archivo requerido sin caracteres de ruta.

**Alternativas:** El validador devuelve lista vacía si recibe anexo null. El coordinador también omite la relación cuando falta ese bloque y normaliza nombres largos antes de persistir.

**Errores:** Los incumplimientos producen errores INVALID en fase Validation con detalles sanitizados; no se elimina AnexoRespuesta del request para evadirlos.

**Resultado:** Lista vacía permite continuar; una lista de errores conserva los controles anteriores al FIX. No se crea una relación desde este componente.

Firmas vinculadas:

- `ValidatePayload(anexoRespuesta: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input.StorageAnexoRespuestaInputModel?, idAlmacen: long, nombreGabinete: string?, nombreArchivo: string?): System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError>`.
- `ValidateRequiredText(errors: System.Collections.Generic.ICollection<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError>, value: string?, field: string, maxLength: int? = null): void`.
- `AddInvalid(errors: System.Collections.Generic.ICollection<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError>, detail: string): void`.

## UC-ANEXO-04

**Actores:** Consumidor que aporta metadata de la tabla de relaciones obtenida por el repositorio existente.

**Precondiciones:** Se dispone de columnas leídas de information_schema en la conexión/transacción del consumidor.

**Flujo principal:** ValidateSourceOfTruth comprueba cinco columnas por nombre, tipo, nulabilidad, longitud y clave primaria cuando corresponde.

**Alternativas:** Las búsquedas agrupan nombres sin distinguir mayúsculas y emplean la primera columna de cada grupo; el esquema existente no se altera.

**Errores:** Metadata vacía o columnas no conformes producen INVALID; no se transforma el error en una orden de crear o modificar tablas.

**Resultado:** La lista vacía acredita conformidad de las columnas esperadas dentro de este control, sin certificar una auditoría completa del esquema.

Firmas vinculadas:

- `ValidateSourceOfTruth(columns: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaSchemaColumnRow>?): System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError>`.
- `RequireColumn(errors: System.Collections.Generic.ICollection<MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core.StorageError>, lookup: System.Collections.Generic.IReadOnlyDictionary<string, MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta.StorageAnexoRespuestaSchemaColumnRow>, columnName: string, dataType: string, nullable: bool, maxLength: long?, key: string?): void`.
