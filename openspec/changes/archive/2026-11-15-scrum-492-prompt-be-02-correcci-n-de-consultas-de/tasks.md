# Plan atómico de SCRUM-492

D-01..13 están en design.md y RQ-01..13 en specs/jira-scrum-492/spec.md. D-13/RQ-13 formalizan la ampliación autorizada de selecciones y complementan las trazas D/RQ originales de sus tareas. Los deltas de jira-scrum-352/406 conservan sus títulos canónicos y se trazan por D-04/05/08 y RQ-04/05/08/09. S/M/L indican complejidad relativa, sin estimación temporal. Docs492 = Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/. La aceptación runtime se acredita únicamente mediante sus evidencias específicas; el estado de un artefacto textual no sustituye pruebas.

## 1. Baseline y preparación

Ampliación autorizada por el usuario: corregir los desplegables Tipo de Población y Tipo de Recepción dentro de SCRUM-492. Alcance: estructura/select/opciones, nombres canónicos, filtros seguros, compatibilidad de valores históricos y aceptación real. Evidencia previa a corregir: `Docs492/03-Verificacion-Selects-Reales.md` y `Docs492/Evidencias/verificacion-selects-reales.json` (9 solicitudes HTTP, 17 comprobaciones; 8 aprobadas y 9 fallidas). El estado actual de cada tarea se indica en sus casillas; las pendientes son requisito previo a publicación/cierre. La verificación inicial del defecto no acredita por sí sola su corrección.

- [x] 1.1 [S] Registrar revisión focal y estado de los checkouts. Área/archivos: `refinement-source-review.json; openspec/context/multi-repo-context.md`. Origen: D-01, D-12, RQ-01, RQ-12. Verificación: 30 hashes backend/tests/runners y tres React vigentes; estado ajeno identificado sin leer/publicar secretos.

- [x] 1.2 [S] Contrastar la dependencia integrada SCRUM-491. Área/archivos: `refinement-source-review.json; Docs491/Traspaso-BE02-BE05.md`. Origen: D-02, D-04, RQ-02, RQ-04. Verificación: firmas y cinco merges son ancestros de origin/main observado; capacidad interna diferenciada de adopción HTTP.

- [x] 1.3 [S] Sincronizar impacto y grafo de la implementación. Área/archivos: `design.md; sync.md; orchestration-state.json`. Origen: D-12, RQ-12. Verificación: cuatro satélites requieren código, DTOs queda en trazabilidad y el grafo coincide con el PR Plan nativo.

- [x] 1.4 [S] Registrar inventario E2E y decisión de reutilización. Área/archivos: `Docs492/Evidencias/inventario-e2e.json`. Origen: D-09, RQ-09. Verificación: ocho candidatos encontrados; no se ejecutaron login/API/SQL ni escrituras por inventario.

- [x] 1.5 [S] Preparar checkouts aislados y bases propias. Área/archivos: `implementation-checkouts.json; repos de D-12`. Origen: D-06, D-12, RQ-06, RQ-12. Verificación: ramas parten de bases integradas y configuraciones ajenas de API/React permanecen separadas.

- [x] 1.6 [M] Verificar checkpoint development del baseline. Área/archivos: `opsxj:orchestrate:local-delivery -- SCRUM-492 -Stage development -NonInteractive`. Origen: D-09, D-12, RQ-09, RQ-12. Verificación: recibo de los siete checkouts previo al host gestionado que capturará contratos de la versión base.

- [x] 1.7 [M] Levantar matriz real de configuración e identidades. Área/archivos: `Docs492/Evidencias/levantamiento-datos.json; consultas locales de lectura`. Origen: D-02, D-03, D-08, D-09, RQ-02, RQ-03, RQ-08, RQ-09. Verificación: tablas/columnas, direcciones, modalidades y longitudes acreditadas; cualquier identidad real superior a 60 obliga a resolver diseño/contrato antes de implementar o aceptar.

- [x] 1.8 [M] Capturar contratos HTTP base sanitizados. Área/archivos: `Docs492/Evidencias/baseline-http.json; tres endpoints D-01`. Origen: D-01, D-07, D-08, RQ-01, RQ-07, RQ-08. Verificación: API completa y autenticación reales, casos de éxito/error y casing registrados sin contenido sensible ni afirmación de adopción nueva.

