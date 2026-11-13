# Casos de uso de SCRUM-491

No se añaden endpoints. La autenticación, autorización global, binding y habilitación documental permanecen en los consumidores actuales. Este servicio no valida JWT ni concede permiso por resolver identidad. No hay DTO público nuevo; los modelos internos no declaran required y esa ausencia no equivale a validación funcional. Los métodos rechazan contexto inválido e identidades contradictorias.

## UC-01

actors: Consumidor backend con alias y actor ya autenticados.

preconditions: ID de plantilla positivo y contexto disponible; bloqueo sólo con transacción del llamador.

mainFlow: Resolver configuración explícita, validar identificador y columnas, devolver tabla/dirección/estado.

alternatives: La configuración inactiva se conserva para lectura histórica; sugerencias no exigen consultar el índice general.

errors: Distinguir ID inválido, configuración ausente, tabla no permitida, esquema incompatible y fallo técnico.

results: Tabla configurada sin seleccionar otra plantilla ni ejecutar escrituras.

Firmas reales:

`ResolverTablaPlantillaRadicacionAsync(idPlantilla: int, aliasDa: string, usuarioId: int, requestId: string?, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, bloquear: bool = false, cancellationToken: System.Threading.CancellationToken = default, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.ResolucionDocumental.PlantillaDocumentalRadicacion?>>`

## UC-02

actors: Consumidor backend que necesita una identidad documental persistida.

preconditions: Consecutivo completo y alias autenticado; IDs explícitos opcionales deben concordar.

mainFlow: Leer hasta dos referencias del índice; contrastar configuración y fila por documento/plantilla; comparar consecutivo y tabla.

alternatives: Un histórico inactivo conserva su identidad; conexión propia se libera y recursos del llamador se mantienen.

errors: Ausencia, duplicidad, huérfana y contradicción tienen motivos distintos; un fallo de consulta no se presenta como ausencia.

results: Identidad completa contrastada sin reparación, sustitución por default ni cambios de datos.

Firmas reales:

`ResolverIdentidadDocumentoRadicacionAsync(consecutivo: string, aliasDa: string, usuarioId: int, requestId: string?, idPlantilla: int? = null, idDocumento: long? = null, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, bloquear: bool = false, cancellationToken: System.Threading.CancellationToken = default, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion?>>`

`ConsultarIdentidadDocumentoRadicacionAsync(consecutivo: string, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, idPlantilla: int? = null, idDocumento: long? = null, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, bloquear: bool = false, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ResolucionDocumental.ResultadoResolucionDocumental<MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion>>`

## UC-03

actors: Flujo backend que conoce la dirección operativa y su contexto.

preconditions: Dirección interna Entrante/Saliente; revalidación exige ID esperado, conexión y transacción emparejados y del alias.

mainFlow: Delegar selección o revalidación al selector de SCRUM-496 y propagar su resultado con correlación segura.

alternatives: Una activa por cada dirección es válida; el flujo saliente sólo se prueba internamente.

errors: Cero/múltiples activas, marca incoherente, cambio de selección o fallo técnico mantienen el diagnóstico seguro del selector.

results: Plantilla operativa validada sin algoritmo paralelo ni nuevas opciones del frontend.

Firmas reales:

`ResolverPlantillaOperativaRadicacionAsync(aliasDa: string, direccion: MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion, usuarioId: int, requestId: string?, idPlantillaEsperada: int? = null, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, cancellationToken: System.Threading.CancellationToken = default, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.PlantillaRadicado.SystemPlantillaRadicado?>>`
