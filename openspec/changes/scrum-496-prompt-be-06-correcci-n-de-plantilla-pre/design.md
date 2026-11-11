## Context

- Jira issue key: SCRUM-496
- Jira summary: Prompt BE-06 — Corrección de plantilla predeterminada por dirección
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-496

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-6924ff660b0ea46adb6a14c789542f5e Fuente: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-06-correccion-plantilla-predeterminada.md <!-- opsxj: {"dependsOn":[]} -->

# Prompt BE-06 — Corrección de plantilla predeterminada por dirección

Fecha: 2026-11-06. Estado: prompt de implementación preparado, pendiente de ejecución. Su redacción no acredita implementación, compatibilidad runtime ni pruebas ejecutadas.

## ROL ESPERADO

Actúa como arquitecto y desarrollador senior .NET. Bajo D:/imagenesda/GestorDocumental/DocuArchiCore, trabajar en los checkouts afectados: DocuArchi.Api, MiApp.Repository, MiApp.Services, MiApp.DTOs y MiApp.Models; DocuArchiCore coordina documentación/pruebas. Inspeccionar AGENTS, estado y cambios locales; preservar trabajo ajeno y contratos HTTP.

## OBJETIVO

Corregir la selección de la plantilla predeterminada en el flujo entrante implementado: utilizar la única plantilla activa de su dirección, coherente con la marca default, y adaptar sus consumidores sin parámetros HTTP nuevos ni cambios frontend. El mecanismo interno debe admitir ambas direcciones; el flujo saliente todavía no está implementado según aclaración funcional del usuario.

## ALCANCE

Crear o modificar funciones C# del selector compartido de plantilla y de sus diez servicios consumidores actuales, con cambios de contratos internos, DI y pruebas pertinentes. Preservar rutas, verbos, parámetros públicos, DTOs HTTP, casing JSON, claims y políticas de autorización existentes. Prohibido incorporar tipoPlantilla, tipo u otro argumento público para esta corrección, tanto requerido como no requerido. Conservar el significado de respuestas y el comportamiento de solicitudes válidas con configuración válida.

No implementar saliente, activar/desactivar plantillas ni migrar datos reales. No ampliar autorizaciones sobre pendientes históricos. Las seis operaciones de Consulta Previa con rad_gestion fija conservan sus correcciones BE-02..04; esta selección de default no reemplaza su resolución documental. El autocomplete documental nuevo y su contrato propio corresponden a BE-05; sus campos públicos no se trasladan a APIs existentes.

## FUENTES Y DEPENDENCIAS

