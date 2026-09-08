# SCRUMCORE-EMAIL-02 - Arquitectura

## Vista General

```mermaid
flowchart TD
    API[DocuArchi.Api Program.cs] --> DI[AddEmailDispatchEngine]
    DI --> RepoInterface[IRepositorioCorreo]
    RepoInterface --> Repo[RepositorioCorreo]
    Repo --> Engine[DapperCrudEngine]
    Engine --> DB[(MySQL ra_email_*)]
```

## Decisiones Arquitectonicas

- El alcance se limita a Repository Layer.
- La DI queda encapsulada en `EmailServiceCollectionExtensions`.
- `Program.cs` solo llama `builder.Services.AddEmailDispatchEngine(builder.Configuration)`.
- El repository no usa `HttpContext`, claims, controller, service, worker ni proveedores externos.
- El repository retorna `AppResponses<T>` existente, sin modificar `AppResponses<T>`, `AppError` ni `AppMeta`.
- Las escrituras usan `InsertDynamicWithValidationAsync` y `UpdateDynamicWithValidationAsync` del engine.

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

`DapperCrudEngine` no expone sobrecargas con `CancellationToken`. El repository recibe `CancellationToken` y valida cancelacion antes de invocar el engine. Para cancelacion cooperativa real durante IO, se requiere extender `DapperCrudEngine`.
