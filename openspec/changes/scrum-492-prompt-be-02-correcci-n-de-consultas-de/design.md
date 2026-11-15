## Context

SCRUM-492 adopta SCRUM-491 en Consulta Previa. Se inspeccionaron 30 fuentes backend/tests/runners y tres fuentes React; hashes y HEAD en refinement-source-review.json. Es inspección focal estática, no aprobación semántica completa ni prueba runtime. Los cinco commits integrados de SCRUM-491 son ancestros de origin/main observado en sus checkouts; se conservaron configuraciones locales ajenas.

Query/ConsultaPreviaRadicadoRepository.cs usa rad_gestion AS r en resultados, COUNT y detalle. Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs repite esa tabla. Ambos equiparan Tipo_radicado_plantilla=1/2 con entrante/saliente. El resolvedor acreditado deriva dirección de system_plantilla_radicado.Tipo_Plantilla (RADICACION ENTRANTE/SALIENTE), no de modalidad ni TipoRadicado interna/externa.

Los repositorios de Consulta Previa convierten Success=false en InvalidOperationException construida desde ErrorMessage/Message y pierden Cause. FromFailure de Query/Detalle reconstruye respuestas sin conservar metadata; Autocomplete transforma cualquier fallo de estructura en campo no permitido. La fábrica incorpora diagnóstico variable a message y Detalle registra excepciones crudas. Estos puntos deben corregirse únicamente en los recorridos afectados.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md.
- AGENTS.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md; Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md.
- Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md, secciones 5/6/8, y prompt/Backend/BE-02-consultas-consulta-previa.md.
- Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md. Sus pruebas históricas no acreditan la adopción actual.
- Docs/Radicacion/ConsultaPrevia/Core/SCRUM-406-api-autocomplete-consulta-previa/ y documentación previa de Consulta Previa: conservar resultados históricos y enlazar este SCRUM.
- Dependencias integradas SCRUM-491: Models 1a80d27c5557cd86835118de50b6664bae217c2f; Repository 911bf0769b699fc77e233fdc1047ac3f704e4068; Services 7bbae5d87c6f07a1429c6ae7f8a040ebd29620cc; API d65dd09c4115fb076ade777ebe71a2e915445843; archivo Core 5893778d40b8b7c0a5c5ac0ef5ff2d47d18d0bfe. Son bases funcionales verificadas, no snapshots de implementación de SCRUM-492.

## Goals / Non-Goals

Adoptar tabla e identidad acreditadas, conservar contratos de las tres operaciones, evitar pérdida de causa y producir aceptación con datos reales. Registrar uso de históricos válidos sin sustituirlos por la plantilla operativa vigente.

No crear rutas/DTOs públicos ni modificar React, escrituras, identidades especiales de copia, selector operativo o políticas de propiedad por registro. No introducir EF, caché global por plantilla, DDL ni reparaciones históricas. La prueba de CopiarDatosAsync verifica su acceso al detalle; no certifica corregidas las identidades de BE-04.

## Decisions

### D-01 — Frontera y contratos existentes

RQ-01. Mantener POST /api/radicacion/consulta-previa/query, GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=..., POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete. Preservar [Authorize], ApiController, claims defaulalias/usuarioid, límites, AppResponses y PropertyNamingPolicy=null. Estructura es una dependencia/configuración existente; su ampliación autorizada D-13 completa Control/Opciones existentes para dos campos de selección. No se crea controller ni DTO público ni modelo de tabla nuevo: rutas canónicas y configuración se inspeccionaron. Alternativa descartada: una segunda API de detalle para ocultar incompatibilidades.

### D-02 — Tabla explícita y dirección acreditada

RQ-02. Servicios Query y Autocomplete invocarán ResolverTablaPlantillaRadicacionAsync de SCRUM-491 con ID explícito y contexto autenticado, una vez por operación. Comparar Direccion devuelta con tipo normalizado antes de leer documentos. Cada configuración tiene su propia tabla, según aclaración expresa del usuario. Conservar el ID de plantilla parametrizado como defensa y retirar el predicado de modalidad, sin sustituirlo por TipoRadicado. Plantillas históricas inactivas válidas continúan consultables; no invocar selección operativa/default. Alternativa descartada: deducir dirección del primer documento o pedir nombre de tabla al cliente.

