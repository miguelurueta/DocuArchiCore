## 1. Contrato y metadata

- [x] 1.1 [M] Agregar DTOs tipados de request, response, item y configuración autocomplete sin propiedades físicas. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs`. Origen: D-05, D-07, RQ-01, RQ-02, RQ-06. Verificación: build MiApp.DTOs y pruebas de serialización/shape.
- [x] 1.2 [M] Extender aditivamente el DTO de estructura con `control` y configuración opcional. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs`. Origen: D-01, D-03, RQ-09. Verificación: campos no habilitados conservan contrato/control previo.

## 2. Resolución y acceso a datos

- [x] 2.1 [M] Incorporar `campo_sistema` a la lectura de metadata sin inferir nulos como dinámicos. Área/archivos: `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`, `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs`. Origen: D-01, D-02, RQ-03. Verificación: prueba focal distingue sistema, dinámico y nulo.
- [x] 2.2 [L] Extraer un resolvedor compartido y allowlist para campos fijos/dinámicos usados por Query y Autocomplete. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/` y modelos internos mínimos. Origen: D-01, D-03, D-04, RQ-03, RQ-04, RQ-05. Verificación: pruebas mapean todos los campos fijos y rechazan columna dinámica no autorizada.
- [x] 2.3 [M] Crear repository `distinct_values` con `IDapperCrudEngine`, `QueryOptions`, `RawParameters`, orden y `limit + 1`. Área/archivos: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/`. Origen: D-04, D-07, RQ-05, RQ-07, RQ-08. Verificación: prueba inspecciona QueryOptions y demuestra que request no altera tabla/columna/alias.

## 3. Servicio y proveedores

- [x] 3.1 [L] Implementar servicio autocomplete con validación de request, contexto vacío, catálogo híbrido y límites 20/50. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/`. Origen: D-01, D-02, D-05, D-07, RQ-02, RQ-03, RQ-07. Verificación: unitarias cubren cada rechazo antes del repository.
- [x] 3.2 [M] Implementar proveedor especializado de radicado sobre la fuente autorizada, sin fallback silencioso. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/`, `MiApp.Repository/.../Autocomplete/`. Origen: D-03, D-04, RQ-04, RQ-06. Verificación: value/label corresponden a `Consecutivo_Rad`, filtrado por plantilla y tipo.
- [x] 3.3 [L] Caracterizar los servicios legacy y habilitar providers especializados de remitente/destinatario sobre `r.Remitente_Cor`/`r.Destinatario_Cor`, devolviendo el texto filtrable y sin IDs técnicos ni fallback. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/`. Origen: D-03, D-07, RQ-04, RQ-06. Verificación: providers validan nombre/columna exactos y E2E reutiliza `value` en Query.
- [x] 3.4 [M] Publicar metadata autocomplete solo para campos autorizados y conservar fecha/select/text actuales. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/`. Origen: D-01, D-02, D-03, RQ-03, RQ-09. Verificación: pruebas cubren fijo, dinámico autorizado, no autorizado, fecha y select.
- [x] 3.5 [M] Extender fachada y catálogo/factory de errores con respuestas sanitizadas. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/`, `Errors/`. Origen: D-06, D-08, RQ-01, RQ-10. Verificación: fachada delega y errores conservan code/userMessage/requestId sin detalle interno.

## 4. API y composición

- [x] 4.1 [M] Agregar endpoint al controller con `[Authorize]`, claims `defaulalias`/`usuarioid`, HTTP y OpenAPI reales. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`. Origen: D-05, D-06, RQ-01, RQ-02, RQ-10. Verificación: tests cubren 401 middleware, claims 400, éxito y 500 sanitizado.
- [x] 4.2 [S] Registrar resolver, servicio, providers y repository en la extensión DI del módulo. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: RQ-01, RQ-13. Verificación: prueba resuelve el grafo completo sin cambios en Program.cs.

## 5. Pruebas e integración

- [x] 5.1 [M] Agregar pruebas de seguridad contractual contra alias/tabla/columna/contexto y texto similar a SQL. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPrevia*Autocomplete*Tests.cs`. Origen: D-05, D-07, RQ-02, RQ-08, RQ-10. Verificación: suite focal PASS y repository no recibe identificadores del request.
- [x] 5.2 [M] Agregar pruebas de contrato, providers, cero resultados, duplicados, límite y `hasMore`. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPrevia*Autocomplete*Tests.cs`. Origen: D-03, D-07, RQ-04, RQ-06, RQ-07. Verificación: suite focal PASS.
- [x] 5.3 [S] Ejecutar builds por repositorio y host API en el orden de dependencias. Área/archivos: proyectos `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`. Origen: RQ-11, RQ-13. Verificación: comandos exactos y resultados registrados.
- [x] 5.4 [M] Ejecutar E2E real estructura → sugerencia → query para todos los campos fijos: nueve positivos y `fechaRadicacion` como control date sin autocomplete. Área/archivos: `Tools/e2e-agent/test/`, `Tools/e2e-agent/reports/`. Origen: D-08, RQ-11. Verificación: matriz real sanitizada; `remitente` usa semilla EMS y todos los `value` positivos se reutilizan en Query.

## 6. Documentación y cierre

- [x] 6.1 [L] Crear documentación técnica de SCRUM-406 con requerimientos, contrato, frontend, pruebas, riesgos e inventario. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-406-api-autocomplete-consulta-previa/`. Origen: D-08, RQ-12, RQ-13. Verificación: inventario corresponde a símbolos y firmas finales.
- [x] 6.2 [L] Actualizar el flujo compartido AS-BUILT después del último cambio funcional y eliminar marcadores. Área/archivos: `Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md`. Origen: D-08, RQ-12. Verificación: cero `[POR IMPLEMENTAR]`, HTTP/filtros/archivos/líneas y pruebas coinciden con HEAD.
- [x] 6.3 [M] Implementar y ejecutar la prueba estructural de documentación exigida por el prompt sin modificar lógica productiva. Área/archivos: infraestructura de tests/CI existente y documentación SCRUM-406. Origen: D-08, RQ-12. Verificación: valida inventario explícito de diagramas y símbolos con análisis estructural.
- [x] 6.4 [M] Ejecutar OpenSpec estricto, revisión backend y registrar `architecture-review.json` contra HEAD. Área/archivos: cambio OpenSpec y evidencia de revisión. Origen: RQ-10, RQ-11, RQ-12, RQ-13. Verificación: validaciones PASS y cero hallazgos bloqueantes.
- [x] 6.5 [S] Publicar únicamente tras checkpoint explícito, satélites compatibles y reconstrucción completa final. Área/archivos: PRs `MiApp.DTOs → MiApp.Models → MiApp.Repository → MiApp.Services → DocuArchi.Api → DocuArchiCore`. Origen: D-08, RQ-13. Verificación: orden y gates del PR Plan respetados; no merge atropellado. <!-- opsxj:post-publish -->
