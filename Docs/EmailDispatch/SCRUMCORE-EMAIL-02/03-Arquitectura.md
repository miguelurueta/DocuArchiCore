# SCRUMCORE-EMAIL-02 - Arquitectura

## Vista General

```mermaid
flowchart TD
    API[DocuArchi.Api Program.cs] --> DI[AddEmailDispatchEngine]
    DI --> Service[IServicioCorreo / ServicioCorreo]
    Consumer[Consumidor interno] --> Service
    Service --> RepoInterface
    DI --> RepoInterface[IRepositorioCorreo]
    RepoInterface --> Repo[RepositorioCorreo]
    Repo --> Engine[DapperCrudEngine]
    Engine --> DB[(MySQL ra_email_*)]
```

## Decisiones Arquitectonicas

- El alcance incluye Repository Layer y servicio de registro atomico; el envio externo queda fuera de alcance.
- La DI queda encapsulada en `EmailServiceCollectionExtensions`.
- `Program.cs` solo llama `builder.Services.AddEmailDispatchEngine(builder.Configuration)`.
- El repository no usa `HttpContext`, claims, controller, service, worker ni proveedores externos.
- El repository retorna `AppResponses<T>` existente, sin modificar `AppResponses<T>`, `AppError` ni `AppMeta`.
- Las escrituras usan `InsertDynamicWithValidationAsync` y `UpdateDynamicWithValidationAsync` del engine.
- El registro completo usa `ServicioCorreo.RegistrarEnvioAsync` -> `RepositorioCorreo.RegistrarEnvioAtomicoAsync` -> `DapperCrudEngine.InsertRelatedAtomicAsync`, con conexion y transaccion compartidas, commit conjunto y rollback ante fallo.
- `RegistrarOutboxAsync` y `RegistrarIdempotenciaAsync` son primitivas independientes; no deben componerse como sustituto del registro atomico.

## Tablas Consultadas O Modificadas

| Tabla | Consulta | Insercion | Actualizacion |
|---|---:|---:|---:|
| `ra_email_proveedor` | si | no | no |
| `ra_email_tipo_envio` | si | no | no |
| `ra_email_estado_catalogo` | si | no | no |
| `ra_email_proceso` | si | no | no |
| `ra_email_outbox` | si | si | si |
| `ra_email_idempotencia` | si | si | no |
| `ra_email_estado` | si | si | no |
| `ra_email_dlq` | si | si | si |
| `ra_email_evidencia_certificada` | si | si | si |

No se crean, alteran ni eliminan tablas.

## Trazabilidad

El repository propaga o usa como filtros:

- `message_id`
- `correlation_id`
- `codigo_proceso`
- `entidad_negocio`
- `id_entidad_negocio`
- `numero_radicado`
- `referencia_funcional`

## Deuda Tecnica

`InsertRelatedAtomicAsync` propaga `CancellationToken` a comandos y commit; el rollback usa `CancellationToken.None`. Los metodos historicos de consulta y escritura individual conservan la validacion previa de cancelacion, sin cancelacion cooperativa durante el IO del motor. Esta limitacion no debe atribuirse al nuevo camino transaccional.
