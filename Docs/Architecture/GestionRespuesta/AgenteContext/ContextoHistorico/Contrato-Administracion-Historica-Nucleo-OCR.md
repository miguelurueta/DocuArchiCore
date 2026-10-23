# Contrato de integración del administrador histórico con DocumentProcessing

Actualizado: 2026-10-23. Instrucciones de implementación; no certifica runtime. Obligatorio para los prompts BE-01–16 y FE-01–10 de este directorio.

## Fuentes y límites de la exploración

Código inspeccionado desde el coordinador: `../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs`, `../MiApp.Services/Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs`, `../DocuArchi.Api/Infrastructure/HostedServices/OcrWorkerHostedService.cs`, `../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs`. React: `D:/imagenesda/React/DocuArchiCore.react/src/app/auth/Infraestructura/authClaimsAdapter.ts` y `app/auth/Hoks/useAuth.ts`.

El controller actual espera RunAsync; el adaptador histórico puede consultar durante 120 segundos. El resolver compartido guarda SelectedConfigJson y aún utiliza RespuestaHistoricalOcrOptions como fallback. El worker lee Enabled al inicio. El builder emite permisos operativos gcor.ctxhist.index.*; React compara valores normalizados y no traduce ADM a gcor. No se identificó el administrador completo en los checkouts consultados. Revalidar commits y trazado login → builder registrado → JWT real antes de implementar; no asumir que una clase con nombre similar es la usada por DI. No se ejecutaron APIs ni migraciones en esta revisión.

## Propiedad y dependencias

- DocumentProcessing es dueño único de motores OCR/Office, jobs, resultados versionados, perfiles y políticas compartidas. Reutilizar resolvers/repositorios; no crear catálogos, workers ni extractores históricos paralelos.
- Histórico es dueño de pertenencia a respuestas, indexación histórica, cobertura y operaciones seleccionadas por respuesta/rango. Su panel puede mostrar proyecciones autorizadas del núcleo, sin atribuirse propiedad exclusiva de recursos compartidos.
- [SCRUM-450, fase 01](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/01-politica-identidad-persistencia.md) debe congelar rutas/DTOs/permisos de política. [SCRUM-453, fase 04](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/04-api-politicas-consulta-autorizada.md) los implementa. Los prompts actuales no fijan nombres HTTP definitivos: no inventarlos en React.
- [SCRUM-443, histórico 12](../../Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) define aceptación y seguimiento asíncronos compatibles. No asumir endpoint nuevo, HTTP 202 ni DTO final antes de su contrato publicado. FE-09 depende de esa entrega.
- BE-09–15 amplían diagnóstico y lectura, no sustituyen la API de política de 453. BE-10/11 son solo lectura en este paquete; cambios de perfiles compartidos requieren entrega separada con permisos e impacto entre consumidores.

## Rutas y contratos

Para nuevas consultas históricas, BE-02 fija el prefijo `/api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas`: resumen, operaciones, documentos, fragmentos, eventos, fallidos, integridad y artefactos. FE-02/03/04 y BE-03–08 usan exactamente ese contrato. Las rutas de configuración, workers, políticas técnicas y resumen de artefactos de BE-09–15 conservan sus contratos específicos fuera de `/consultas`. No añadir alias duplicados por un error documental. Si existe implementación nueva al iniciar, demostrar consumidores y adoptar evolución compatible.

Antes de cada vista publicar método/ruta, casing, tipos, nulabilidad, paginación, filtros, permisos, estados, errores y ejemplos HTTP sanitizados con commit/OpenAPI. No inferir DTOs desde tablas ni prototipo. El backend filtra ámbito/gabinete/documento antes de conteos y páginas. El índice y el permiso administrativo no reemplazan ACL documental.

## Permisos únicos por capacidad

Para nuevas consultas usar permisos RBAC `perm` emitidos por backend; no agregar flags de consultas a perfiles legacy. BE-16 implementa emisión compatible y menú; BE-06 aplica autorización. BE-16 debe incluir en su SQL propuesto los permisos adicionales DIAGNOSTICO/PREVIEW y validarlos con motor y FKs reales antes de ejecutar.

| Capacidad | Permiso requerido |
|---|---|
| Menú | ADM_MENU_VER |
| Resumen, operaciones, documentos y metadatos de fragmentos | ADM_CTX_HIST_CONSULTA |
| Fallidos, integridad, eventos técnicos y artefactos | ADM_CTX_HIST_DIAGNOSTICO |
| Preview de texto | ADM_CTX_HIST_CONSULTA + ADM_CTX_HIST_PREVIEW + ACL documental vigente |
| Campos de auditoría/snapshots autorizados | ADM_CTX_HIST_AUDITORIA |
| Configuración histórica y proyección técnica autorizada de solo lectura | ADM_CTX_HIST_CONFIG |
| Estado, reindexación, extracción/reintento existentes | Permisos reales de cada endpoint gcor.ctxhist.index.estado/reindexar/operar, conservando sus combinaciones existentes |
| Política compartida por gabinete | Permisos específicos publicados por 450/453; ADM_CTX_HIST_CONFIG/OPERAR no los concede |

