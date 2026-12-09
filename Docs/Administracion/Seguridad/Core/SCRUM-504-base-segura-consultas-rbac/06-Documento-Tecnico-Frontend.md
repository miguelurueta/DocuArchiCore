# Contrato técnico React — consultas administrativas RBAC

## 1. Alcance y estado real

Este documento define cómo integrar las ocho consultas implementadas en SCRUM-504 con el frontend existente. Incluye controles reutilizables, pantallas, contratos wire, adaptación, autorización, caché, errores y pruebas. **El módulo React RBAC aún no está implementado**: `src/modules/administrador/seguridad/rbac/` es una ubicación propuesta, no una carpeta creada por este backend. El consumidor futuro es SCRUM-507.

La referencia funcional es `docs/Architecture/Administracion/Core/PROMPT-FE-02-ADMINISTRACION-RBAC-PERFILES-USUARIOS-PERMISOS.md` del repositorio React. Ese prompt también incluye comandos futuros de SCRUM-505/506. Aquí se documentan únicamente las ocho lecturas disponibles: no hay APIs publicadas para crear/editar/activar perfiles, asignar/revocar relaciones o buscar un directorio global de personas. No conectar botones a endpoints ficticios.

Contratos detallados y diagramas: [índice de ocho APIs](03-Resumen-Funcional-Apis-Y-Funciones.md), [contrato HTTP](05-Contratos-Api.md). Los 71 pasos E2E del backend no acreditan navegación ni pantallas React.

## 2. Fuentes inspeccionadas y reutilización concreta

Rutas de esta sección relativas a `D:/imagenesda/React/DocuArchiCore.react`. Su procedencia y SHA256 están en `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/evidencias/ampliacion-documentacion-apis-frontend.json`. No se modificó el repositorio React para redactar este contrato.

| Fuente existente | Uso en RBAC | Cuidado de integración |
|---|---|---|
| `src/api/Clienteaxios.ts`, singleton `clienteApi` | GET autenticados y cancelables | Reutiliza `VITE_API_URL`, token vigente y `withCredentials`; no crear otro Axios ni escribir Bearer en componentes. Conserva el rechazo original. |
| `src/api/ApiResponse.ts` y `ApiMeta.ts` | Envelope común | `ApiMeta` declara `total/page/pageSize`; RBAC devuelve `Total/Page/PageSize`. Hace falta adaptación local, no un cast. |
| `src/app/auth/Estado/AutenticacionContext.ts` y `authSessionLifecycle.ts` | Sesión y aislamiento de caché | Reutilizar `session.sessionReady/sessionScope`. La época opaca de autenticación no contiene token ni datos personales; no crear otra. |
| `src/app/auth/Infraestructura/ManejadorJWT.ts` | Token y cierre de sesión | `obtenerClaims()` prioriza el snapshot legacy editable en localStorage; no acredita por sí solo las capacidades ADM nuevas. |
| `src/app/auth/Infraestructura/authClaimsAdapter.ts` | Utilidades existentes de claims | Admite nombres legacy y roles. Para RBAC leer `perm` canónico del token de la sesión, sin conceder por `role`, `scope` o snapshot. |
| `src/app/auth/ProteccionRuta/RutaProtegida.tsx` y `Autorizado.tsx` | Autenticación y presentación | `Autorizado` evalúa `some`: OR, no AND, sobre claims del contexto. No asumir que ya resuelve el requisito canónico nuevo. |
| `src/app/Components/UI/DomainGuard/DomainGuard.tsx` | Fallback de bloqueo | Props reales: `isBlocked`, `fallback`, `children`. Presenta un estado; no autoriza por sí solo. |
| `AppToolbar`, `AppTabs`, `AppButton`, `AppIconActionButton` en `src/app/Components/UI/` | Cabecera, pestañas y acciones de lectura | Reutilizar variantes y labels; acciones de icono con `aria-label`. |
| `AppTable/AppTable.tsx` y `AppTable.types.ts` | Filas tipadas y responsive | `rows`, `columns`, `getRowId`, `loading`, `total`, `paginationMode="server"`. No paginar nuevamente la página recibida. |
| `AppTable/AppTableQueryWrapper.tsx` | Búsqueda, actualizar y paginación | Props `queryState/onQueryChange/total/loading/onRefresh`; opciones actuales 10/25/50/100. |
| `AppTable/hooks/useAppTableQueryState.ts` | Estado controlado de consulta | Su serializador produce `search`, `sortField` y filtros estructurados; no enviarlo directamente al contrato RBAC. |
| `AppModal`, `AppInput`, `AppInputSearch`, `AppInputSelect` | Detalle informativo y filtros | Mantener foco, labels y estilos compartidos; no introducir otra librería visual. |
| `src/shared/api/appResponseError.ts` y `appResponseDiagnostic.ts` | Mensaje funcional y diagnóstico seguro | Reutilizar extracción de UserMessage/código/correlación; no imprimir excepción ni payload completo. |
| `src/shared/hooks/useAxiosErrorNotifier.ts`, `useAppErrorNotifier.ts` | Notificación de fallos | Un único propietario del aviso por intento, sin toast duplicado entre service, hook y contenedor. |
| `src/app/routes/routes.tsx`, `src/modules/dashboard/components/DashboardLayout` | Navegación y providers | Conservar Router, QueryClient, autenticación, Sidebar y Navbar existentes. |

