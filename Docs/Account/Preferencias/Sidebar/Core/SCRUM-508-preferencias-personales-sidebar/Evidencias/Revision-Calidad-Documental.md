# Revisión de calidad documental — SCRUM-508

Revisor: Codex. Fecha UTC: 2026-12-14T16:44:36.264Z. SourceDigest: c61f60cc52a519b0f51922993c8df09cb370d5eeeb5c75ce7121ba37db75593b.

Se contrastaron los siete métodos de FronteraHttpPreferenciaSidebar, callbacks MVC por ServiceFilter, llamadas directas del controlador, cortocircuitos y composición condicional del error. Se revisaron clases con 61 miembros, 10 imágenes y controles del visor. Identidad y operaciones Dapper permanecen resumidas con el alcance declarado en 00-Radiografia-Por-Api.md. La evidencia E2E corresponde a la ejecución real del 14-12-2026 a las 13:39 UTC, no a esta revisión documental.

GET /api/account/me/preferencias/sidebar: acción, frontera, servicio y persistencia revisados con firmas reales. Los rechazos previos omiten la acción, el servicio devuelve errores controlados y OnExceptionAsync solo aparece para excepciones no controladas de su ámbito, sin serializar dentro del controlador.

GET /api/account/me/preferencias/sidebar: FronteraHttpPreferenciaSidebar conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PreferenciaSidebarController conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PreferenciaSidebarService conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PropietarioSidebarService conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PreferenciaSidebarRepository conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PreferenciaSidebarErrorResponseFactory conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

GET /api/account/me/preferencias/sidebar: PreferenciaSidebarErrorCatalog conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: acción, frontera, servicio y persistencia revisados con firmas reales. Los rechazos previos omiten la acción, el servicio devuelve errores controlados y OnExceptionAsync solo aparece para excepciones no controladas de su ámbito, sin serializar dentro del controlador.

PUT /api/account/me/preferencias/sidebar: FronteraHttpPreferenciaSidebar conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: GuardarPreferenciaSidebarSolicitudConvertidor conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PreferenciaSidebarController conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PreferenciaSidebarService conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PropietarioSidebarService conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PreferenciaSidebarRepository conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PreferenciaSidebarErrorResponseFactory conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

PUT /api/account/me/preferencias/sidebar: PreferenciaSidebarErrorCatalog conserva las llamadas vinculadas a sus firmas. Se distingue la invocación del framework, la llamada directa y las ramas alternativas según el recorrido principal y su detalle de helpers.

Las imágenes y el visor conservan la revisión registrada en Diagramas/renderizado.json y Diagramas/validacion-y-archivos.json. Los hashes vigentes figuran en qualityReview.visualReview. No se confunde validación estructural con fidelidad completa del comportamiento ni se presenta una nueva ejecución E2E.
