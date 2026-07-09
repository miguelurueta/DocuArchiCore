# Clases

```mermaid
classDiagram
    class RadicacionController {
      +RegistrarEntrante(request, tipoModuloRadicacion)
    }
    class RegistrarRadicacionEntranteService {
      +RegistrarRadicacionEntranteAsync(request, idUsuarioGestion, defaultDbAlias, ipUsuario, tipoModuloRadicacion)
    }
    class AuditModuleCatalog {
      +TryNormalize(value, normalized)
      +Radicacion
    }
    class RegistrarRadicacionEntranteRepository {
      +RegistrarRadicacionEntranteAsync(..., moduloRegistro, ...)
    }
    class RegistroLogRespuestalBuilder {
      +Build(idRespuesta, idUsuarioRadicador, idUsuarioGestion, ipUsuario, moduloRegistro, userOper)
    }

    RadicacionController --> RegistrarRadicacionEntranteService
    RegistrarRadicacionEntranteService --> AuditModuleCatalog
    RegistrarRadicacionEntranteService --> RegistrarRadicacionEntranteRepository
    RegistrarRadicacionEntranteRepository --> RegistroLogRespuestalBuilder
    RegistroLogRespuestalBuilder --> AuditModuleCatalog
```

