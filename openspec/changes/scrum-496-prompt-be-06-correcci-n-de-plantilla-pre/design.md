## Context

SCRUM-496 / BE-06. Motivación y alcance en [proposal.md](proposal.md); requisitos en [specs/jira-scrum-496/spec.md](specs/jira-scrum-496/spec.md). Se sustituye el scaffolding de `abc18342`, conservado en Git. La [fuente BE-06](../../../Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-06-correccion-plantilla-predeterminada.md) conserva las matrices PD-01..10 y E2E-PD-01..14 completas.

Inspección estática de checkouts locales del 2026-11-11; HEAD, rutas y hashes en `refinement-source-review.json`. No se consultó una base real ni se acreditó despliegue. DocuArchi.Api tiene cambios locales previos en `RadicationCompletionPolicyController.cs`, `.csproj.user` y `appsettings.Development.json`: conservarlos y aislar la implementación si siguen presentes. No copiar configuración ni credenciales a evidencia.

| Fuente inspeccionada | Hallazgo | Consecuencia |
|---|---|---|
| `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs` | Dos sobrecargas default; filtro por marca, ID DESC, Limit=1. La consulta explícita por ID es distinta. | Dirección interna obligatoria y selección separada de históricos. |
| `MiApp.Models/Models/Radicacion/PlantillaRadicado/SystemPlantillaRadicado.cs` | Ya existen Tipo_Plantilla, Estado_Plantilla y util_default_radicado. | No requiere columna ni migración. |
| `TipologiasDocumentalesContextStrategies.cs` | TryParse normaliza y reconoce los dos textos; EsEntranteCompatible admite desconocidos. | Reutilizar semántica estricta, sin fallback permisivo. |
| Autocomplete token, fecha límite, lista de pendientes | Fallo de selector convertido en éxito vacío. | Separar ausencia legítima y error. |
| `PlantillaRadicacionDefaultService` y otros consumidores | Fallos reducidos a mensajes genéricos/catch sin causa. | Propagación interna y diagnóstico seguro en frontera. |
| `DatabaseOperationDiagnostics`, `TomarRadicadoPendienteErrors` | Captura primaria/secundaria y metadata; la fábrica de tomar concatena diagnóstico en message. | Reutilizar captura/proyección compatibles, sin copiar esa concatenación para el delta. |
| `RegistrarRadicacionEntranteRepository` | Transacción, bloqueo de secuencia Q01, escrituras Q02/Q03 y relaciones Q04. | Revalidar selección antes de consumir/escribir, no confundirlo con Q04. |
| `IDapperCrudEngine` | GetAllAsync y GetAllBeginTransAsync con conexión, transacción y FOR UPDATE. | Reutilizar lectura bloqueante existente. |
| Composición API | Registros históricos en Program.cs y default service en AddRadicacionCore. | DI modular del componente, sin reorganización general. |

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- `openspec/context/multi-repo-context.md`, regenerado para el refinamiento; inventario operativo, no prueba de compatibilidad entre commits.
- `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`: capas, interfaces, contratos y revisión. En DI prevalece la instrucción específica BE-06: extensión modular, Program.cs solo invoca composición.
- [Exploración y política 7.1](../../../Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md#71-política-aprobada-de-plantilla-activa-por-dirección), con auditoría histórica enlazada. Revalidar valores, constraints y proveedor al implementar.
- SCRUM-496 entrega primero el selector; SCRUM-491 reutiliza su contrato y desarrolla tabla/identidad explícita e histórica. No existe dependencia inversa.
- Los satélites siguen `traceability_only` operativamente hasta existir diff real; el impacto previsto no autoriza PRs vacíos ni editar sync.md sin reconciliar orchestration-state.json mediante tooling.

## Goals / Non-Goals

**Goals:** selector único por dirección; diez consumidores entrantes coherentes; rechazo de incoherencias antes de efectos; diagnóstico seguro; contrato reutilizable por BE-01; compatibilidad HTTP demostrada.

**Non-Goals:** flujo saliente completo, administración/activación o reparación de plantillas/datos, BE-01..05, nuevas rutas/parámetros HTTP, cambios React, migración general de errores/nombres/DI o autorización ampliada sobre históricos.

## Decisions

### D-01 — Dirección interna explícita

Crear `DireccionPlantillaRadicacion` en `MiApp.Models/Models/Radicacion/PlantillaRadicado/`, con Entrante y Saliente y correspondencia estricta a RADICACION ENTRANTE/SALIENTE. El valor predeterminado o desconocido se rechaza: no significa Entrante implícito. Normalizar como TryParse, sin trasladar dependencias desde Repository a Services ni cambiar tipologías incidentalmente.

Evolucionar `ISystemPlantillaRadicadoR` con nombres propuestos `ConsultarPlantillaPredeterminadaPorDireccionAsync` y `RevalidarPlantillaPredeterminadaPorDireccionAsync`. Ambos exigen dirección; el segundo recibe conexión/transacción del llamador e ID esperado. Reutilizar AppResponses y diagnóstico interno. Conservar cancelación donde el mecanismo la soporte, sin prometerla para operaciones que no la reciben. Actualizar llamadas y dobles; retirar/adaptar las dos sobrecargas globales sin dejar camino productivo sin dirección. La consulta explícita por ID mantiene su semántica histórica.

Alternativa descartada: bool/dirección opcional o global; admite omisiones y confusión con interna/externa o modalidad.

### D-02 — Cardinalidad antes de marca

En el alias autenticado consultar hasta dos activas (Estado_Plantilla=1) de la dirección solicitada, sin filtrar primero util_default_radicado. Cero rechaza configuración; dos detectan duplicidad aunque solo una esté marcada; una exige marca=1. El orden no determina ganador. Validar ID y nombre de tabla de metadata persistida con reglas existentes y valores parametrizados; no aceptar tabla/alias cliente ni fallback a rad_gestion.

Compartir criterios y evaluación entre GetAllAsync y GetAllBeginTransAsync para evitar divergencias. Revalidar collation/normalización del proveedor en fixtures. Si QueryOptions no expresa la comparación requerida, justificar Dapper parametrizado y probarlo; no concatenar datos cliente. Una consulta por marca primero es insuficiente aunque use Limit=2.

Distinguir cero activas, duplicidad, marca incoherente, dirección desconocida, metadata inválida y fallo técnico. Capturar causa disponible incluso con Success=false sin excepción. Reutilizar códigos públicos por endpoint desde baseline; no imponer un catálogo global nuevo.

### D-03 — Diez consumidores y once pares HTTP

Rutas de servicios relativas a `MiApp.Services/Service/Radicacion/`. La fuente de dirección es el contexto funcional entrante confirmado en BE-06, no el nombre genérico de la ruta. El frontend no aporta un tipo nuevo. Contradicciones con identidad persistida se rechazan sin sustituir IDs.

| Servicio / archivo | Verbo y ruta existente | Integración |
|---|---|---|
| PlantillaRadicado/PlantillaRadicacionDefaultService.cs | GET /api/PlantillaRadicado/plantilla-default | ID/nombre/tipo de la activa entrante. |
| PlantillaRadicado/PlantillaRadicacionL.cs | GET /api/PlantillaRadicado/listaPlantilla | Estructura/campos/metadatos de esa plantilla. |
| PlantillaRadicado/SolicitaAutoCompleteTokenRadicadoService.cs | POST /api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado | Tabla backend validada; rowTomSelect/límites y consulta histórica admitida. |
| Tramite/RegistrarRadicacionEntranteService.cs | POST /api/radicacion/registrar-entrante | Dirección explícita de operación; trámite coherente; IdPlantilla backend conserva JsonIgnore. |
| Tramite/FechaLimiteRespuestaService.cs | GET /api/tramite/tramites/solicitaFechaLimiteRespuesta | Contrastar idTipoTramite con la operativa entrante; conservar fechaBase/calendario. |
| Tramite/RadicacionPendienteEstadoActivoService.cs | GET /api/radicacion/pendientes/estado-activo | Ámbito entrante, usuario/alias, permisos y contexto de reentrada vigentes. |
| Tramite/RadicacionPendientesContadorService.cs | GET /api/radicacion/pendientes/contador | Mismo usuario/plantilla/ámbito del listado sin búsqueda. |
| Tramite/ListaRadicadosPendientesService.cs | GET y POST /api/tramite/tramites/apListaRadicadosPendientes | Paginación, búsqueda, orden, total y body actuales. |
| Tramite/EnviarRadicadoPendienteService.cs | POST /api/radicacion/pendientes/{idEstadoRadicado:long}/enviar-pendiente | Identidad/propietario/estado/plantilla persistidos frente a operativa; transición 0→1. |
| Tramite/TomarRadicadoPendienteService.cs | POST /api/radicacion/pendientes/{idEstadoRadicado:long}/tomar | Mismo contraste; transición 1→0, exclusión, Workflow y compensación. |

Descartado: corregir solo plantilla-default; deja nueve consumidores con selección global o error silenciado.

### D-04 — Conexión, transacción e identidad

Tras abrir la transacción del alta y antes de Q02/Q03 u otro consumo/escritura, revalidar dirección e ID esperado con la conexión/transacción existente. Si Q01 debe seguir siendo primer bloqueo por orden de concurrencia, documentar y probar el orden; leer/bloquear secuencia no equivale a consumirla. Conservar orden consistente respecto de plantilla/activo para evitar inversión de locks.

Probar lectura bloqueante, aislamiento, índices y visibilidad del conjunto que determina cardinalidad; bloquear únicamente la fila elegida no demuestra exclusividad frente a otra activación. BE-06 impide escribir con selección contradictoria en el instante protegido; no certifica escritores administrativos no cooperantes ni implementa exclusividad persistente. Una lectura previa en otra conexión es insuficiente.

Conservar Q04, identidades, control de activo y filas afectadas. En enviar/tomar mantener predicados transaccionales de estado/propietario/plantilla y coordinar la selección validada con esos controles. Mantener causa primaria y secundarias de rollback/compensación. No introducir transacción distribuida ni nuevas reglas de Workflow.

### D-05 — Baseline y respuestas compatibles

Antes de editar, capturar para once pares HTTP request válido, ausencia y errores funcional/técnico; inspeccionar binding, serializadores, HTTP status real, message/errors y consumidor React vigente. Varios controllers retornan Ok(result) y otros BadRequest(result): no uniformar status por conveniencia.

Con configuración válida conservar resultados y ausencia legítima. Con fallo de selector, autocomplete token, fecha y listado devuelven fallo correlacionado, sin éxito vacío. Documentar esos rechazos nuevos y su efecto en consumidores, reutilizando códigos/estados cuando expresen el caso. Mantener significado de campos, DTOs públicos, casing, claims, autorización, parámetros y serialización global. No requerir cambios frontend.

### D-06 — Errores y observabilidad

Tipo: API existente; alcance de implementación `existing_api_errors`. Aplicar [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar errors[].Code, errors[].UserMessage, significado de message y meta.RequestId. Publicar Stage, Operation, TechnicalCode y TechnicalDetail disponibles en meta.Metadata, o justificar equivalencia existente con evidencia; no inventar causa desconocida.

Conservar DatabaseOperationDiagnostics y cadena interna repositorio/servicio/frontera, incluido resultado fallido sin excepción. Reutilizar catálogo/fábrica/proyección seguros cuando sean compatibles; nunca adjuntar el objeto interno al response. Sanitizar antes de truncar; preferir códigos/descripciones controlados. Prohibir ex.Message crudo, ex.ToString(), SQL, rutas, stack traces, secretos y datos personales/documentales en respuesta y logs.

Correlacionar logs/respuesta por requestId, con stage, operation, errorCode, metaStatus, durationMs y usuarioId pertinente. Separar causa principal y fallos secundarios de rollback, compensación, limpieza o logging. Diagnóstico seguro disponible en Production/Network, sin depender de stdout/Development; Console exige prueba frontend distinta.

No copiar al delta la concatenación de Code/requestId a message observada en la fábrica de tomar, ni cambiar globalmente esa fábrica histórica. Preservar mensajes existentes y añadir metadata por el mecanismo compatible verificado.

### D-07 — Capas, composición y entrega a BE-01

MiApp.Models contiene el tipo interno; Repository consulta/revalida; Services orquesta contexto y errores; API compone y serializa. MiApp.DTOs se inspecciona por compatibilidad y conserva contratos públicos; no se fuerza un diff. No SQL en controllers/services ni Entity Framework nuevo.

Reutilizar `DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs` y `RadicacionPendientesServiceCollectionExtensions.cs`. Registros nuevos/sustituidos del componente van allí; eliminar únicamente duplicados que impidan DI inequívoca. Program.cs conserva llamadas de alto nivel y registros ajenos.

Cada traspaso incluye diseño/spec, archivos/commits revisados, AGENTS del coordinador y enlaces explícitos a [LEG](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): no se heredan automáticamente. BE-01 recibe firmas finales, DI, motivos de rechazo y propiedad de conexión/transacción/cancelación realmente soportada, sin selector paralelo.

### D-08 — Verificación funcional y E2E

Conservar completas PD-01..10 y E2E-PD-01..14 de BE-06. Inventariar `Tools/e2e-agent` con scopes radicacion y "fecha limite"; inventario no ejecuta APIs. Reutilizar runners SCRUM-318..322, 326, 329, 340, 341, 345 y 485 tras revisar sus mutaciones/opt-in. Agregar E2E dedicada del autocomplete token si sigue ausente. Registrar comandos reproducibles de suite/caso que existan realmente al implementar.

Pruebas focales e integración cubren direcciones, cardinalidad/marca, aislamiento, metadata, vacío/fallo, trámite/fecha, permisos/identidad, bloqueo/concurrencia y primaria/secundarias. Las pruebas HTTP Production de los once pares observan serialización, causa conocida/desconocida, resultado fallido sin excepción, sanitización antes de truncar y correlación/compatibilidad.

E2E-PD-01..10: diez servicios con GET/POST de PD-08 separados; PD-11 configuración/aislamiento/JWT; PD-12 recorrido encadenado; PD-13 concurrencia por barreras; PD-14 errores Production. Autenticación y pipeline productivos, base real aislada y persistencia por conexión independiente; dobles de fallos no reemplazan E2E positivas. No flags públicos ni sleeps arbitrarios.

Fixtures: una activa por dirección con mayor ID saliente, tablas/datos distinguibles, calendario/trámites conocidos, estados propios/ajenos/de otra plantilla e históricos inactivos. Configuración inválida solo allí. Guardar evidencia antes de destruir el esquema y limpiar únicamente datos propios sin rebobinar secuencias compartidas. El usuario autorizó el servidor de base de datos local el 11 de noviembre de 2026: utilizar esquemas propios allí, sin requerir Docker ni modificar sus datos existentes. Credenciales, host o Workflow faltantes se registran como impedimento/skipped, nunca PASS.

### D-09 — Legibilidad de métodos

Aplicar LEG-01..08 a métodos nuevos/modificados, interfaces y constructores públicos/privados/primarios: nombres españoles con acción y objeto, Async cuando corresponda y XML útil con summary, parámetros reales y returns incluso Task/ValueTask. Excepciones de nombre por framework/dependencia/compatibilidad requieren justificación por miembro. Sin renombrado general histórico.

Revisar comportamiento, efectos y errores por miembro/hash; registrar reviewedBy, reviewedAtUtc, id, sourceHash y explicación en architecture-review.json.codeReadabilityReview. Ejecutar validador -Verify antes de publicar. XML válido/compilación no certifican significado.

### D-10 — Documentación y evidencia propia

Crear `Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/`, enlazando exploración y antecedentes SCRUM-345/346, 318..322, 340 y 416. Conservar índices y evidencias históricas; no acumular esta implementación en la exploración ni reescribir resultados históricos como actuales.

Entregar 01-Resumen, 02-Cambios-Tecnicos, 02-Modelo-De-Requerimientos, 04-Funciones, 05-Pruebas, 05-Contratos-Api y 06-Documento-Tecnico-Frontend. Este último documenta compatibilidad actual sin exigir React nuevo. Diagramas de casos de uso, secuencia, estados y clases, más los aplicables, se contrastan con símbolos, firmas, DTOs, autorización y validaciones reales.

Aplicar DOC-01..08 con documentation-local.json, diagram-contract.json/revisión ligada a sourceDigest y local-documentation.json del cambio. Ejecutar validación documental local al cierre con comando, resultado, alcance, exclusiones y hashes; sin jobs nuevos CI. Consistencia estructural no certifica fidelidad funcional completa.

La revisión de implementación registra architecture-review.json.apiErrorReview con existing_api_errors y ocho requisitos ERR-01..08: explicación, rutas/hashes de código/prueba/resultado, comando real, outcome y commits por repo. No crear passed provisional. Este refinamiento acredita solo inspección estática y validación de artefactos.

### D-11 — Ejecución y entrega local

Orden: contrato/selector → revalidación → consumidores/DI → pruebas/documentación → entrega local de desarrollo antes de pruebas API gestionadas → revisión vigente/publicación. Usar `opsxj:orchestrate:local-delivery -- SCRUM-496 -Stage development -NonInteractive` según el estado real y conservar cambios ajenos/configuración local; revalidar evidencia sobre el checkout ejecutado.

Publicar solo después de las tareas y revisión con `opsxj:orchestrate:publish -- SCRUM-496 -NonInteractive`; merge y archivo son pasos posteriores. La excepción de CI del merge documental no acredita una futura implementación. Este refinamiento no publica ni modifica Jira, ejecuta CI/workflows o APIs live.

## Risks / Trade-offs

- Configuración antes tolerada pasará a rechazo → casos inválidos y comunicación del rechazo, sin reparar producción.
- Locks/collation dependen de proveedor/índices/aislamiento → pruebas con barreras y observación real; no afirmar exclusividad administrativa universal.
- Tres consumidores cambian su salida ante fallo → baseline y verificación HTTP/React, manteniendo vacío válido.
- HEAD satélites/changelog local pueden variar → revalidar hashes antes de editar/ejecutar y aislar el delta del ticket.
- Pruebas compartidas pueden no compilar con fuentes incompatibles, como el fallo CI previo de SCRUM-472 → reconstruir unidad compatible y registrar impedimentos; no declarar PASS ni ocultarlo cambiando workflows.
- Saliente carece de flujo implementado → probar selección interna con fixtures sin atribuir recorrido completo.

## Migration Plan

Sin migración de esquema/datos autorizada. Entregar conjuntamente modelos internos, Repository, Services y composición compatibles. Probar en esquema aislado y conservar appsettings del usuario. Diagnosticar mediante lectura autorizada configuraciones inválidas de otros entornos y remitir su corrección al responsable administrativo.

Rollback coordinado de commits del ticket, sin alterar documentos/estados/secuencias para acomodarlo. Volver a la selección global reintroduce el defecto y se registra como riesgo. Versiones y procedimiento ejecutados se documentan al implementar; aquí no se ejecuta despliegue.
