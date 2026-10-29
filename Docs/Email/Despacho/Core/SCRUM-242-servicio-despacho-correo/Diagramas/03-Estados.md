# Estados de la solicitud

Convencion: `code:` identifica simbolos del codigo; `<<concepto>>` identifica estados persistidos o resultados conceptuales.

<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.ServicioDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.Repository type=MiApp.Repository.Repositorio.Email.IRepositorioCorreo member=RegistrarDespachoAtomicoAsync -->

Estos estados describen el flujo de la operacion; no agregan valores al catalogo persistente.

```mermaid
stateDiagram-v2
    [*] --> Validando
    Validando --> Rechazada: solicitud invalida
    Validando --> Replay: clave equivalente
    Validando --> Transaccion: nueva solicitud
    Transaccion --> Rechazada: rollback
    Transaccion --> Persistida: commit / Estado EN_COLA
    Persistida --> Publicada: publicacion confirmada
    Persistida --> RecuperacionPendiente: error o cancelacion post-commit
    RecuperacionPendiente --> Publicada: EmailOutboxRecoveryService de SCRUM-245
    Replay --> [*]
    Rechazada --> [*]
    Publicada --> [*]
```

Publicada no significa enviada ni entregada. Un replay no degrada ENVIADO/ENTREGADO/ABIERTO a EN_COLA.
