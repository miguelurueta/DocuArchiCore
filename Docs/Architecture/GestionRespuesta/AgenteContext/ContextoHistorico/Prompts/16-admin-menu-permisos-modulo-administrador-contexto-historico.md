# Prompt 16 - Menu y permisos para modulo Administrador de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior backend, especializado en seguridad, RBAC, menu dinamico, integracion legacy compatible, claims JWT y migraciones SQL con integridad referencial.

## CONTEXTO

El frontend carga el menu desde:

```text
POST /api/Menu/inicioMenu
```

El contrato actual no debe romperse. El frontend espera un arreglo compatible con `RawMenuItem[]` y usa campos como `IdMenuPrincipal`, `NombreModulo`, `ValueNode`, `UrlNode`, `VisibleNode`, `IdPadre`, `Orden`, `Icono`, `AcesoDirecto` y `TIpoModulo`.

El backend actual usa:

- `DocuArchi.Api/Controllers/Account/MenuController.cs`;
- `MiApp.Services/Service/Home/Menu/MenuL.cs`;
- `MiApp.Repository/Repositorio/Home/Menu/MenuR.cs`;
- `MiApp.Models/Models/Home/Menu/RaMenuPrincipal.cs`;
- tabla `ra_menu_principal`;
- usuario de gestion en `remit_dest_interno`;
- permisos actuales desde claims `perm`.

La tabla `remit_dest_interno` administra identidad de usuarios. No debe crecer con flags administrativos por modulo.

## OBJETIVO

Implementar el modulo `Administrador > Contexto Historico` sin romper `/api/Menu/inicioMenu`, agregando un modelo RBAC normalizado e integrado al menu existente.

## ARCHIVO SQL OBLIGATORIO