La maqueta en `docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-maqueta-frontend-rbac/` es una referencia de interacción, no código conectado. No copiar su menú ficticio al Dashboard ni instalar dependencias nuevas por preferencia.

## 3. Pantallas y composición de solicitudes

Rutas **propuestas** bajo DashboardLayout. La implementación frontend debe registrarlas y conciliarlas con el menú/UrlNode real; SCRUM-504 no crea esas rutas React ni aprovisiona entradas nuevas de navegación.

| Ruta propuesta | Consultas y comportamiento |
|---|---|
| `/dashboard/administrador/seguridad/rbac/perfiles` | R01 directorio; seleccionar por Codigo → R02 ficha; pestañas R04 Permisos/R05 Usuarios. Actividad usa R16 con PerfilCodigo y guard independiente. |
| `/dashboard/administrador/seguridad/rbac/usuarios` | Selección de persona mediante un mecanismo existente; R06 perfiles y R07 acceso efectivo. No inventar una novena API de directorio. |
| `/dashboard/administrador/seguridad/rbac/permisos` | R03 catálogo de lectura por módulo/estado/texto. |
| `/dashboard/administrador/seguridad/rbac/auditoria` | R16 con filtros y detalle obtenido de la fila. No existe `GET /auditoria/{id}`. |

La raíz RBAC redirige a una vista autorizada: perfiles si puede consultar, auditoría si solo puede auditar, bloqueo en otro caso. Un guard padre que exija siempre consulta general impediría incorrectamente auditoría a un actor autorizado solo para R16.

Recorrido de perfiles: sesión/capacidad → R01 página 1 → selección por Codigo → R02 cabecera → cargar únicamente la pestaña activa. Cada pestaña conserva filtros y página propios. Cambiar de perfil cancela solicitudes anteriores y limpia detalle ajeno; no mostrar A bajo la cabecera B. Un 404 retira selección y ofrece volver al directorio; un 503 conserva contexto para reconsulta.

Recorrido de personas: mientras no exista un usuarioId positivo válido, R06/R07 permanecen deshabilitadas. R06 permite varios perfiles; R07 es la proyección autoritativa del acceso efectivo y de todos sus orígenes. No reconstruirlo descargando la primera página de R06/R04. El usuario consultado nunca sustituye al operador autenticado.

## 4. Matriz de autorización de UI

| Acción | Capacidad canónica | Sin capacidad |
|---|---|---|
| R01–R07: directorios, detalle, relaciones y acceso efectivo | `ADM_RBAC_CONSULTAR` | Bloquear ruta/sección, no iniciar query ni mostrar caché protegida. |
| R16: auditoría o actividad del perfil | `ADM_RBAC_AUDITORIA_CONSULTAR` | No consultar R16; explicar la pestaña no disponible. No exigir adicionalmente consulta general. |
| Entrada al menú Administrador | Depende además de menú real y `ADM_MENU_VER` | No insertar entradas ficticias ni conceder esa capacidad desde React. |
| Crear/editar/asignar/revocar/activar/desactivar | Fuera de estas ocho consultas | No habilitar un comando hasta contar con su API y contrato aceptados. |

