# Secuencia

Alcance de SCRUM-491. [Inventario real](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md).

```mermaid
sequenceDiagram
participant external_consumidor as Consumidor backend [external]
participant code_servicio as ResolucionDocumentoRadicacionService [code]
participant code_repositorio as IResolucionDocumentoRadicacionRepository [code]
external_consumidor->>code_servicio: ResolverIdentidadDocumentoRadicacionAsync(consecutivo: string, aliasDa: string, usuarioId: int, requestId: string?, idPlantilla: int? = null, idDocumento: long? = null, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, bloquear: bool = false, cancellationToken: System.Threading.CancellationToken = default, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion?>>
code_servicio->>code_repositorio: ConsultarIdentidadDocumentoRadicacionAsync(consecutivo: string, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, idPlantilla: int? = null, idDocumento: long? = null, conexion: System.Data.IDbConnection? = null, transaccion: System.Data.IDbTransaction? = null, bloquear: bool = false, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ResolucionDocumental.ResultadoResolucionDocumental<MiApp.Models.Models.Radicacion.ResolucionDocumental.IdentidadDocumentalRadicacion>>
Note over code_repositorio: [concept] Índice hasta dos filas, configuración y documento en la misma conexión
alt identidad correcta
code_repositorio-->>code_servicio: [concept] Identidad contrastada
else rechazo o fallo
code_repositorio-->>code_servicio: [concept] Motivo tipado y diagnóstico interno separado
end
code_servicio-->>external_consumidor: [concept] AppResponses seguro con correlación
```
