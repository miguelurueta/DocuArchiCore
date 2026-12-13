## Context

- Jira issue key: SCRUM-508
- Jira summary: PROMPT ARQUITECTÓNICO — Preferencias personales del sidebar
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-508

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-5cf6d1691b82cedd1b1ef18b2a873d33 Fuente: Docs/Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md # PROMPT ARQUITECTÓNICO — Preferencias personales del sidebar

Estado: preparado para una implementación backend integral. Fecha: 2026-12-12. SCRUM: pendiente de asignación; no asociar este cambio a SCRUM-506.

## ROL ESPERADO

Actúa como arquitecto .NET y desarrollador backend de DocuArchi. Implementa esta capacidad completa entre los repositorios afectados, respetando Controller → Service/use case → Repository, contratos existentes, DI modular, transacciones, autorización y evidencia verificable. Este es un único encargo; sus fases internas no requieren crear prompts ni tickets separados.

## OBJETIVO

Implementar GET y PUT `/api/account/me/preferencias/sidebar` para consultar y guardar el color y patrón del sidebar del usuario autenticado. Persistir una sola configuración por propietario canónico de Gestión, compartida por los módulos que resuelven ese mismo propietario. La preferencia debe sobrevivir a nuevas sesiones, reinicio de aplicación y acceso desde otro equipo.

Entregar el cambio funcional completo: migración versionada, DTOs, modelo interno, resolución del propietario, repositorio, servicio, controlador, DI, OpenAPI, pruebas y documentación técnica. El cliente no selecciona al propietario.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer antes de editar:

- [Exploración consolidada](../Exploracion/2026-12-12-sidebar/README.md).
- [Alcance y acuerdos](../Exploracion/2026-12-12-sidebar/01-Alcance-Y-Decisiones.md).
- [Identidad y persistencia](../Exploracion/2026-12-12-sidebar/02-Identidad-Y-Persistencia.md).
- [Contrato API](../Exploracion/2026-12-12-sidebar/03-Contrato-Api.md).
- [Evidencia y validación pendiente](../Exploracion/2026-12-12-sidebar/04-Evidencia-Y-Validacion.md).
- [Contrato original aportado](../Exploracion/2026-12-12-sidebar/Fuentes/03-Contrato-Propuesto-Backend.md), especialmente secciones 11–13 y transiciones T1–T5.
- [Trazabilidad de fuentes](../Exploracion/2026-12-12-sidebar/Evidencias/trazabilidad-fuentes.json) y [agregados sanitizados de base local](../Exploracion/2026-12-12-sidebar/Evidencias/exploracion-bd-sanitizada.json).

Inspeccionar nuevamente los archivos actuales indicados en el manifiesto, los AGENTS aplicables y la documentación existente. Ubicar documentación existente y actualizar sus enlaces pertinentes, conservando la exploración como antecedente y los cambios nuevos en su carpeta propia.

El esquema local observado usa MySQL 5.1.37-community e InnoDB; la inspección se realizó con MySql.Data 6.9.12 y el proyecto actual declara 9.5.0. Verificar conexión y operaciones con el conector, fábrica y configuración efectivos antes de depender de la estrategia transaccional. No asumir compatibilidad ni cambiar globalmente de proveedor o degradar dependencias como solución implícita. Si hay una incompatibilidad real, documentar causa y alternativa concreta antes de continuar el trabajo dependiente.

Las bases docuarchi, workflowtconta y workflowdocument son nombres del entorno explorado, no constantes universales. Los agregados históricos no sustituyen una validación del entorno de implementación.

## RESTRICCIONES CRÍTICAS

- Crear únicamente `ra_usuario_preferencia_sidebar`, con el prefijo aprobado `ra_usuario_preferencia_`; reutilizar `remit_dest_interno`.
- Conservar las rutas y contratos de APIs existentes, política JSON global, autenticación histórica y comportamiento del cliente compartido.
- Implementar preferencias propias sin exigir permisos administrativos ni permitir administrar otras cuentas.
- No persistir CSS, HTML, SVG, archivos, imágenes, URLs, tokens ni datos de sesión como configuración.
- No reparar, crear ni reasignar relaciones de identidad durante GET o PUT.
- Mantener los catálogos en el contrato/aplicación; no crear tablas ni endpoints de catálogo, historial completo, DELETE, endpoint de reset o subsistema de Idempotency-Key.
- Notificaciones, accesibilidad y visualización son ejemplos futuros fuera del encargo.
- Preparar la migración y ejecutarla en el entorno de prueba autorizado. No ejecutar escrituras ni pruebas E2E contra cuentas operativas por el solo hecho de disponer de acceso de lectura.
- Mantener configuraciones locales y secretos fuera del diff, los reportes y los logs. Esta implementación no implica publicar, mergear ni desplegar automáticamente.