La entrega React debe resolver `perm` canónico dentro de un guard/adaptador acotado: obtener el token actual de ManejadorJWT y leer el campo string o lista de strings mediante el decoder existente. Decodificar sirve para presentación; **no verifica la firma ni sustituye al servidor**. No combinar permisos por nombres de perfil, roles, scope o snapshot editable para conceder acceso RBAC. Conservar compatibilidad de los módulos históricos y probarla.

Backend exige claims escalares coherentes `usuarioid/uid/emp/mod/modName/defaulalias`, sin `pur`, y ámbito acreditado. React no fabrica esos claims ni envía actor/alias/tenant en body/query como autoridad. Un JWT previo puede conservar un permiso revocado; su 403 de autoridad vigente prevalece sobre cualquier dato local.

## 5. Contrato wire y adaptación

PropertyNamingPolicy=null: envelope `success/message/data/meta/errors` en minúscula; DTO/meta en PascalCase. `errors` puede ser null en éxito. Listas devuelven arreglo; R02 un objeto; fallos data=null. No convertir una incompatibilidad de payload en lista vacía exitosa. La revisión concreta de columnas y datos de la maqueta está en [compatibilidad con AppTable](12-Compatibilidad-Maqueta-AppTable.md): el control es reutilizable, pero la maqueta no se conecta sin adaptaciones y decisiones sobre datos faltantes.

```ts
// Diseño de tipos/adaptadores futuros; no archivos productivos ya creados.
type RbacMetaWire = {
  Total: number; Page: number; PageSize: number;
  Status: string | null; RequestId: string | null;
  Metadata?: Record<string, unknown> | null;
};
type RbacErrorWire = {
  Code?: string | null; UserMessage?: string | null;
  Message?: string | null; Type?: string | null;
};
type RbacEnvelopeWire<T> = {
  success: boolean; message: string; data: T | null;
  meta: RbacMetaWire | null; errors: RbacErrorWire[] | null;
};
type PaginaRbac<T> = {
  items: T[]; total: number; page: number; pageSize: number; requestId: string;
};
```

Service recibe `response.data` como unknown; el adaptador valida runtime el envelope y la proyección, y después transforma Total/Page/PageSize al modelo UI. `as ApiResponse<T>` no cambia el casing ni valida datos. R02 se adapta a perfil + requestId; no forzar un objeto de detalle a arreglo. `meta.Total` se conserva incluso si una página fuera de rango trae `[]` con Total positivo.

| DTO wire | Campos reales | Uso y clave estable |
|---|---|---|
| `RbacPerfilDto` | Id, Codigo, Nombre, Descripcion, Activo, CreadoEn, CreadoPor, ActualizadoEn, ActualizadoPor | Directorio/ficha; key Id, navegar por Codigo. Descripción y metadatos nullable no se inventan. |
| `RbacPermisoDto` | Id, Codigo, Nombre, Descripcion, Modulo, Activo | Catálogo; key Id; no presume delegabilidad. |
| `RbacPerfilPermisoDto` | PerfilCodigo, PerfilActivo, Permiso: RbacPermisoDto, RelacionActiva, AsignadoEn, AsignadoPor | R04; tres estados separados; key PerfilCodigo:Permiso.Id. |
| `RbacMiembroDto` | UsuarioId, Login, UsuarioActivo, PerfilCodigo, PerfilActivo, RelacionActiva, AsignadoEn, AsignadoPor, RevocadoEn, RevocadoPor | R05; key PerfilCodigo:UsuarioId; no email/documento/nombre completo. |
| `RbacUsuarioPerfilDto` | UsuarioId, UsuarioActivo, Perfil: RbacPerfilDto, RelacionActiva, AsignadoEn, AsignadoPor, RevocadoEn, RevocadoPor | R06; key UsuarioId:Perfil.Id; perfiles y relación pueden estar inactivos por separado. |
| `RbacPermisoEfectivoDto` | Codigo, PerfilesOrigen: string[] | R07; key Codigo por usuario; una fila por permiso y todos sus orígenes. No trae Nombre, Id ni token. |
| `RbacEventoDto` | Origen, Id, Familia, Operacion, PerfilCodigo, PermisoCodigo, DestinatarioId, ActorId, EstadoAnterior, EstadoActual, CambioAplicado, FechaUtc, CorrelacionEvento | R16; key Origen:Id; permiso/destinatario nullable; sin motivo privado, key, huella o resultado interno. |

