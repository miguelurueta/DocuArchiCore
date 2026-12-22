# Exploración y plan de SCRUM-433

## Actualización posterior a la implementación base

Este archivo conserva la exploración inicial como antecedente. El estado actual está en [01-Resumen.md](01-Resumen.md), las pruebas ejecutadas en [07-Pruebas.md](07-Pruebas.md) y la radiografía del código en [Flujo-Tecnico-Operacion.txt](Diagramas/Flujo-Tecnico-Operacion.txt). No interpretar las brechas iniciales como ausencia del código añadido después.

Decisión aclarada por el usuario: la fila acreditada de `ra_respuesta_radicado.ID_RESPUESTA_RADICADO` puede ocupar `IdSolicitud` interno nullable. `IdRespuestaRadicado` sigue opcional y no limita los orígenes RA/WF.

Base y preparación común acotada implementadas y probadas; admisión automática del indexador, invalidaciones, E2E worker y CI/revisión finales continúan pendientes. El agente no ejecuta DDL.

## Evidencia y alcance de la exploración inicial

Revisión estática de código local, contratos, SQL versionado y runners. `Evidencias/exploracion.json` registra commits, rutas, hashes y comandos. No se consultó ni modificó la base de negocio, ni se ejecutaron build, CI o E2E de indexación en esta revisión.

Preparar pertenencia y disponibilidad documental en segundo plano; la extracción permanece en DocumentProcessing. El endpoint de SCRUM-431 no dispara preparación. `IdRespuestaRadicado` sigue opcional; las solicitudes no se restringen a `ra_respuesta_radicado`.

## Código disponible

Rutas relativas al coordinador; las firmas completas permanecen en las fuentes inventariadas.

| Componente real | Método real | Ruta y límite observado |
|---|---|---|
| SolicitudDocumentalConsultaAdapter | ConsultarDocumentosRelacionadosSolicitudAsync | `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs`: resuelve RA/WF, construye request legacy y pagina; exige radicado, no resuelve idSolicitud. |
| ContextoDocumentalRadicadoService | ResolveAsync | `../MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`: exige radicado en RA/WF y ruta+tarea en WF; acredita estado y asignación. |
| ContextoDocumentalRepository | ResolveWorkflowTaskAsync | `../MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs`: consulta ruta/tarea y contrasta radicado aportado; no obtiene contexto partiendo solo de la tarea en su contrato actual. |
| ListaDocumentosRadicadosRepository | SolicitaDocumentosRelacionadosAsync | `../MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs`: listado reutilizable con filtros, orden y paginación; no duplicar SQL documental. |
| SolicitudDocumentalContextService | ConsultarContextoSolicitudAsync | `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`: claims, origen RA/WF/respuesta opcional, responsabilidad y ACL; metadata partial/empty, sin lectura del índice preparado. |
| SolicitudDocumentalContextIndexRepository | GuardarProyeccionAsync / ConsultarContextoAsync | `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs`: CAS, referencias, auditoría y checkpoint atómicos; instantánea completa desvincula omitidos; máximo 200 asociaciones vigentes. |
| SolicitudDocumentalContextEventRepository | ConsultarCheckpointAsync / ConsultarEventosAsync | `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs`: cursor durable y auditoría, hasta 2000 eventos sin paginación en este contrato; no es una cola de trabajos. |
| SolicitudContextoReglas | ValidarProyeccion | `../MiApp.Models/Models/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudContextoProyeccion.cs`: máximo 200 documentos/2000 referencias por proyección; sin texto; IdSolicitud interno nullable sin resolutor de negocio. |
| StorageProcessingIdentityResolver | ResolveAsync | `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIdentity.cs`: ámbito y gabinete de servidor; identidad no sustituye ACL. CanonicalIdentity.Document deriva la identidad común. |
| StorageProcessingTextQueryService | ConsultarTextoDocumentoAsync | `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryService.cs`: autoriza, inspecciona y entrega texto/versiones/referencias; no ofrece aquí lectura de disponibilidad/referencias sin texto ni verificación física. |
| StorageProcessingTextVersionService | VerificarVersionAsync | `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextVersionService.cs`: llama VerifySetAsync y verifica archivos físicos. |
| StorageProcessingTextQueryRepository | ConsultarCandidatosAsync / ConsultarFragmentosAsync | `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingTextQueryRepository.cs`: candidatos y fragmentos OCR/Office; exige autorización y verificación en Services. Candidato no acredita vigencia. |
| StorageProcessingAdmissionService | PrepareAsync | `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdmissionService.cs`: depende del contexto/reserva de almacenamiento y describe archivos antes de transacción; no admite preparación por identidad documental sola. |
| StorageProcessingBackfillPreparation | PrepareAsync | `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillPreparation.cs`: enumera archivos, verifica conjunto y describe contenido; pertenece al procesamiento común de fondo. No copiarlo al indexador ni iniciar backfill de gabinete por una solicitud. |