## UBICACIÓN ESPERADA Y RESPONSABILIDADES

Aplicar el patrón canónico ya utilizado por los prompts del repositorio:

~~~text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
~~~

Las rutas concretas del cambio son:

| Repositorio | Carpeta |
|---|---|
| DocuArchi.Api | `Controllers/Account/Preferencias/Sidebar/` |
| MiApp.DTOs | `DTOs/Account/Preferencias/Sidebar/` |
| MiApp.Models | `Models/Account/Preferencias/Sidebar/` |
| MiApp.Services | `Service/Account/Preferencias/Sidebar/` |
| MiApp.Repository | `Repositorio/Account/Preferencias/Sidebar/` |
| DocuArchiCore | Proyectos de pruebas existentes pertinentes y carpeta documental propia del SCRUM |

Reutilizar los contratos y mecanismos actuales; crear solo las clases y abstracciones necesarias. MiApp.Models contiene el modelo interno; MiApp.DTOs los contratos HTTP; Repository no depende del DTO HTTP como resultado de persistencia; Services hace validación, autorización, mapping y orquestación. El coordinador no debe alojar código funcional que corresponde a un satélite.

## IDENTIDAD Y AISLAMIENTO ENTRE MÓDULOS

La referencia estable es `remit_dest_interno.id_Remit_Dest_Int INT UNSIGNED` en la base canónica de Gestión autorizada. Validar empresa, módulo, conexión, estado y vigencia aplicables.

| Módulo de la identidad | Resolución |
|---|---|
| Gestión | Id autenticado → PK de remit_dest_interno |
| Workflow, incluido extendido | PK de usuario_workflow en la conexión de su módulo → Relacion_Gestion → PK de Gestión |
| DocuArchi | usuarios_da.Clave_Usuario → Relacion_Gestion → PK de Gestión |
| Radicación | usuario_radicador.id_usuario → Relacion_Gestion → PK de Gestión |

TokenService emite uid/usuarioid según el módulo. No interpretar siempre ese número como la PK de Gestión. Reutilizar ICurrentUserService para leer claims cuando corresponda; completar la resolución canónica sin crear un segundo parser general de JWT ni modificar globalmente sus consumidores.

Contrastar claims duplicados/contradictorios y emp/mod/alias con el catálogo del servidor. Rechazar tokens de recuperación con pur=RECOVERY. No confiar únicamente en un Authorize o en un alias recibido como selector; DbConnectionFactory tiene fallback de alias vacío que no debe decidir silenciosamente la base del propietario.

Usar el vínculo directo Relacion_Gestion. No resolver por relaciones inversas con LIMIT 1: la exploración observó duplicados. Se hallaron dos usuarios activos de Workflow con propietario inexistente y 79 activos de Workflow extendido sin vínculo; probar esos casos con fixtures propios. En DocuArchi la validación existente usa EstadoUsuario, aunque existe también Estado_Usuario. Radicación tiene propietarios inactivos.

Un vínculo ausente, propietario no vigente o contradicción que impida acreditar pertenencia exige rechazo controlado, sin defaults de éxito ni reparación. Una relación inversa discrepante o varias cuentas que comparten propietario no prueban por sí solas un error: documentar qué evidencia hace autorizable el vínculo directo. Un fallo técnico de consulta no se clasifica como ausencia o falta de permisos.

## TABLA, INTEGRIDAD Y FECHAS

Preparar una migración compatible con el motor efectivo y el servidor observado. Tabla InnoDB propuesta:

| Campo | Tipo y regla |
|---|---|
| usuario_gestion_id | INT UNSIGNED NOT NULL, PK y FK a remit_dest_interno.id_Remit_Dest_Int |
| sidebar_color | VARCHAR(16) NOT NULL, identificador exacto de catálogo |
| sidebar_pattern | VARCHAR(16) NOT NULL, identificador exacto de catálogo |
| revision | INT NOT NULL, 1..2147483647 |
| created_at | DATETIME NOT NULL, UTC de primera persistencia |
| updated_at | DATETIME NOT NULL, UTC de último cambio real |