### D-03 — Resultados y COUNT con la misma resolución

RQ-03. Extender aditivamente los modelos internos ConsultaPreviaRadicadoQuery/AutocompleteQuery con el contexto tipado resuelto de SCRUM-491; DetalleQuery llevará identidad resuelta. No exponerlos en DTO/JSON. Mantener interfaces de lectura compatibles; actualizar constructores/callers afectados coordinadamente y demostrar compatibilidad de la secuencia. La transición de un llamador interno sin contexto sólo podrá resolver por ID desde backend, nunca utilizar rad_gestion por defecto; una composición incompleta falla explícitamente.

QueryOptions usará tabla validada con alias r, la misma colección de parámetros/predicados de plantilla, filtros/search y el mismo alcance para SELECT y COUNT. Sólo SELECT recibe sort/limit/offset. Conservar whitelist compartida Fields y alias canónicos, parámetros y proyecciones visibles. Contrastar columnas físicas de proyección/filtros/sort con metadata de la tabla resuelta; ante columna incompatible devolver fallo controlado, no valor vacío. Si hace falta helper de esquema, ubicar interfaz/implementación en Repositorio/Radicador/ConsultaPrevia/Query/, usando metadata parametrizada; no duplicar resolución general ni crear un motor nuevo. No se promete snapshot transaccional entre dos lecturas con escrituras concurrentes.

Hallazgo acreditado del baseline: RAD_GESTIONSALIENTE no tiene TipoRadicado ni CARGO_DESTINATARIO. TipoRadicado se proyecta hoy como tipo pero luego se sustituye por la dirección solicitada tanto en fila como en detalle: retirar esa lectura redundante y conservar el valor público acreditado. CARGO_REMITENTE es otro rol, como distingue DetallePlantillaRadicadoR.SolicitaCamposEspecializados por dirección; no mapearlo como cargo de destinatario. La estructura aplicará sus campos fijos pertinentes a la dirección: cargoDestinatario sólo entrante; los campos dinámicos configurados conservarán sus nombres/visibilidad. Esto evita publicar un fijo que no aplica al saliente, sin sustituir por nulos una columna configurada inexistente. Todo campo efectivamente publicado/solicitado sigue requiriendo columna válida o error controlado. Evidencia: Docs492/01-Baseline-Real.md y metadata-campos-baseline.json. Es ajuste explícito de proyección/metadata necesario para el caso saliente observado, no reparación de datos ni equivalencia entre roles.

### D-04 — Detalle por identidad persistida

RQ-04. ResolverIdentidadDocumentoRadicacionAsync recibe el consecutivo completo sin imponer inicialmente la plantilla HTTP. Contrasta índice/configuración/fila y luego el consumidor compara plantilla y dirección acreditadas con la solicitud explícita: una identidad válida de otra plantilla/dirección conserva DetalleNotFound/404; una contradicción entre índice/configuración/fila sigue siendo fallo técnico. Esta separación evita clasificar una solicitud de plantilla ajena como corrupción del índice. No depende de un query previo. Repositorio proyecta por ID documental + plantilla + consecutivo en tabla resuelta; comparar dirección acreditada sin filtrar modalidad. Conservar whitelist visible, orden, destacados y campos fijos pertinentes, incluido asunto. Una referencia ausente da DetalleNotFound/404; huérfana, ambigua o contradictoria es un fallo de identidad, jamás ausencia exitosa ni reparación. Alternativa descartada: buscar LIMIT 1 en tabla fija o cambiar el ID a la plantilla activa.

### D-05 — Autocomplete de campos independiente

RQ-05 y delta jira-scrum-406/RQ-05. Mantener catálogo y estrategias distintas, mínimo de texto, contexto vacío, default 20/máximo 50, limite+1, orden/distintos y hasMore sin COUNT. Propagar contexto de tabla a los proveedores existentes. Mantener la allowlist defensiva de columna y configuración propia de cada campo; no resolver una identidad de índice por cada sugerencia. Actualizar la spec canónica mediante delta, no reescribir evidencia histórica de SCRUM-406. No implementar POST /api/radicacion/radicados/autocomplete de BE-05.

