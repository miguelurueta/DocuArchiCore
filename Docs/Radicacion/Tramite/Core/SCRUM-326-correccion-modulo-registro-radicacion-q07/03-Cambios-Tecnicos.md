# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs` | Catalogo | Normalizar aliases de modalidades de radicacion a `RADICACION`. | Texto de modulo/modalidad | Modulo oficial | Cambio funcional controlado |
| MiApp.Services | `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | Service | Validar descripcion funcional y enviar `AuditModuleCatalog.Radicacion` a repository. | Request radicacion, configuracion plantilla | AppResponses registro | Cambio funcional controlado |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/*` | Tests | Cubrir aliases, builder Q07 y service. | Casos unitarios | PASS/FAIL | Validacion |
| DocuArchiCore | `Docs/Radicacion/Tramite/Core/SCRUM-326...` | Docs | Documentar diagnostico, contratos y pruebas. | SCRUM-326 | Documentacion | Cumplimiento SKILL |

## Detalle Por Pieza

### AuditModuleCatalog

- Repo: `MiApp.Models`
- Clase: `AuditModuleCatalog`
- Metodo principal: `TryNormalize(string? value, out string normalized)`
- Responsabilidad: convertir entradas historicas o variantes a modulos oficiales.
- Cambio: agrega aliases `RADICACION SIMPLIFICADA`, `RADICACION INTERNA`, `RADICACION PUBLICA` y variantes con tilde hacia `RADICACION`.
- Retorno: `true` con modulo oficial o `false` si no se reconoce.
- Pruebas: `AuditModuleCatalogTests`.

### RegistrarRadicacionEntranteService

- Repo: `MiApp.Services`
- Clase: `RegistrarRadicacionEntranteService`
- Metodo: `RegistrarRadicacionEntranteAsync(...)`
- Responsabilidad: orquestar validaciones de radicacion entrante y ejecutar repository transaccional.
- Cambio: mantiene consulta y validacion de `Descripcion_tipo_radicacion`, pero no la usa como `moduloRegistro`; envia `AuditModuleCatalog.Radicacion`.
- Retorno: `AppResponses<RegistrarRadicacionEntranteResponseDto>`.
- Errores: conserva validaciones controladas existentes.
- Pruebas: `RegistrarRadicacionEntranteServiceTests`.

### RegistroLogRespuestalBuilder

- Repo: `MiApp.Repository`
- Clase: `RegistroLogRespuestalBuilder`
- Metodo: `Build(...)`
- Responsabilidad: construir campos de Q07 para `ra_log_respuesta_radicado`.
- Cambio de codigo: ninguno en SCRUM-326.
- Comportamiento validado: acepta aliases que el catalogo normaliza a `RADICACION` y rechaza otros modulos oficiales.
- Pruebas: `RegistrarRadicacionEntranteRepositoryTransactionTests`.