## Brechas y decisiones previas a activación

1. **Disponibilidad común sin trabajo físico ni texto.** Extender el núcleo existente con evidencia para obtener versión vigente, estado, motivo y referencias OCR/Office del conjunto completo. Definir qué confirmación durable acredita vigencia. No inventar extractionRef local ni interpretar una fila completed como resultado vigente suficiente.
2. **Preparación durable por documento.** Las interfaces revisadas de admisión/backfill no ofrecen la operación específica de consulta/suscripción y preparación autorizada por identidad para este caso. Definir la extensión y probar la carrera de finalización. Puede usarse barrido durable reanudable con convergencia demostrada; no otra cola OCR, Task.Run ni pendientes solo en memoria.
3. **Tarea sola.** Agregar recorrido interno aditivo que derive radicado/gabinete desde tarea y ruta acreditada por servidor. Reutilizar asignación y estados persistidos; conservar validaciones del contrato público existente.
4. **idSolicitud — resuelto después de esta exploración.** Se usa la clave de la fila de respuesta acreditada según la aclaración del usuario, de forma nullable. No es obligatorio en RA/WF ni añade un parámetro al body HTTP.
5. **Página frente a instantánea.** Cada página con InventarioCompleto=true desvincularía páginas anteriores. Diseñar barrido/generación con finalización tras inventario autorizado completo, o rechazar el límite antes de escribir. Probar 201 documentos; no prometer más de 200 con la persistencia actual ni usar acumulación sin límite. Ante fallo/interrupción conservar vínculos anteriores y cursor coherente.
6. **Admisión y host.** Definir quién admite el trabajo, actor/ámbito revalidados en scope de fondo, recuperación y checkpoint. Un cursor no es cola ni lease. No persistir tokens o principal aportado por cliente. La lectura HTTP no se transforma en disparador de OCR.

SCRUM-450–453 tienen código archivado; estas brechas corresponden a su adaptación al caso concreto. La integración ejecutable permanece pendiente. La base implementable se delimitará con contratos comprobados, sin stubs que aparenten integración. No hay aprobación arquitectónica concedida.

## Flujo objetivo, todavía no implementado

```text
[Admisión durable autorizada / proceso de fondo: contrato pendiente]
       |
       v
[Resolver origen y actor actuales]
       |-- RA: radicado, radicador y configuración autorizados
       |-- WF: identidad + ruta + tarea + asignación; derivar relación persistida
       |-- Respuesta opcional: responsabilidad/área y referencias consistentes
       |-- idSolicitud sin resolutor acreditado: rechazo funcional trazable
       v
[Construir ListaDocumentosRadicadosTreeQueryRequestDto]
       v
[ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync]
       |-- fallo/data null/inventario incoherente: causa preservada; no empty
       |-- página válida: ACL documental + identidad común + presupuesto
       v
[Núcleo común: contrato de disponibilidad/referencias pendiente]
       |-- resultado vigente autorizado: reutilizar con disparo incluso apagado
       |-- ausente + política habilitada: preparación durable común, sin OCR aquí
       |-- ausente + política deshabilitada: excluded, no pending indefinido
       |-- pausa/parcial/fallo/no soportado: estado y causa seguros reales
       |-- reemplazo/borrado/revocación: invalidar, no servir texto antiguo
       v
[Asociaciones + cobertura + evento + checkpoint en transacción con CAS]
       |-- página incompleta: no desvincular lo todavía no recorrido
       |-- barrido completo: reconciliar omitidos según contrato final
       |-- error/conflicto: rollback, sin avance del cursor
       v
[Reintento / reconciliación durable de fuentes actuales]
       '-- resultado interno del proceso; sin endpoint HTTP supuesto
```

Este es diseño pendiente, no radiografía de un indexador existente. Al finalizar se reemplazará por recorrido del código real, con firmas, decisiones, errores y salidas. No se asignan códigos HTTP a un worker interno. Documentar por separado cualquier secuencia HTTP afectada.

## Rutas previstas, SQL y normas

- Services: `Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/`; interfaz/clase en el mismo archivo por convención local; métodos en español y XML útil. Las firmas de indexación/reconciliación dependen del contrato final.
- Models: `Models/GestionCorrespondencia/GestionSolicitud/AgentContext/`; comandos/resultados internos sin texto ni paths. Extensiones comunes en el módulo DocumentProcessing existente.
- Repository: `Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/`; extender reconciliación/paginación con DapperCrudEngine + QueryOptions. No duplicar listado.
- Api: DI modular en `Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs`; HostedServices solo tras definir admisión/recuperación/actor de fondo. No endpoint administrativo nuevo por defecto ni DI funcional directa en Program.cs.
- DTOs y Abstractions: sin cambios públicos previstos; reevaluar solo con necesidad demostrada.
- Core: pruebas en `tests/TramiteDiasVencimiento.Tests/`, runners en `Tools/e2e-agent/`, documentación propia y OpenSpec.

