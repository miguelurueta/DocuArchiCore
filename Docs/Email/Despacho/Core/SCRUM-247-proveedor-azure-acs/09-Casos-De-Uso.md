# Casos de uso del delta SCRUM-247

Endpoints, autorizacion HTTP y DTO HTTP nuevos: No aplica. El procesamiento corre en el Worker; la seguridad de empresa/usuario se resuelve antes de construir Outbox. No se inventan ramas por rol en el adaptador.

## UC-247-01

actors: Worker con Outbox y copias autorizadas.

preconditions: NORMAL/AZURE_ACS, sin certificado; configuracion presente y limites validos.

mainFlow: Valida entrada, prepara EmailMessage desde Outbox, invoca SDK una vez y devuelve identificador de operacion.

alternatives: Sin adjuntos usa SendAsync; con adjuntos usa SendWithAttachmentsAsync.

errors: Rechazo local permanente por opciones, manifiesto, tipo, traza, direcciones o contenido invalidos.

results: Aceptacion ACS con Success=true; no acredita entrega al destinatario.

Participantes:
- `SendAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>`
- `SendWithAttachmentsAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>`
- `EnviarCorreoPreparadoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>`

## UC-247-02

actors: Worker y SDK ACS.

preconditions: Mensaje preparado y llamada SDK iniciada.

mainFlow: Vincula cancelacion con TimeoutSeconds y conserva excepcion original.

alternatives: Cancelacion previa evita SDK; timeout o cancelacion posterior conservan incertidumbre.

errors: RequestFailedException 400/401/403/429/503, cancelacion u operacion sin Id valido se propagan.

results: Worker existente conserva ENVIO_INCIERTO; no se agregan retries del adaptador.

Participantes:
- `EnviarCorreoPreparadoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Services.Service.Email.Attachments.EmailAttachmentContent>, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.EmailProviderResult>`

## UC-247-03

actors: Framework IHealthCheck.

preconditions: Opciones locales y Broker.UseAzureServiceBus disponibles.

mainFlow: Evalua solo presencia de opciones y limites; no consulta Azure ni envia mensajes.

alternatives: Broker deshabilitado: Healthy; activo con opciones presentes: Degraded.

errors: Opciones ausentes/limites invalidos: Unhealthy; cancelacion del llamador se propaga.

results: Diagnostico local controlado; ningun endpoint HTTP nuevo.

Participantes:
- `CheckHealthAsync(context: Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult>`

## UC-247-04

actors: Host de API en composicion.

preconditions: IServiceCollection e IConfiguration no nulos.

mainFlow: AddEmailDispatchEngine conserva motor y agrega mapper singleton y health scoped.

alternatives: TryAdd permite mapper ya registrado; repetir extension no duplica azure-email.

errors: ArgumentNullException ante parametros nulos; validadores previos de opciones conservan su comportamiento.

results: Resolucion DI compatible con constructor anterior y mapper opcional.

Participantes:
- `AddEmailDispatchEngine(services: Microsoft.Extensions.DependencyInjection.IServiceCollection, configuration: Microsoft.Extensions.Configuration.IConfiguration): Microsoft.Extensions.DependencyInjection.IServiceCollection`
