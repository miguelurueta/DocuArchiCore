# Exploración de implementación RBAC desde BE-04

Estado: exploración de fuentes locales y propuesta técnica, realizada antes de implementar. Punto de partida: [PROMPT BE-04](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md). No es una certificación de despliegue, de esquema real ni de comportamiento HTTP. SCRUM pendiente de asignación. [Contexto vigente acotado](CONTEXTO-MULTIREPO-RBAC.md), [evidencia e inventario](evidencias/exploracion-rbac.json) y [plan de prompts](PLAN-DE-PROMPTS.md).

## 1. Resultado y alcance

La investigación inicial de el cierre de contratos del prompt 01 se realiza aquí. No se pospone a otra implementación una búsqueda genérica de qué existe. Quedan identificados componentes reutilizables, contratos existentes, brechas, propuestas de decisión y comprobaciones concretas pendientes.

Se inspeccionaron los hosts DocuArchiCore y DocuArchi.Api; las áreas RBAC, autenticación, menú, datos, diagnóstico, DTOs/modelos y pruebas focales de los repos hermanos; el asistente local; SQL base/bootstrap/auditoría; consumidores React en dos checkouts y tooling E2E. Las fuentes y commits efectivos se registran por archivo con SHA256. No se leyeron valores de configuración privada, tokens, credenciales o datos de personas.

Exclusiones: bases reales, servidor iniciado/Swagger desplegado, ejecución de login, DML, build de la solución y E2E vivo. Los resultados de tests históricos se describen como antecedentes, no como ejecuciones de esta exploración. El inventario es textual/manualmente contrastado; no es extracción Roslyn ni certificación de todos los símbolos de los repositorios.

**Conclusión:** existe una base de lectura/emisión/menú reutilizable. No se encontraron las fronteras HTTP administrativas R01..R16 en los controladores inspeccionados. El BE-04 existente diseña únicamente permiso–perfil y excluye expresamente usuario–perfil y creación de perfiles. Su ampliación requiere contratos complementarios, no interpretar esas exclusiones como APIs ya construidas.

## 2. Qué existe y cómo se reutiliza

Rutas observadas en atributos de controladores locales, no consultadas contra un servidor:

| Superficie | Contrato/función observada | Decisión |
|---|---|---|
| `POST /api/accout/ValidaUserAplicacion` | Login por `AutenticacionApplicationService.ValidarLogin(LoginRequestDTO)`; genera datos de sesión/permisos y token mediante componentes existentes. La grafía `accout` es la del código. | Conservar. No crear login RBAC ni cambiar la ruta para corregir su nombre dentro de esta ampliación. |
| `POST /api/accout/VerificarSegundoFactor` | Flujo de segundo factor y emisión delegada a `TokenIssuer`/`TokenService`. | Conservar y cubrir con regresión cuando se use ese flujo de aceptación. No inferir que cada camino reconstruye exactamente los mismos permisos sin probarlo. |
| `POST /api/Menu/inicioMenu` | `MenuController` delega en `MenuL`; mantiene `AppResponses<List<RaMenuPrincipalDto>>`. | Consumidor existente. No sustituirlo por un menú administrativo nuevo. |
| `POST /api/seguridad/TestUserClaim` | Diagnóstico con `ValidationToken` propio y exportación opcional; no usa el contrato propuesto de administración. | No reutilizarlo como API productiva de catálogo o permisos efectivos. No transportar su secret/body ni su manejo de excepciones a las APIs nuevas. |
| GET `.../permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos` y `.../usuarios/{idUsuario}/permisos` | Permisos del visor PDF ligados a una implementación. | Dominio diferente. No equivalen a permisos efectivos de `adm_*`. |
| `POST /api/PlantillaRadicado/solicitaAutoCompleteDestinatarioRestriccion` | Autocomplete de destinatarios con restricciones de Radicación, identidad/alias desde claims, proyección propia y límite 10. | No es directorio administrativo general; no ampliar sus permisos o quitar restricciones para seleccionar miembros RBAC. |
| `/local/perfiles/consultas`, `/local/perfiles/catalogo`, `/local/perfiles/planes` y paquetes | HTTP local PowerShell: lectura, plan y archivos SQL. Sesión propia local, configuración de conexiones y aplicación manual externa. | Antecedente de reglas/fixtures. No trasladar esos mecanismos de sesión, conexión o SQL al backend productivo. |

La resolución `IRbacPermissionRepository`/`IRbacPermissionService` contiene métodos internos, no endpoints administrativos. La ruta API se debe construir aunque se reutilice la semántica de esos métodos.

## 3. Recorrido efectivo de permisos y consumidor

### 3.1 Emisión

`AutenticacionApplicationService.ValidarLogin` usa `InicioSesionL.InicioSesion` y `TokenService.CrearToken`. El inicio de sesión resuelve el módulo; en Gestión llama `InicioModuloGestorL.IniciaModuloGestorToken`, que llama `PermissionClaimsOrchestrator.BuildAsync` con el ID de `remit_dest_interno` y alias de Gestión. Este orquestador añade los claims de `AdministracionClaimsProvider.BuildAsync` sin quitar los legacy.

