# Guia de implementacion base del modulo Administrador

## Proposito

Esta guia consolida la ejecucion y aceptacion de los prompts que construyen la base extensible
del modulo `Administrador`. No reemplaza el detalle de cada prompt: define el orden, las
dependencias, la frontera entre desarrollo y provisionamiento SQL, la evidencia minima y los
controles que debe revisar el implementador antes de solicitar aceptacion.

Para configurar un perfil, sus permisos y la asignacion a un usuario hasta
mostrar OCR de almacenamiento, seguir el
[manual paso a paso de RBAC y menu OCR](MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md).
Incluye ensayos SQL, verificacion de relaciones, nuevo login y limites actuales
de la integracion React y de las APIs.

Actualización SQL OCR: usar la pareja **00 de prevalidación + 02 de creación**
en la misma conexión, y **04 de verificación**. Los IDs nuevos son automáticos;
02 no crea perfiles ni modifica órdenes ajenos. La asignación 03 exige un perfil
existente elegido. Ver [alcance y evidencia del ajuste](../../../Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente/README.md).

Prompts cubiertos en este repositorio:

Ampliación independiente pendiente de implementación: [BE-04 — APIs para asignar/revocar permisos de un perfil y bootstrap SQL](SCRUM-PENDIENTE-api-permisos-perfil/README.md). No confundir con asignar perfiles a personas ni con crear opciones de menú.

- `PROMPT-BE-01-RBAC-PERSISTENCIA-ADMINISTRADOR.md`.
- `PROMPT-BE-02-PERMISOS-CLAIMS-ADMINISTRADOR.md`.
- `PROMPT-BE-03-MENU-DECLARATIVO-ADMINISTRADOR.md`.
- `PROMPT-QA-01-PRUEBAS-INTEGRALES-RBAC-ADMINISTRADOR.md`.

