# Cambios técnicos

| Repo | Ubicación | Pieza | Función/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionDocumental/InstrumentosArchivisticos` | Controller | `GetRetention` | IDs y fecha query | `ActionResult<AppResponses<Dto>>` | HTTP |
| `DocuArchi.Api` | `Infrastructure/Observability` | Correlación | `RequestId` seguro | Header/Activity | string | Transversal |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | DI | Registros scoped | services/configuration | services | Composición |
| `MiApp.DTOs` | `DTOs/GestorDocumental/InstrumentosArchivisticos` | DTO | Contrato público | No aplica | propiedades JSON | Contrato |
| `MiApp.Services` | `Service/GestorDocumental/InstrumentosArchivisticos` | Servicio/reglas/errores | Validar, consultar, calcular y responder | contexto y parámetros | `AppResponses<Dto>` | Aplicación |
| `MiApp.Repository` | `Repositorio/GestorDocumental/InstrumentosArchivisticos` | Repositorio | Lecturas parametrizadas | IDs y alias | proyecciones | Datos |
| `DocuArchiCore` | `tests`, `Tools/e2e-agent`, `Docs` | Verificación | Unitarias, contrato documental y E2E | código/documentos/API real | evidencia | Integración |

Las firmas, parámetros, retornos, filtros y dependencias exactos están en [04-Funciones.md](04-Funciones.md). No se agregó Model, mapper, feature flag ni request body. El endpoint amplía la ruta histórica `api/instrumentos-archivisticos`; por compatibilidad no se cambió a un prefijo nuevo de dominio.