- [x] 1.9 [M] Formalizar el contrato de los dos campos de selección en los artefactos activos. Área/archivos: `design.md; specs/jira-scrum-492/spec.md; proposal.md`. Origen: D-01, D-03, D-06, RQ-01, RQ-03, RQ-06. Verificación: documentar GRUPOSOCIAL→tipoPoblacion y MEDIORECEPCION→tipoRecepcion, Control/Opciones existentes, equals, representación de Value, equivalencias no ambiguas entre ID/texto y rechazos compatibles; mantener rutas/DTOs públicos y ausencia de reparación histórica. Completar antes de implementar 3.7 y 4.9..4.12.

## 2. Contexto interno


- [x] 2.1 [M] Agregar contexto documental tipado a entradas internas. Área/archivos: `../MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`. Origen: D-03, D-04, D-06, RQ-03, RQ-04, RQ-06. Verificación: Query/Autocomplete transportan plantilla resuelta y Detalle identidad; sin cambiar DTO/JSON públicos ni duplicar tipos de SCRUM-491.

## 3. Persistencia

- [x] 3.1 [M] Unificar fuente y predicados de resultados y COUNT. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: ambos QueryOptions usan la misma tabla/plantilla/search/filtros parametrizados y sólo SELECT lleva paginación/orden.

- [x] 3.2 [M] Proyectar detalle desde identidad contrastada. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs`. Origen: D-04, RQ-04. Verificación: ID documental, plantilla y consecutivo delimitan la tabla real sin modalidad como dirección ni LIMIT 1 ambiguo.

- [x] 3.3 [M] Consultar sugerencias en tabla acreditada. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs`. Origen: D-02, D-05, RQ-02, RQ-05. Verificación: conserva whitelist defensiva, distintos, orden, limite+1/HasMore sin COUNT y filtro explícito de plantilla.

- [x] 3.4 [M] Validar columnas del plan contra el esquema real. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/; Autocomplete/`. Origen: D-03, D-06, RQ-03, RQ-06. Verificación: proyección/filtros/sort incompatibles fallan controladamente y no se convierten en valores vacíos; metadata parametrizada y alcance explícito.

- [x] 3.5 [M] Transportar causa de lecturas fallidas. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/; Autocomplete/; Estructura/`. Origen: D-07, RQ-07. Verificación: Cause conocida/desconocida/no disponible queda en diagnóstico interno; no recrear excepción con ErrorMessage ni perder principal por secundarios.

- [x] 3.6 [M] Verificar compatibilidad de llamadores de transición. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/; Autocomplete/; constructores afectados`. Origen: D-03, D-12, RQ-03, RQ-12. Verificación: llamador previo resuelve por ID desde backend o composición incompleta falla explícitamente; ningún fallback fijo y pruebas de composición de la secuencia.

- [x] 3.7 [M] Obtener opciones acreditadas por plantilla y campo desde el catálogo existente. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/; ../MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaValoresCamposSeleccionPlantillaRadicadoR.cs`. Origen: D-03, D-06, D-07, RQ-03, RQ-06, RQ-07. Verificación: reutilizar la fuente ra_valores_campos_seleccion_plantilla_radicado sin catálogo paralelo, con alias autenticado y valores parametrizados; distinguir catálogo vacío de fallo técnico y conservar Cause sin convertir un fallo del proveedor en éxito vacío. Contrastar primero reutilización y composición del mecanismo existente.

## 4. Servicios y diagnóstico


- [x] 4.1 [M] Resolver plantilla y dirección del listado. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs`. Origen: D-02, D-03, D-06, RQ-02, RQ-03, RQ-06. Verificación: una resolución por operación con alias/actor válidos, comparación de dirección y contexto tipado en el plan.

- [x] 4.8 [M] Publicar sólo los campos fijos pertinentes a la dirección. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs`. Origen: D-03, RQ-03. Verificación: cargoDestinatario se conserva en entrante y no se publica como fijo saliente; CARGO_REMITENTE no se renombra como destinatario y los campos dinámicos mantienen visibilidad/configuración.

- [x] 4.2 [M] Resolver identidad antes del detalle. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs`. Origen: D-04, D-08, RQ-04, RQ-08. Verificación: detalle directo contrasta identidad/histórico y conserva campos visibles, orden y destacados.

- [x] 4.3 [M] Resolver contexto del autocomplete configurado. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs`. Origen: D-02, D-05, D-06, RQ-02, RQ-05, RQ-06. Verificación: catálogo/validaciones conservados y ningún índice documental por sugerencia.

