# Preparacion certificada local

Sin llamada a Certimail ni recepcion de acuse.

```mermaid
sequenceDiagram
 participant concept_caller as Llamador de pruebas [concept]
 participant code_repo as RepositorioCorreo [code]
 participant code_engine as DapperCrudEngine [code]
 participant external_mysql as MySQL InnoDB [external]
concept_caller->>code_repo: PrepararEnvioCertificadoAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailEvidenciaCertificada>, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
code_repo->>code_engine: PrepararEvidenciasCertificadasAtomicoAsync(reserva: MiApp.Repository.DataAccess.QueryOptions, evidencias: System.Collections.Generic.IReadOnlyList<MiApp.Repository.DataAccess.QueryOptions>, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>
code_engine->>external_mysql: Comprobar tres tablas InnoDB e iniciar transaccion [external]
code_engine->>external_mysql: UPDATE condicional y reserva existente [external]
alt Reserva obtenida y sin evidencia previa
 code_engine->>external_mysql: INSERT de todo el lote y COMMIT [external]
 code_engine-->>code_repo: Ganador true [concept]
else Reserva perdida o error
 code_engine->>external_mysql: ROLLBACK [external]
 code_engine-->>code_repo: false o error controlado [concept]
end
```
