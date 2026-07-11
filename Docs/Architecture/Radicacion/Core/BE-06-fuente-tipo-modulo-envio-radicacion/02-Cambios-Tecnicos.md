# Cambios tecnicos

## Codigo productivo

Archivo: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroRadicacionPolicyService.cs`

La policy ahora calcula `tipoModuloEnvio` con prioridad backend:

```csharp
var tipoModuloEnvio = citaEstructuraTipoDoEntrante?.util_tipo_modulo_envio > 0
    ? citaEstructuraTipoDoEntrante.util_tipo_modulo_envio
    : request?.tipoModuloRadicacion ?? 1;
```

Luego Q08 se activa solo con `tipoModuloEnvio == 2 || tipoModuloEnvio == 3`.

## Pruebas

- Se agregan pruebas unitarias directas de `RegistroRadicacionPolicyService`.
- Se ajustan pruebas de transaccion para validar que Q08 depende de `util_tipo_modulo_envio` backend.
- Se deja una prueba E2E live preparada y desactivada por defecto en `Tools/e2e-agent/test/scrum329TipoModuloEnvioRadicacion.live.e2e.test.js`.

## Sin cambios

- No cambia el endpoint `POST /api/radicacion/registrar-entrante`.
- No cambia el contrato publico del request.
- No cambia la estructura de base de datos.
- No cambia la autenticacion JWT.