- [x] 4.4 [S] Propagar contexto a proveedores existentes. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteProviders.cs`. Origen: D-05, RQ-05. Verificación: cada estrategia conserva su guardia/campo y recibe la misma tabla acreditada.

- [x] 4.5 [M] Adaptar fallos de resolución y dependencias. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/; Detalle/; Autocomplete/; Errors/`. Origen: D-07, RQ-07. Verificación: tabla de mapeo D-07 conserva códigos/HTTP y metadata; fallo técnico de estructura no se degrada a campo no permitido.

- [x] 4.6 [M] Proyectar errores públicos seguros de estas lecturas. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs; Errors/ConsultaPreviaRadicadoErrorCatalog.cs`. Origen: D-07, RQ-07. Verificación: Code/UserMessage/message estables y Stage/Operation/TechnicalCode/TechnicalDetail seguros en Production, sin migrar acciones ajenas.

- [x] 4.7 [M] Registrar eventos correlacionados sin causa cruda. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/; Detalle/; Autocomplete/; Errors/`. Origen: D-07, RQ-07. Verificación: RequestId coincide con HTTP y eventos contienen contexto seguro; fallo de logging no reemplaza causa principal.

- [x] 4.9 [S] Asociar las columnas de selección a sus nombres canónicos públicos. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs`. Origen: D-01, D-03, RQ-01, RQ-03. Verificación: metadata real GRUPOSOCIAL y MEDIORECEPCION publica respectivamente tipoPoblacion y tipoRecepcion, conservando NombreCampo físico, visibilidad y orden, sin renombrar columnas persistidas.

- [x] 4.10 [M] Publicar los desplegables con sus opciones reales. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs; ../MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs (contrato existente de referencia)`. Origen: D-01, D-03, D-07, RQ-01, RQ-03, RQ-07. Verificación: los dos campos autorizados devuelven Control=select, Opciones Value/Label del catálogo y Operador=equals conforme al contrato de 1.9; no se inventan opciones ni se presenta una dependencia fallida como desplegable vacío exitoso. Preservar controles de fecha/texto/autocomplete ajenos.

- [x] 4.11 [M] Admitir los filtros de selección acreditados en la whitelist compartida. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Fields/ConsultaPreviaRadicadoFieldResolver.cs; Query/ConsultaPreviaRadicadoQueryService.cs`. Origen: D-03, D-05, D-06, RQ-03, RQ-05, RQ-06. Verificación: los dos nombres canónicos configurados, visibles y con columna válida llegan a query; campos ocultos, desconocidos, columnas arbitrarias y selecciones sin autorización siguen rechazados. No habilitar globalmente comportamientos dinámicos desconocidos ni convertir select en autocomplete.

- [x] 4.12 [M] Resolver el filtro contra representaciones históricas acreditadas sin modificar datos. Área/archivos: `../MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/; ../MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs; ../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs`. Origen: D-03, D-06, RQ-03, RQ-06. Verificación: la opción seleccionada se relaciona únicamente con ID/texto de su propio catálogo bajo el contrato de 1.9; los predicados parametrizados de filas y COUNT son equivalentes, sin conversiones numéricas indiscriminadas, coincidencias ambiguas ni UPDATE/DDL sobre históricos.

## 5. Frontera y composición





- [x] 5.1 [M] Preservar diagnóstico en las fronteras HTTP afectadas. Área/archivos: `../DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`. Origen: D-01, D-07, RQ-01, RQ-07. Verificación: acciones query/detalle/autocomplete conservan rutas/claims/status y catch no publica ex.Message ni pierde diagnóstico; otras acciones permanecen compatibles.

- [x] 5.2 [S] Registrar dependencias en extensión modular existente. Área/archivos: `../DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: D-11, RQ-11. Verificación: composición real resuelve constructores/helpers sin registros individuales ni política JSON nueva en Program.cs.

- [x] 5.3 [S] Entregar instrucciones explícitas a repos hermanos. Área/archivos: `Docs492/Traspaso-Implementacion.md`. Origen: D-10, D-11, RQ-10, RQ-11. Verificación: AGENTS/LEG/ERR/DOC, rutas, contratos, bases revisadas y evidencia pendiente presentes en cada traspaso.

## 6. Unidad y verificación controlada

- [x] 6.1 [S] Fijar snapshots y manifiesto propios. Área/archivos: `implementation-snapshots.json; build-manifest.json`. Origen: D-12, RQ-12. Verificación: siete repositorios y commits reales de la unidad probada; sin fallback a manifiestos de otro SCRUM.

