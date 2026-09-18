## 1. Descubrimiento y diseño verificable

- [x] 1.1 Revisar Jira/prompt, `OPSXJ_BACKEND_RULES.md` y el estándar de revisión backend.
- [x] 1.2 Inspeccionar las cuatro fuentes legacy obligatorias y registrar reglas de creación, TRD/TVD, XML, log y transacción.
- [x] 1.3 Inventariar implementación moderna reutilizable: SCRUM-400, alcance, permisos, catálogos, retención, Dapper transaccional y almacenamiento XML.
- [x] 1.4 Definir repos impactados: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services`, `MiApp.Repository` y Core; `MiApp.Models` sólo si una estructura persistente nueva resulta necesaria.
- [x] 1.5 Confirmar que no se crea tabla nueva: se persiste en estructuras legacy existentes; no se requiere DDL para un modelo nuevo.
- [x] 1.6 Documentar la topología DB/archivo y el mecanismo exacto de rollback/compensación antes de implementar XML.
- [x] 1.7 Completar estrategia de PR multirepo y sincronizar manifiesto/orchestration-state con los repos realmente impactados.

## 2. Contratos y errores (`MiApp.DTOs`)

- [x] 2.1 Crear `CrearExpedienteRequestDto` sin alias DB, scope, consecutivo ni código único; declarar obligatoriedad y validaciones. (`aliasExpediente` funcional sí pertenece al contrato.)
- [x] 2.2 Crear `CrearExpedienteResponseDto` con identidad y valores backend realmente producidos.
- [x] 2.3 Crear catálogo/descriptores de error estables y fábrica `AppResponses<T>` sanitizada.
- [x] 2.4 Agregar pruebas de contrato; impedir exposición de propiedades prohibidas.

## 3. Persistencia transaccional (`MiApp.Repository`)

- [x] 3.1 Definir `IExpedienteWriteRepository` y comandos internos tipados para validación, asignación, inserción y log.
- [x] 3.2 Implementar lecturas parametrizadas con `DapperCrudEngine`/`QueryOptions`, incluyendo bloqueo para asignación concurrente.
- [x] 3.3 Implementar unidad de trabajo con una conexión/transacción obtenida desde `IDbConnectionFactory`.
- [x] 3.4 Insertar expediente y log mediante APIs transaccionales de `IDapperCrudEngine`; no usar SQL concatenado/interpolado.
- [x] 3.5 Probar commit, rollback por etapa, reserva serializada mediante `FOR UPDATE`, códigos sucesivos y filtros estructurados en `QueryOptions`.

## 4. Dominio y caso de uso (`MiApp.Services`)

- [x] 4.1 Aplicar `GA_REGISTRA_EXPEDIENTES` mediante `ICurrentUserService` en el caso de uso (sin crear una envoltura sin lógica adicional).
- [x] 4.2 Validar contrato, catálogos, alcance y compatibilidades archivísticas entre caso de uso y repository parametrizado.
- [x] 4.3 Reutilizar la regla/repository de retención existente sin duplicar TRD/TVD; configuración obligatoria faltante rechaza la creación.
- [x] 4.4 Implementar generador de consecutivo/código exclusivamente backend sobre la reserva transaccional verificada.
- [x] 4.5 Implementar inicializador XML conforme al formato/ruta legacy y compensación física idempotente.
- [x] 4.6 Implementar `ICrearExpedienteUseCase` coordinando autorización, validación, retención, transacción, XML, log y respuesta.
- [x] 4.7 Registrar observabilidad segura: requestId, usuarioId, stage, durationMs, errorCode y metaStatus.
- [x] 4.8 Probar permiso, validaciones, scope, TRD/TVD, identidad, XML/compensación, log y sanitización mediante suites focales y E2E live de 56 casos.

## 5. API y composición (`DocuArchi.Api`)

- [x] 5.1 Extender `GestionExpedientes` con `POST /api/gestion-expedientes`, `[ApiController]`, `[Authorize]` y `ActionResult<AppResponses<CrearExpedienteResponseDto>>`.
- [x] 5.2 Resolver `usuarioid`, `defaulalias` y requestId desde contexto autenticado; mapear sólo códigos HTTP producidos.
- [x] 5.3 Documentar Swagger para request, response y `201/400/401/403/404/422/500` implementados; no anunciar 409 inexistente.
- [x] 5.4 Registrar dependencias en `GestionExpedientesServiceCollectionExtensions`; no editar `Program.cs` salvo conexión faltante.
- [x] 5.5 Agregar pruebas de controller, DI y frontera Controller → UseCase.

## 6. Pruebas integradas y E2E real

- [x] 6.1 Ejecutar inventario `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-401 --format json`.
- [x] 6.2 Crear escenario live que descubra datos válidos desde catálogos, invoque el POST real e imprima request/response sanitizados.
- [x] 6.3 Verificar `201`, wrapper, id/código backend, persistencia, log y evidencia XML; usar marcador único auditable.
- [x] 6.4 Ejecutar matriz real no destructiva de 56 casos: obligatoriedad, tipos, longitudes, rangos, fechas, folios y referencias; confirmar cero filas creadas. (No se dispuso de una identidad sin permiso independiente.)
- [x] 6.5 Ejecutar build y suites focales por repo, diferenciando fallos basales ajenos a SCRUM-401.

## 7. Documentación técnica AS-BUILT (Core)

- [x] 7.1 Crear `Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/` (corrige `GestionDocumental` del prompt).
- [x] 7.2 Documentar resumen, cambios, funciones, contratos, frontend, pruebas y paridad/brechas legacy. (Ejemplo real pendiente de E2E.)
- [x] 7.3 Entregar diagramas de texto y UML reales: casos de uso, secuencia, estados y clases, con firmas exactas y trazabilidad.
- [x] 7.4 Incorporar prueba estructural de documentación con inventario explícito de diagramas.
- [x] 7.5 Actualizar documentación después de la última modificación de código y enumerar elementos no verificables.

## 8. Revisión y publicación

- [x] 8.1 Validar OpenSpec en modo estricto y completar artefactos/estado del orquestador.
- [x] 8.2 Ejecutar revisión arquitectónica backend y ligar `architecture-review.json` al commit funcional revisado.
- [x] 8.3 Preparar commits y estrategia de publicación de PRs en secuencia compatible, sin incorporar cambios ajenos.
- [x] 8.4 Preparar el gate de CI remoto y los criterios de comparación: manifiesto, SHA, validationUnitId, perfiles/comandos y manifestDigest.
- [x] 8.5 Documentar que, si CLI merge sigue bloqueado, sólo se usará el procedimiento autorizado de visibilidad temporal, merge y restauración privada.
- [x] 8.6 Establecer como gate operativo que el archivo se ejecutará únicamente después de implementación, pruebas, E2E real, documentación AS-BUILT y merges confirmados.

Las operaciones remotas `publish`, CI, merge y `archive` se ejecutan después de cerrar estas tareas de preparación; sus resultados quedan en `orchestration-state.json`, `sync.md` y las evidencias del orquestador, no se predeclaran como exitosos en esta lista.