El proveedor administrativo obtiene los permisos efectivos, conserva códigos con prefijo **ordinal** `ADM_`, deduplica y construye claims `perm`. Ante fuente indisponible o excepción devuelve colección vacía administrativa. Ese comportamiento permite mantener el login legacy y falla sin conceder permisos administrativos.

`TokenService.CrearToken` emite `usuarioid`, `uid`, alias `defaulalias`, empresa/módulo y cada permiso de `usuario.permisos`. No emite una autorización administrativa especial por nombre de perfil. `CurrentUserService` resuelve identidad desde `usuarioid`/`uid`/NameIdentifier y compara permisos sin distinguir mayúsculas. `PermissionCatalogRegistry` enumera GD/WF/WFD/RA; `AuthorizationExtensions` crea políticas desde ese catálogo. **La emisión dinámica y el registro de políticas son responsabilidades diferentes.**

El token también transporta IDs legacy diferenciados (Workflow, Radicación y DA). El contrato administrativo debe resolver específicamente identidad de Gestión; no tratar cualquier ID de otro módulo como `id_Remit_Dest_Int`. `RefreshTokenService.cs` declara interfaz pero contiene la clase de ejemplo comentada: su presencia no acredita renovación automática que reconstruya permisos vigentes. La aceptación debe usar un nuevo login real o un mecanismo de renovación efectivamente verificado.

El inicio Workflow inspeccionado llama la variante síncrona `Build`, que no añade el proveedor administrativo. No generalizar cobertura ADM a cualquier módulo de login. La implementación deberá usar un login de Gestión válido para su aceptación o justificar expresamente una extensión de otro flujo.

### 3.2 Lectura efectiva

`RbacPermissionRepository.ResolveEffectivePermissionsAsync` consulta asignaciones activas del usuario, perfiles activos, relaciones permiso–perfil activas y permisos activos, y calcula su unión en memoria. Usa hasta cuatro consultas; tres leen conjuntos activos más amplios que el usuario. No conserva el origen de cada permiso en el DTO final ni verifica ahí `Estado_Usuario` de la persona.

`EffectivePermissionDto` solo tiene `Code`; `EffectivePermissionsResolutionDto` solo `SourceAvailable` y `Permissions`. No contienen paginación, metadatos completos, miembros, procedencia o causa técnica detallada. R07 necesita una proyección de origen nueva y consultas acotadas; R01..R06 no se obtienen exponiendo directamente estos DTOs internos.

### 3.3 Menú y React

`MenuL.ApplyDeclarativeMenuPermissionsAsync` carga requisitos en lote, aplica OR por nodo y poda contenedores administrativos vacíos conservando ancestros cuando queda un hijo visible. Ante fuente no disponible oculta nodos administrativos. Se mantiene el filtrado legacy del resto del menú. La visibilidad sigue sin autorizar una operación API.

Se encontraron dos checkouts React distintos; ninguno contiene `src/modules/administrador` ni llamadas a las rutas RBAC candidatas en los archivos TS/TSX inspeccionados. Ambos consumen login y `/api/Menu/inicioMenu`. En el checkout usado por las pruebas locales, `authClaimsAdapter` adapta claims, `Autorizado` controla presentación y `buildMenuTree` conserva estructura/visibilidad del menú. Esas funciones son reutilizables; no constituyen una pantalla de administración de perfiles.

No se crea frontend dentro de BE-04. Los contratos de API deben permitir esa futura pantalla sin aceptar permisos, actor o alias del navegador como autoridad.

```mermaid
flowchart LR
  external_persona["Persona [external]"] --> code_login["AutenticacionApplicationService.ValidarLogin [code]"]
  code_login --> code_sesion["InicioSesionL.InicioSesion [code]"]
  code_sesion --> code_inicio["InicioModuloGestorL.IniciaModuloGestorToken [code]"]
  code_inicio --> code_orquestador["PermissionClaimsOrchestrator.BuildAsync [code]"]
  code_orquestador --> code_proveedor["AdministracionClaimsProvider.BuildAsync [code]"]
  code_proveedor --> code_lector["RbacPermissionRepository.ResolveEffectivePermissionsAsync [code]"]
  code_login --> code_token["TokenService.CrearToken [code]"]
  code_token --> concept_jwt["JWT con perm [concept]"]
  concept_jwt --> code_menu["MenuController.ServiceSolicitaEstructuraMenuPrincipal [code]"]
  code_menu --> code_menu_servicio["MenuL.InicioMenuPrincipal [code]"]
```

Vista manual de responsabilidades existentes; no es una traza ejecutada de un login ni sustituye la secuencia técnica exigida al implementar cada endpoint.

## 4. Datos y límites físicos observados

El SQL base declara InnoDB y latin1. Es una definición versionada, no el inventario de una base actual. Tipos/índices/FK/charset/motores deben contrastarse con el destino durante el provisionamiento manual.