- [x] 6.2 [M] Renovar entrega development del código implementado. Área/archivos: `opsxj:orchestrate:local-delivery -- SCRUM-492 -Stage development -NonInteractive`. Origen: D-09, D-12, RQ-09, RQ-12. Verificación: recibo vigente y compilación completa antes de iniciar host de aceptación; configuración ajena preservada.

- [x] 6.3 [M] Probar tabla, modalidad y coherencia del listado. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs; Radicacion/ConsultaPrevia/`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: tablas distintas/compartidas, modalidades, filtros/search/sort/paginación y COUNT sin perder garantías de whitelist.

- [x] 6.4 [M] Probar identidad y proyección del detalle. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs; Radicacion/ConsultaPrevia/`. Origen: D-04, D-08, RQ-04, RQ-08. Verificación: detalle directo/histórico, ausente/ajeno/contradictorio y campos visibles; límite 60/61 y copia desde otra tabla diferenciada de BE-04.

- [x] 6.5 [M] Probar configuración y fuente del autocomplete. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoAutocompleteServiceTests.cs; ConsultaPreviaRadicadoAutocompleteControllerTests.cs`. Origen: D-05, RQ-05. Verificación: estrategias/campos/no habilitado, límites/distintos/vacío y mismo alcance al aplicar sugerencia en query.

- [x] 6.6 [M] Probar aislamiento, rangos y cancelación. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ConsultaPrevia/`. Origen: D-06, RQ-06. Verificación: alias/tabla cliente no alteran fuente; int/long inválidos no desbordan y cancelación respeta límites reales del motor.

- [x] 6.7 [M] Probar ERR en HTTP serializado Production. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ConsultaPrevia/; host controlado de errores`. Origen: D-07, RQ-07. Verificación: matriz de causa conocida/desconocida/sin excepción/secundaria, sanitización antes de truncar y correlación con logs; host controlado identificado como tal.

- [x] 6.8 [M] Probar composición y contratos compatibles. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs; Radicacion/ConsultaPrevia/`. Origen: D-01, D-08, D-11, RQ-01, RQ-08, RQ-11. Verificación: DI real, JSON PascalCase y códigos/HTTP frente a baseline; no cambios globales ni segunda API de detalle.

- [x] 6.9 [M] Ejecutar regresiones afectadas de Radicación. Área/archivos: `tests/TramiteDiasVencimiento.Tests/; pruebas SCRUM-491/Q01/Q04 aplicables`. Origen: D-09, D-12, RQ-09, RQ-12. Verificación: resultados y omisiones reales registrados, sin reparar fixtures compartidos ni convertir skip en PASS. Resultado: conjunto explícito 213/213 (202/202 histórico conservado); primer intento amplio conservado con 387 aprobadas, 12 omitidas y un fallo de fixture histórico pendiente, sin atribuirle aprobación.

- [x] 6.10 [M] Probar estructura y autorización de los campos de selección. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs; Radicacion/ConsultaPrevia/`. Origen: D-01, D-03, D-06, D-07, RQ-01, RQ-03, RQ-06, RQ-07. Verificación: observar canónicos/select/opciones/equals y rechazos de campo oculto/desconocido; probar catálogo vacío y fallido, propagación de causa y diagnóstico HTTP Production conforme a ERR, conservando controles DIGITACION y autocomplete existentes.

- [x] 6.11 [M] Probar equivalencias históricas y coherencia entre filas y COUNT. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ConsultaPrevia/; ConsultaPreviaRadicadoServiceTests.cs`. Origen: D-03, D-06, RQ-03, RQ-06. Verificación: cubrir valores guardados como ID/texto, equivalencia unívoca, colisión/ambigüedad, valor ajeno a catálogo y aislamiento entre plantilla/alias; filtros individuales y combinados conservan parametrización, paginación y el mismo total SQL. Identificar estas pruebas controladas como distintas de E2E real.


## 7. Aceptación real por operación



- [x] 7.1 [M] Corregir descubrimiento y oráculos de datos reales. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js; consultaPreviaRadicadoDetalle.live.e2e.test.js; scrum406AutocompleteConsultaPrevia.live.e2e.test.js`. Origen: D-09, RQ-09. Verificación: selectores/oráculo independientes usan configuración/esquema acreditados; no rad_gestion fijo ni modalidad como dirección y sin ejecutar arneses de escritura.

- [x] 7.2 [M] Ejecutar E2E real de listado y totales. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js; Docs492/Evidencias/REAL-Query/`. Origen: D-02, D-03, D-09, RQ-02, RQ-03, RQ-09. Verificación: API completa/JWT/MySQL local; tablas propias por configuración y modalidades acreditadas, filtros/sort/páginas/COUNT contrastados con SQL independiente y resultados visibles. Ejecución disponible: tablas distintas de plantillas 67 y 69 aprobadas; tabla compartida no aplicable por aclaración del usuario (no-aplica-tabla-compartida.json), sin declarar su ejecución.

