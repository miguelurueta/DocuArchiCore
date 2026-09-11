## Plan de implementación atómico

- [x] 1.1 [S] Confirmar alcance de listado y detalle de instrumentos. Área: `openspec/changes/scrum-395-lista-instrumentos-archivisticos`. Origen: RQ-01. Verificación: se excluyen series, ciclos y retención.
- [x] 1.2 [S] Registrar matriz de impacto multi-repositorio y dependencias de merge. Área: `design.md`, `sync.md`. Origen: D-01. Verificación: DTOs → Repository → Services → API → Core, con `MiApp.Models` condicionado a inspección.
- [x] 1.3 [S] Confirmar que las rutas canónicas no existen o identificar archivos a actualizar. Área: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/`, `MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/`, `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/`, `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-02. Verificación: inventario de archivos y documentación previa registrado.

## Contratos y dominio

- [x] 2.1 [M] Crear `InstrumentoArchivisticoDto` y `InstrumentoArchivisticoDetalleDto` con los campos autorizados por el diseño. Área: `MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoDtos.cs`. Origen: RQ-02. Verificación: compilación y serialización contienen `IdInstrumento`, `NombreInstrumento`, `IdTipoInstrumento`, `TipoInstrumento`, `IdOrganigrama`, `Activo`, `ScopeEfectivo` y `Descripcion` solo en detalle.
- [x] 2.2 [S] Definir contratos de error para listado y detalle usando `AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`. Área: contratos existentes de `DocuArchiCore`. Origen: RQ-03. Verificación: cada error incluye `requestId`, `Code`, `UserMessage` y no incluye excepción, SQL ni ruta física.

## Acceso y reglas de negocio

- [x] 3.1 [M] Crear `IInstrumentoArchivisticoScopePolicy` y `InstrumentoArchivisticoScopePolicy` para resolver manager (`GA_MANAGER_GESTION` o permiso equivalente) y organigrama permitido. Área: `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs`, `InstrumentoArchivisticoScopePolicy.cs`. Origen: D-03, RQ-04. Verificación: la policy ignora cualquier `scope=GLOBAL` enviado por querystring.
- [x] 3.2 [M] Crear `IInstrumentoArchivisticoRepository.ListAsync` usando `IDapperCrudEngine` y `QueryOptions`, con `Estado_instrumento = 1` cuando `soloActivos=true`. Área: `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs`, `InstrumentoArchivisticoRepository.cs`. Origen: D-04, RQ-05. Verificación: alias proviene de claim/configuración backend y no existe concatenación de input.
- [x] 3.3 [M] Crear `IInstrumentoArchivisticoRepository.GetByIdAsync(int idInstrumento)` con parámetros y validación de existencia/estado. Área: `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos`. Origen: RQ-06. Verificación: `idInstrumento <= 0` o inexistente devuelve resultado funcional controlado.
- [x] 3.4 [M] Crear `IInstrumentoArchivisticoQueryService` y `InstrumentoArchivisticoQueryService` para coordinar policy, repository y mapeo TRD/TVD. Área: `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs`, `InstrumentoArchivisticoQueryService.cs`. Origen: D-03, RQ-04, RQ-05. Verificación: 1=TRD, 2=TVD y otro=DESCONOCIDO.

## API y composición

- [x] 4.1 [M] Crear `GET /api/instrumentos-archivisticos` en `InstrumentosArchivisticosController` con `[ApiController]`, `[Authorize]`, usuario desde seguridad y `AppResponses<List<InstrumentoArchivisticoDto>>`. Área: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`. Origen: RQ-02, RQ-03. Verificación: Swagger documenta parámetros, respuestas y códigos HTTP.
- [x] 4.2 [M] Crear `GET /api/instrumentos-archivisticos/{idInstrumento}` en el mismo controller con validación `idInstrumento > 0` y `AppResponses<InstrumentoArchivisticoDetalleDto>`. Área: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`. Origen: RQ-03, RQ-06. Verificación: detalle inexistente produce error funcional sanitizado.
- [x] 4.3 [S] Crear `InstrumentosArchivisticosServiceCollectionExtensions.AddInstrumentosArchivisticos`. Área: `DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs`. Origen: D-05. Verificación: controller, service, policy y repository se resuelven desde DI; `Program.cs` solo invoca la extensión.

## Pruebas

- [x] 5.1 [S] Probar `InstrumentoArchivisticoScopePolicy` para manager, no manager y scope global forzado. Área: pruebas unitarias del módulo. Origen: RQ-04. Verificación: los tres escenarios pasan.
- [x] 5.2 [S] Probar `ListAsync` con `soloActivos`, organigrama permitido y mapeo TRD/TVD. Área: pruebas de repository/service. Origen: RQ-05. Verificación: inactivos se excluyen y tipos se normalizan.
- [x] 5.3 [S] Probar `GetByIdAsync`, controller y sanitización de errores. Área: pruebas de service/API. Origen: RQ-03, RQ-06. Verificación: 400/404 funcionales sin SQL ni stack trace.
- [x] 5.4 [S] Ejecutar `dotnet build DocuArchiCore.sln` y pruebas focales `InstrumentoArchivisticoQuery|InstrumentoArchivisticoScope`. Área: solución `DocuArchiCore`. Origen: D-06. Verificación: ambos comandos finalizan correctamente.
- [x] 5.5 [S] Ejecutar el inventario E2E del módulo y registrar runner, escenario, autenticación y datos de prueba. Área: `Tools/e2e-agent/` y `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-*`. Origen: D-06, RQ-07. Verificación: inventario reporta dos escenarios declarativos específicos para SCRUM-395.
- [x] 5.6 [M] Ejecutar E2E real del listado y detalle contra la API integrada. Área: endpoints `/api/instrumentos-archivisticos` y `/api/instrumentos-archivisticos/{idInstrumento}`. Origen: RQ-02, RQ-03, RQ-04, RQ-06. Verificación: usuario manager obtiene scope GLOBAL; usuario no manager queda limitado a su organigrama; `soloActivos` y detalle inexistente devuelven resultados contractuales esperados.
- [x] 5.7 [S] Registrar request, response sanitizado, `requestId`, HTTP status y commit de la E2E sin credenciales ni datos sensibles. Área: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-*/05-Pruebas.md`. Origen: RQ-07. Verificación: evidencia reproducible y aprobable.

## Documentación y cierre

- [x] 6.1 [M] Crear o actualizar documentación técnica, contratos, funciones y diagramas. Área: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-*`. Origen: D-07. Verificación: refleja exactamente la implementación.
- [x] 6.2 [S] Registrar revisión arquitectónica ligada al commit final. Área: `openspec/changes/scrum-395-lista-instrumentos-archivisticos`. Origen: D-08. Verificación: `architecture-review.json` vigente.
- [x] 6.3 [M] Publicar PRs compatibles en `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services` y `DocuArchi.Api` en el orden de dependencias. Área: ramas y PRs de cada repositorio. Origen: D-01, D-06. Verificación: cada PR mergea antes de habilitar el siguiente.
- [x] 6.4 [M] Ejecutar integración final en `DocuArchiCore` con `full_reconstruct`. Área: solución y documentación de `DocuArchiCore`. Origen: D-01, D-06. Verificación: build completo, pruebas focales, documentación y validación OpenSpec pasan.
- [x] 6.5 [M] Revisar documentación contra assemblies, actualizar casos de uso/diagramas/inventario e integrar prueba estructural de diagramas al perfil CI `docs`. Área: `Docs/GestionDocumental/InstrumentosArchivisticos`, `tests/TramiteDiasVencimiento.Tests`, `.github/workflows`. Origen: revisión arquitectónica solicitada. Verificación: `InstrumentosArchivisticosDocumentationContractTests` pasa 3/3 y `docs-review` pasa.