| Tabla | Identidad/columnas relevantes | Consecuencia para el contrato |
|---|---|---|
| `adm_perfil` | ID unsigned, código único varchar(80), nombre(120), descripción nullable(250), activo, creación/actualización. | Crear vacío; editar metadatos por separado de estado y concesiones; código inmutable. No existe versión monotónica. |
| `adm_permiso` | ID unsigned, código único(120), nombre(160), descripción(250), módulo(80), activo/auditoría. | Consulta de catálogo existente; no alta de códigos desde las APIs propuestas. |
| `adm_usuario_perfil` | PK `(id_Remit_Dest_Int,id_perfil)`, activo, asignado_en/por, revocado_en/por, motivo(250). | Un usuario puede tener varios perfiles; no hay columna de perfil único ni DELETE para revocar. |
| `adm_perfil_permiso` | PK `(id_perfil,id_permiso)`, activo, asignado_en/por. | No tiene revocado_en/por ni motivo: no escribir campos imaginarios ni reemplazar asignado_por por el revocador. |
| `adm_menu_permiso` | PK menú/permiso, activo, creado_en/por. | Consumidor indirecto; sin DML desde gestión de perfiles/personas. |
| `ra_menu_principal` | Fuente del árbol existente; identidad y jerarquía propias. | No crear rutas/pantallas ni cambiar el árbol como efecto de asignar un perfil. |
| `remit_dest_interno` | Identidad de Gestión ya existente. Los lectores/modelos incluyen más datos que los necesarios para administración. | Resolver personas existentes; proyectar campos mínimos, sin duplicar usuarios ni exponer estructuras completas. |
| `adm_rbac_evento` propuesta BE-04 | id_perfil, **id_permiso y permiso_codigo NOT NULL**, actor, operación, estados, motivo, key/huella, correlación y fecha. | Sirve al alcance permiso–perfil, no directamente a creación de perfiles/usuario–perfil. Unique de key protege solo esa tabla. |

Los modelos `AdmPerfil` y `AdmPermiso` actuales son mínimos: no describen todo el esquema ni todas las relaciones/auditorías requeridas. Incorporar modelos/DTOs necesarios en sus áreas existentes, sin asumir que ya hay modelos completos porque exista el nombre de la tabla.

Hay diferencia entre IDs unsigned de DB y varios servicios de identidad que usan `int`. Evitar conversiones implícitas/desbordamientos y fijar el rango HTTP compatible o una adaptación explícita, con pruebas de borde. Códigos nuevos canónicos uppercase; la collation de DB puede comparar sin distinguir mayúsculas mientras el emisor filtra ordinalmente `ADM_`: rechazar variantes ambiguas, sin renombrar masivamente registros históricos.

### Máquina de estados de una relación

```mermaid
stateDiagram-v2
  [*] --> Ausente
  Ausente --> Activa: asignar con expectativa ausente
  Activa --> Inactiva: revocar con expectativa activo
  Inactiva --> Activa: reactivar con expectativa inactivo
  Activa --> Activa: asignar con expectativa activo, sin cambio
  Inactiva --> Inactiva: revocar con expectativa inactivo, sin cambio
  Ausente --> Ausente: revocar con expectativa ausente, sin crear fila
```

Estados conceptuales propuestos para las dos familias; el estado del enlace debe diferenciarse del estado del perfil, permiso o usuario. El contrato de no-op/replay debe conservar el evento exitoso cuando corresponda. No se describe una implementación ya existente.

## 5. Infraestructura reutilizable y brechas de diagnóstico

| Símbolo real | Firma/retorno observado | Uso y límite |
|---|---|---|
| `IDbConnectionFactory.GetOpenConnectionAsync` | `string? dbAlias = null` -> `Task<IDbConnection>` | Alias aprobado; abre conexión. Un alias vacío puede caer en el predeterminado: la frontera RBAC debe validarlo antes. |
| `IDbConnectionFactory.GetAvailableAliases` | Sin parámetros -> `IEnumerable<string>` | Lista de alias configurados; no demuestra aislamiento entre organizaciones. |
| `IDapperCrudEngine.GetAllBeginTransAsync<T>` | `QueryOptions _Option, IDbConnection conn, IDbTransaction trans, bool OptionForUpdate` -> `Task<QueryResult<T>>` | Lectura usando recursos prestados; admite FOR UPDATE. No abrir otra conexión mediante GetAllAsync para decidir dentro de la transacción. |
| `IDapperCrudTransactionalEngine.InsertExactBeginTransV2Async` | `QueryOptions option, IDbConnection connection, IDbTransaction transaction, CancellationToken cancellationToken` -> `Task<QueryResult<int>>` | Inserción parametrizada sin identidad; devuelve filas afectadas. |
| `IDapperCrudTransactionalEngine.InsertLongBeginTransV2Async` | Mismos parámetros -> `Task<QueryResult<long>>` | Inserción con identidad; útil para perfil/evento. Verificar alias/proveedor/validaciones reales. |
| `IDapperCrudTransactionalEngine.UpdateExactBeginTransV2Async` | Mismos parámetros -> `Task<QueryResult<bool>>` | Filtros obligatorios, UpdateValues y nulabilidad; distinguir Success, filas afectadas, no-op y conflicto. |
| `DatabaseOperationDiagnostics` | Capture, CaptureSecondary, AttemptCommit, ConfirmCommit, ThrowIfFailed | Contexto interno ya existente para causa primaria/secundaria y estado de commit; nunca serializarlo. |
| `StorageProcessingStore` | Patrón actual de conexión/transacción y captura diagnóstica | Referencia de composición; no heredar su ámbito/códigos ni acoplar RBAC al dominio OCR. |

