# Clases

```mermaid
classDiagram
    class RegistrarRadicacionEntranteRequestDto {
        int tipoModuloRadicacion
        TipoRadicadoEntradaDto TipoRadicado
    }

    class TipoDocEntrante {
        int util_tipo_modulo_envio
        int requiere_respuesta
    }

    class RegistroRadicacionPolicyService {
        Evaluate(request, tipoDocEntrante) RegistroRadicacionDecision
    }

    class RegistroRadicacionDecision {
        bool EjecutaQ06Q07
        bool EjecutaQ08
        bool EjecutaQ09
    }

    RegistrarRadicacionEntranteRequestDto --> RegistroRadicacionPolicyService
    TipoDocEntrante --> RegistroRadicacionPolicyService
    RegistroRadicacionPolicyService --> RegistroRadicacionDecision
```
