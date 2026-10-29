# Secuencia

Convencion: `code:` identifica tipos y miembros del codigo compilado; `[externo]` identifica actores o sistemas externos; `<<concepto>>` identifica estados o conceptos sin clase fuente.

Actores externos: C (consumidor interno visto desde este servicio) y DB (MySQL). Participantes de codigo: S, R, F y Q, ligados por la prueba a sus tipos compilados. Los estados y validaciones descritos en notas son conceptos.

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.ServicioDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.ServicioDespachoCorreo member=ConsultarEstadosAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=RegistrarDespachoAtomicoAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.Queue.IServicioColaCorreo member=PublicarAsync -->

<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=ObtenerProcesoAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=ObtenerProveedorAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=ObtenerTipoEnvioAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=ObtenerRemitentesEmpresaAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=ObtenerEnvioPorIdempotenciaAsync -->

```mermaid
sequenceDiagram
    participant C as Consumidor
    participant S as ServicioDespachoCorreo
    participant R as IRepositorioCorreo
    participant DB as MySQL
    participant F as IIdempotencyKeyFactory
    participant Q as IServicioColaCorreo
    C->>S: SolicitarEnvioAsync(solicitud: SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: CancellationToken = default): Task<AppResponses<RespuestaEnvioCorreoDto>>
    Note over S: Valida empresa positiva, alias configurado, contenido y todos los destinatarios
    S->>R: ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProceso?>>
    S->>R: ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProveedor?>>
    S->>R: ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailTipoEnvio?>>
    S->>R: ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>
    Note over S: Un remitente autorizado, snapshot y clave delimitada por empresa
    opt IdempotencyKey vacia
        S->>F: Crear(correo: RaEmailOutbox, defaultDbAlias: string): string
    end
    S->>R: ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>
    opt Reserva existente
        S->>F: EsEquivalente(original: RaEmailOutbox, candidato: RaEmailOutbox, strict: bool): bool
    end
    alt Solicitud existente equivalente
        R-->>S: Outbox original
        S-->>C: Replay con IDs originales
    else Nueva solicitud
        S->>R: RegistrarDespachoAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>>
        R->>DB: Transaccion Outbox + Idempotencia + Estado
        alt Falla cualquier insercion
            DB-->>R: Rollback
            R-->>S: Error
            S-->>C: Error sanitizado sin publicacion
        else Commit
            DB-->>R: ID Outbox
            R-->>S: Persistido
            S->>Q: PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task
            Q-->>S: Confirmacion o error
            S-->>C: Resultado con identidad persistida
        end
    end
```

Firmas compiladas principales y retornos: [04-Funciones.md](../04-Funciones.md). Los retornos de catalogos y sus firmas completas estan en el inventario compartido. Cada fallo de validacion/consulta termina antes de escribir. Un conflicto de contenido devuelve EMAIL_IDEMPOTENCY_CONFLICT. Si se pierde una carrera UNIQUE se recupera el ganador; sin ganador confirmado se devuelve EMAIL_REPOSITORY_ERROR y no se publica. Error/cancelacion post-commit conserva la identidad; la recuperacion pertenece a SCRUM-245.
