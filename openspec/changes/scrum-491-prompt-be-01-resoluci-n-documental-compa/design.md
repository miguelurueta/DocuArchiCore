## Context

SCRUM-491 / BE-01. Motivación en [proposal.md](proposal.md), requisitos en [specs/jira-scrum-491/spec.md](specs/jira-scrum-491/spec.md) e inspección estática en [refinement-source-review.json](refinement-source-review.json). Se sustituye el scaffolding de ae28d0c1, conservado en Git. Fuente funcional: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md.

Inspección de checkouts primarios del 2026-11-13: 18 fuentes y HEAD por repositorio, sin consultar bases ni endpoints. Los hashes identifican código revisado; no certifican comportamiento ni despliegue IIS. Conservar los archivos locales de configuración de API y el package-lock de React ajenos.

| Fuente actual | Hallazgo | Consecuencia |
|---|---|---|
| ConsultaRadicadosRelacionados.cs | Está en el partial del alta; tabla del índice con regex, hasta dos coincidencias y contraste de fila. | Capacidad independiente y contraste de tabla contra configuración; no migrar Q04 incidentalmente. |
| RegistroGeneralBuilder.cs | Persiste plantilla, documento, tabla y consecutivo; admite alternativas conocidas del esquema. | Reutilizar significados y rechazar discrepancias; no escoger una fuente silenciosamente. |
| SystemPlantillaRadicadoR.cs | Consulta explícita por ID separada del default; fallo legacy puede perder causa. | Preservar contratos y añadir lectura interna con causa si hace falta. |
| SystemPlantillaRadicadoR.PredeterminadaPorDireccion.cs | Selector/revalidación de SCRUM-496 y dirección interna. | Delegar selección y propagar resultados, sin duplicar política. |
| Query/autocomplete Consulta Previa | Conservan rad_gestion AS r fijo. | Contexto de consumidores para SCRUM-492/495, no adopción incidental aquí. |
| IDapperCrudEngine y DbConnectionFactory | GetAllAsync/GetAllBeginTransAsync/GetOpenConnectionAsync no reciben CancellationToken. | No prometer cancelación SQL inexistente ni extender masivamente infraestructura. |
| ConsultaPreviaRadicadoErrorResponseFactory | Concatena detalle/correlación en message. | No copiarlo al resultado nuevo; conservar contratos existentes y demostrar compatibilidad. |
| ConsultaPreviaRadicadoServiceCollectionExtensions | Existe composición modular con interfaces. | Registrar capacidad allí; no registros individuales en Program.cs. |

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- openspec/context/multi-repo-context.md regenerado desde catálogo/Git; no es evidencia runtime.
- openspec/context/OPSXJ_BACKEND_RULES.md: interfaces junto a implementación, Dapper existente, AppResponses, DI modular y pruebas por responsabilidad. Rutas internas propuestas concretadas abajo antes de crear código.
- Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Traspaso-BE01.md, contrastado con el cierre y archivo integrado de SCRUM-496.
- [AGENTS.md](../../../AGENTS.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md).
- Exploración secciones 6/7 y contrato de autocomplete en Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/Exploracion/.

## Goals / Non-Goals

Entregar capacidad interna comprobable para tabla, identidad y selección operativa, reutilizable sin acoplarse al alta. Resolver tabla para sugerencias no exige consultar el índice general por cada fila; resolver un documento existente sí contrasta identidad.

Quedan fuera: endpoints/DTOs públicos nuevos, cambios React, adopción de BE-02..05, reglas nuevas de propietario, administración de activación, reparación histórica, flujo saliente productivo e incidente PDF grande. Las pruebas internas salientes no acreditan ese flujo.

## Decisions

### D-01 — Capacidad interna por responsabilidad

RQ-01/RQ-09/RQ-12. Modelos en MiApp.Models/Models/Radicacion/ResolucionDocumental/; interfaz/implementación juntas en MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/ResolucionDocumentoRadicacionRepository.cs y MiApp.Services/Service/Radicacion/ResolucionDocumental/ResolucionDocumentoRadicacionService.cs. Interfaces previstas: IResolucionDocumentoRadicacionRepository e IResolucionDocumentoRadicacionService.

Operaciones previstas: ResolverTablaPlantillaRadicacionAsync, ResolverIdentidadDocumentoRadicacionAsync y ResolverPlantillaOperativaRadicacionAsync. Son nombres/destinos propuestos; documentar firmas reales al implementarlas. Contratos internos separan ID de plantilla, tabla física, dirección persistida, documento, consecutivo y motivo controlado. No serializar conexiones/excepciones/diagnóstico crudo. Evitar el acoplamiento a la clase concreta del alta y reutilizar precedentes compatibles sin extraer Q04 incidentalmente.

### D-02 — Tabla configurada por ID explícito

RQ-02/RQ-07. Consultar system_plantilla_radicado por ID positivo en alias autenticado. Validar Nombre_Plantilla_Radicado, pertenencia al contexto y esquema compatible; una regex válida no acredita pertenencia. Tablas compartidas requieren filtro de plantilla. Mantener nombre visible separado del físico; no fallback rad_gestion, nombres SQL/alias del cliente ni DDL por crear contratos internos.

### D-03 — Identidad completa y discrepancias

RQ-03. Resolver hasta dos coincidencias del índice por consecutivo completo y contrastar IDs explícitos cuando existan. La tabla configurada, la referencia general y la fila real deben concordar en plantilla/documento/consecutivo. Diferenciar ausencia válida, ambigüedad, huérfana, discrepancia, esquema incompatible y fallo técnico. No ocultar duplicados con LIMIT 1 ni completar identidades contradictorias. Excepciones históricas requieren evidencia expresa; no se autoriza ninguna nueva por suposición.

### D-04 — Históricos independientes de default

RQ-04. Mantener plantilla/ID persistidos incluso inactivos; no sustituirlos por la predeterminada vigente. Resolver no concede permisos de edición/transición/escritura; conservar habilitación vigente del consumidor.

### D-05 — Selector entregado por SCRUM-496

RQ-05. Delegar en ISystemPlantillaRadicadoR.ConsultarPlantillaPredeterminadaPorDireccionAsync y RevalidarPlantillaPredeterminadaPorDireccionAsync, con DireccionPlantillaRadicacion. Probar reutilización/propagación, sin duplicar cardinalidad/default. Entrante procede del contexto interno del flujo entrante; no añadir parámetros HTTP. Dirección explícita/histórica se contrasta con configuración. No inferirla de módulo/modalidad/tabla/ruta; una activa por cada dirección es válida. No implementar administración de exclusividad ni flujo saliente.

### D-06 — Conexión, transacción y cancelación

RQ-06. Recibir recursos del llamador por parámetros internos cuando corresponda; validar conexión abierta y pertenencia de la transacción. No abrir otra conexión ni confirmar/revertir/cerrar recursos ajenos. Sin recursos, liberar únicamente los propios. Conservar causa primaria y secundarios de limpieza.

Reutilizar DapperCrudEngine/QueryOptions para lecturas expresables. Consultas transaccionales o de metadata que no exprese el motor pueden usar Dapper parametrizado con la misma conexión/transacción, con justificación. FOR UPDATE solo en revalidación solicitada bajo transacción; no bloquear cada sugerencia. Conservar orden Q01 y revalidación Q04; probar integración sin migrar el alta.

Incluir CancellationToken en operaciones nuevas; comprobarlo antes/entre etapas y usar CommandDefinition cuando permita cancelación real. Las dependencias reutilizadas sin token solo admiten comprobaciones antes/después: no prometen interrumpir SQL ya enviado. No extender el motor general ni modificar SCRUM-496 para aparentar esa garantía.

### D-07 — Alias y SQL controlados

RQ-07. Mantener alias autenticado y habilitación documental actual; no introducir propietario por registro. Valores parametrizados, identificadores solo desde metadata validada y delimitados por mecanismo/proveedor existente. Verificar aislamiento entre alias y rechazo de tablas ajenas. No añadir caché global por ID ni inferir compatibilidad entre proveedores sin pruebas.

### D-08 — Causa, proyección y compatibilidad

RQ-08. Reutilizar DatabaseOperationDiagnostics para causa conocida/desconocida, resultado fallido sin excepción y secundarios. No convertir fallo técnico en ausencia ni serializar causa cruda. Motivos nuevos son internos; al proyectar hacia un consumidor se conservan Code/UserMessage/message/HTTP y RequestId.

Tipo: API existente; no se crea API. Al integrar nuevos errores, separar Stage/Operation/TechnicalCode/TechnicalDetail en metadata segura, sanitizar antes de truncar y correlacionar logs con requestId, stage, operation, errorCode, metaStatus, durationMs y actor cuando resuelto. Prohibir SQL, secretos, rutas, stack traces y contenido documental también en logs. No copiar concatenación legacy ni migrar todas las fábricas.

Inspeccionar consumidores/serializador/status antes de modificar frontera. Exigir HTTP serializado en Production, causa conocida/desconocida/sin excepción/secundaria, sanitización, correlación y compatibilidad. Host representativo con dobles se identifica como integración controlada; no certifica adopción de BE-02..05. apiErrorReview declara scope según delta real: existing_api_errors si hay proyección integrada; not_applicable solo con evidencia de que ninguna frontera cambió, sin omitir causa interna. Registrar los ocho requisitos, comandos, resultados y hashes cuando aplican; nunca ocho PASS por redacción.

### D-09 — DI y entrega a BE-02..05

RQ-09/RQ-12. Registrar la capacidad en DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs con el motor existente. Prueba DI con composición real. Entregar entradas/resultados/motivos, ownership, cancelación y ejemplos de tabla explícita, histórico y selección operativa a SCRUM-492..495. Las APIs actuales son baseline, no endpoints nuevos. Registrar un servicio no acredita que query/detalle/autocomplete/copia ya estén corregidos.

### D-10 — Matriz y datos reales

RQ-10. Probar tablas distintas/compartidas, identificadores malformados/ajenos, discrepancia índice/configuración, ausencia/huérfana/ambigüedad/IDs cruzados, inactiva histórica, aislamiento y fallos de consulta/limpieza. Con selector: activa por dirección, cero/dos activas del mismo tipo, única marca entre dos activas, default inactiva, activa sin marca e incompatibilidad.

Pruebas propuestas en tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/; proyecto focal propio solo si el acoplamiento de compilación lo justifica. Incluir Q01/Q04, recursos y cancelación. Inventariar Tools/e2e-agent; inventario, mocks y dry-run no son E2E.

Preferencia del usuario: MySQL local y resultados reales visibles, sin arrancar Docker. Usar esquemas temporales autorizados/aislados para casos inválidos. El smoke sobre datos existentes es de lectura y acredita únicamente sus condiciones observadas. No mutar referencias, reparar datos para pasar ni repetir el radicado preservado de SCRUM-496. Falta de autorización/configuración de fixtures queda pendiente; no PASS.

### D-11 — LEG y documentación propia

RQ-11. Aplicar LEG-01..08 a métodos nuevos/modificados, interfaces y constructores: nombre descriptivo español, Async, XML útil sobre propósito, parámetros reales y retorno. Excepciones por framework/dependencia/compatibilidad justificadas por miembro; sin renombrado histórico general. Revisar significado/código y sourceHash vigente.

Carpeta propia Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/, enlazada a exploración y SCRUM-496. Crear contratos DOC, inventario y cuatro diagramas desde símbolos reales después de implementar. Propuestas aquí no son firmas ejecutadas. DOC local no añade jobs CI ni acredita por sí sola fidelidad funcional. Transportar AGENTS y normas LEG/ERR/DOC explícitamente a cada repo hermano.

### D-12 — Impacto, secuencia y evidencia

RQ-12. Models/Repository/Services/API requieren implementación; coordinador pruebas/docs/OpenSpec. DTOs solo trazabilidad; Abstractions/Web sin cambio. Se corrige la clasificación inicial automática. Secuencia aditiva Models → Repository → Services → API → coordinador; sin PRs vacíos.

Dependencia funcional SCRUM-496: contrastar commits integrados y archivo; no inventar entradas de dependencia externa operativa. Antes de CI de implementación fijar snapshots y manifiesto propio, evitando fallback a otro SCRUM. Publicar solo con gates/evidencias vigentes y -MeasurePublish según petición del usuario; ese flag solo aplica en orchestrate:publish. La planificación del PR774 no acredita implementación/merge. No modificar workflows ni añadir jobs documentales.

## Risks / Trade-offs

- Índice/configuración discrepantes: rechazo explícito, sin reparación automática.
- Esquemas legacy diferentes: alternativas conocidas verificadas y rechazo cuando falte identidad; no inferir proveedores.
- Cancelación parcial en dependencias sin token: límite documentado y pruebas observables.
- Servicio registrado aún no adoptado: aceptación interna y traspaso explícito; no certificar endpoints pendientes.
- Expectativas de prueba equivocadas: contrastar escritor/configuración/consulta y lectura real independiente.
- Cambios locales ajenos: preservar configuración API y frontend; usar checkouts limpios al implementar.

## Migration Plan

Sin DDL ni reparación de datos. Entrega aditiva por capas y validación de unidad fijada por SHA. Antes de pruebas API gestionadas completar checkpoint development. Rollback coordinado de registros/servicios aditivos preservando transporte/históricos. Archivo/cierre exige merges, entrega local final y autorización correspondiente. Las tareas de publicación no autorizan por sí mismas un merge.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | contratos internos y pruebas focales aprobados |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | consultas y ownership transaccional aprobados |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | orquestación y causa aprobadas |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Repository, MiApp.Services | composición y HTTP aplicable aprobados |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | unidad por SHA y evidencias vigentes |