### D-06 — Contexto, tipos y cancelación

RQ-06. Alias/actor provienen del contexto autenticado; nunca de campos físicos agregados por cliente. El resolver usa int y el contrato previo usa long: validar positividad/rango antes de convertir, con códigos de validación/claims existentes, sin overflow ni cast silencioso. Validar correspondencia plantilla/identidad/contexto antes de construir SQL. Valores parametrizados, identificadores provenientes de configuración/esquema permitido y delimitación compatible. Reutilizar DapperCrudEngine/QueryOptions para las lecturas expresables, sin auditoría de SQL/valores sensibles. Comprobar cancelación antes/después del motor y entre etapas; no prometer interrumpir SQL legado que no recibe token. El caso es de lectura, sin locks ni transacciones de escritura.

### D-07 — Errores compatibles con causa útil y segura

RQ-07. Tipo: API existente; apiErrorReview.scope esperado existing_api_errors. Aplicar ERR-01..08 a diseño, código y pruebas. Reutilizar DatabaseOperationDiagnostics/DatabaseOperationDiagnosticException y Cause del motor; no recrear excepciones desde ErrorMessage. Preservar causa conocida/no clasificada/no disponible y secundarios (incluido logging); no serializar objetos internos ni pasar excepciones crudas al logger.

Extender la fábrica/catálogo de Consulta Previa con proyección controlada por operación: mantener Code/UserMessage, significado de message, HTTP y RequestId existentes para validaciones y fallos ya catalogados. message conserva descripción funcional/técnica estable, sin interpolar texto arbitrario del proveedor; Stage/Operation/TechnicalCode/TechnicalDetail van en meta.Metadata segura. Normalizar RequestId una vez y usarlo en respuesta/logs stage, operation, errorCode, metaStatus, durationMs y usuarioId pertinente. Sanitizar antes de truncar; excluir SQL, secretos, rutas, stack traces y contenido documental en respuestas y logs, también en Production. La ruta legacy compartida por acciones ajenas conserva su comportamiento; agregar una entrada específica para los recorridos tocados en lugar de migrar todas las fábricas.

Mapeo público previsto: entrada/tipo/contexto inválido a los códigos 400 existentes de cada operación; plantilla sin configuración a NoConfigurada o CampoNoPermitido existentes/400; documento ausente o ajeno a plantilla/dirección solicitada a DetalleNotFound/404; fallos de proveedor/esquema/ambigüedad/huérfana/contradicción a RepositoryError existente de la operación/500 con motivo técnico diferenciado. No proyectar ciegamente SuggestedHttpStatus interno de SCRUM-491 ni publicar un DOCUMENTAL_* que el controller no reconoce. Un fallo técnico de Estructura hoy degradado a 400 por Autocomplete debe propagarse como fallo técnico 500: corrección deliberada documentada y probada, conservando 400 para campo realmente no autorizado. Los fallos de configuración contradictoria no producen filas ni vacíos exitosos. Probar HTTP serializado en Production, correlación observable, causas conocida/desconocida/sin excepción, secundarios aplicables y compatibilidad; registrar exactamente ERR-01..08 con código/prueba/resultado/comando/SHA actuales antes de aprobar. No declarar cumplimiento por prompt-review/build.

### D-08 — React, copia y límites históricos

RQ-08. El DTO real usa Campos como lista PascalCase: NombreCampo, NombreCanonico, Etiqueta, Valor, TipoDato, Orden, Destacado y Visible. Preservarlo y corregir la discrepancia documental de jira-scrum-352 mediante delta. React usa las rutas conservadas, pero ConsultaPreviaDetalleResponse declara campos como diccionario camelCase y el mapper lo extiende como objeto; esa incompatibilidad previa pertenece a FE-03, no se compensa alterando la API. Entregar ejemplos sanitizados de los tres contratos para su adopción.