Las tablas necesarias deben quedar en un archivo aparte:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/Sql/01-admin-rbac-menu-contexto-historico.sql
```

Ese archivo debe ser la fuente de verdad del DDL y debe contener:

- tablas normalizadas;
- claves primarias;
- indices;
- claves foraneas;
- seeds base idempotentes;
- registros de menu sugeridos;
- asociaciones menu-permiso;
- consulta de verificacion;
- ejemplo comentado de asignacion controlada de usuario administrador.

## MODELO DE DATOS REQUERIDO

Crear o implementar equivalente compatible:

- `adm_perfil`;
- `adm_permiso`;
- `adm_usuario_perfil`;
- `adm_perfil_permiso`;
- `adm_menu_permiso`.

Integridad referencial obligatoria:

- `adm_usuario_perfil.id_Remit_Dest_Int` -> `remit_dest_interno.id_Remit_Dest_Int`;
- `adm_usuario_perfil.id_perfil` -> `adm_perfil.id_perfil`;
- `adm_perfil_permiso.id_perfil` -> `adm_perfil.id_perfil`;
- `adm_perfil_permiso.id_permiso` -> `adm_permiso.id_permiso`;
- `adm_menu_permiso.id_menu_principal` -> `ra_menu_principal.IdMenuPrincipal`;
- `adm_menu_permiso.id_permiso` -> `adm_permiso.id_permiso`;
- campos de auditoria `creado_por`, `asignado_por`, `revocado_por` deben referenciar `remit_dest_interno` cuando apliquen.

No agregar columnas a `remit_dest_interno`.

No agregar nuevas columnas obligatorias a `ra_menu_principal` para no romper consumidores.

## PERMISOS INICIALES

Crear:

```text
ADM_MENU_VER
ADM_CTX_HIST_CONSULTA
ADM_CTX_HIST_CONFIG
ADM_CTX_HIST_AUDITORIA
ADM_CTX_HIST_OPERAR
```

Crear perfil:

```text
ADMINISTRADOR
```

Asociar los permisos anteriores al perfil `ADMINISTRADOR`.

La asignacion de usuario al perfil debe ser controlada por ambiente y documentada. No asignar usuarios masivamente.

## MENU REQUERIDO

Crear registros compatibles en `ra_menu_principal`:

Nodo raiz:

```text
NombreModulo = Administrador
ValueNode = ADM-PR-00
UrlNode = ""
TIpoModulo = ADM
IdPadre = 0
VisibleNode = 1
AcesoDirecto = 0
Icono = fa-solid fa-shield-halved
```

Nodo hijo:

```text
NombreModulo = Contexto Historico
ValueNode = ADM-CTX-HIST-01
UrlNode = /dashboard/administrador/contexto-historico
TIpoModulo = ADM
IdPadre = <id Administrador>
VisibleNode = 1
AcesoDirecto = 1
Icono = fa-solid fa-clock-rotate-left
```

Asociar:

- `ADM-PR-00` -> `ADM_MENU_VER`;
- `ADM-CTX-HIST-01` -> `ADM_CTX_HIST_CONSULTA`.

## COMPATIBILIDAD API MENU

Mantener:

```text
POST /api/Menu/inicioMenu
```

Mantener response actual:

```text
AppResponses<object> con data = List<RaMenuPrincipalDto>
```

No cambiar shape de `RaMenuPrincipalDto`.

No exigir cambios en el frontend para pintar el menu.

## FILTRADO REQUERIDO

Modificar internamente `MenuL` y/o repositorios para aplicar filtrado compatible:

- cargar menu actual desde `ra_menu_principal`;
- obtener permisos efectivos del usuario autenticado;
- respetar filtros legacy ya existentes por `_currentUser.HasPermission(...)`;
- sumar filtrado declarativo desde `adm_menu_permiso`;
- nodo sin permisos asociados se comporta como hoy;
- nodo con permisos asociados aparece solo si el usuario tiene al menos uno de esos permisos;
- si un padre no tiene permiso directo pero tiene hijos visibles permitidos, conservar el padre;
- si un padre no tiene hijos visibles ni permiso, excluirlo;
- no eliminar descendientes permitidos por un filtro aplicado al padre si la regla de negocio exige conservarlo como contenedor.

## CLAIMS JWT

Integrar permisos `adm_permiso.codigo` al flujo de claims `perm`.

Reglas:

- al hacer login, el JWT debe incluir `perm=ADM_MENU_VER`, `perm=ADM_CTX_HIST_CONSULTA`, etc.;
- despues de asignar perfil/permisos, exigir login nuevo;
- no aceptar permisos enviados por body/query/header custom;
- backend debe validar claims en APIs administrativas;
- menu no es autorizacion suficiente.

Si el flujo actual de claims se basa en `GestionDocumentalClaimsBuilder`, extenderlo de forma compatible para sumar permisos RBAC normalizados sin quitar permisos legacy existentes.

## FRONTEND ESPERADO

El frontend creara modulo:

```text
src/modules/administrador/
src/modules/administrador/contextoHistorico/
```

Ruta:

```text
/dashboard/administrador/contexto-historico
```

El menu debe aparecer automaticamente si `/api/Menu/inicioMenu` devuelve los nodos.

Si el usuario navega directo sin claim, la ruta debe bloquearse con `RutaProtegida`/`Autorizado`.

## PRUEBAS OBLIGATORIAS

### SQL

- tablas creadas;
- FKs existentes y validas;
- seeds idempotentes;
- menu insertado sin duplicados;
- `adm_menu_permiso` asociado correctamente;
- asignacion de usuario administrador controlada.

### Repository/service

- usuario sin perfil administrador no recibe `Administrador`;
- usuario con `ADM_MENU_VER` recibe raiz `Administrador`;
- usuario con `ADM_CTX_HIST_CONSULTA` recibe hijo `Contexto Historico`;
- nodos legacy sin permisos asociados siguen apareciendo segun reglas actuales;
- padres se conservan cuando tienen hijos visibles;
- no cambia el shape de `RaMenuPrincipalDto`.

### Controller/API

- `POST /api/Menu/inicioMenu` sigue respondiendo 200 para usuario valido;
- response mantiene `RawMenuItem[]` compatible;
- usuario sin permiso no ve nodos administrativos;
- usuario administrador si los ve;
- errores no exponen SQL ni datos sensibles.

### E2E real

- login real de usuario sin permisos: menu no contiene `Administrador`;
- login real de usuario con perfil `ADMINISTRADOR`: menu contiene `Administrador > Contexto Historico`;
- navegar a `/dashboard/administrador/contexto-historico` sin claim bloquea;
- navegar con claim permite cargar shell inicial;
- no imprimir token, connection string ni SQL sensible.

## DOCUMENTACION OBLIGATORIA

Documentar:

- modelo RBAC;
- SQL aplicado;
- rollback operativo;
- como asignar perfil `ADMINISTRADOR`;
- como validar claims;
- impacto en `/api/Menu/inicioMenu`;
- impacto frontend;
- pruebas ejecutadas;
- riesgos residuales.

## CRITERIOS DE ACEPTACION

- No se rompe `/api/Menu/inicioMenu`.
- No se cambia `RaMenuPrincipalDto`.
- No se agregan flags a `remit_dest_interno`.
- Las tablas nuevas tienen integridad referencial.
- Los nodos administrativos estan protegidos por permisos.
- Los permisos se emiten como claims `perm`.
- Front puede pintar el menu sin cambios en `Sidebar`.
- Usuarios sin permisos no ven ni acceden al modulo.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.