Prompt frontend ubicado en el repositorio React:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore.react/
docs/Architecture/Administracion/Core/PROMPT-FE-01-SHELL-MODULO-ADMINISTRADOR.md
```

Fuentes de arquitectura y datos:

- `Docs/Architecture/Administracion/01-exploracion-configuracion-base-modulo-administrador.md`.
- `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql`.

## Invariantes arquitectonicas

1. Los permisos administrativos se modelan como datos normalizados `adm_*`; no se agregan
   columnas administrativas a perfiles legacy.
2. La identidad sigue perteneciendo a `remit_dest_interno`; el RBAC no duplica usuarios ni
   credenciales.
3. El menu sigue originandose en `ra_menu_principal` y
   `POST /api/Menu/inicioMenu` conserva su contrato.
4. `adm_menu_permiso` controla visibilidad declarativa; ocultar el menu nunca reemplaza la
   autorizacion de la API.
5. Los permisos efectivos llegan al JWT mediante claims canonicos `perm`; no se aceptan desde
   body, query, headers personalizados ni almacenamiento del navegador.
6. La aplicacion nunca ejecuta DDL, seeds, migraciones automaticas ni autorreparacion del
   esquema. El SQL se ejecuta manualmente por DBA/operador autorizado.
7. Si el esquema administrativo no existe o es incompatible, los permisos `ADM_*` fallan
   cerrados y la aplicacion no intenta crear ni reparar tablas.
8. Agregar una opcion administrativa exige datos/migracion SQL incremental y su modulo; no una
   condicion especial en `MenuL`.

## Frontera de responsabilidad SQL

| Actividad | Desarrollo | DBA/operador | Aplicacion en ejecucion |
|---|---:|---:|---:|
| Diseñar/versionar script SQL | Si | Revisa | No |
| Validar tipos, FK, charset y tenant | Participa | Aprueba | No |
| Ejecutar SQL por ambiente | No | Si | No |
| Ejecutar consultas de verificacion | Entrega consultas | Si | No |
| Crear modelos/repositorios C# | Si | No | Consume esquema existente |
| Ejecutar DDL/seeds en startup | Prohibido | No aplica | Prohibido |
| Reparar tablas ausentes | Prohibido | Mediante procedimiento SQL | Prohibido |
| Autorizar despliegue de codigo | Entrega evidencia tecnica | Entrega evidencia SQL | No |

La evidencia SQL debe identificar ambiente, version o hash del script, fecha, responsable,
resultado de verificaciones y rollback disponible, sin publicar credenciales ni SQL sensible.

## Orden obligatorio de implementacion

| Fase | Prompt o responsable | Implementacion | Dependencia para avanzar |
|---:|---|---|---|
| 0 | Arquitectura + DBA | Validar multitenencia, tipos, signedness, charset, IDs de menu y script base | SQL aprobado para el ambiente |
| 1 | DBA/operador | Ejecutar manualmente `01-admin-rbac-menu-base.sql` y sus verificaciones | Evidencia de esquema compatible |
| 2 | BE-01 | Implementar modelos, repositorios, resolucion RBAC y DI sobre esquema existente | Consultas de integracion y fail closed en PASS |
| 3 | BE-02 | Integrar permisos efectivos al orquestador y JWT sin quitar permisos legacy | Login real emite claims `ADM_*` correctos |
| 4 | BE-03 | Filtrar menu declarativamente y preservar jerarquia/contrato | Menu correcto para usuarios con y sin permisos |
| 5 | FE-01 React | Crear shell, rutas lazy y guard reutilizable | Contrato de menu y claims publicado/estable |
| 6 | QA-01 | Ejecutar pruebas SQL, backend, login, menu, React, API y E2E | Evidencia integral sin accesos no autorizados |

No iniciar BE-02 o BE-03 contra un ambiente sin evidencia de provisionamiento SQL. Una base de
prueba automatizada puede ser provisionada por un paso externo y visible del pipeline, nunca por
la aplicacion o sus repositories.

## Matriz detallada de implementacion y aceptacion

| Prompt | Detalle de implementacion | Que cubre | Que debe revisar el implementador | Evidencia minima para aceptacion |
|---|---|---|---|---|
| BE-01 | Consumir las tablas `adm_perfil`, `adm_permiso`, `adm_usuario_perfil`, `adm_perfil_permiso` y `adm_menu_permiso`; crear modelos, repositorios, servicios y DI; resolver permisos distintos y activos por usuario/tenant | Persistencia y lectura RBAC sin migraciones desde codigo | Perfil, permiso, asignacion y relaciones deben estar activos; no hay permisos directos inventados; no hay DDL, seeds, `EnsureCreated` ni reparacion desde C#; multitenencia y tipos reales estan resueltos | Evidencia SQL manual; build; unitarias; repository/integracion con BD de prueba provisionada externamente; caso esquema ausente; documentacion y `prompt-review` PASS |
| BE-02 | Agregar proveedor administrativo al `PermissionClaimsOrchestrator`; emitir claims `perm`; conservar builders y permisos legacy; aplicar fail closed administrativo | Login, JWT, renovacion y convivencia legacy | No se emiten nombres de perfil; no hay duplicados; inactivos no conceden; alias/tenant correcto; ningun permiso viene del cliente; falla RBAC no concede `ADM_*` ni ejecuta SQL | Pruebas unitarias y login real; token inspeccionado sin registrarlo; usuario con/sin perfil; revocacion con nuevo login; indisponibilidad y aislamiento probados |
| BE-03 | Consultar asociaciones `adm_menu_permiso`; combinar filtro legacy; aplicar semantica OR; conservar ancestros autorizados y eliminar contenedores vacios | Menu declarativo y jerarquico sin cambiar `RaMenuPrincipalDto` | Nodos sin asociacion conservan conducta legacy; nodos protegidos exigen claim; no hay N+1 ni listas hardcodeadas de opciones; esquema ausente oculta Administrador y no se autorrepara | Contract test de `/api/Menu/inicioMenu`; arbol de tres niveles; usuarios autorizado/no autorizado; conteo de consultas; E2E con JWT real |
| FE-01 | Crear `src/modules/administrador/`, layout, rutas lazy, guard y estados 401/403/carga/error; reutilizar Sidebar y menu actual | Shell React extensible y navegacion protegida | No existe segundo menu; Sidebar no contiene reglas por opcion; URL directa sin permiso se bloquea; frontend no autoriza APIs ni almacena permisos editables | Build, lint, Vitest, routing/componentes, E2E y documentacion en repo React |
| QA-01 | Verificar provisionamiento manual, login, JWT, menu, rutas, API, aislamiento, tampering, compatibilidad y fallos | Demostracion integral de la frontera de seguridad | No reemplazar E2E por mocks; manipular UI no concede acceso; usuarios legacy siguen funcionando; revocacion se refleja tras nuevo login; no se ejecuta DDL desde aplicacion/pruebas funcionales | Matriz ejecutada, comandos, `requestId`, reportes sanitizados, evidencia SQL, resultados PASS/FAIL, defectos y dictamen final |

## Flujo de provisionamiento y despliegue

| Paso | Responsable | Accion | Aceptacion |
|---:|---|---|---|
| 1 | Desarrollo/arquitectura | Entrega script versionado y consultas de verificacion | Revision tecnica completa |
| 2 | DBA/operador | Valida compatibilidad con esquema y tenant del ambiente | Script autorizado |
| 3 | DBA/operador | Ejecuta SQL manualmente | Tablas, FK, indices y seeds verificados |
| 4 | DBA/operador | Registra version/hash y resultado | Evidencia vinculada al despliegue |
| 5 | Desarrollo/DevOps | Despliega BE-01 | Repositories consultan sin modificar esquema |
| 6 | Desarrollo/DevOps | Despliega BE-02 y fuerza nuevo login de prueba | Claims administrativos correctos |
| 7 | Desarrollo/DevOps | Despliega BE-03 y FE-01 | Menu y rutas protegidos |
| 8 | QA | Ejecuta QA-01 | Gate integral aprobado |

## Flujo tecnico que debe quedar implementado

| Etapa | Entrada | Procesamiento backend | Salida/efecto |
|---:|---|---|---|
| 1. Login | Usuario autenticado y alias/tenant validado | Orquestador obtiene permisos legacy y RBAC | JWT con claims `perm` distintos |
| 2. Menu | JWT y contexto de sesion | Menu legacy + asociaciones activas + filtro jerarquico | `RawMenuItem[]` compatible |
| 3. React | Arbol de menu y claims de identidad | Sidebar pinta; guard valida ruta | Opcion visible o 403 |
| 4. API administrativa | JWT del usuario | `[Authorize]` y permiso requerido | Acceso o 403 independiente del menu |
| 5. Cambio de perfil | SQL administrativo controlado | No cambia el token existente | Nuevo login regenera claims |
| 6. Esquema ausente | Consulta RBAC falla | Fail closed y error sanitizado | Cero claims/opciones administrativas; sin DDL automatico |

## Regla para agregar nuevas opciones

| Paso | Entregable | Que se debe revisar |
|---:|---|---|
| 1 | Permisos `ADM_<DOMINIO>_<CAPACIDAD>` | Separar consulta de operacion mutable y aplicar minimo privilegio |
| 2 | Script `Sql/NN-<opcion>-permisos-menu.sql` | Idempotencia, verificacion, rollback y ejecucion manual |
| 3 | Nodos `ra_menu_principal` | `ValueNode` estable, ruta, padre, orden, icono y tipo correctos |
| 4 | Asociacion `adm_menu_permiso` | Cada opcion navegable exige permiso de consulta |
| 5 | Asociacion perfil-permiso | No asignar usuarios masivamente ni convertir `ADMINISTRADOR` en bypass |
| 6 | Backend de la opcion | API valida claim especifico y nunca confia en menu/frontend |
| 7 | Modulo React | Ruta hija y guard; Sidebar permanece generico |
| 8 | Pruebas | Usuario sin permiso, consulta, operacion, URL directa, API directa y revocacion |

## Puerta de aceptacion transversal

| Area | Criterio de aceptacion | Como revisarlo | Rechazar si |
|---|---|---|---|
| SQL | Provisionamiento manual, idempotente, auditable y reversible | Revisar evidencia DBA, hash, consultas de verificacion y rollback | La aplicacion ejecuta DDL/seeds o no existe evidencia por ambiente |
| Multitenencia | Un usuario solo resuelve perfiles de su contexto | Prueba cruzada entre aliases/tenants | Un perfil de una organizacion concede permisos en otra |
| Persistencia | Solo relaciones activas conceden permisos | Pruebas repository con estados inactivos | Perfil, permiso o relacion inactiva concede acceso |
| Claims | Los `ADM_*` se originan en servidor como `perm` | Login real y pruebas del orquestador | Body/query/header/local storage altera permisos |
| Compatibilidad | Login y permisos legacy no pierden comportamiento | Regresion focal con usuarios existentes | Usuario sin RBAC deja de autenticarse o pierde permisos legacy |
| Fail closed | Ausencia/falla RBAC no concede administracion | Simular dependencia ausente/incompatible | Se concede acceso o se intenta reparar el esquema |
| Menu | Filtro declarativo conserva ancestros y elimina vacios | Arbol de tres niveles y contract test | Se hardcodea una opcion en `MenuL`, hay padres vacios o desaparecen hijos autorizados |
| Contrato | `/api/Menu/inicioMenu` mantiene DTO, casing y HTTP | Comparar contrato/OpenAPI y consumidor React | Se exige adaptar Sidebar por cambio incompatible |
| Backend API | Menu no sustituye `[Authorize]` y permiso especifico | Invocacion directa con/sin claim | Ocultar boton es la unica proteccion |
| React | Guard reusable, lazy loading y estados 401/403 | Unitarias, routing y E2E | URL directa carga contenido o dispara API sin permiso |
| Rendimiento | Resolucion y menu no generan N+1 | Instrumentar numero de consultas | Consultas crecen linealmente por perfil, permiso o nodo |
| Seguridad | Errores/logs sanitizados | Revisar logs y respuestas | Aparecen token, password, connection string, SQL o `ex.Message` |
| Auditoria | Asignaciones y revocaciones conservan responsable/fecha | Consultar registros y documentacion | Se borra historia fisicamente sin politica aprobada |
| Extensibilidad | Nueva opcion se configura sin rama especial del menu | Spike o prueba con nodo adicional | Requiere modificar Sidebar o agregar `if` por `ValueNode` |

## Evidencia que debe entregar el implementador

| Entregable | Contenido obligatorio |
|---|---|
| Resumen tecnico | Componentes por capa, decisiones, dependencias y desviaciones justificadas |
| SQL manual | Archivo/version/hash, responsable, ambiente, fecha, verificaciones, idempotencia y rollback |
| Multitenencia | Decision adoptada y prueba de aislamiento por alias/tenant |
| Build y pruebas | Comandos, versiones, salida resumida y PASS/FAIL sin ocultar fallos |
| Repository | Casos activo/inactivo, duplicados, multiples perfiles, esquema ausente y BD real de prueba |
| Login/JWT | Usuarios con/sin perfil, claims esperados, revocacion y compatibilidad legacy, sin publicar token |
| Menu | Payload sanitizado, jerarquia, permisos, cantidad de consultas y contrato estable |
| React | Build/lint/Vitest/E2E, ruta directa, 401/403, Sidebar y lazy loading |
| API | Respuestas autorizada/403 y evidencia de que menu no es la unica proteccion |
| Seguridad | Tampering, fail closed y muestra sanitizada de logs/errores |
| Riesgos residuales | Riesgo, impacto, mitigacion, responsable y condicion de seguimiento |

## Lista final antes de solicitar aceptacion

- [ ] El script SQL fue revisado y ejecutado manualmente por DBA/operador en el ambiente objetivo.
- [ ] Se registro version/hash, fecha, responsable, verificaciones y rollback del SQL.
- [ ] La aplicacion no contiene DDL, seeds, migraciones automaticas, `EnsureCreated` ni autorreparacion.
- [ ] La decision de multitenencia esta documentada y probada.
- [ ] BE-01 resuelve solo perfiles, permisos, asignaciones y relaciones activas.
- [ ] Un esquema ausente/incompatible falla cerrado y no dispara creacion automatica.
- [ ] BE-02 conserva permisos legacy y agrega claims `ADM_*` sin duplicados.
- [ ] Altas o revocaciones se validaron mediante un nuevo login.
- [ ] BE-03 filtra por `adm_menu_permiso` sin condiciones especiales por opcion.
- [ ] El menu conserva ancestros permitidos, elimina contenedores vacios y evita N+1.
- [ ] `/api/Menu/inicioMenu` conserva el contrato esperado por React.
- [ ] FE-01 reutiliza Sidebar/menu actual y bloquea URL directa sin permiso.
- [ ] Cada API administrativa valida permisos independientemente del frontend.
- [ ] Se probaron usuarios sin RBAC, consulta, operacion, revocacion e inactivos.
- [ ] Se probo aislamiento entre aliases/tenants y tampering desde cliente.
- [ ] Logs y errores no exponen tokens, passwords, connection strings, SQL ni `ex.Message`.
- [ ] Documentacion tecnica, Swagger, diagramas y evidencias reflejan el comportamiento final.
- [ ] `prompt-review` pasa para cada prompt modificado.
- [ ] Build, pruebas focales, integracion y E2E estan en PASS o existe bloqueo formal verificable.

## Condicion de aceptacion

La base del modulo Administrador se acepta solamente cuando el esquema fue provisionado
manualmente con evidencia, el codigo lo consume sin modificarlo, los permisos efectivos llegan
al JWT, el menu y React aplican visibilidad/navegacion coherentes y cada API mantiene su propia
autorizacion. La existencia aislada de tablas, codigo o pruebas mockeadas no demuestra seguridad,
compatibilidad legacy, aislamiento ni extensibilidad real.

## SCRUM-363 — Integración del menú de inicio

La implementación de BE-03 mantiene sin cambios la respuesta de `POST /api/Menu/inicioMenu`
(`AppResponses<object>` con `data` como `List<RaMenuPrincipalDto>`). Después del filtrado legacy,
`MenuL` resuelve en lote las asociaciones activas de `adm_menu_permiso` y los códigos activos de
`adm_permiso`, y cruza esos requisitos con los claims `perm` del JWT.

La semántica es OR por nodo: basta un permiso requerido. Los nodos protegidos se conservan cuando
ellos o un descendiente autorizado son visibles; los contenedores administrativos vacíos se eliminan.
Los nodos no asociados conservan el comportamiento legacy. La consulta usa dos lecturas batched y no
realiza N+1 por nodo. Si las tablas no están disponibles o son incompatibles, el resultado es fail
closed para `TIpoModulo = 'ADM'`, con log técnico y respuesta sanitizada; no se ejecuta DDL, seed ni
autorreparación.

Validación ejecutada en SCRUM-363:

| Capa | Comando | Resultado |
|---|---|---|
| DTOs | `dotnet build MiApp.DTOs.csproj --no-restore` | PASS, 0 errores |
| Repository | `dotnet build MiApp.Repository.csproj --no-restore` | PASS, 0 errores |
| Services | `dotnet build MiApp.Services.csproj --no-restore` | PASS, 0 errores |
| API | `dotnet build DocuArchi.Api.csproj --no-restore` | PASS, 0 errores |

La prueba E2E con JWT real, conteo de consultas y evidencia DBA queda condicionada al ambiente con
RBAC provisionado externamente; no se sustituye por mocks ni se altera el esquema desde la aplicación.