CopiarDatosAsync llama directamente a GetDetalleAsync con plantilla origen y TipoDestino; probar recuperación desde otra tabla para dirección compatible sin query previo, sin afirmar corregida copia entre direcciones ni referencias especiales. El límite público de detalle/copiar es 60 y el resolvedor interno admite 120: conservar 60 mientras no exista necesidad real acreditada; no truncar identidades. El levantamiento de datos antes de implementar debe detectar longitudes superiores y, si aparecen, revisar explícitamente este diseño/contrato y sus pruebas antes de aceptar. No dejar una discrepancia observada sin resolver ni atribuir a BE-04 una falla de detalle dentro del alcance.

### D-09 — Pruebas y E2E real obligatoria

RQ-09. Inventario local ejecutado: ocho runners candidatos; evidencia propia inventario-e2e.json. No se ejecutaron API/login/SQL ni E2E en este refinamiento. Reutilizar runners Query/Detalle/SCRUM-406; sus selectores de escenarios hoy fijan rad_gestion y derivan dirección de modalidad, por lo que necesitan corrección. El oráculo SQL debe ser independiente de los objetos/SQL producidos por el nuevo servicio: descubrir configuración y esquema de tablas permitidas, contrastar filas/COUNT/identidad por lecturas parametrizadas y permitir datos elegidos explícitamente. El descubrimiento falla si no puede acreditar el escenario; no toma otra tabla conveniente para declarar PASS.

E2E con API completa Production, JWT/login real, MySQL local y datos existentes autorizados, sin Docker ni mocks como sustituto. Antes del host gestionado ejecutar checkpoint development vigente. No reutilizar el proceso del usuario detenido ni arrancar una instancia IIS; usar host propio identificado y detenerlo al finalizar. Ejecutar prueba por prueba con resultado sanitizado revisable, identificando commits y hashes de estado antes/después. No publicar JWT, conexión, datos personales, SQL sensible o dumps en evidencia.

Matriz: tablas propias de cada configuración con filtro de plantilla, dirección/configuración, Nuevo/Anexo/Relacionado de la misma dirección, búsqueda/filtros/sort/paginación/totales, detalle directo e histórico inactivo, campo configurado/no habilitado, respuestas vacías/negativas/autenticación y recuperación del detalle desde copiar. Casos de proveedor/ambigüedad/configuración inválida podrán inducirse en pruebas controladas o fixtures aislados autorizados, sin alterar datos compartidos; se distinguen de E2E con datos existentes. Si faltan datos reales para un escenario obligatorio, registrar el impedimento y no cerrar ni marcar PASS. No ejecutar arneses de acciones de escritura por defecto.

### D-10 — LEG y documentación propia

RQ-10. Métodos C# nuevos/modificados, interfaces y constructores (incluidos primarios) aplican LEG-01..08: nombres españoles descriptivos de acción/objeto, Async, XML útil con summary, parámetros reales y returns cuando procede. Justificar por miembro los nombres impuestos por framework/dependencia/contrato compatible; no renombrar el histórico intacto. Revisar semántica y hashes vigentes, ejecutar validador con Verify y registrar codeReadabilityReview; no aprobar idioma/significado por etiquetas.

Documentación propia en Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/, enlazando componentes previos y SCRUM-491. Inventario Roslyn, firmas, casos, DTOs/autorización/validaciones, cuatro diagramas canónicos y contratos locales se construyen desde el código implementado. Aplicar DOC-01..08, validar sólo localmente, conservar alcance/exclusiones/comandos/hashes/resultados. No agregar jobs CI ni declarar fidelidad completa por consistencia estructural. No inventar firmas como si fueran as-built.

### D-11 — Composición y traspasos explícitos

RQ-11. Controller delega, Services orquesta y Repository consulta. Interfaces propias y clases nuevas en un mismo archivo según patrón vigente; no mover interfaces históricas intactas sólo por uniformidad. Reutilizar AddConsultaPreviaRadicado y registrar cualquier helper en Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs; Program.cs conserva sólo la llamada de alto nivel y política JSON. Cada traspaso a API/Models/Repository/Services incluye AGENTS, enlaces explícitos LEG/ERR/DOC, contratos, rutas, tareas/evidencias pendientes y SHA base. Esas normas no se heredan automáticamente en repos hermanos.

### D-12 — Secuencia, unidad y entrega