Antes de cambios cruzados regenerar `openspec/context/multi-repo-context.md` desde checkouts reales. Cada traspaso incluirá AGENTS y enlaces explícitos a `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08/radiografia-v1) y `REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08). No se heredan automáticamente en hermanos. No se emitió traspaso de implementación en esta revisión.

Reutilizar las cinco tablas de SCRUM-432. No se propone nueva tabla/SQL por defecto. Si el diseño necesita columnas/índices, inspeccionar esquema destino y redactar migración aditiva/rollback necesarios; **el usuario aplica SQL**. No ejecutar DDL ni tocar el consolidado administrativo por analogía con SCRUM-509.

ERR-01..08: revisión de documentación/plan sin cambios API. La implementación interna conservará causa/cancelación y códigos controlados, sin SQL, rutas, contenido, tokens o ex.Message crudo en logs/respuestas. Si se modifica HTTP/errores, exigir pruebas serializadas, compatibilidad, sanitización, correlación y Production y evidencia en architecture-review.json.apiErrorReview. No inventar un controller para aprobar esta fase.

## Pruebas y reutilización

Inventarios locales ejecutados, con salida en Evidencias (no E2E):

```text
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-433 --format json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope solicitud --format json
```

La búsqueda específica no encontró runner SCRUM-433. Inspección focal adicional:

| Base existente | Reutilización prevista y límite |
|---|---|
| SolicitudDocumentalConsultaAdapterTests.cs | Unidad RA/WF, causas/request legacy; extender tarea sola/referencias inconsistentes. Dobles, no E2E. |
| SolicitudDocumentalContextHttpTests.cs / SolicitudDocumentalCompositionTests.cs | Regresión HTTP/DI de 431; no acreditan indexación. |
| SolicitudContextoPersistenciaTests.cs / SolicitudContextoPersistenciaMySqlTests.cs | CAS, auditoría, rollback y checkpoints. Referencias de fixture no acreditan extracción común. |
| Tools/e2e-agent/run-scrum432-persistencia-real.ps1 | Conexión y captura DB; extender para invocar indexador real, sin reutilizar PASS de 432 como resultado 433. |
| Tools/e2e-agent/run-scrum431-existing-data.cjs | Login/API y datos autorizados; HTTP actual no lee contexto preparado. |
| Tools/e2e-agent/run-scrum452-live.cjs / run-scrum453-live.cjs | Fixtures/worker común OCR/Office y políticas. Revisar precondiciones/efectos antes de ejecutar; sin backfill masivo. |

Matriz mínima pendiente de ejecución:

1. Vacío autorizado frente a error/null/duplicados/incoherencia de listado; fallo nunca es empty.
2. RA, WF completo/tarea sola, idSolicitud sin resolución, respuesta opcional y referencias en conflicto.
3. Reutilización vigente con política apagada; preparación habilitada idempotente; ausencia apagada excluida; pausa/parcial/fallo/no soportado.
4. Documento en dos solicitudes comparte extracción; igual ID entre bases/gabinetes aislado; identidad independiente de URL/nombre.
5. Documento defectuoso no rompe lote; revocación/ámbito no se convierten en fallo ordinario que filtre metadata.
6. Reemplazo/borrado/desvinculación/revocación; eventos duplicados/tardíos; finalización concurrente con suscripción o barrido.
7. Multiarchivo incompleto; cobertura parcial/contadores exclusivos; límites de documentos/fragmentos, incluido documento 201.
8. Caída antes/después de commit, evento estable, CAS concurrente, rollback, recuperación y checkpoint sin extracciones duplicadas.
9. Cero archivos/OCR/parsers en el indexador; cero bytes/paths/texto/secretos en las tablas de contexto y logs; causa y cancelación preservadas.

E2E futuro: comandos, entradas/salidas reales sanitizadas, identidad/versión/referencias comprobadas, snapshots antes/después de las cinco tablas y las comunes afectadas, hashes y distinción entre fixtures autorizados y datos existentes. Convergencia con worker real, revocación y reemplazo. Lectura HTTP de contexto preparado depende de 434/435; no se declarará aprobada antes.

## Siguiente control

Resolver disponibilidad/preparación, admisión/reanudación y paginación; fijar entradas por tarea/idSolicitud. Implementar y probar la base habilitada y conservar bloqueada cualquier integración pendiente. Después: documentación radiografia-v1, validación local, CI remota por cada repo con código, reconstrucción inmutable y publicación. Un inventario estático no permite cerrar el SCRUM.