IDs uint positivos caben en JS. El Id de evento es ulong: rechazar números no enteros seguros; soportar IDs mayores que Number.MAX_SAFE_INTEGER requiere acordar transporte sin pérdida con backend antes de usarlos. No hacer BigInt después del redondeo de JSON.parse ni afirmar que el contrato actual devuelve string.

FechaUtc del evento es UTC; indicar zona en UI y convertir límites enviados a UTC explícito. Fechas históricas de asignación/creación no acreditan UTC por sí solas: no agregar Z para inventar zona. Distinguir el label de CorrelacionEvento histórica del RequestId de la petición actual.

## 6. Filtros, parámetros y paginación

| Estado/control UI | Query HTTP | Regla |
|---|---|---|
| queryState.page | Page | Base 1; reset a 1 al cambiar búsqueda, entidad, estado o módulo. |
| queryState.pageSize | PageSize | 1..100; opciones existentes 10/25/50/100. |
| queryState.search | Buscar | Máximo 120; omitir vacío. Texto literal, no comodines %/_. |
| Todos/activo/inactivo | Activo | Todos=omitir; preservar false, no filtrarlo por truthiness. |
| Estado del vínculo | RelacionActiva | Solo R04/R05/R06; independiente de entidad. |
| Módulo | Modulo | Máximo 80; solo R03/R04/R07. |
| Procedencia/familia/perfil/actor/destinatario/fechas | Origen/Familia/PerfilCodigo/ActorId/DestinatarioId/DesdeUtc/HastaUtc | Solo R16; intervalo [DesdeUtc,HastaUtc), inicio menor que fin. |
| sortField/sortDir/searchType/structuredFilters | No enviar | Orden fijo y filtros cerrados; no llamar al endpoint de tablas dinámicas por usar AppTable. |

| API | Semántica particular |
|---|---|
| R01 | Activo=estado del perfil. |
| R02 | Page=1; no Activo ni Buscar; perfilCodigo como segmento escapado. |
| R03/R04 | Activo=estado del permiso; en R04 RelacionActiva=estado del vínculo. |
| R05 | Activo=persona, no perfil; RelacionActiva=membresía. |
| R06 | Activo=perfil; UsuarioActivo y RelacionActiva se muestran aparte. |
| R07 | Solo vías activas conceden acceso; Activo=false devuelve vacío; sin RelacionActiva. |
| R16 | Activo filtra CambioAplicado: label UI «Hubo cambio». No inventar parámetro CambioAplicado. |

No pasar serializedQueryState directamente a Axios: search no es Buscar y su filtro estructurado no está implementado aquí. Usar una lista permitida por ruta; los campos reconocidos pero incompatibles producen 400, pero no asumir que MVC rechaza cualquier nombre desconocido. Axios serializa query params; codificar segmentos de ruta.

AppTableQueryWrapper.total recibe el total filtrado del servidor; AppTable muestra únicamente las filas de la página con paginationMode=server. Ese modo no deshabilita los defaults sortable=true/filter=true: las columnas RBAC deben fijar sortable=false/filter=false mientras no exista orden/filtro global compatible. No aplicar otra paginación, quick filter local u orden local que parezca global. La exportación de la página no puede presentarse como exportación del catálogo completo. Si una página queda vacía con Total positivo, corregir a una página válida y reconsultar como máximo una vez, sin bucles.

## 7. Responsabilidades y funciones propuestas

Ubicación futura: `src/modules/administrador/seguridad/rbac/`: pages para cuatro pantallas; components de tablas/pestañas/ficha; hooks de lectura y capacidades; services HTTP; adapters wire/filtros; types de DTO, modelo de página, props y errores. React Query es dueño de datos remotos; el contenedor de selección/filtros; los componentes presentan props y emiten eventos. No duplicar colecciones remotas en otro estado global ni crear un repository frontend genérico.

Funciones **a implementar en React**, no creadas por SCRUM-504:

| Función | Entrada | Retorno adaptado / objetivo |
|---|---|---|
| consultarCatalogoPerfilesRbac | filtros R01, AbortSignal | PaginaRbac de perfiles para directorio. |
| consultarDetallePerfilRbac | perfilCodigo, AbortSignal | Perfil + requestId para cabecera. |
| consultarCatalogoPermisosRbac | filtros R03, AbortSignal | PaginaRbac de permisos por módulo/estado. |
| consultarPermisosAsignadosAlPerfilRbac | perfilCodigo, filtros R04, AbortSignal | Permisos con estados de perfil/permiso/enlace. |
| consultarUsuariosVinculadosAlPerfilRbac | perfilCodigo, filtros R05, AbortSignal | Miembros y estado de asignación. |
| consultarPerfilesAsignadosAlUsuarioRbac | usuarioId, filtros R06, AbortSignal | Todas las asignaciones del destinatario. |
| consultarPermisosEfectivosUsuarioRbac | usuarioId, filtros R07, AbortSignal | Unión efectiva y orígenes completos. |
| consultarEventosAuditoriaRbac | filtros R16, AbortSignal | Eventos públicos de auditoría. |
| adaptarPaginaConsultaRbac | unknown, validador DTO | Página tipada o error con causa conservada; sin vacíos fabricados. |
| construirParametrosConsultaRbac | tipo API, estado de tabla, filtros de dominio | Parámetros permitidos por ruta, preservando false. |
| obtenerCapacidadesCanonicasRbacSesion | sesión/token de infraestructura existente | puedeConsultar/puedeAuditar desde perm canónico. |

Ocho hooks propuestos: usePerfilesRbac, useDetallePerfilRbac, useCatalogoPermisosRbac, usePermisosPerfilRbac, useUsuariosPerfilRbac, usePerfilesUsuarioRbac, usePermisosEfectivosUsuarioRbac y useAuditoriaRbac. Cada uno recibe recurso/filtros y sesión/capacidad, habilita su query cuando corresponde y entrega el estado al contenedor. Componentes sin fetch/Axios directo.

## 8. Caché, sesión y concurrencia

Ejemplo de key: `['administracion','rbac',sessionScope,'perfil-permisos',perfilCodigo,filtrosNormalizados]`. Incorporar el ámbito autenticado necesario si puede cambiar durante navegación; nunca JWT ni DSN en la key. No aceptar alias desde formulario/query string como autoridad.

- enabled requiere sesión preparada/vigente, capacidad y recurso válido. No iniciar R06/R07 sin usuario ni R16 por abrir una pestaña no autorizada.
- Pasar AbortSignal de la query a clienteApi.get con signal/params. Cancelación no genera toast ni sobrescribe el detalle de una selección posterior.
- Cambiar sessionScope, logout o ámbito cancela y retira las queries/datos anteriores antes de mostrar otra identidad. Reutilizar authSessionLifecycle, no otro QueryClient/proveedor.
- Inicialmente retry=false en queries RBAC; 401/403/404 no se reintentan. «Actualizar» ofrece reconsulta GET explícita. No cambiar defaults de otros consumidores.
- Conservar datos previos solo del mismo recurso/ámbito e indicar actualización. No mostrar A como placeholder del detalle B.
- Un 403 tras revocación retira el recurso protegido del caché aunque el JWT previo conserve el claim. R07 nunca actualiza el token del operador.

No hay invalidaciones de mutations en esta entrega de lectura. Los futuros comandos 505/506 invalidarán ámbito y entidades afectadas solo tras confirmación real; no recargar todo el Dashboard ni hacer window.location.reload().

## 9. Estados y tratamiento de errores

| Estado | Presentación / acción | Datos |
|---|---|---|
| Sin sesión preparada o sin selección | Guard/instrucción contextual; no spinner infinito | Query deshabilitada. |
| Carga inicial | Skeleton y texto accesible | Sin filas/contadores ficticios. |
| 200 con datos | Ficha/tabla con total y estados textuales | DTO validado, keys estables. |
| 200 sin coincidencias | «No hay resultados para estos filtros» y limpiar filtros | Solo después de éxito real; distinto de fallo de dependencia. |
| Refetch del mismo recurso | Indicador de actualización | Mantener selección válida sin mezclar recursos. |
| 400 RBAC_SOLICITUD_INVALIDA | Corregir filtros/rango/código | Conservar filtros, no simular vacío exitoso. |
| 401 RBAC_NO_AUTENTICADO | Ciclo de sesión existente y retorno seguro | Cancelar/retirar caché de sesión. |
| 403 RBAC_OPERACION_NO_AUTORIZADA | Bloqueo y explicación de autoridad vigente | Retirar dato protegido aunque siga en caché/JWT. |
| 404 RBAC_RECURSO_NO_ENCONTRADO | Volver a selección/directorio | No confundir con relación vacía. |
| 503 dependencia/ámbito o 500 fallo | Mensaje controlado, correlación, reintentar lectura | No simular catálogo vacío ni conceder por indisponibilidad. |
| 503 RBAC_RESULTADO_INCIERTO | Mensaje y referencia de soporte | En un GET no afirmar «cambio aplicado»; conciliación de comandos es otro flujo. |
| Abort o respuesta obsoleta | Sin error funcional | No actualizar contexto/caché de otra selección. |

