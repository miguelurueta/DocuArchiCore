# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes` | contratos | Defaults, responsable textual y autocomplete cerrado | JSON del formulario | DTOs públicos | sin lógica/SQL |
| MiApp.Repository | `Repositorio/GestorDocumental/InstrumentosArchivisticos` | repository | Instrumentos, series, subseries y ciclos por relaciones reales | IDs + scope + alias | rows internos | Dapper/QueryOptions |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes` | query/write repositories | Autocomplete; validación y escritura transaccional | prefijo/áreas o comando validado | sugerencias / resultado write | MySQL y transacción |
| MiApp.Services | `Service/GestorDocumental/Expedientes` | services/use case | Scope, contexto, defaults, autocomplete y barrera final | current user + DTOs | `AppResponses<T>` | reglas de aplicación |
| MiApp.Services | `Service/GestorDocumental/InstrumentosArchivisticos` | query service | Validar contexto y traducir 403/404 | IDs autenticados | catálogos DTO | no SQL |
| DocuArchi.Api | `Controllers/GestorDocumental` | controllers | Binding, HTTP y RequestId de ocho APIs | JWT + route/query/body | envelopes HTTP | sin reglas/SQL |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI | Registrar grafo vigente, sin catálogo relacional obsoleto | `IServiceCollection` | composición | scoped |
| DocuArchiCore | `Tools/e2e-agent`, `Docs`, `openspec` | pruebas/coordinación | E2E real, contratos, trazabilidad y documentación | API+MySQL | evidencia | sin código funcional |

- DTOs: nueve defaults, responsable textual, request/response de autocomplete y tuplas completas de clasificación.
- Repository: alcance de áreas, instrumentos contextualizados, series/subseries por tupla, ciclos por tipo y autocomplete parametrizado.
- Services: `AuthorizationScope` separado de `InitialExpedienteContext`; composición compatible de defaults; validación final previa a transacción.
- API: rutas existentes conservadas, única ruta nueva `POST /api/gestion-expedientes/campos/autocomplete`; envelopes, `RequestId` y códigos funcionales preservados.
- Persistencia: sin DDL ni corrección de históricos; consecutivo `FOR UPDATE`, expediente, log e XML continúan transaccionales/compensados.

Las firmas completas y tablas/filtros están inventariadas en las fuentes propietarias enlazadas desde `10-Matriz-Trazabilidad-Apis.md`. No se introdujeron Models ni cambios físicos de esquema.