`QueryOptions` ya contiene filtros parametrizados, límite/offset, orden, parámetros/condiciones controladas por servidor y LockMode.ForUpdate. No exponer QueryOptions o SQL al cliente. `TotalRecords` de las lecturas inspeccionadas se obtiene del conjunto retornado: no asumir que es el total global de un listado paginado; consultar el conteo con el mismo filtro.

El engine conserva `QueryResult.Cause` interno en fallos de lectura y escritura. `RbacPermissionRepository` lo descarta al producir `SourceAvailable=false`. La nueva frontera puede conservarlo dentro de Repository y usar el mecanismo diagnóstico existente; no hace falta convertir Cause en propiedad pública serializable. Nunca proyectar `SqlGeneral`, `Parameters`, `ErrorMessage` o `ex.Message` crudos a HTTP/logs.

La DI ya registra el engine y la fábrica; extensiones existentes como WorkflowTerminar usan `TryAddScoped<IDapperCrudTransactionalEngine>` sobre el engine registrado. Extender AddAdministracion con el patrón compatible y probarlo aislado; no depender accidentalmente de que otro módulo registre su contrato ni introducir un segundo engine/transacción.

## 6. Identidad, ámbito y autorización

### 6.1 Hallazgos actuales

- `CurrentUserService` usa claims firmados para ID/alias y acepta convenciones legacy. `SesionActual.DefaultDbAlias` usa almacenamiento de sesión. `InicioModuloGestorL.IniciaModuloGestor` asigna ese alias desde resolución de módulo. No hay en las nuevas APIs una comprobación de consistencia porque todavía no existen.
- El alias permite escoger una conexión configurada, pero `adm_*` no tiene empresa/tenant. Dos empresas dentro de la misma DB no quedan aisladas por un parámetro de alias.
- La identidad de la ruta usuarioId será el destinatario. El actor debe seguir viniendo del JWT y validarse como persona de Gestión vigente; no usar el destinatario como creado_por/asignado_por.
- Las políticas actuales operan sobre claims emitidos. Revocar datos no retira claims de un JWT anterior. La autoridad viva debe implementarse para los comandos sensibles.
- `[Authorize(Policy=...)]` puede rechazar antes del controller. Un catch en el caso de uso no garantiza un error HTTP propio correlacionado para 401/403; probar la frontera real y aplicar una solución acotada sin cambiar los challenges de todas las APIs.

### 6.2 Decisiones técnicas propuestas

Estas son propuestas de diseño derivadas de la exploración; requieren formalización de contrato antes del código. No implican nuevas concesiones en una base.