`ADM_CTX_HIST_OPERAR` queda reservado: no concede ni sustituye `gcor.ctxhist.index.operar`. React usa el permiso efectivo del endpoint para acciones operativas. No traducir por semejanza ni otorgar un superpermiso automáticamente; preservar consumidores operativos existentes. No usar `index.operar` como superpermiso de las nuevas consultas/previews. Comprobar login real, renovación/revocación según mecanismo vigente, navegación directa y llamadas HTTP sin UI. Mantener compatibilidad del menú y de permisos ajenos. Probar por separado pertenencia al ámbito y autorización documental.

## Asincronía, política y evidencia

HTTP no ejecuta ni espera OCR. Una aceptación durable no significa ready/completed. Separar operationId, jobId, versión del resultado y requestId; no asumir correspondencia uno a uno. Estado se consulta sin efectos secundarios. FE-09 sigue el contrato de 443 con polling acotado, cancelación al desmontar/cambiar ámbito, reanudación por identificador autorizado y tratamiento explícito de terminal/error/pausa. Un timeout de red no prueba que la operación no fue aceptada: consultar estado antes de ofrecer reenvío y usar idempotencia si el contrato la soporta. DryRun no muta; force no omite políticas, permisos ni concurrencia.

Distinguir política base/override por gabinete, pausa operativa, perfil/motor activo y Enabled del worker. No son un interruptor único. La política es deshabilitada por defecto; gabinete hereda/habilita/deshabilita según contrato común. Rehabilitar no lanza backfill; pausar no borra resultados; los trabajos ya en curso siguen la semántica del núcleo. Deshabilitar no elimina acceso a texto vigente autorizado, revocar ACL sí. No alterar web.config ni prometer hot reload de opciones de arranque.

Campos SyncExecution y MaxSynchronousDocuments heredados solo se muestran como diagnóstico identificado; nunca habilitan ejecución síncrona en estos flujos. Cambios de perfil/manifiesto generan nueva versión conforme a 450; no refragmentar en histórico resultados compartidos ni invalidar citas silenciosamente. Snapshot de configuración no equivale a snapshot de evidencia. Retención distingue temporales, resultados y referencias de contextos/agente; no purgar evidencia referenciada. BE-13 solo diagnostica y no elimina artefactos. Revocación de acceso se respeta incluso si la auditoría conserva datos.

## Errores, verificación y entrega

Aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) a APIs nuevas/cambios explícitos de contrato o errores. Incluir norma y obligaciones en traspasos a repos hermanos. Identificar contrato/consumidores y puntos de pérdida de causa antes de editar. Preservar message, Code y HTTP status existentes; diagnóstico disponible sanitizado en meta.Metadata (Stage, Operation, TechnicalCode, TechnicalDetail) o contrato equivalente demostrado. Conservar causa de excepciones/resultados fallidos y distinguir compensación. Sanitizar antes de truncar; no exponer ex.Message crudo, SQL, rutas, secretos, stack traces o contenido documental. Correlacionar requestId/logs sin datos sensibles y mantener diagnóstico seguro en Production.

Ejecutar pruebas HTTP serializadas de causa conocida/desconocida, fallo sin excepción, compensación si existe, sanitización, correlación, Production y regresión de consumidores. Registrar `architecture-review.json.apiErrorReview` con scope justificado y ocho entradas ERR-01..08, código/prueba/resultado, hashes, comando y resultado real conforme a la norma. Fases internas enlazan la prueba HTTP de su consumidor; no inventan controllers ni declaran verificación no ejecutada. React usa errors[].UserMessage y codes según contrato; preserva módulos existentes, no hace comparaciones con mensajes técnicos ni vuelca respuestas/documentos a consola. No crear normalizador general nuevo sin inspeccionar el existente.

Pruebas por frontera: login → permisos → menú/API; extracción aceptada → worker → estado terminal; consulta → referencia exacta; configuración → valor efectivo sin mutación; política por gabinete → resultado sin cruces de ámbito. Reutilizar pruebas existentes, distinguir mocks de E2E real, y no certificar runtime con prompt-review.

Cada SCRUM mantiene carpeta técnica propia bajo el dominio existente con contrato, cambios, pruebas, observabilidad y referencias a implementaciones previas. En cambios existentes actualizar índices/enlaces sin sobrescribir evidencia histórica. Registrar commits de todos los repos y dependencias pendientes. Este paquete no modifica Jira ni despliega por sí solo.

## Actualización previa a Jira: reutilización RBAC

La consulta de Jira identificó SCRUM-361/362/363/364 finalizados. Código confirmado: repositorio/servicio RBAC, AdministracionClaimsProvider integrado al orquestador y servicio RBAC consumido por MenuL. BE-16 es un delta histórico, no una reimplementación. Revalidar commits, semillas, entorno y pruebas. SQL incremental se entrega para ejecución manual autorizada; no introducir DDL/seeds automáticos en aplicación.