La PK garantiza una fila por propietario; no añadir otro id o índice único redundante. Revisar FK y compatibilidad del borrado físico antes de adoptar ON DELETE/UPDATE RESTRICT, como propone la exploración. Desactivar la cuenta conserva su fila. No hacer un backfill de defaults para todos los usuarios.

Usar comparación binaria adecuada para códigos, por ejemplo ascii_bin, y validación ordinal en aplicación. La collation general observada es latin1_swedish_ci; no confiar en ella ni exclusivamente en CHECK para validar el catálogo.

Al crear, created_at y updated_at tienen el mismo valor UTC. Cambios reales conservan creación y actualizan modificación. Lecturas, PUT sin cambio con revisión vigente, navegación y logout conservan las fechas. El cliente no puede imponerlas. El desfase local observado era UTC−5: generar UTC explícitamente y usar la precisión realmente persistida, sin diferencias ficticias entre PUT y GET. Mantener la semántica de fechas de vigencia de acceso separada de estos timestamps.

Versionar script, verificación de instalación y estrategia de reversión. La reversión de aplicación conserva datos; eliminar la tabla es destructivo y no debe ejecutarse como rollback automático sin pérdida.

## REPOSITORIO Y CONCURRENCIA

Reutilizar DapperCrudEngine + QueryOptions y los métodos transaccionales existentes, con SQL parametrizado y nombres de tabla/columna controlados por backend. No introducir Entity Framework ni lógica específica de sidebar en el motor genérico.

GET consulta la fila del propietario validado sin INSERT ni bloqueo de escritura. Ausencia real y fallo técnico deben distinguirse.

PUT usa una conexión y transacción InnoDB para bloquear la fila existente del propietario con FOR UPDATE, verificar el estado relevante bajo protección, leer la preferencia y aplicar expectedRevision. El bloqueo del propietario protege también la primera creación cuando aún no existe la preferencia. Mantener la transacción corta y no adquirir el bloqueo en otra conexión. Preservar un orden de bloqueo consistente. Si se justifica una estrategia equivalente, exigir las mismas pruebas de carreras y atomicidad y documentar la decisión.

| Estado protegido | Petición | Resultado |
|---|---|---|
| Sin fila | expectedRevision = 0 | Insertar revisión 1 y fechas iguales |
| Sin fila | expectedRevision > 0 | 409, sin escritura |
| Con fila | Revisión distinta, aun con contenido idéntico | 409, sin escritura |
| Con fila | Revisión vigente y par idéntico | Éxito sin cambiar revisión ni fechas |
| Con fila | Revisión vigente y par diferente | Actualizar ambos, incrementar revisión y updated_at |
| Revisión máxima | Revisión vigente y par diferente | Rechazo controlado, sin overflow ni escritura |

Cerrar antes de implementar la transición límite el HTTP/código público definitivo reutilizando la familia de errores acordada; no introducir silenciosamente campos nuevos ni reiniciar la revisión. Registrar esa decisión en el contrato entregado. Con revisión máxima y contenido idéntico, conservar el éxito sin cambio.

Comprobar Success, filas afectadas y datos reales: el motor puede devolver Success con cero filas. No tratar un resultado fallido con Data vacío como ausencia; conservar Cause. Ante rollback fallido, mantener la causa principal separada del fallo secundario. Ante commit incierto, no afirmar ni éxito ni ausencia de persistencia; responder diagnóstico controlado y permitir reconciliación GET. Confirmar persistencia antes del HTTP 200. No hacer upsert que sobrescriba otra revisión ni reintentos ciegos.

## CONTRATO HTTP Y JSON

Ambas operaciones requieren [ApiController], [Authorize] y AppResponses<T> con el status HTTP efectivo coherente con el resultado. En el controlador: **No SQL, no repository directo, delegar a service/use case**. Resolver requestId con el mecanismo existente, por ejemplo HttpContext.TraceIdentifier, y propagarlo a errores y logs.

PUT acepta exactamente:

~~~json
{
  "sidebarColor": "sky",
  "sidebarPattern": "technology",
  "expectedRevision": 3
}
~~~

Catálogos exactos y sensibles a mayúsculas:

- sidebarColor: blue, violet, lightBlue, sky, white, gray.
- sidebarPattern: none, school, technology, documents, geometry, nature.