RQ-12. Models/Repository/Services/API requieren implementación; Core pruebas/docs/coordinación. DTOs sólo trazabilidad, Abstractions/Web sin cambio. Corregir clasificación automática inicial. Secuencia compatible por adiciones internas, contratos públicos estables y lectura backend acreditada para callers de transición: Models → Repository → Services → API → Core; verificar compatibilidad de cada frontera, no presumirla por el orden. Si una firma necesaria rompe esa secuencia, actualizar estrategia/puente y su evidencia antes de publicar, sin desactivar gates.

Crear checkouts aislados cuando haya cambios ajenos (API conserva csproj.user y appsettings.Development.json). No incorporarlos al ticket. Fijar snapshots/manifiesto propios con siete repositorios y SHA reales de la unidad; no usar manifiesto de otro SCRUM. Revisión arquitectónica requerida, pruebas/ERR/LEG/DOC y checkpoint development vigentes antes de publicar implementación; MeasurePublish con medición real, sin inventar duración. CI/checks antes de merge; final delivery y archivo remoto verificados antes de Jira Finalizado. La excepción sin E2E de SCRUM-491 no se hereda.

La ventana temporal pública autorizada por el usuario sólo se usa cuando corresponda a CI/merge y con repos concretos, diario de visibilidad y restauración privada verificada incluso ante fallos. No cambiar visibilidad como parte de este refinamiento.

### D-13 — Selecciones acreditadas de población y recepción

Ampliación autorizada por el usuario y trazada por las tareas 1.9, 3.7, 4.9..12, 6.10..11, 7.7..10 y 8.8; extiende D-01/03/06 y RQ-01/03/06 mediante RQ-13. Baseline real: Docs492/03-Verificacion-Selects-Reales.md y Evidencias/verificacion-selects-reales.json. La configuración ya es SELECCION, los catálogos existen y el defecto está en integración/whitelist; no se crean opciones a partir de documentos ni se reparan datos.

GRUPOSOCIAL publica tipoPoblacion; MEDIORECEPCION publica tipoRecepcion. Sólo campos configurados, visibles, no sistema y acreditados por backend reciben Control=select, Operador=equals y Opciones Value/Label existentes. Value es el ID positivo del catálogo como string decimal invariante y Label su descripción no vacía recortada. El catálogo se restringe por alias autenticado, ID de plantilla y campo físico permitido. Los demás comportamientos conservan su política, incluido el autocomplete. Un catálogo vacío válido produce cero opciones; un fallo de consulta produce error técnico con causa preservada, nunca éxito vacío.

Agrupar descripciones iguales tras recortar extremos y comparar sin distinguir mayúsculas para publicar una opción semántica por grupo. Si varios IDs del mismo campo describen esa opción, elegir el menor ID como Value estable y conservar internamente los IDs equivalentes y textos originales/recortados. Rechazar configuración ambigua: un mismo ID con descripciones diferentes o un token ID/texto que identifique opciones distintas. No elegir una opción arbitraria ni usar deduplicación entre plantillas/campos.

Query acepta el Value publicado o una representación textual/ID histórica que identifique inequívocamente ese grupo del catálogo actual. Una selección vacía no aplica predicado; un valor sin correspondencia o un operador distinto de equals se rechaza con el catálogo de validación existente. El plan interno lleva las representaciones equivalentes como strings y construye el mismo predicado parametrizado para filas y COUNT. Comparar representaciones textuales, sin convertir indiscriminadamente el contenido documental a números: por ejemplo 001 no equivale automáticamente al ID 1. No ampliar a valores desconocidos ni escribir históricos.

La lectura del catálogo reutiliza DapperCrudEngine/QueryOptions y la tabla ra_valores_campos_seleccion_plantilla_radicado. El método legado RaValoresCamposSeleccionPlantillaRadicadoR puede transformar fallos en NO_RECORD_FOUND y pierde Cause; adaptar la lectura en el módulo de Consulta Previa preservando el diagnóstico en lugar de reutilizar esa pérdida de causa. Compartir agrupación/validación entre Estructura y Query en un servicio del módulo, registrado por AddConsultaPreviaRadicado, sin caché global ni contexto del cliente. La metadata y el filtro pueden realizar lecturas separadas; no se promete snapshot de cambios concurrentes del catálogo.

