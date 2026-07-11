# Secuencia

```mermaid
sequenceDiagram
    participant Front as Frontend
    participant Api as RadicacionController
    participant Svc as RegistrarRadicacionEntranteService
    participant Repo as RegistrarRadicacionEntranteRepository
    participant Policy as RegistroRadicacionPolicyService
    participant Db as MySQL

    Front->>Api: POST registrar-entrante?tipoModuloRadicacion=1
    Api->>Svc: RegistrarRadicacionEntranteAsync
    Svc->>Db: Resolver tipo_doc_entrante
    Svc->>Repo: Registrar con TipoDocEntrante
    Repo->>Policy: Evaluate(request, tipoDocEntrante)
    Policy-->>Repo: EjecutaQ08 segun util_tipo_modulo_envio
    alt util_tipo_modulo_envio 2 o 3
        Repo->>Db: INSERT ra_rad_estados_modulo_radicacion
    else util_tipo_modulo_envio 1
        Repo->>Db: Omite Q08
    end
    Repo-->>Svc: Resultado transaccional
    Svc-->>Api: AppResponses
    Api-->>Front: Response actual
```