Las 36 combinaciones son válidas. Rechazar omisiones, null, tipos JSON incorrectos, propiedades adicionales, espacios, códigos desconocidos y expectedRevision no entero o fuera de 0..2147483647. Distinguir expectedRevision omitido de cero explícito; no confiar en el valor por defecto de un int C#.

No aceptar ids, empresa, organización, timestamps ni conexión como selectores en body/query. GET no recibe body. Mantener PropertyNamingPolicy global de Program.cs y fijar explícitamente los nombres JSON del DTO para respetar camelCase.

GET y PUT exitosos responden HTTP 200 con success, message, data, errors y meta según el sobre existente. data contiene sidebarColor, sidebarPattern, revision y updatedAt ISO 8601 UTC. created_at es interno. Mensajes funcionales: «Preferencias del menú lateral consultadas.» y «Preferencias del menú lateral guardadas.».

Sin fila, GET devuelve blue/none, revision 0 y updatedAt null, sin INSERT. No presentar errores de dependencia o identidad como defaults exitosos. Incluir Cache-Control: no-store. Restablecer usa PUT con blue/none y revisión conocida.

Ante conflicto, conservar el estado persistido y devolver 409; frontend debe consultar/reconciliar y decidir antes de reemplazar. Ante respuesta perdida, reconciliar con GET. No incrementar revisión en cliente ni reemplazarla automáticamente para repetir PUT. En el contrato frontend aclarar cómo combinar VITE_API_URL y /api para no duplicar el prefijo. Este encargo entrega el contrato de integración; no incluye cambiar la interfaz React.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva. Alcance: GET y PUT /api/account/me/preferencias/sidebar, validación, autorización específica, persistencia y traducción de fallos de esta capacidad.

Aplicar [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Antes de editar inspeccionar consumidores, serializadores, middleware/status y puntos donde se pierde la causa. Reutilizar los mecanismos existentes de ErrorCatalog, ErrorDescriptor y ErrorResponseFactory; adaptar el catálogo del componente cuando corresponda sin duplicar infraestructura ni cambiar contratos históricos.

| HTTP | Código propuesto | Situación |
|---|---|---|
| 400 | SIDEBAR_PREFERENCE_INVALID | Body/campos/catálogos inválidos |
| 401 | Convención de autenticación existente | Identidad ausente, inválida o expirada |
| 403 | Convención de autorización existente | Cuenta o ámbito sin acceso vigente |
| 409 | SIDEBAR_PREFERENCE_CONFLICT | Revisión obsoleta o carrera de primera escritura |
| 500 | SIDEBAR_PREFERENCE_ERROR | Fallo inesperado |
| 503 | SIDEBAR_PREFERENCE_UNAVAILABLE | Dependencia temporalmente no disponible identificada |

Confirmar las convenciones 401/403 aplicables a propósito incompatible, claims y propietario no resoluble; documentar los códigos definitivos y probarlos. No confundir indisponibilidad técnica con rechazo funcional.

ERR-01/02: Publicar en la respuesta HTTP diagnóstico sanitizado con etapa (Stage), operación (Operation), código técnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. Usar meta.Metadata para Stage/Operation/TechnicalCode/TechnicalDetail según la convención; no inventar información desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensación o rollback.

ERR-04: Exigir sanitización antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no pueda garantizarse la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout ni Development. La respuesta segura no depende de una consola frontend.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad con ApiResponse.ts, Clienteaxios.ts y appResponseError.ts. Si existe diagnóstico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migración general.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Inspeccionar código/aserciones y resultados de respuestas HTTP serializadas con configuración Production. Una aprobación textual o compilación no demuestra cumplimiento runtime.

Registrar architecture-review.json.apiErrorReview con scope new_api, reason y ocho entradas ERR-01..ERR-08 conforme a la norma: explicación, archivos de código/prueba/resultado con SHA256, comando realmente ejecutado y resultado. No declarar passed con pendientes, metadatos de ejemplo ni resultados de prompt-review. Conservar rutas accesibles y commits revisados en cada repositorio afectado.

## INYECCIÓN DE DEPENDENCIAS Y SWAGGER

Aplicar el patrón modular existente:

~~~text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
~~~

Para este cambio, ubicar la composición en PreferenciasUsuarioSidebarServiceCollectionExtensions.cs dentro de esa carpeta. Usar un nombre español descriptivo para el método nuevo, por ejemplo AgregarPreferenciasUsuarioSidebar; Program.cs solo llama builder.Services.AgregarPreferenciasUsuarioSidebar(builder.Configuration). El patrón Add<Modulo> describe la convención histórica, no exige una excepción de idioma para un método propio nuevo.

Reutilizar lifetimes y composición de contexto/conexiones existentes. Mantener AddScoped/AddTransient/AddSingleton/AddHostedService dentro de la extensión correspondiente; no agregar registros directos en Program.cs ni duplicar registros ya existentes.

Agrupar como Cuenta.Preferencias en Swagger/OpenAPI. Incluir GET y PUT en v1 y transversal según las reglas reales del proyecto, sin duplicar operaciones ni cambiar rutas históricas. Documentar esquema estricto, enums, nulabilidad, revisión, ejemplos y códigos HTTP. Comparar la superficie anterior/posterior para acreditar que las operaciones existentes se conservan y aparecen únicamente las dos operaciones previstas.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md), fuente normativa Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.

LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real; por ejemplo ConsultarPreferenciasSidebarAsync, GuardarPreferenciasSidebarAsync y ResolverPropietarioPreferenciasUsuarioAsync.

LEG-ALCANCE: Aplicar a funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del histórico intacto.

LEG-XML: Documentar con XML útil encima de métodos públicos y privados, interfaces y constructores incluidos primarios. Exigir summary del propósito, param reales no vacíos y returns significativo cuando aplica; describir errores y efectos reales pertinentes.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio.

LEG-EVIDENCIA: Inspeccionar el código y registrar revisión semántica por miembro y hash SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita significado, idioma ni comportamiento.

## PRUEBAS OBLIGATORIAS

Ejecutar build de repositorios afectados y pruebas unitarias, focales, contract, DI y repository según el impacto. Reutilizar proyectos y harness existentes; usar fixtures propios y conexiones independientes para carreras. Las pruebas forman parte de la misma implementación, no de otro prompt.

| Grupo | Aserciones observables |
|---|---|
| Identidad | Mismos propietarios comparten preferencias entre módulos; cuentas distintas aisladas; no hay selección de propietario por cliente |
| Autorización | Tokens ausentes/expirados/RECOVERY; claims contradictorios; módulo/empresa/alias incorrectos; origen o propietario inactivo/vencido; vínculos 0/inexistentes/discrepantes |
| Binding | Campos omitidos, null, extra y tipos incorrectos; ids ajenos; entero string/fraccionario/negativo/fuera de rango; nombres JSON efectivos |
| Catálogos | Seis colores, seis patrones y 36 combinaciones; rechazo de diferencias de mayúsculas, espacios, CSS y URLs |
| GET | Ausencia devuelve blue/none, revisión 0 y fecha null sin INSERT; fallo de consulta devuelve error, no defaults; no-store |
| PUT y fechas | Primera revisión 1, cambio real, mismo par, revisión obsoleta con par idéntico, reset; creación inmutable y updated_at solo en cambios |
| Concurrencia | Dos primeras escrituras y dos cambios con revisión común: una fila, un ganador y un 409; sin actualización parcial; no basar la prueba solo en sleeps |
| Límite | Revisión máxima con cambio no desborda ni escribe; mismo par conserva revisión y fechas |
| Fallos | Cero filas, resultado fallido sin excepción, causa conocida/desconocida, rollback secundario, commit incierto y respuesta perdida |
| Durabilidad | Reinicio de aplicación, sesión nueva y otra sesión/equipo recuperan valores; logout no borra la fila |
| UTC | Igualdad entre fecha persistida y fechas PUT/GET con sesión de base UTC−5; sin fracciones no persistidas |
| Diagnóstico | HTTP serializado y logs correlacionados en Production; sanitización antes de truncar y ausencia de datos sensibles |
| Integración | OpenAPI muestra dos operaciones nuevas, enum/nulabilidad/status correctos, URL base sin duplicar /api y contratos existentes estables |
| Migración/DI | FK, tipos, índices, política de borrado, resolución de servicios/lifetimes y reversión que conserva datos |

Para E2E, revisar el inventario local E2E de Tools/e2e-agent y registrar evidencia de la decisión antes de ejecutar recorridos. Preparar la verificación apropiada a este flujo; ejecutar escrituras reales únicamente en el entorno de prueba autorizado. Si el ambiente impide alguna prueba, entregar el bloqueo concreto, la prueba preparada y el resultado parcial; no sustituir integración con un mock ni declarar finalización total.