Los fallos de configuración/catálogo aplican ERR-01..08 dentro del scope existing_api_errors y conservan catálogo/HTTP del consumidor. Traspasos a Models/Repository/Services/API incluyen AGENTS y los enlaces explícitos REGLA-LEGIBILIDAD-METODOS.md, REGLA-DIAGNOSTICO-ERRORES-API.md y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md de Docs/Architecture/Core. Registrar evidencia vigente por miembro/causa/contrato, no sólo compilación. Aceptar con API/JWT/MySQL real por campo, SQL independiente para las equivalencias, filtros combinados y guardias; la interacción de select en React requiere evidencia propia de navegador en el trabajo frontend separado, descartado del alcance de implementación de SCRUM-492 por instrucción expresa del usuario.

## Risks / Trade-offs

Instrucción expresa del usuario, 2026-11-14: los cambios React se revirtieron y su corrección requiere un prompt frontend separado (FE-06). No implementar, reaplicar ni integrar código React desde SCRUM-492. La ejecución experimental retirada no acredita aceptación frontend vigente.

- Configuración/columnas históricas heterogéneas → contrastar esquema y fallar con diagnóstico seguro, sin sustituir tabla ni ocultar columnas fallidas.
- Resultados y COUNT son dos lecturas → equivalencia de alcance/predicados; no afirmar snapshot bajo escrituras concurrentes.
- Validación de esquema añade consultas → una resolución por operación, metadata necesaria sin índice por fila ni caché global por ID.
- Límite 60/120 y rango long/int → levantamiento/bordes antes de aceptación, sin casts ni truncado silenciosos.
- Shared factory/DTOs/acciones → extensión específica y regresión de consumidores ajenos, sin migración global.
- Casos reales faltantes → aceptación permanece pendiente; pruebas controladas se reportan por separado.
- WARN del guard inicial y archivos locales ajenos → conservar baseline y resolver sólo hallazgos pertinentes; sin borrar datos/configuración para pasar.

## Migration Plan

Sin DDL ni reparación. Levantar baseline HTTP/datos autorizados, implementar unidad en checkouts propios, reconstruir/entregar development, ejecutar pruebas y E2E, documentar y revisar contra commits reales. Integrar la secuencia sólo con CI verde y compatibilidad demostrada; verificar entrega final/archivo/Jira. Una reversión se coordina por unidad de commits y no revierte datos históricos, ya que el cambio no debe escribirlos. No se acredita despliegue IIS por integrar Git.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | CI y modelos internos aditivos |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | CI y lecturas/contratos compatibles |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | CI y propagación/compatibilidad verificadas |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Repository, MiApp.Services | CI, HTTP Production y DI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Unidad propia, E2E real, ERR/LEG/DOC y entrega vigentes |

Decisión de entrega 2026-11-15: el usuario descartó la implementación React y autorizó publicar el prompt separado. FE-06 e índice quedaron mergeados mediante PR #777; DocuArchiCore regresó a privado. La tarea 7.10 registra esta entrega documental en lugar de exigir implementar o aprobar una UI que el usuario excluyó. Los escenarios reales backend faltantes siguen siendo obligatorios. Evidencias: decision-alcance-react.json e integracion-prompt-fe06.json de Docs492/Evidencias.

Aclaración de dominio 2026-11-15: cada configuración tiene su propia tabla. Se retira del cierre la E2E hipotética de tabla compartida como no aplicable, sin aprobarla ficticiamente ni modificar SQL o configuración. Query queda aceptado con las ejecuciones reales de plantillas 67 y 69 sobre tablas distintas; histórico inactivo sigue pendiente. Evidencia: Docs492/Evidencias/no-aplica-tabla-compartida.json.

Decisión de aceptación autorizada: el usuario excluye únicamente la E2E de histórico inactivo; permanece no ejecutada y no se prepara integración inducida. La regla operativa indicada es una plantilla activa por dirección. Se conserva código/compatibilidad histórica y se acepta el detalle real de las plantillas activas 67 y 69, sin omitir las demás pruebas ni gates. Véase Docs492/Evidencias/exclusion-historico-inactivo.json.