- [x] 7.3 [M] Aceptar el detalle directo con datos reales del alcance operativo y registrar la exclusión autorizada del histórico inactivo. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoDetalle.live.e2e.test.js; Docs492/Evidencias/aceptacion-lecturas-reales.json; exclusion-historico-inactivo.json`. Origen: D-04, D-08, D-09, RQ-04, RQ-08, RQ-09 y autorización expresa del usuario. Verificación: API completa/JWT/MySQL real, detalle directo de plantillas activas 67 y 69 aprobado sobre sus propias tablas; el subcaso de histórico inactivo queda excluido del cierre, no ejecutado ni aprobado. Regla operativa comunicada por el usuario: una plantilla activa entrante y una saliente. Se conserva la compatibilidad implementada y la cobertura controlada del histórico.

- [x] 7.4 [M] Ejecutar E2E real de estructura sugerencia y query. Área/archivos: `Tools/e2e-agent/test/scrum406AutocompleteConsultaPrevia.live.e2e.test.js; Docs492/Evidencias/REAL-Autocomplete/`. Origen: D-05, D-09, RQ-05, RQ-09. Verificación: configuración propia conserva sugerencias/distintos/HasMore y valor seleccionado filtra la tabla correcta con contraste independiente.

- [x] 7.5 [M] Verificar recuperación de detalle desde copiar sin persistir. Área/archivos: `.tmp/scrum492-copiar-lectura-real.cjs (comando/hash conservados); Docs492/Evidencias/aceptacion-copiar-lectura.json`. Origen: D-08, D-09, RQ-08, RQ-09. Verificación: dirección compatible y origen de otra tabla recuperan detalle sin listado previo; no ejecutar escrituras ni afirmar corregidas identidades especiales.

- [x] 7.6 [S] Conservar reporte de aceptación y no mutación. Área/archivos: `Docs492/Evidencias/aceptacion-e2e.json; hashes de estado`. Origen: D-06, D-09, RQ-06, RQ-09. Verificación: cada caso identifica comando/entorno/commit/resultado y preservación de datos, sin secretos; host propio detenido y sin cierre con pendientes.

- [x] 7.7 [M] Ejecutar E2E real del desplegable Tipo de Población. Área/archivos: `Tools/e2e-agent/run-scrum492-selects-real.cjs; Docs492/Evidencias/aceptacion-selects-reales.json`. Origen: D-03, D-09, RQ-03, RQ-09. Verificación: API completa Production/JWT/MySQL existente publica opciones reales de GRUPOSOCIAL y filtra una opción disponible por tipoPoblacion; filas y COUNT coinciden con SQL independiente y la evidencia distingue representaciones ID/texto disponibles sin modificar datos.

- [x] 7.8 [M] Ejecutar E2E real del desplegable Tipo de Recepción. Área/archivos: `Tools/e2e-agent/run-scrum492-selects-real.cjs; Docs492/Evidencias/aceptacion-selects-reales.json`. Origen: D-03, D-09, RQ-03, RQ-09. Verificación: API completa Production/JWT/MySQL existente publica opciones reales de MEDIORECEPCION y filtra una opción disponible por tipoRecepcion; filas y COUNT coinciden con SQL independiente y la evidencia distingue representaciones ID/texto disponibles sin modificar datos.

- [x] 7.9 [M] Ejecutar la matriz real de filtros combinados y guardias conservadas. Área/archivos: `Tools/e2e-agent/run-scrum492-selects-real.cjs; Docs492/Evidencias/aceptacion-selects-reales.json`. Origen: D-03, D-06, D-09, RQ-03, RQ-06, RQ-09. Verificación: ambos desplegables combinados coinciden con SQL, limpiar filtros conserva el listado y sus totales, un campo desconocido continúa rechazado y sin JWT continúa 401; conservar hashes del alcance de datos comprobado y verificar cierre del host propio.

- [x] 7.10 [M] Entregar la corrección React como prompt independiente y descartar su implementación en SCRUM-492. Área/archivos: `Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md; Docs492/Evidencias/decision-alcance-react.json; integracion-prompt-fe06.json`. Origen: D-01, D-08, D-09, RQ-01, RQ-08, RQ-09, RQ-13 e instrucción expresa del usuario. Verificación: implementación React revertida y descartada; tres fuentes originales verificadas, prompt autocontenido entregado por PR #777 mergeado y repositorio privado restaurado. Esta tarea acredita entrega documental, no interacción UI aprobada; implementación y E2E frontend quedan fuera del cierre backend y requieren otro trabajo expresamente invocado.


## 8. Documentación y revisión





- [x] 8.1 [S] Redactar cambios y contratos propios. Área/archivos: `Docs492/01-Resumen.md; 02-Cambios-Tecnicos.md; 05-Contratos-Api.md; 06-Documento-Tecnico-Frontend.md`. Origen: D-01, D-08, D-10, RQ-01, RQ-08, RQ-10. Verificación: distingue comportamiento implementado, FE-03/BE-04 pendientes, compatibilidad y antecedentes históricos.

- [x] 8.2 [M] Construir inventario y casos desde símbolos reales. Área/archivos: `Docs492/04-Funciones.md; 02-Modelo-De-Requerimientos.md; diagram-contract.json`. Origen: D-10, RQ-10. Verificación: firmas/propietarios/DTOs/autorización/validaciones/casos corresponden a fuentes actuales, sin firmas inventadas.

- [x] 8.3 [M] Construir los cuatro diagramas canónicos. Área/archivos: `Docs492/Diagramas/; documentation-local.json; local-documentation.json`. Origen: D-10, RQ-10. Verificación: casos/secuencia/estados/clases usan símbolos reales code_/external_/concept_ y alcance/exclusiones explícitos.

- [x] 8.4 [M] Validar documentación local vigente. Área/archivos: `Docs492/documentation-local.json; Docs492/Evidencias/validacion-documental.json`. Origen: D-10, RQ-10. Verificación: DOC-01..08 sin pendientes y hashes vigentes; sin jobs CI nuevos ni atribuir prueba funcional al chequeo estructural.

- [x] 8.5 [M] Revisar legibilidad semántica por miembro. Área/archivos: `architecture-review.json.codeReadabilityReview; request LEG y validador Verify`. Origen: D-10, RQ-10. Verificación: nombres españoles/XML reales, excepciones por miembro justificadas y sourceHash actual de métodos/interfaces/constructores afectados.

- [x] 8.6 [M] Registrar cumplimiento observado de ERR-01 a ERR-08. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-07, RQ-07. Verificación: scope existing_api_errors y ocho requisitos con código/prueba/resultado/comando/commit/hash vigentes; ninguna aprobación textual sustituye ejecución.

- [x] 8.7 [M] Vincular revisión arquitectónica a la unidad probada. Área/archivos: `architecture-review.json; build-manifest.json; snapshots y evidencia`. Origen: D-11, D-12, RQ-11, RQ-12. Verificación: decisiones/contratos/código/tests/compatibilidad reales revisados; pendientes bloquean publicación de implementación.

- [x] 8.8 [M] Actualizar documentación y revisión con el contrato de selección implementado. Área/archivos: `Docs492/03-Verificacion-Selects-Reales.md; 05-Contratos-Api.md; 06-Documento-Tecnico-Frontend.md; Traspaso-Implementacion.md; architecture-review.json`. Origen: D-07, D-10, D-11, RQ-07, RQ-10, RQ-11. Verificación: conservar los 9 fallos previos como baseline y enlazar nuevas evidencias por campo/representación, contratos y hashes vigentes; aplicar explícitamente AGENTS/ERR/LEG/DOC en traspasos a repos hermanos. No declarar aprobación de estos campos con la E2E anterior del listado/radicado ni cerrar con tareas de selección pendientes.

## 9. Publicación y cierre


- [x] 9.1 [M] Publicar implementación con medición vigente. Área/archivos: `opsxj:orchestrate:publish -- SCRUM-492 -NonInteractive -MeasurePublish`. Origen: D-12, RQ-12. Verificación: sólo después de gates y autorización aplicables, con PRs de código real, unidad propia y reporte de medición. <!-- opsxj:post-publish -->

- [x] 9.2 [M] Verificar merges y entrega final autorizada. Área/archivos: `opsxj:orchestrate:archive; final delivery; evidencia final`. Origen: D-09, D-12, RQ-09, RQ-12. Verificación: CI aprobado, E2E real y siete checkouts finales verificados antes de archivo/Jira; restauración privada comprobada si hubo ventana pública. <!-- opsxj:post-publish -->
