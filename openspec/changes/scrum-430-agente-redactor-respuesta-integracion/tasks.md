# SCRUM-430 — Plan atómico de normalización AgentContext

Reemplaza 33 tareas genéricas no completadas; no había tareas marcadas como realizadas. Complejidad relativa, no tiempo. Las marcas de avance reflejan verificación ejecutada, no el PASS textual del refinamiento.

Las áreas de documentación abreviadas se resuelven desde la carpeta técnica propia del SCRUM; las áreas de código se resuelven desde el coordinador. Confirmar primero el diccionario y rutas; no ejecutar DDL en la base de la aplicación por preparar este plan. D-01/RQ-01 a D-08/RQ-08 están definidos en design.md y spec.

## 1. Baseline y contratos antes de código

- [x] 1.1 [S] Congelar payloads HTTP previos y consumidores observados. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalCompatibilityTests.cs; 05-Contratos-Api.md`. Origen: D-01, RQ-01. Verificación: Comparar respuesta serializada y casos 200/400/401 (sin política 403 añadida) con baseline; no dar por revisados clientes externos no disponibles.

- [x] 1.2 [S] Confirmar inventario de ámbito, aliases y autorización de lectura. Área/archivos: `03-Cambios-Tecnicos.md; ../MiApp.Services/Service/Seguridad/Autorizacion/`. Origen: D-06, RQ-06. Verificación: Dos ámbitos sintéticos, alias equivalente y permiso revocado tienen política de lectura verificable antes de modelos.

- [x] 1.3 [M] Confirmar diccionario de evidencia y migración aditiva. Área/archivos: `03-Cambios-Tecnicos.md; Sql/01-call-evidence-mysql51.sql`. Origen: D-05, RQ-05. Verificación: Estructura validada contra esquema real; no se crea modelo sin confirmarla; no texto/PII ni procedimientos.

- [x] 1.4 [S] Fijar fixtures de envelope para histórico y proveedores futuros. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextContractFixtures/`. Origen: D-02, RQ-02. Verificación: JSON de éxito/fallo con arrays vacíos y SourceRef versionado; fixtures no acreditan proveedores inexistentes.


## 2. Contratos y dominio por repo

- [x] 2.1 [M] Definir envelope común y SourceRef con nombres JSON explícitos. Área/archivos: `../MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-02, RQ-02. Verificación: Serialización exacta de schemaVersion/requestId/contextRequestId/estados/colecciones y confianza sin duplicar claves por casing.

- [x] 2.2 [S] Añadir propiedad AgentContext opcional al DTO histórico. Área/archivos: `../MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs`. Origen: D-01, RQ-01. Verificación: Con valor nulo se omite; Fuentes, DatosFaltantes y demás propiedades previas mantienen nombre y tipo.

- [x] 2.3 [M] Definir identidad y registro internos de evidencia. Área/archivos: `../MiApp.Models/Models/GestionCorrespondencia/AgentContext/Comun/`. Origen: D-04, RQ-04. Verificación: Mismo documento conserva identidad entre proveedores; distinto ámbito/gabinete no colisiona; no incluye usuario/solicitud.

- [x] 2.4 [S] Definir interfaces comunes de adaptación y resolución. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-02, RQ-02. Verificación: Interfaces reutilizables aceptan identidad autenticada y referencias; no dependen del generador ni agregan DTOs a Abstractions.


## 3. Persistencia y lectura verificable

- [x] 3.1 [M] Implementar lectura de fragmentos persistidos y procedencia. Área/archivos: `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`. Origen: D-04, RQ-04. Verificación: QueryOptions consulta IDs/hash/versiones existentes con parámetros y alias servidor; no genera fragmentos ni rellena extracción ausente.

- [x] 3.2 [M] Implementar escritura inmutable de manifiesto de referencias. Área/archivos: `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-05, RQ-05. Verificación: UUID por consulta y filtro scope_key; dos llamadas con el mismo requestId no se sobreescriben; no persiste texto.