| ID | Propuesta | Comprobación requerida |
|---|---|---|
| D01 | Actor y ámbito desde JWT válido más resolución autorizada del servidor. Comprobar alias contra configuración y coherencia de empresa/módulo; ante desacuerdo con sesión, rechazar o resolver conforme al contrato explícito, nunca usar un fallback silencioso. | Dos alias/bases con códigos iguales e IDs distintos; claims/estado de sesión incompatibles no cruzan ámbito. |
| D02 | Admitir únicamente ámbitos de DB cuyo aislamiento esté documentado. Si organizaciones comparten las mismas tablas sin frontera verificable, no habilitar administración sobre ese ámbito. | Evidencia de configuración/resolución por destino; el SQL local no la demuestra. |
| D03 | Políticas separadas por responsabilidad. Conservar ADM_RBAC_ASIGNAR/REVOCAR para permiso–perfil y proponer capacidades específicas de consulta, usuario–perfil, ciclo de perfil y auditoría. | Matriz política/claim/vigencia/operación y bootstrap manual incremental revisable. |
| D04 | Las capacidades administrativas autorizan delegación sobre permisos ADM delegables; no exigir que el administrador tenga acceso documental personal a cada permiso de negocio. Reservar ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC al bootstrap/DBA. | Se permite delegar un permiso de negocio autorizado sin concedérselo al actor; se rechaza elevar autoridad RBAC por otra relación. |
| D05 | Para permiso–perfil y ciclo de perfil, conservar la protección BE-04 sobre perfiles del operador y perfiles reservados. Para usuario–perfil, impedir autoasignación/reactivación y gestión de perfiles reservados; no confundir asignar a un tercero un perfil de negocio con modificar los permisos de un perfil propio. | Matriz por familia, actor distinto del destinatario y bypass indirecto denegado. |
| D06 | Asignar/reactivar un perfil revisa todos sus permisos activos y su delegabilidad dentro de la transacción. Activarlo revisa también los enlaces que recuperarían efecto y sus miembros. No basta comprobar el nombre o estado global del perfil. | Cambio concurrente del contenido/autoridad se serializa o devuelve conflicto, sin concesión inesperada. |
| D07 | No-op, transiciones y expectativas explícitas. Código de perfil inmutable; cambios de metadatos separados de estado y concesiones; sin DELETE. | Pruebas por estado de entidad/enlace; filas/auditoría originales preservadas donde corresponda. |
| D08 | Auditoría aditiva de todas las familias con key única en el ámbito de comandos API; conservar la tabla histórica de permiso–perfil y sus consumidores. | Sin permiso ficticio/ID cero, replay cruzado entre familias detectado y consulta histórica con procedencia. |
| D09 | Reutilizar conexión, locks y engine V2 con parámetros del servidor; causa disponible se conserva en Repository y se proyecta de forma controlada. | Auditoría fallida revierte; 1062 se traduce a replay/conflicto esperado; causa secundaria no reemplaza primaria. |
| D10 | R01..R07 son lecturas administrativas nuevas sobre servicios/modelos existentes, sin modificar login/menú ni reutilizar endpoints PDF/diagnóstico. | Contratos/paginación/autorización propios y regresión de consumidores vigentes. |
| D11 | Resolver destinatarios por ID validado usando la identidad existente. La búsqueda para una futura pantalla se trata como contrato adicional si se solicita: el autocomplete de Radicación no es equivalente. | R08/R09 funcionan con IDs existentes; no se introduce silenciosamente una ruta 17 ni se crea otro directorio. |
| D12 | Nuevo login de Gestión real como mecanismo verificable para emitir claims actualizados; no prometer refresh automático o invalidación global por un cambio RBAC. | Token anterior frente a permisos efectivos actuales y token nuevo, con reglas de cada API explícitas. |

Matriz candidata de capacidades: `ADM_RBAC_CONSULTAR` (R01..R07), `ADM_RBAC_USUARIO_ASIGNAR` (R08), `ADM_RBAC_USUARIO_REVOCAR` (R09), existentes propuestos `ADM_RBAC_ASIGNAR`/`ADM_RBAC_REVOCAR` (R10/R11), `ADM_RBAC_PERFIL_CREAR` (R12), `ADM_RBAC_PERFIL_EDITAR` (R13), `ADM_RBAC_PERFIL_ESTADO` (R14/R15) y `ADM_RBAC_AUDITORIA_CONSULTAR` (R16). Los siete códigos adicionales son propuestas no provisionadas. Que una API exija una capacidad ADM_RBAC_* no autoriza a esa API a concederla como permiso objetivo.

## 7. Inventario reconciliado de R01..R16

Se conserva la base propuesta `/api/administracion/seguridad/rbac`. «Crear» significa frontera nueva; no duplicar sus dependencias existentes. La revisión no encontró una API productiva equivalente que permita eliminar automáticamente una de estas rutas del inventario.

| ID | Ruta relativa | Acción y reutilización concreta | Brecha/condición de aceptación |
|---|---|---|---|
| R01 | GET `/perfiles` | Crear consulta acotada sobre adm_perfil y engine existente. | Filtros/orden/paginación y conteo real, mínimos datos necesarios. |
| R02 | GET `/perfiles/{perfilCodigo}` | Crear proyección completa del perfil existente. | 404 real vs 503; perfil inactivo consultable por autorizado; sin inventar versión. |
| R03 | GET `/permisos` | Crear catálogo administrativo existente. | Diferenciar activo y reservado/no delegable; no alta de permisos. |
| R04 | GET `/perfiles/{perfilCodigo}/permisos` | Crear lectura de relación + permiso. | Estados independientes, relaciones inactivas, sin representar ausentes como filas existentes. |
| R05 | GET `/perfiles/{perfilCodigo}/usuarios` | Crear consulta por PK/índice y proyección de identidad mínima. | Vínculo activo/inactivo, perfil/usuario por separado y conteo para impacto. |
| R06 | GET `/usuarios/{usuarioId}/perfiles` | Crear consulta de todas las relaciones del usuario. | No seleccionar un único perfil ni confundir ID de Gestión con otros IDs legacy. |
| R07 | GET `/usuarios/{usuarioId}/permisos-efectivos` | Crear frontera y proyección con origen; reutilizar semántica de la unión actual. | Exclusivamente ADM del ámbito; no JWT ni permisos PDF/legacy mezclados; fuente caída != vacío. |
| R08 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar` | Crear caso usuario–perfil y resolver identidad existente. | Asignar/reactivar explícitamente, preservar otros perfiles y revisar delegación/estados. |
| R09 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar` | Crear caso usuario–perfil. | Actualizar revocado_en/por/motivo sin borrar ni sustituir asignado_por; unión restante correcta. |
| R10 | POST `/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/asignar` | Implementar BE-04 con engine/transacción existentes. | Contrato ya propuesto, runtime pendiente; adaptar auditoría si se adopta D08. |
| R11 | POST `/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/revocar` | Implementar BE-04 con evento histórico de asignación conservado. | No escribir columnas inexistentes; no implica que todos pierdan el permiso por otras vías. |
| R12 | POST `/perfiles` | Crear perfil vacío con identidad/único del destino. | Duplicados/ambigüedad, replay de creación y evento compatible. |
| R13 | PATCH `/perfiles/{perfilCodigo}` | Crear edición cerrada de nombre/descripción. | Comparación de metadatos/estado esperados bajo lock; sin cambiar código o concesiones. |
| R14 | POST `/perfiles/{perfilCodigo}/activar` | Crear transición global controlada. | Vuelven a tener efecto enlaces previamente activos; revisión de todos los miembros/concesiones. |
| R15 | POST `/perfiles/{perfilCodigo}/desactivar` | Crear transición global sin destruir relaciones. | Impacto y no-op explícitos; JWT previos no se invalidan por SQL. |
| R16 | GET `/auditoria` | Crear lectura de eventos existentes/nuevos con origen explícito. | Permiso específico, filtros/cursor estable y exposición mínima; IDs de distintas tablas no son globalmente únicos. |

## 8. Contrato de transición de usuario–perfil

Recomendación concreta compatible con las columnas existentes, pendiente de formalizar DTOs de la ampliación:

| Operación y estado esperado | Resultado propuesto | Auditoría |
|---|---|---|
| Asignar + ausente | INSERT activo=1, asignado_por/en del actor/UTC; no tocar otros perfiles. | Evento exitoso con antes=ausente/después=activo. |
| Asignar + inactivo | Reactivación explícita; nueva asignación; limpiar revocado_en/por; conservar la historia previa en evento. | Motivo y transición separados de la autoría histórica. |
| Asignar + activo | No-op si la expectativa coincide. | Resultado idempotente sin renovar asignado_en/por por repetir. |
| Revocar + activo | UPDATE activo=0, revocado_en/por y motivo; conservar asignado_en/por. | Evento antes=activo/después=inactivo. |
| Revocar + inactivo/ausente | No-op si coincide la expectativa; no fabricar fila. | Evento exitoso del comando conforme al contrato. |
| Expectativa diferente del estado observado | 409 sin cambio. | No registrar transición exitosa ficticia. |

Asignar exige persona y perfil habilitados según las reglas aceptadas. Revocar una relación existente no debería quedar bloqueado solo porque la persona ya esté inactiva: distinguir retirada de concesión de concesión nueva. Un usuario con dos perfiles mantiene la unión de las otras vías activas. No se inventan permisos directos usuario–permiso.

## 9. Auditoría e idempotencia: diseño a formalizar

La tabla de BE-04 no admite perfiles sin permiso ni destinatario usuario–perfil. No alterar su significado o los fixtures históricos del asistente. La recomendación es una **tabla aditiva de eventos de gestión** para los nuevos comandos de todas las familias, con tipo de recurso, perfil, destinatario/permiso cuando correspondan, datos mínimos antes/después, actor, motivo privado, resultado contractual mínimo, key/huella y correlación. Nombre físico y DDL deben fijarse antes de implementar el prompt 01; no se entrega aquí un CREATE TABLE listo para ejecutar.

En ese esquema aditivo, unique de key dentro del ámbito de comandos API permite detectar uso de la misma key para otra familia/actor/huella. Los eventos anteriores conservan su tabla/canal; no prometer replay HTTP de una operación SQL histórica. R16 debe combinar orígenes sin duplicar sucesos ni usar solo id_evento como identidad universal. El contenido variable puede modelarse en columnas o texto serializado revisado; no requerir tipo JSON nativo en MySQL 5.1 ni guardar bodies/tokens completos.

Si el diseño final opta por tablas especializadas, necesita resolver explícitamente esa unicidad/idempotencia entre familias; varios UNIQUE aislados no la garantizan. BE-04 deberá recibir una adenda de auditoría compatible cuando se adopte el diseño ampliado. Sus dos contratos HTTP siguen siendo el punto de partida; su evidencia original no certifica esa adenda.

Reautorizar antes de responder un replay; una key conocida no sustituye autorización. Distinguir error de commit con resultado incierto de rollback confirmado: conservar estado diagnóstico y permitir conciliación mediante la misma key, sin reintento ciego que duplique el comando.

## 10. Concurrencia y unidad de trabajo

No aplicar el patrón actual de lector RBAC con cuatro conexiones independientes como si autorizara de forma atómica una escritura. Usar la misma conexión/transacción para autoridad, estado objetivo, decisión, cambio y evento. Bloquear el perfil padre al serializar un enlace ausente; PK/unique de DB sigue siendo última defensa.

Definir un orden estable entre perfil de autoridad, perfiles afectados, persona/enlace y evento. Probarlo para revocación de autoridad simultánea y cambios de permisos de un perfil que se asigna/activa. No asumir aislamiento absoluto ante un DBA externo que ignora el protocolo de locks; declarar la ventana operativa de escrituras manuales.

No depender de NOWAIT/SKIP LOCKED u otras prestaciones no verificadas en el motor objetivo. Los errores de unicidad se resuelven como replay/conflicto, no 500 genérico; deadlocks/timeouts exigen política de reintento acotada y resultado inequívoco respecto de commit. Comparar estado/metadatos esperados no equivale a una versión monotónica ni detecta ABA; ampliar ese contrato solo si se decide introducir versionado.

```mermaid
sequenceDiagram
  actor external_operador as Operador [external]
  participant concept_api as API RBAC propuesta [concept]
  participant concept_caso as Caso de uso propuesto [concept]
  participant code_fabrica as IDbConnectionFactory.GetOpenConnectionAsync [code]
  participant external_mysql as MySQL [external]
  external_operador->>concept_api: Comando, motivo, expectativa y key
  concept_api->>concept_caso: Actor y ámbito resueltos en servidor
  concept_caso->>code_fabrica: GetOpenConnectionAsync(alias aprobado)
  concept_caso->>external_mysql: Iniciar transacción y adquirir locks estables
  concept_caso->>external_mysql: Reautorizar y comprobar key/huella/estado
  concept_caso->>external_mysql: Cambio de relación y evento aditivo
  alt Cambio y evento correctos
    concept_caso->>external_mysql: COMMIT
    concept_api-->>external_operador: Resultado contractual y correlación
  else Error antes de confirmar
    concept_caso->>external_mysql: ROLLBACK, conservando causa primaria/secundaria
    concept_api-->>external_operador: Error público controlado
  end
```

Secuencia de diseño, no comportamiento ejecutado. Ante commit incierto se requiere el tratamiento descrito arriba, no afirmar que el rollback siempre deshace un commit ya confirmado.

## 11. Contrato HTTP y errores

`AppResponses<T>` conserva miembros externos `success/message/data/meta/errors`; `AppMeta` y `AppError` declaran miembros PascalCase. Program fija PropertyNamingPolicy=null. No cambiar la serialización global ni inventar un envelope RBAC con otro shape. Paginación puede reutilizar `AppMeta.Total/Page/PageSize`, con conteo real del filtro y orden estable.

BE-04 ya propone 400/401/403/404/409/503/500 y códigos RBAC estables, motivo 1..250, códigos canónicos, expectativa e Idempotency-Key. Reutilizar ese criterio para las nuevas familias, cerrando las diferencias de creación (201/replay), metadatos y estado. Las consultas no necesitan key de idempotencia de escritura ni motivo para cargar un listado.

ERR-01..08 exige conservar causa y proyectar Stage/Operation/TechnicalCode/TechnicalDetail disponibles en `meta.Metadata`, además de RequestId y código/mensaje funcional. El patrón de `DatabaseOperationDiagnostics` y proyecciones controladas existentes es reutilizable; no copiar mensajes de dominio OCR ni crear otro framework global. Validar 401/403 reales, no solo excepciones atrapadas dentro del controller. No migrar los errores históricos ajenos como parte de estas APIs.

`PermissionTestController` contiene una proyección de excepción cruda en su código actual: refuerza que su patrón no es una plantilla para las nuevas APIs. Se registra como antecedente fuera de la implementación RBAC, no como una corrección realizada ni como un diagnóstico de explotación en producción.

## 12. Pruebas encontradas y evidencia que falta

| Fuente | Cobertura encontrada en el código | Límite |
|---|---|---|
| `RbacPermissionServiceTests.cs` | 4 Facts: delegación, DI y SourceAvailable. | Mocks de Repository; no HTTP, DB ni escritura. |
| `AdministracionClaimsProviderTests.cs` | 3 Facts: filtro/deduplicación ADM, fuente caída y combinación de claims. | Proveedor/servicio sustituido; no login real. |
| `AdministracionMenuRbacTests.cs` | 3 Facts: ocultación, conservación de ancestro y fuente caída. | Menú con dependencias sustituidas; no JWT/HTTP desplegado. |
| `validar-sql-bootstrap.mjs` y `evidencias/sql-docker.json` de BE-04 | Antecedente de 18 casos SQL en MySQL 5.7.44. | No APIs; no certifica MySQL 5.1. No se reejecutó en esta exploración. |
| Suite del asistente local | SQL sintético, paquetes, variables, modos/collations y UI local. | No autoriza ni demuestra endpoints productivos; proveedor/runtime diferente. |
| `scrum364RbacContextHistory.live.e2e.test.js` y escenario de Contexto Histórico | Hay antecedente RBAC de lecturas/menú de otro módulo y mecanismo de login reusable. | No cubre asignar/revocar perfiles ni el ciclo propuesto. No ejecutar sobre bases reales para probar mutaciones. |
| Inventario E2E ejecutado | Modo local_read_only, scope literal `rbac administracion perfiles`, cero coincidencias. | El buscador compara esa frase como substring: cero coincidencias no significa ausencia universal de tests RBAC. Se complementó con inspección de las fuentes anteriores. |

Las 10 pruebas C# se contaron/inspeccionaron, no se ejecutaron ni reconstruyeron aquí. No se declaran PASS por encontrarlas.

Matriz mínima nueva: cada ruta con autorizado/no autenticado/sin capacidad; dependencia caída frente a vacío; paginación; actor/destinatario distintos; dos perfiles/permiso repetido; usuario/perfil/permiso/enlace inactivos; reserva/autodelegación; expectativa/no-op/replay; concurrencia y key cruzada; evento fallido/rollback secundario/commit incierto; aislamiento entre bases; charset/longitudes; Production HTTP serializado y logs correlacionados; login real antes/después y regresión del menú legacy.

El backend referencia **MySql.Data 9.5.0** sobre .NET 10; el asistente utilizó un proveedor distinto para su compatibilidad legacy. Probar SET/SELECT con el asistente o Docker 5.7 no demuestra handshake, tipos, transacciones, locks y DML del backend en MySQL 5.1. Mantener una matriz de versiones/proveedores realmente ejecutados, con esa compatibilidad pendiente hasta tener evidencia propia.

## 13. Relación con BE-04 y siguientes entregas

BE-04 conserva valor: contratos R10/R11, prohibición de autodelegación, autorización viva, transacción/idempotencia y reglas ERR/LEG/DOC. Sus exclusiones originales deben respetarse mientras sea el prompt de esas dos operaciones. Crear prompts complementarios para R08/R09, R12..R15 y las lecturas; no ejecutar BE-04 suponiendo que implementará usuario–perfil.

La investigación de el cierre de contratos del prompt 01 ya se materializa en este documento y contexto. el cierre de contratos del prompt 01 pasa a **formalización y revisión de las decisiones D01..D12**, DTOs y esquema aditivo, a partir de fuentes identificadas. Solo reabrir una búsqueda cuando cambien sus hashes, commits o requisitos; evitar otra exploración general sin motivo.

Orden vigente: prompt 01 (contratos, base y ocho consultas, incluida auditor?a) -> prompt 02 (ciclo de perfiles y asignaciones a usuarios) -> BE-04 (permisos del perfil). Pruebas, documentaci?n y aceptaci?n se integran en las tres entregas; no hay un prompt separado de cierre.

```mermaid
flowchart TD
  concept_exploracion["Exploración documentada [concept]"] --> concept_base["01 contratos, base y ocho consultas [concept]"]
  concept_base --> concept_gestion["02 perfiles y usuarios [concept]"]
  concept_gestion --> concept_permisos["BE-04 permisos del perfil [concept]"]
  concept_base --> concept_pruebas["Pruebas y documentación en cada entrega [concept]"]
  concept_gestion --> concept_pruebas
  concept_permisos --> concept_pruebas
```

Cuarta vista de planificación, íntegramente conceptual. Las entregas futuras requieren sus propias secuencias y símbolos contrastados con código implementado.

## 14. Pendientes concretos, sin repetir la investigación

| Pendiente | Resultado requerido antes de escribir producción |
|---|---|
| Contratos ampliados | Formalizar DTOs por familia, HTTP/replay de creación, filtros, proyecciones y política de exposición de auditoría; conservar el envelope actual. |
| Política de delegación | Convertir D03..D06 en una matriz explícita de capacidades/perfiles/actor/destinatario y pruebas; no una excepción «es administrador». |
| Esquema de eventos | DDL incremental aditivo, unicidad por ámbito de comandos API, lectura de historia y reversión revisable; sin alterar la semántica de la tabla anterior. |
| Destino aislado | Contrastar configuración autorizada y esquema del fixture/destino antes de habilitar administración; no inferirlo del alias. |
| Compatibilidad del backend | Ejecutar pruebas con su proveedor/runtime y motor objetivo. MySQL 5.1 sigue sin quedar certificado para estas APIs. |
| Selección de personas en UI futura | Si se solicita búsqueda, definir su autorización/proyección/acotación propia; no reciclar restricciones de Radicación. Las 16 APIs pueden resolver IDs existentes sin crear otro usuario. |
| Entrega e infraestructura | Mantener la ventana pública autorizada, validación y retorno a PRIVATE en finally conforme al procedimiento existente. Esta exploración no cambia visibilidad, credenciales o CI. |

La asignación de SCRUM y la formalización OpenSpec posteriores conservan esta exploración como antecedente con hashes. No se usa un PASS textual para declarar implementadas APIs, demostrada fidelidad del comportamiento o completadas pruebas de ERR/LEG/DOC.