Preservar errors[].Code; mostrar UserMessage mediante utilidades comunes y ofrecer copiar meta.RequestId. El panel de soporte puede presentar Metadata.Stage/Operation/TechnicalCode/TechnicalDetail controlados, incluso en Production. No imprimir SQL, stack, token, connection string, motivo privado o payload completo. message es un código público estable, no el mensaje humano que deba inventar la UI.

Comprobar success además del HTTP; preservar causa y payload de un rechazo Axios sin serializarlos indiscriminadamente. Elegir un único hook/contenedor dueño de la notificación. El interceptor existente conserva el rechazo y registra según su política; no exigir Console en Production para ofrecer diagnóstico visible y copiable en pantalla/Network.

## 10. Accesibilidad y responsive

Separar estados de perfil, permiso y relación con etiquetas, no solo color. En R07 mostrar todos los perfiles de origen y en auditoría distinguir procedencia y las dos correlaciones. No mostrar booleanos true/false como lenguaje de negocio.

En móvil, AppTable usa tarjetas y acciones client_event/onActionTriggered; no suponer que cualquier cellRenderer de escritorio se convierte en acción de tarjeta. El renderer de tarjetas calcula su key desde row.id y no usa getRowId como el grid. El adaptador debe aportar id:string estable para cada fila y configurar getRowId con ese mismo valor, siguiendo las claves de la sección 5; nunca el índice de página.

Labels asociados, foco visible, teclado, aria-busy y anuncios de carga/error. AppModal informativo contiene foco, admite Escape cuando corresponda y devuelve foco al origen. Un solo botón/handler de actualizar por intención. Probar 320/390/768/1024/1440 px, altura reducida y zoom: filtros reacomodados, pestañas operables y códigos largos sin recortes. CSS Modules acotados; sin cambios globales de AppTabs/AppTable/AppModal.

## 11. Pruebas exigidas a la futura entrega React

Son **criterios pendientes de SCRUM-507**, no pruebas ejecutadas por escribir esta documentación.

| Nivel | Casos mínimos |
|---|---|
| Unitarias de adaptadores | PascalCase meta/DTO; errors=null en éxito; success=false; payload inválido; R02 objeto; nullables/fechas; evento fuera de rango entero seguro rechazado. |
| Unitarias de filtros | Ocho listas permitidas; Page base 1; límites; false preservado; R05 Activo=persona; R16 Activo=CambioAplicado; sin searchType/sort/filtros estructurados. |
| Unitarias de capacidades | perm canónico; role/storage no concede; auditoría sin consulta general; sesión inválida; R07 no eleva actor. |
| Hooks/integración HTTP | Path codificado, parámetros y signal; Total real con página vacía; cambio A→B; query deshabilitada; 400/401/403/404/503 con diagnóstico preservado. |
| Controles | AppTable/wrapper sin doble paginación; reset por filtro; keys estables; tres estados; orígenes completos y key Origen:Id. |
| Sesión/caché | Dos usuarios/épocas no comparten filas; logout retira datos; revocación con JWT previo limpia sección; refresh no revive capacidad. |
| E2E navegador | Tres perfiles; menú real y URL directa; ocho recorridos; consulta sin auditoría y auditoría sin consulta; vacío vs dependencia; teclado/foco/móvil. |
| Diagnóstico/compatibilidad | Un aviso por intento; código/correlación en Production; sin datos privados; login, menú y otras tablas mantienen comportamiento. |

La evidencia disponible de backend está en [ejecución real](11-Ejecucion-E2E-Real.md). Para aceptar React hacen falta la implementación y sus pruebas/navegación real; una maqueta, compilación o este contrato no las sustituyen.

## Ampliación backend vigente

El contrato incorpora dos GET, agregados, nombres de efectivos e identidad exacta de auditoría según [13-Ampliacion-Consultas-Backend.md](13-Ampliacion-Consultas-Backend.md). La documentación de controles anterior es contexto de integración; no autoriza modificar React.