## DOCUMENTACIÓN TÉCNICA

Aplicar la ruta canónica de los prompts: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`. Concretarla como `Docs/Account/Preferencias/Sidebar/Core/SCRUM-<ID>-preferencias-personales-sidebar/` al disponer del identificador real. No inventar un SCRUM, reutilizar SCRUM-506 ni acumular evidencias en la carpeta de otra implementación.

Enlazar esta exploración y mantener separados contratos, código, pruebas y evidencias propios. Entregar:

- 01-Resumen.md y 02-Cambios-Tecnicos.md.
- 04-Funciones.md: Repo, Tipo, Ruta, Clase/interfaz, Nombre, parámetros/tipos, retorno, descripción, dependencias y errores de funciones realmente implementadas.
- 05-Pruebas.md con comandos, entorno, resultados y límites.
- 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md.
- Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md.
- Migración, estrategia de despliegue/reversión y evidencias sanitizadas con commits y hashes revisados.

Adoptar documentation-local-policy: v1 para la implementación y aplicar [DOC-01 a DOC-08](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): inspeccionar código, declarar fuentes/contexto/exclusiones, usar nodos code_/external_/concept_ con sufijos, resolver símbolos y firmas reales, contrastar inventario con Roslyn y casos de uso con autorización y DTOs efectivos. Configurar documentation-local.json, diagram-contract.json y el enlace local-documentation.json del cambio; ejecutar la validación local, corregir hallazgos y conservar evidencia ligada al sourceDigest. No añadir tareas a CI ni presentar esta validación estructural como certificación completa de comportamiento.

Las cuatro imágenes SVG ausentes del contrato de entrada son dependencias históricas registradas. Los diagramas de implementación deben derivarse del código entregado; no copiar gráficos conceptuales como prueba de símbolos existentes.

En traspasos a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository incluir explícitamente los enlaces ERR, LEG y DOC anteriores, las obligaciones de pruebas HTTP/Production, las rutas de evidencia y los commits revisados: AGENTS del coordinador no se hereda a los satélites.

## ORDEN DE EJECUCIÓN DEL ÚNICO ENCARGO

1. Revisar fuentes actuales, contratos, configuración efectiva y evidencia; cerrar decisiones técnicas pendientes dentro del alcance.
2. Implementar migración/modelo/DTOs, resolución de identidad y persistencia transaccional con sus pruebas.
3. Integrar servicio, controlador, composición modular y OpenAPI.
4. Ejecutar validación integral y resolver fallos; actualizar documentación y revisiones con hashes finales.
5. Entregar el resultado concreto y sus límites. No publicar ni desplegar por inferir autorización del pedido de implementación.

## CRITERIOS DE ACEPTACIÓN

- Existe una sola tabla nueva, con el prefijo aprobado, PK/FK y fechas UTC conforme al diseño.
- GET y PUT funcionan con propietario canónico validado; mismo propietario entre módulos obtiene la misma configuración y otra cuenta no puede consultarla ni modificarla.
- Se cumplen catálogos, DTO estricto, defaults sin escritura, atomicidad, T1–T5, revisión límite, fechas y reconciliación.
- Se preservan contratos existentes y se verifican las dos operaciones nuevas en Swagger Cuenta.Preferencias.
- Errores y logs cumplen ERR-01..ERR-08 con evidencia HTTP en Production y causas preservadas/sanitizadas.
- Métodos afectados cumplen LEG-01..LEG-08 y la documentación local cumple DOC-01..DOC-08 con evidencia vigente.
- Build y pruebas apropiadas pasan; pendientes se declaran como pendientes y no se certifican mediante un PASS textual.

## ENTREGABLE FINAL

Informar cambios por repositorio, rutas y commits reales revisados; migración y reversión; endpoints y ejemplos HTTP capturados; comandos/resultados de pruebas; evidencia de concurrencia, aislamiento, durabilidad, diagnóstico y fechas; revisiones arquitectónicas y documental local. Identificar riesgos o bloqueos pendientes sin inventar verificaciones ejecutadas. Mantener el contrato listo para integrar frontend y distinguir lo implementado de ejemplos futuros. OPSXJ-MANAGED-END:opsxj-prompt-5cf6d1691b82cedd1b1ef18b2a873d33

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-508-prompt-arquitect-nico-preferencias-perso.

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