- [x] 3.3 [M] Implementar consulta de evidencia por ámbito e identidad de llamada. Área/archivos: `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-06, RQ-06. Verificación: Una clave de otro ámbito o registro expirado no retorna evidencia utilizable.

- [x] 3.4 [M] Probar migración y rollback con datos previos en DB aislada. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs; Sql/`. Origen: D-08, RQ-08. Verificación: MySQL compatible conserva tablas/datos ajenos; rollback rechaza evidencia poblada; permisos y limpieza limitados al fixture.


## 4. Adaptación y resolución de servicios

- [x] 4.1 [M] Mapear el histórico al envelope sin alterar el DTO previo. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-02, RQ-02. Verificación: Matriz Fuentes->sources/DatosFaltantes->missingData/RequestId->requestId y arrays vacíos comprobada.

- [x] 4.2 [M] Calcular estados y cobertura comunes de forma conservadora. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-03, RQ-03. Verificación: Completo vacío=empty; truncado/pendiente/omitido=partial; errores=failed; viejo=stale; no abre originales ni prepara OCR.

- [x] 4.3 [M] Leer formatos legacy y estructurado sin fabricar citas. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs`. Origen: D-04, RQ-04. Verificación: Objetos con FragmentId conservan procedencia; cadenas sin versión se marcan no resolubles; regresión de arrays previos.

- [x] 4.4 [M] Registrar referencias por llamada antes de anunciar citas comunes. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-05, RQ-05. Verificación: EvidenceRetentionDays válido y hash de manifiesto; fallo de escritura produce fallo controlado, sin ready ni citas ficticias.

- [x] 4.5 [M] Resolver exactamente la versión referenciada. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-05, RQ-05. Verificación: Tras reindexación recupera la versión anterior si existe o source_not_found; nunca sustituye por texto nuevo; truncado conserva hallazgo.

- [x] 4.6 [M] Aplicar acceso vigente antes de devolver fuentes o conteos. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Origen: D-06, RQ-06. Verificación: Revocación, documento eliminado y ámbito ajeno impiden lectura aunque la evidencia permanezca guardada.


## 5. Errores y frontera HTTP existente

- [x] 5.1 [M] Preservar causa segura de fallos de repositorio. Área/archivos: `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`. Origen: D-07, RQ-07. Verificación: Resultado fallido y excepción conservan causa disponible y requestId; no se devuelve SQL o ex.Message crudo.

- [x] 5.2 [M] Extender la fábrica de errores histórica con diagnóstico seguro. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs`. Origen: D-07, RQ-07. Verificación: Consume upstreamErrors; mantiene Code/UserMessage/message y añade Stage/Operation/TechnicalCode/TechnicalDetail disponibles tras sanitizar antes de truncar.

- [x] 5.3 [M] Correlacionar logging sin datos personales ni contenido. Área/archivos: `../MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/; ../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`. Origen: D-07, RQ-07. Verificación: Captura logs con requestId/stage/operation/errorCode/metaStatus/durationMs/usuarioId pertinente y ausencia de radicado, texto y secretos.

- [x] 5.4 [S] Integrar adaptador sin cambiar ruta ni resolución HTTP. Área/archivos: `../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`. Origen: D-01, RQ-01. Verificación: Éxito 200/fallo servicio 400 y autenticación mantienen baseline, con el bloque común aditivo.

- [x] 5.5 [S] Registrar composición modular y opciones con flag deshabilitado. Área/archivos: `../DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`. Origen: D-08, RQ-08. Verificación: DI resuelve servicios scoped sin nuevo hosted service; flag false conserva contrato; true requiere scope/retención configurados.


## 6. Verificaciones de aceptación

- [x] 6.1 [M] Ejecutar contratos HTTP serializados en Production. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs`. Origen: D-01, RQ-01. Verificación: Kestrel Production con serializer real prueba antiguo/nuevo, casing, 200/400/401 (sin política 403 añadida) y colecciones.

- [x] 6.2 [M] Ejecutar matriz de errores ERR-01 a ERR-08. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalErrorHttpTests.cs`. Origen: D-07, RQ-07. Verificación: HTTP y logs prueban causa conocida/desconocida, Success=false, sanitización antes de truncar, correlación, compatibilidad y Production; compensación se cubre si existe.

- [x] 6.3 [M] Ejecutar resolución e aislamiento con DB real. Área/archivos: `tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs`. Origen: D-05, RQ-05. Verificación: Reindexación, borrado, expiración, truncado y revocación no retornan otra versión; dos ámbitos no cruzan evidencia.

- [x] 6.4 [M] Implementar escenario E2E histórico con fixtures sintéticos. Área/archivos: `Tools/e2e-agent/test/scrum430AgentContext.live.e2e.test.js`. Origen: D-08, RQ-08. Verificación: Reutiliza httpClient y JWT validado; no acredita endpoint login; HTTP real contra API y DB aislada verifica contrato aditivo y fuentes; no usa datos reales por defecto.

- [x] 6.5 [S] Ejecutar regresiones históricas y composición. Área/archivos: `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextServiceTests.cs; RespuestaHistoricalContextReadRepositoryTests.cs; RespuestaHistoricalContextDependencyInjectionTests.cs`. Origen: D-08, RQ-08. Verificación: Pruebas previas pasan junto a las nuevas; registrar comandos y resultados sanitizados, distinguir mocks de DB/HTTP.

- [x] 6.6 [S] Ejecutar reconstrucción final de manifiesto y compilación integrada. Área/archivos: `Tools/jira-open/workspace-reconstruct.ps1; build-manifest.json`. Origen: D-08, RQ-08. Verificación: Snapshot inmutable de commits finales compila; validateOnly no se presenta como E2E HTTP.


## 7. Documentación, revisión y entrega

- [x] 7.1 [M] Completar documentación y cuatro diagramas con evidencias. Área/archivos: `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/`. Origen: D-08, RQ-08. Verificación: Nueve documentos canónicos, firmas/errores, matriz RQ->código->prueba->resultado y enlaces previos; frontend declarado fuera de alcance.

- [x] 7.2 [S] Registrar traspasos y commits reales de los repos impactados. Área/archivos: `Traspaso-Repos.md; sync.md; orchestration-state.json`. Origen: D-08, RQ-08. Verificación: Cada traspaso incluye ERR-01..08, rutas de evidencia y commits; promover traceability_only solo al existir diff funcional.

- [x] 7.3 [M] Revisar arquitectura y evidencia ejecutada por cada requisito ERR. Área/archivos: `architecture-review.json; Evidencias/`. Origen: D-07, RQ-07. Verificación: Ocho entradas passed solo tras inspección de código y ejecución, con hashes/comando/resultado vigentes; no vale prompt-review o build.

- [x] 7.4 [S] Verificar activación y rollback compatible en pruebas. Área/archivos: `09-Riesgos-Y-Compatibilidad.md; tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalHttpTests.cs`. Origen: D-08, RQ-08. Verificación: Flag false omite extensión, true con configuración válida funciona y reversión no borra evidencia.

- [x] 7.5 [S] Validar coherencia OpenSpec final antes de publicar. Área/archivos: `openspec/changes/scrum-430-agente-redactor-respuesta-integracion/`. Origen: D-08, RQ-08. Verificación: openspec validate --strict pasa; RQ-01..RQ-08 tienen evidencia real, sin cerrar proveedores/agente futuros.

- [ ] 7.6 [S] Publicar con revisión vigente y entregar el alcance verificado. Área/archivos: `Tools/jira-open/opsxj.ps1; README.md`. Origen: D-08, RQ-08. Verificación: Publicación autorizada con commits revisados y CI; -MeasurePublish solo en orchestrate:publish; informe distingue lo pendiente de 442/443. <!-- opsxj:post-publish -->