Leer el [índice](../README.md), la [política 7.1](../../Exploracion/01-Exploracion-Consolidada.md#71-política-aprobada-de-plantilla-activa-por-dirección) y la [auditoría con fuentes/hashes](../../Exploracion/Evidencias/AuditoriaDefault-2026-11-06/informe-auditoria.json). Revalidar código actual; esa auditoría local no acredita despliegue.

Puntos iniciales: MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/SystemPlantillaRadicadoR.cs; MiApp.Models/Models/Radicacion/PlantillaRadicado/SystemPlantillaRadicado.cs; MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesContextStrategies.cs y su TipologiasDocumentalesDireccion.TryParse. Revisar los controllers PlantillaRadicacionController, RadicacionController, RadicacionPendientesController y TramiteController, sus servicios, repositorios y composición DI real.

BE-06 (SCRUM-496) se ejecuta primero y entrega el selector único por dirección, contrato interno, DI y garantías transaccionales. [BE-01](BE-01-resolucion-documental-compartida.md) (SCRUM-491) depende de esa entrega y reutiliza el selector para selección operativa; desarrolla tabla e identidad documental explícita e histórica.

## CONTRATOS Y CONSUMIDORES A CORREGIR

Inventariar de nuevo todas las llamadas a SolicitaEstructuraPlantillaRadicacionDefault y comprobar las dos sobrecargas actuales. La lista inicial comprende diez servicios y once combinaciones HTTP:

| Método y ruta existente | Servicio actual | Regla de integración |
|---|---|---|
| GET /api/PlantillaRadicado/plantilla-default | PlantillaRadicacionDefaultService | El servicio del flujo entrante actual aporta dirección interna Entrante. |
| GET /api/PlantillaRadicado/listaPlantilla | PlantillaRadicacionL | Mantener estructura/controles y resolver la activa entrante de la operación actual. |
| POST /api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado | SolicitaAutoCompleteTokenRadicadoService | Buscar en la tabla de la activa entrante resuelta por backend; conservar el contrato rowTomSelect y los límites existentes. |
| POST /api/radicacion/registrar-entrante | RegistrarRadicacionEntranteService | Dirección entrante explícita de operación; validar coherencia del trámite con la plantilla antes de consumir consecutivos o escribir. |
| GET /api/tramite/tramites/solicitaFechaLimiteRespuesta | FechaLimiteRespuestaService | Contrastar la plantilla asociada al idTipoTramite existente y la configuración operativa entrante; conservar fechaBase y algoritmo de cálculo. |
| GET /api/radicacion/pendientes/estado-activo | RadicacionPendienteEstadoActivoService | Resolver ámbito entrante internamente y mantener permisos/contrato de reentrada. |
| GET /api/radicacion/pendientes/contador | RadicacionPendientesContadorService | Mismo ámbito entrante y usuario del listado. |
| GET y POST /api/tramite/tramites/apListaRadicadosPendientes | ListaRadicadosPendientesService | Mantener paginación, búsqueda y conteo en el mismo ámbito entrante; conservar el body actual. |
| POST /api/radicacion/pendientes/{idEstadoRadicado:long}/enviar-pendiente | EnviarRadicadoPendienteService | Resolver identidad/plantilla persistida del estado y contrastarla con la operativa entrante, conservando controles de usuario, estado y filas afectadas. |
| POST /api/radicacion/pendientes/{idEstadoRadicado:long}/tomar | TomarRadicadoPendienteService | Mismo contraste; conservar exclusión de activo, coordinación Workflow, transacciones, compensaciones y concurrencia existentes. |

El usuario confirmó que el flujo actual es entrante; el nombre genérico de una ruta no lo demuestra. Registrar ámbito y llamadas por consumidor. Preservar identidades persistidas de documento/estado/trámite, sin reemplazarlas por IDs de la default.

## POLÍTICA Y GARANTÍAS

1. En el contexto autenticado existente, Tipo_Plantilla reconoce RADICACION ENTRANTE y RADICACION SALIENTE; Estado_Plantilla=1 indica activa y util_default_radicado=1 la predeterminada. Reutilizar normalización/validación ya implementada cuando sea compatible. La dirección no es interna/externa, módulo ni Nuevo/Anexo/Relacionado.
2. Para la dirección interna solicitada, consultar hasta dos activas sin filtrar primero la marca default. Debe existir exactamente una y esa misma fila debe tener util_default_radicado=1. Una activa entrante y otra saliente es válido; dos activas del mismo tipo son inválidas aunque solo una tenga la marca. No resolver por mayor ID ni devolver el primer duplicado.
3. Distinguir cero/varias activas, activa sin marca, marca solo inactiva, dirección desconocida, tabla inválida y fallo de proveedor. Inactivas no son candidatas; no reparar marcas ni ignorar incoherencias. Validar contexto/identificadores backend y parametrizar valores; prohibido tabla/alias cliente o fallback a rad_gestion.
4. Resolver ambas direcciones internamente; los consumidores entrantes aportan contexto explícito. Prohibido Entrante implícito global o una sobrecarga que seleccione por ID descendente. Revisar todos los consumidores al cambiar firmas; conservar DatabaseOperationDiagnostics y su propagación de causa.
5. Para alta y cálculo de fecha, el trámite recibido debe existir y pertenecer a la plantilla operativa validada; reutilizar relaciones backend del tipo de trámite. Rechazar contradicción antes de escrituras. IdPlantilla del alta conserva JsonIgnore y su asignación backend. Mantener los cálculos de vencimiento y las modalidades implementadas.
6. Enviar/tomar conservan rechazos por usuario, estado y plantilla distinta de la operativa; resolver un histórico no habilita su transición. Mantener IDs, filtros, exactamente una fila y bloqueos/transacciones. La lectura/relación histórica conserva su capacidad y no recibe un filtro global de activa.
7. Revalidar la plantilla operativa en la conexión/transacción del alta que protege consecutivos y escrituras ante cambios concurrentes. Conservar bloqueo de plantilla/control de activo; una lectura previa en otra conexión no basta. Documentar consistencia y constraints realmente observados.
8. Activación administrativa/exclusividad persistente requieren entrega propia. BE-06 detecta configuración inválida; no certifica otros escritores. Prohibido activar, desactivar o reparar datos reales para pasar pruebas.

## TAREAS

1. Capturar baseline de firmas HTTP, DTOs, JSON serializado, HTTP status, códigos, mensajes y comportamiento vacío/error de cada endpoint. Inventariar consumidores actuales y sus cambios locales; identificar qué evidencia de React está disponible. Una copia fechada no se considera checkout vigente sin evidencia.
2. Diseñar el contrato interno de dirección y resultados de resolución, reutilizando modelos y diagnóstico existentes; entregar ese contrato y sus garantías de conexión/transacción a BE-01. Prohibido introducir parámetros HTTP o cambios frontend como solución.
3. Corregir el selector compartido con cardinalidad/estado/tipo/marca, validación de tabla y preservación de causa. Identificar todas las llamadas y actualizar los diez servicios del cuadro; no dejar variantes globales sin resolver.
4. Adaptar fuentes de contexto según el cuadro, contrastar identidad de trámite/estado y conservar reglas transaccionales. No renombrar DTOs públicos ni cambiar serialización global.
5. Autocomplete token, lista de pendientes y fecha límite deben propagar configuración inválida/fallo de proveedor como error y conservar vacío legítimo con configuración válida. Reutilizar política HTTP/códigos/mensajes existentes cuando expresen el caso. Documentar nuevos rechazos de configuración preservando el manejo de error del consumidor.
6. Ejecutar pruebas focales por servicio, integración de repositorio, contrato HTTP y la matriz E2E obligatoria completa de este prompt; comprobar DI/serialización y regresión de alta/pendientes/Workflow según impacto. Registrar compatibilidad por endpoint y el comportamiento de requests existentes sin nuevos campos.
7. Documentar el SCRUM real. Ante consumidor ajeno al flujo entrante o incompatibilidad, registrar el impedimento y continuar trabajo independiente; prohibido resolverlo con un argumento público, reinterpretar la solicitud o aceptar con pendientes.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Estos IDs PD identifican pruebas de este prompt, no tickets ni pruebas ya ejecutadas.

| ID | Escenario | Resultado exigido |
|---|---|---|
| PD-01 | Una activa entrante y una saliente; mayor ID saliente. | El flujo entrante obtiene entrante sin tipo en HTTP. Resolver interno saliente funciona mediante fixture, sin declarar flujo saliente implementado. |
| PD-02 | Dos activas del mismo tipo con una o ambas marcadas default. | Error de configuración; nunca primera/mayor ID. |
| PD-03 | Cero activas, marca inactiva y activa sin marca. | Rechazos diferenciados sin reparación, fallback ni éxito vacío. |
| PD-04 | Dos contextos autenticados distintos y metadata malformada. | Aislamiento y error controlado; tabla de fuente backend validada. |
| PD-05 | Los diez consumidores y once combinaciones HTTP. | Requests existentes y cuerpos válidos sin cambios de ruta, campos, casing o argumentos públicos; DI correcta. |
| PD-06 | Configuración válida con cero coincidencias y fallo de selector/proveedor. | Conservar vacío legítimo; error correlacionado para configuración/fallo técnico, también en los tres consumidores que lo ocultaban. |
| PD-07 | Alta/trámite/fecha base y plantilla contradictorios. | Rechazo antes de consumo/escritura; algoritmos, contrato JsonIgnore y resultados válidos compatibles. |
| PD-08 | Enviar/tomar propio/ajeno, activo/pendiente y plantilla distinta/inactiva. | Mantener autorizaciones, rechazos y transiciones; no reasignar IDs ni ampliar históricos. |
| PD-09 | Cambio concurrente de configuración, competencia por activo y fallos durante alta/tomar. | Vigencia contrastada con transacción pertinente; mantener bloqueos, rollback/compensación y causa principal/secundaria. |
| PD-10 | Fallos conocidos/desconocidos, resultado fallido sin excepción y Production. | HTTP serializado, sanitización, propagación, correlación y compatibilidad ERR-01..08 con evidencia ejecutada. |

Las pruebas deben observar opciones/parámetros reales y tablas objetivo, no imponer una default global histórica en sus mocks. Mantener casos válidos previos; adaptar aserciones que exigían ID descendente/Limit=1. Un test que retorna anticipadamente por falta de Docker no acredita integración ejecutada. Usar esquemas/fixtures autorizados; no mutar registros históricos ni ejecutar arneses live por defecto.

## E2E OBLIGATORIAS PARA LOS DIEZ SERVICIOS

Ejecutar E2E de los diez servicios y once combinaciones HTTP, incluidos GET/POST del listado: autenticación, DI/servicios/repositorios de producción y proveedor de base real, en entorno aislado. Mocks, llamadas directas C#, contratos aislados e inventario no son E2E. Conservar requests sin cambiar frontend; navegador React es cobertura distinta.

### Inventario y reutilización comprobables

Antes de crear o extender runners, ejecutar el inventario local de Tools/e2e-agent y conservar su salida:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope radicacion --format json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "fecha limite" --format json
```

Estos comandos generan un inventario de archivos locales; no ejecutan las APIs. El inventario realizado al preparar este prompt encontró los siguientes precedentes, que deben revalidarse al implementar: test/scrum345PlantillaDefaultRadicacion.live.e2e.test.js para predeterminada; test/scrum341ValidacionDinamicaRadicacion.live.e2e.test.js para estructura; test/scrum340FechaLimiteFechaBase.live.e2e.test.js para fecha; test/scrum326ModuloRegistroRadicacion.live.e2e.test.js, test/scrum329TipoModuloEnvioRadicacion.live.e2e.test.js y test/scrum485PropietarioInicialRadicacion.live.e2e.test.js para alta; test/scrum318PendientesRadicacion.live.e2e.test.js, test/scrum319EstadoActivoRadicacion.live.e2e.test.js, test/scrum320ContadorPendientesRadicacion.live.e2e.test.js, test/scrum321EnviarPendienteRadicacion.live.e2e.test.js y test/scrum322TomarPendienteRadicacion.live.e2e.test.js para pendientes. Las rutas son relativas a Tools/e2e-agent. Su existencia no demuestra cobertura de la política nueva ni ejecución satisfactoria.

Reutilizar runners/helpers/escenarios según Tools/e2e-agent/README.md; documentar extensiones. No se encontró runner dedicado a solicitaAutoCompleteTokenRadicado: verificar y cubrir E2E-PD-03. Identificar casos nuevos por SCRUM real, conservando evidencia histórica. Inspeccionar mutaciones/configuración/fixtures antes de ejecutar runners live; encontrar sus nombres no autoriza ejecutarlos todos.

### Fixtures, autenticación y alcance de la observación

Usar bases/esquemas desechables y perfiles de prueba. Sembrar una activa por dirección, ambas marcadas y mayor ID saliente; tablas/registros distinguibles, activo y pendientes propios/ajenos/de otra plantilla, históricos inactivos y trámite/calendario conocidos. Registrar claims/alias y baseline sin secretos ni datos personales. Sembrar configuraciones inválidas solo allí; no alterar datos del usuario ni implementar administración.

Autenticar y verificar JWT/claims con el pipeline real, sin bypass de autorización. Contrastar persistencia mediante conexión independiente de los repositorios bajo prueba; HTTP 200 no basta. Las lecturas preservan documentos/consecutivos; distinguir escrituras técnicas de autenticación/auditoría y de negocio.

### Matriz E2E por servicio

| ID E2E | Servicio y ruta | Verificación positiva y de estado real |
|---|---|---|
| E2E-PD-01 | PlantillaRadicacionDefaultService — GET /api/PlantillaRadicado/plantilla-default | Sin dirección nueva en HTTP, devuelve exactamente el ID/nombre/tipo de la activa entrante del fixture aunque saliente tenga mayor ID; comparar con configuración persistida y contrato serializado baseline. |
| E2E-PD-02 | PlantillaRadicacionL — GET /api/PlantillaRadicado/listaPlantilla | La estructura, campos y metadatos pertenecen a la entrante correcta; usar campos sintéticos que distingan plantillas y verificar contrato de controles sin cambios documentales/consecutivos. |
| E2E-PD-03 | SolicitaAutoCompleteTokenRadicadoService — POST /api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado | Request actual; devuelve consecutivos inequívocos de la tabla entrante y no los sembrados exclusivamente en otra tabla saliente, conserva rowTomSelect/límite y acredita vacío legítimo con configuración válida. Preservar la consultabilidad histórica ya admitida dentro del alcance; este caso no introduce un filtro documental nuevo por estado activo. |
| E2E-PD-04 | RegistrarRadicacionEntranteService — POST /api/radicacion/registrar-entrante | Un alta controlada crea el documento y las referencias generales/estado/respuesta aplicables con el ID de plantilla entrante y el mismo consecutivo; verificar incremento exacto de la secuencia correspondiente y ausencia de escritura en la tabla/secuencia saliente. Conservar JsonIgnore y las ramas actuales de modalidad/módulo aplicables al fixture. |
| E2E-PD-05 | FechaLimiteRespuestaService — GET /api/tramite/tramites/solicitaFechaLimiteRespuesta | Trámite de la plantilla operativa, fechaBase explícita y omitida, calendario con fin de semana/feriado y resultado esperado fijado en el fixture; contrastar días/plantilla persistidos. Un trámite contradictorio se rechaza; no recalcular el esperado llamando al mismo servicio. |
| E2E-PD-06 | RadicacionPendienteEstadoActivoService — GET /api/radicacion/pendientes/estado-activo | Tras el alta propia devuelve la misma identidad activa; los estados salientes, ajenos e históricos del fixture no contaminan el ámbito. Comprobar también ausencia legítima de activo después de enviarlo a pendiente. |
| E2E-PD-07 | RadicacionPendientesContadorService — GET /api/radicacion/pendientes/contador | Total exacto contra los pendientes propios entrantes sembrados; excluir otros usuarios/plantillas/estados. Comprobar variaciones +1 al enviar y -1 al tomar sobre la misma base aislada. |
| E2E-PD-08 | ListaRadicadosPendientesService — GET y POST /api/tramite/tramites/apListaRadicadosPendientes | Cubrir ambos verbos por separado, paginación/búsqueda/orden vigentes y total contra filas persistidas con el mismo filtro. Sin filtro de búsqueda, total y contador coinciden; con búsqueda, contrastar el subconjunto esperado sin confundirlo con el contador global. |
| E2E-PD-09 | EnviarRadicadoPendienteService — POST /api/radicacion/pendientes/{idEstadoRadicado:long}/enviar-pendiente | Transición propia 0→1 sobre exactamente el registro indicado; activo/lista/contador reflejan el resultado. Segundo envío, usuario ajeno, estado incompatible y plantilla distinta/inactiva conservan sus rechazos y no cambian identidades ni otros registros. |
| E2E-PD-10 | TomarRadicadoPendienteService — POST /api/radicacion/pendientes/{idEstadoRadicado:long}/tomar | Transición propia 1→0 con la misma identidad; verificar activo/lista/contador, ausencia de otro activo y coordinación Workflow real cuando la configuración la exige. Repetición, usuario ajeno, plantilla distinta/inactiva y competencia por activo mantienen reglas y dejan un único estado activo, sin vínculos Workflow duplicados. |

Registrar GET/POST del listado separadamente y variantes reales de permisos/error/ausencia. Conservar contratos; no inventar cuerpos ni homogeneizarlos para facilitar pruebas.

### Escenarios transversales y recorrido integrado

- E2E-PD-11 — Configuración y aislamiento en once pares HTTP: con perfiles/requests/estados/trámites válidos, probar cero activas, dos entrantes con una/ambas marcas, activa sin marca, default solo inactiva y metadata incompatible. Exigir rechazo correlacionado, sin fallback saliente, escrituras documentales ni consumo de secuencia. Repetir con dos contextos/alias; comprobar ausencia de JWT y claims insuficientes con contratos vigentes. No confundir una activa por tipo con duplicidad ni ocultar el selector tras errores de body/propiedad.
- E2E-PD-12 — Diez servicios encadenados: login → predeterminada → estructura → autocomplete antiguo presembrado → fecha → alta con identidad nueva → activo → enviar → contador → listado GET/POST → tomar → activo/lista/contador finales. Asertar identidad/estado entre pasos y persistencia independiente final; HTTP exitosos sin esas comprobaciones no bastan.
- E2E-PD-13 — Concurrencia/transacciones: con barreras, coordinar cambio de configuración en la revalidación del alta y competencia por pendientes del mismo usuario/plantilla. Verificar decisión coherente, escrituras exactas, exclusión de activo y rollback/compensación vigentes. Fallos solo en entorno aislado; sin esperas arbitrarias ni flags públicos de prueba.
- E2E-PD-14 — Production en once pares HTTP: después de autenticar/resolver contexto, inducir fallo del selector/proveedor, resultado fallido sin excepción y causas secundarias aplicables; acreditar etapa real. Verificar HTTP, sanitización antes de truncar, correlación y compatibilidad ERR-01..08. Stubs que sustituyan la cadena real cuentan como integración de fallos, sin reemplazar E2E positivas HTTP/base real.

### Ejecución y evidencia exigidas

Entregar comandos reproducibles de suite y por servicio, existentes en package/runner, con host/configuración no secreta, perfiles, commits/hashes y fixtures. Conservar opt-in/controles del runner. Inventario, discovery, dry-run y muestras no acreditan ejecución. Credenciales fuera de Git y reportes.

Por E2E-PD-01..14/subcaso, registrar en 05-Pruebas.md y JSON sanitizado: servicio, verbo/ruta, perfil, precondición/configuración, request, HTTP status/body, requestId, aserciones, verificación independiente de persistencia, duración, resultado y limpieza. Vincular PD-01..10, apiErrorReview y commits ejecutados; separar fallos principales/secundarios.

Limpiar solo datos propios del esquema de prueba, también ante fallos; no rebobinar secuencias compartidas. Guardar evidencia antes de destruirlo. Omitidos/skipped/bloqueados por Docker, credenciales, host, base o Workflow requieren motivo; retorno anticipado no es PASS. Aceptación completa exige diez servicios, once pares HTTP y transversales ejecutados. Saliente solo prueba selección interna con fixtures PD-01.

## RESTRICCIONES CRÍTICAS Y ARQUITECTURA

Cuando el alcance afecte frontera HTTP, conservar [ApiController], [Authorize] y AppResponses<T>, AppMeta/AppError, claims defaulalias/usuarioid, requestId y atributos existentes. El controller debe delegar a service/use case: no SQL ni acceso directo a repositorios; servicios orquestan reglas y repositorios consultan/persisten. Reutilizar DapperCrudEngine + QueryOptions para lecturas; operaciones transaccionales conservan conexión/Dapper cuando el engine no expresa sus garantías. No introducir Entity Framework ni SQL sensible concatenado desde el cliente.

Mantener responsabilidad por capa y rutas canónicas del componente. Para piezas nuevas, usar estos patrones y concretar el dominio/subcarpeta desde el módulo actual antes de editar:

    DocuArchi.Api/Controllers/<Dominio>/<Componente>/
    MiApp.DTOs/DTOs/<Dominio>/<Componente>/
    MiApp.Models/Models/<Dominio>/<Componente>/
    MiApp.Services/Service/<Dominio>/<Componente>/
    MiApp.Repository/Repositorio/<Dominio>/<Componente>/

Reutilizar PlantillaRadicado y Tramite existentes, dominio Radicacion en servicios/API/DTOs/modelos y Radicador en Repository; no mover componentes históricos para cumplir este prompt. Si hay cambios DI, usar extensión modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs. Program.cs se limita a la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration); no agregar registros individuales de servicios allí. Mantener Swagger/OpenAPI fiel al contrato existente y conservar PropertyNamingPolicy global.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente y actualizar documentación existente de los componentes en sus índices/enlaces y contratos afectados, conservando antecedentes y evidencias históricas. Crear la carpeta propia del SCRUM real conforme a Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto; para el área actual, concretar Docs/Architecture/Radicacion/Core/SCRUM-000-correccion-plantilla-predeterminada/. Sustituir el marcador por el ticket asignado antes de implementar, sin inventarlo ni acumular esta entrega en la carpeta de otro SCRUM.

Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, 05-Pruebas.md, 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md, o nombres equivalentes explícitamente mapeados si la estructura existente los impone. Incluir inventario de funciones/parámetros/retornos/errores, DTOs, autorización, validaciones y compatibilidad del transporte actual sin cambios React. Mantener Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md, más los aplicables, ligados a símbolos y firmas reales según DOC-01..08.

## ENTREGABLE FINAL

Ejecutar build y pruebas unitarias, focales, HTTP serializado, DI, repositorio/transacción según impacto, y E2E-PD-01..14 de diez servicios/once pares HTTP en entorno aislado. Inventario selecciona runner, sin sustituir ejecución; evitar live por defecto o E2E atribuidas a mocks. Entregar comandos/resultados, compatibilidad, commits/checkouts y pendientes por criterio. Parcial, compilación o prompt-review no acreditan aceptación.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar [LEG-01 a LEG-08](../../../../../Core/REGLA-LEGIBILIDAD-METODOS.md), fuente Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.
LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.
LEG-ALCANCE: Aplicar a funciones C# de producción nuevas y modificadas, públicas y privadas, interfaces y constructores; conservar Async, sin renombrado general del histórico intacto.
LEG-XML: Documentar con XML útil encima de métodos, firmas de interfaces y constructores, incluidos primarios. Exigir summary del propósito, param reales no vacíos y returns significativo cuando corresponde; describir errores y efectos reales.
LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible; mantener XML obligatorio y verificar consumidores antes de cambiar firmas.
LEG-EVIDENCIA: Inspeccionar el código y registrar revisión semántica por miembro y SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita significado ni cumplimiento del código.

## DOCUMENTACIÓN Y ENTREGA

Aplicar [AGENTS del coordinador](../../../../../../../AGENTS.md), [ERR-01..08](../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Incluir estos enlaces y obligaciones explícitamente en cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository: AGENTS del coordinador no se hereda allí. Leer también sus instrucciones propias.

Para documentación-local-policy: v1, contrastar documentación existente con código, DTOs, autorización y validación. Ejecutar validación local DOC-01..08 con alcance, exclusiones, comandos, resultados, hashes y evidencia vigente. Conservar antecedentes y commits/checkouts revisados, incluido estado local relevante. No añadir trabajo a CI ni atribuir fidelidad funcional al validador. Documentos, diagramas y pruebas obligatorios constan en sus secciones; no publicar ni modificar Jira al ejecutar este prompt.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: errores de selección de plantilla, configuración, contraste de identidad y propagación hacia las once combinaciones HTTP enumeradas, incluyendo los tres servicios que convierten fallos en vacío exitoso. No crear API nueva ni cambiar parámetros HTTP. Registrar apiErrorReview.scope=existing_api_errors para el delta implementado y comprobar compatibilidad por endpoint.

Antes de implementar, inspeccionar contrato HTTP serializado, consumidores, serializadores, resolución de HTTP status y puntos donde se pierde la causa. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory, diagnóstico y logging existentes cuando sean compatibles. Conservar el significado de message, códigos, estados y manejo de los casos existentes; documentar los rechazos nuevos por configuración inválida. No migrar globalmente APIs ni copiar diagnóstico concatenado en message.

ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con etapa Stage, operación Operation, código técnico TechnicalCode y detalle TechnicalDetail disponibles. Separar errors[].Code estable, errors[].UserMessage funcional y diagnóstico técnico; conservar el significado de message y meta.RequestId. Usar meta.Metadata o identificar un contrato existente equivalente con evidencia; no inventar causas desconocidas.

ERR-03: Preservar causa y cadena interna entre repositorio, servicio y frontera HTTP, incluido resultado fallido Success=false sin excepción. Distinguir causa principal de fallos secundarios de rollback, compensación, limpieza o logging; no sustituirla por un mensaje genérico ni silenciar esos fallos.

ERR-04: Exigir sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta. Preferir descripciones controladas cuando no se garantice limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco mediante excepciones crudas.

ERR-06: Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend verificado y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados de APIs existentes. Exigir evidencia y pruebas de compatibilidad del transporte actual sin cambios React; identificar diagnóstico alternativo equivalente si ya existe. Una corrección interna no autoriza migración general de contratos.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Incluir HTTP serializado, causa conocida/desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización antes de truncado y correlación con logs en Production. Usar dobles controlados y fixtures autorizados para persistencia/transacciones; no afectar servicios compartidos.

Registrar evidencia ejecutada por ERR-01..08 en architecture-review.json.apiErrorReview conforme a la norma: explicación por requisito, referencias y hashes vigentes de código/pruebas/resultado, comando real, resultado y commits revisados por repositorio. Mantener los ocho requisitos, sin marcar passed con pendientes ni atribuir ejecución a ejemplos. Trasladar estas obligaciones, rutas de evidencia y commits revisados a cada repo hermano. OPSXJ-MANAGED-END:opsxj-prompt-6924ff660b0ea46adb6a14c789542f5e

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-496-prompt-be-06-correcci-n-de-plantilla-pre.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |