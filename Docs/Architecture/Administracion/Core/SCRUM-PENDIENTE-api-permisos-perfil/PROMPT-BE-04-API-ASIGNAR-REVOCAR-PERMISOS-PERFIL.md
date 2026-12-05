# PROMPT BE-04 — Asignar y revocar permisos de un perfil administrativo

Estado: instrucciones de implementación, no API implementada. SCRUM pendiente de asignación. No reutilizar SCRUM-453 ni SCRUM-488 para esta implementación.

## ROL ESPERADO

Actúa como arquitecto senior .NET, especialista en RBAC, MySQL legacy, transacciones y diagnóstico HTTP. Implementa con contratos explícitos y evidencia real; una compilación o aprobación textual no certifica seguridad ni funcionamiento.

## OBJETIVO

Construir dos APIs para asignar/reactivar y revocar **una relación permiso-perfil** de las tablas administrativas existentes. La asignación de un perfil a una persona es otra operación, sobre otra tabla, y queda fuera de estas APIs. No crear una API SQL genérica ni modificar menús como efecto de una concesión.

Crear y modificar funciones C# de producción en Controllers, DTOs, Models, Services y Repository del alcance indicado, aplicando LEG-01..08; no se trata solo de actualizar documentación.

Permisos que habilitan estas operaciones: `ADM_RBAC_ASIGNAR` y `ADM_RBAC_REVOCAR`. El SQL adjunto los registra y los vincula exclusivamente al perfil de bootstrap `ADMIN_SEGURIDAD_RBAC`; no son permisos existentes verificados en una base real. Registrar datos no sustituye registrar las políticas de autorización del servidor.

## CONTEXTO OBLIGATORIO Y TABLAS

Leer el [análisis de fuentes](README.md), los prompts BE-01..03 y el [SQL base](../../Sql/01-admin-rbac-menu-base.sql). Contrastar con el checkout al empezar: no asumir que los archivos de una conversación anterior conservan su contenido. Fuentes de repos hermanos se resuelven desde la raíz del coordinador:

- `../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs`: resolución de permisos activos y menú; su contrato es de lectura y convierte errores en SourceAvailable=false. No reutilizar ese resultado como si conservara siempre la causa de una escritura.
- `../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs` y `PermissionClaimsOrchestrator.cs`: emisión de claims canónicos `perm` para códigos `ADM_` desde servidor.
- `../MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs`: identidad `usuarioid`/`uid`, login y HasPermission, con comparación ordinal sin distinguir mayúsculas.
- `../MiApp.Services/Service/Seguridad/Autorizacion/Extensiones/AuthorizationExtensions.cs` y `Permisos/PermissionCatalogRegistry.cs`: catálogo actual de políticas estáticas GD/WF/WFD/RA; no incluye por sí solo los códigos administrativos registrados en SQL.
- `../DocuArchiCore.Abstractions/Security/ISesionActual.cs`: DefaultDbAlias y contexto empresarial del servidor. Inspeccionar su resolución real antes de usarlo como frontera de ámbito.
- `../MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.cs`: IDapperCrudEngine/IDapperCrudTransactionalEngine y operaciones sobre conexión/transacción; QueryOptions, filtros parametrizados y comprobación de QueryResult.Success.
- `../MiApp.Repository/Repositorio/DataAccess/DbConnectionFactory.cs`: fábrica de conexión por alias aprobado.
- `../MiApp.Repository/Repositorio/GestorDocumental/Common/Audit/ILogDocuarchiRepository.cs`: exige IdTran, gabinete y ruta documental; no inventar esos datos para registrar un cambio RBAC. Ver propuesta aditiva de auditoría en SQL/02.
- `../MiApp.DTOs/DTOs/Utilidades/AppResponses.cs`: conservar serialización real de success/message/data/meta/errors; no crear un envoltorio paralelo.

| Tabla existente | Papel en esta implementación |
|---|---|
| adm_perfil | Perfil destino, estado activo y PK id_perfil; codigo único |
| adm_permiso | Permiso destino y capacidad del operador; codigo único, modulo y estado activo |
| adm_perfil_permiso | Relación que se crea/reactiva o desactiva; PK compuesta (id_perfil,id_permiso), activo, asignado_en, asignado_por |
| adm_usuario_perfil | Solo lectura para autorización viva e impacto: usuarios que pertenecen a un perfil. Estas APIs no asignan ni revocan usuarios |
| remit_dest_interno | Identidad del operador del servidor; PK referenciada por auditoría. No duplicar usuarios |
| adm_menu_permiso / ra_menu_principal | Consumidores indirectos del cambio de permisos; sin DML ni nuevas opciones de menú desde estas APIs |

adm_perfil_permiso **no tiene** revocado_por, revocado_en ni motivo. No agregar esos nombres a un UPDATE sobre el esquema actual ni sobrescribir asignado_por con el revocador. Usar la tabla aditiva propuesta `adm_rbac_evento`, con instalación manual separada, para conservar motivo, actor, estado anterior/posterior, idempotencia y correlación. El [SQL/02](Sql/02-auditoria-permisos-perfil.sql) es propuesta nueva, no evidencia de tabla existente.

## ALCANCE Y RUTAS CANÓNICAS

| Repositorio | Ruta física objetivo |
|---|---|
| DocuArchi.Api | `Controllers/Administracion/Seguridad/Rbac/PermisosPerfilController.cs` |
| MiApp.DTOs | `DTOs/Administracion/Seguridad/Rbac/PermisosPerfil/` |
| MiApp.Models | `Models/Administracion/Seguridad/Rbac/PermisosPerfil/` |
| MiApp.Services | `Service/Administracion/Seguridad/Rbac/PermisosPerfil/` |
| MiApp.Repository | `Repositorio/Administracion/Seguridad/Rbac/PermisosPerfil/` |
| DocuArchi.Api DI | `Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs` |

Controller con `[ApiController]`, `[Authorize]`, Swagger/OpenAPI y delegación al service/use case. Sin SQL ni acceso directo a repositories desde controller. Interfaces y clases en el mismo archivo cuando corresponda al patrón del repositorio. Flujo API -> Service -> AutoMapper -> Repository; AutoMapper solo para DTO/modelo y nunca para decidir autorización o aceptar campos de actor/ámbito.

Repository obligatorio mediante `DapperCrudEngine` + `QueryOptions` y sus métodos transaccionales disponibles. Reutilizar IDbConnectionFactory para una misma conexión del alias validado. No encadenar métodos que abren conexiones independientes como si compartieran transacción. No modificar el engine genérico salvo necesidad demostrada y pruebas de regresión. No hacer SQL desde Services ni DDL/seeds/startup automático.

Extender la DI modular existente; Program.cs se limita a la llamada de alto nivel `builder.Services.AddAdministracion(builder.Configuration)` si ya existe o corresponde integrarla. No agregar registros individuales AddScoped/AddTransient/AddSingleton/AddHostedService allí. Verificar que el módulo de seguridad registra también las políticas nuevas, sin consultas DB durante el registro de DI.

Fuera de alcance: asignar perfiles a usuarios, crear usuarios/perfiles/permisos mediante HTTP, administrar el menú, cambiar la API de storage OCR, frontend React y cambios del asistente local. SQL/01 puede habilitar expresamente un primer operador como bootstrap manual; eso no implementa una API usuario-perfil.

## CONTRATO DE LOS DOS ENDPOINTS

Ambas operaciones son POST con comando explícito, evitando exigir body de DELETE. No se inventan rutas históricas: son contratos nuevos propuestos.

| Operación | Ruta | Capacidad obligatoria |
|---|---|---|
| Asignar o reactivar permiso del perfil | `POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/asignar` | ADM_RBAC_ASIGNAR |
| Revocar permiso del perfil | `POST /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/revocar` | ADM_RBAC_REVOCAR |

Header obligatorio `Idempotency-Key`: UUID textual de 36 caracteres, normalizado a minúsculas. Body cerrado por DTO, sin modificar globalmente el binding de APIs existentes:

```json
{"motivo":"Cambio autorizado de funciones","estadoEsperado":"ausente"}
```

motivo: texto no vacío tras Trim, 1..250 caracteres y representable por el charset real del destino. estadoEsperado: `ausente`, `activo` o `inactivo`. Códigos: 1..80 para perfil, 1..120 para permiso, alfabeto administrativo canónico A-Z/0-9/guion bajo; rechazar variantes ambiguas sin renombrar registros históricos. No recibir usuarioId, operadorId, login, base, alias, empresa, SQL ni flags de privilegio en body/query/headers personalizados. La identidad proviene del JWT validado y el ámbito de la resolución autorizada del servidor.

Éxito 200, incluso sin cambios, dentro de AppResponses<T>. data: perfilCodigo, permisoCodigo, estadoAnterior, estadoActual, cambioAplicado, usuariosAfectados, requiereNuevoLogin. Los dos estados usan los mismos tres literales; estadoActual será activo/inactivo/ausente según el resultado. UsuariosAfectados cuenta miembros de perfil con asignación activa, no equivale a sesiones/token invalidados. requiereNuevoLogin es true cuando cambia una relación que afecta a la emisión de permisos, sin afirmar invalidación automática de JWT anteriores.

| Condición | HTTP / código estable propuesto |
|---|---|
| Body/código/idempotency key inválido | 400 / RBAC_SOLICITUD_INVALIDA |
| No autenticado | 401 / contrato de autenticación actual, no reemplazar globalmente |
| JWT o autorización viva sin capacidad necesaria | 403 / RBAC_OPERACION_NO_AUTORIZADA |
| Capacidad reservada, perfil protegido o autoadministración | 403 / RBAC_DELEGACION_NO_PERMITIDA |
| Perfil o permiso inexistente dentro del ámbito autorizado | 404 / RBAC_RECURSO_NO_ENCONTRADO |
| Perfil/permiso inactivo, estado cambiado o key reutilizada con otro comando | 409 / RBAC_ESTADO_EN_CONFLICTO |
| Esquema/auditoría/fuente de autorización no disponibles | 503 / RBAC_DEPENDENCIA_NO_DISPONIBLE |
| Fallo inesperado | 500 / RBAC_OPERACION_FALLIDA |

Los códigos nuevos son propuestas de este contrato. Mantener los códigos y significado de message de consumidores existentes; adaptar la frontera nueva al envelope real. Para 401 no crear un login alternativo ni cambiar todos los challenges existentes. En las denegaciones propias de estas APIs conservar diagnóstico público seguro/correlación, sin revelar existencia de perfiles a actores no autorizados.

## AUTORIZACIÓN Y FRONTERA DE DELEGACIÓN

1. Registrar dos políticas explícitas para ADM_RBAC_ASIGNAR/REVOCAR en la extensión del módulo administrativo. Basarlas en el claim canónico `perm` y comparación consistente con los códigos de DB. No basta colocar Authorize(Policy=...) si esa política no existe. No usar nombres de perfil, visibilidad del menú o gd.manager.configuracion como sustitutos.
2. Exigir además autorización **viva** del operador sobre las relaciones activas de su DB/ámbito: usuario-perfil, perfil, perfil-permiso y permiso. Un JWT viejo con claim administrativo no autoriza estas mutaciones si la concesión fue revocada. Ausencia real ->403; indisponibilidad de la fuente ->503 y cero DML. No aceptar permiso a partir de un JWT autogenerado para una prueba de aceptación final.
3. Los destinos actuales de adm_* no tienen columna empresa/tenant: validar aislamiento de base desde configuración y resolución real del servidor. No prometer separación entre organizaciones que comparten esas tablas; bloquear tal ámbito hasta disponer de un contrato verificable. No implementar cambio de alias por parámetro del cliente.
4. Solo permisos administrativos existentes `ADM_*`; no crear códigos ni conceder permisos legacy de otros catálogos que el proveedor administrativo no emite. Los códigos `ADM_RBAC_*` y el perfil ADMIN_SEGURIDAD_RBAC quedan reservados al bootstrap/DBA: estas APIs no pueden otorgar ni retirar su propia autoridad. Documentar esta política para las futuras APIs usuario-perfil.
5. Bloquear cambios sobre perfiles a los que pertenece activamente el operador. Gestionar perfiles propios exige otro administrador autorizado, no una excepción desde el body. No cambiar estas restricciones por el nombre del usuario o por ser root de MySQL.
6. Autorizar antes de revelar recursos, y revalidar relaciones relevantes dentro de la unidad transaccional. Serializar cambios en el perfil objetivo y la autoridad que se usa para decidir con orden estable de locks; probar concurrencia y deadlocks. No afirmar atomicidad ante revocaciones administrativas concurrentes si se autoriza fuera de la transacción y después se escribe sin comprobar.

## TRANSACCIÓN, AUDITORÍA E IDEMPOTENCIA

- Una conexión/alias y una transacción InnoDB para decidir/escribir relación y registrar adm_rbac_evento. Si falla auditoría, rollback del cambio. No usar logdocuarchi con gabinete/ruta/radicado ficticios ni depender exclusivamente de logs de aplicación.
- Resolver IDs por código único del destino; comprobar perfil/permiso activos y operador existente del ámbito. Leer relación con bloqueo según patrón existente; serializar también el caso ausente usando el perfil padre. Validar estadoEsperado bajo esa exclusión.
- Asignación ausente ->INSERT activo=1 y asignado_por/en del servidor; asignación inactiva ->UPDATE activo=1 y nueva asignación auditada; activa con expectativa activa ->200 sin modificar su auditoría anterior. Nunca borrar historia de eventos.
- Revocación activa ->UPDATE solo activo=0; conservar asignado_por/en. Inactiva con expectativa inactiva o ausente con expectativa ausente ->200 sin cambios. No DELETE físico de relación ni desactivar globalmente adm_permiso/adm_perfil. Expectativa que no coincide ->409 sin cambio.
- Releer primero el evento de la key dentro del ámbito y después de autenticar/reautorizar al actor. Huella = operación + códigos + actor + motivo normalizado + estadoEsperado, serializados de forma determinista. Misma key/misma huella y mismo actor ->resultado persistido; distinta huella/actor ->409, sin revelar contenido previo. Guardar también comandos exitosos sin cambios para que el replay sea estable. RequestId identifica cada intento; el evento conserva el original sin reemplazar la correlación del nuevo HTTP.
- La PK de relación y unique de clave_idempotencia son la última defensa frente a carreras; error de unicidad esperado se resuelve como replay/conflicto, no como 500 genérico. No confundir el estadoEsperado con un número de versión completo: no promete detección ABA ni una revisión global de perfil. Probar y documentar esta semántica.
- UTC del servidor y datos permitidos: motivo solo en auditoría privada, nunca en logs/diagnóstico HTTP de error. Evitar persistir tokens, DSN, cuerpos completos o información documental.
- adm_rbac_evento propuesta conserva ambos estados y permite reconstruir transiciones; no sustituir asignado_por con el revocador. SQL de bootstrap tiene auditoría original de adm_*; su instalación es anterior a las APIs y no se presenta como un evento HTTP.
- Reutilizar QueryResult/diagnóstico técnico estructurado del engine y los patrones de excepción existentes que preservan causa. No envolver un error con un texto que elimina InnerException/diagnóstico ni usar ex.Message como respuesta. Falla secundaria de rollback se agrega a la causa principal sin sustituirla.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: los dos comandos HTTP de permisos de perfil, sus validaciones, autorización, persistencia y auditoría; no migración general de errores de otras APIs.

Aplicar [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas, reutilizando ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes o sus equivalentes verificados:

- Separar código público estable, mensaje funcional y diagnóstico técnico. Conservar AppResponses con errors[].Code, errors[].UserMessage, meta.RequestId y el significado funcional de message; data de fallo no contiene un éxito parcial.
- Publicar contexto técnico seguro en meta.Metadata.Stage, Operation, TechnicalCode, TechnicalDetail cuando esté disponible. Conocidos/desconocidos se distinguen; no inventar causa ni convertir un código genérico en diagnóstico aparente.
- Preservar la causa desde Repository a Service y frontera HTTP, incluidos QueryResult.Success=false sin excepción y fallos secundarios de rollback/compensación. No borrar el diagnóstico al mapear un resultado entre capas.
- Sanitizar antes de truncar respuestas y logs. Prohibidos ex.Message crudo, ex.ToString(), SQL, rutas absolutas, stack traces, tokens, passwords, connection strings y datos personales/documentales; usar descripciones controladas para causas del proveedor.
- Correlacionar respuesta y logs por requestId, registrando stage, operation, errorCode, metaStatus, durationMs y usuarioId resuelto cuando pertinente. No registrar motivo, body ni listas de permisos por persona en logs de error.
- Mantener diagnóstico público seguro en Production, visible en Network sin depender de stdout, Development o páginas de excepción. No prometer Console del navegador desde backend.
- Inspeccionar consumidores, serializadores y resolución de HTTP status antes de cambiar contratos existentes; aportar pruebas de compatibilidad de login, menú y APIs vecinas. No modificar el envelope global solo para este módulo.
- Ejecutar pruebas de HTTP serializado, propagación, sanitización, correlación y Production; registrar exactamente ERR-01..08 en architecture-review.json.apiErrorReview con scope=new_api, explicación observada, código/prueba/resultado y SHA256 vigente, comandos realmente ejecutados y resultados. Solo marcar passed cuando exista esa evidencia. Un PASS de prompt-review o build no certifica runtime.

## LEGIBILIDAD Y TRASPASO ENTRE REPOSITORIOS

Aplicar [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) a **todos los métodos C# nuevos o modificados**, interfaces y constructores afectados: nombres descriptivos en español con verbo/objeto, conservar Async y no renombrar código histórico intacto. Ejemplos previstos: AsignarPermisoPerfilAsync, RevocarPermisoPerfilAsync, ValidarDelegacionRbacAsync, RegistrarEventoPermisoPerfilAsync.

XML útil sobre cada método público/privado afectado, firma de interfaz y constructor explícito/primario: summary en español con comportamiento real, param no vacío por cada parámetro real sin sobrantes y returns útil cuando corresponda; documentar errores/efectos sin inventarlos.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio y enlazar el contrato concreto.

LEG-EVIDENCIA: Exigir inspeccion del codigo y registrar revision semantica por miembro y hash SHA256 vigente en architecture-review.json.codeReadabilityReview. Revisar nombre, parámetros, retorno y efectos reales; sourceHash debe corresponder al inventario vigente. Un PASS textual no acredita el significado del codigo.

En cada prompt de traspaso a DocuArchi.Api/MiApp.DTOs/MiApp.Models/MiApp.Services/MiApp.Repository incluir explícitamente los enlaces completos desde el coordinador a ERR, LEG y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), alcance, contratos, rutas de evidencia y commits revisados. AGENTS del coordinador no se hereda allí. Consultar `openspec/context/multi-repo-context.md` y regenerarlo antes de crear un cambio OpenSpec multi-repo; no mezclar con el cambio del asistente local.

## PRUEBAS OBLIGATORIAS

Unitarias sobre interfaces, sin mockear Dapper; integración Repository con MySQL Docker y fixture propio de las tablas existentes/propuesta; contrato HTTP real en Production; DI y E2E real de ambos endpoints mediante `Tools/e2e-agent/` o ruta equivalente justificada. No invocar las nuevas APIs sobre bases reales para validar escritura.

Cubrir como mínimo:

1. 401 sin token; 403 con usuario sin capacidad; políticas registradas sin errores de resolución. Un permiso para asignar no autoriza revocar y viceversa.
2. Token real desde login: operador habilitado por SQL obtiene claims perm nuevos; usuario sin relación no los obtiene; claims legacy y menú conservan comportamiento. Pruebas de login no imprimen JWT ni credenciales.
3. JWT administrativo antiguo tras revocar/desactivar su autoridad: ambas mutaciones denegadas por comprobación viva; fallar fuente de permisos causa 503 sin DML.
4. Asignar ausente, reactivar inactivo, asignar ya activo, revocar activo, revocar ya inactivo y revocar ausente. Verificar campos reales de relación y evento, no solo status HTTP.
5. EstadoEsperado divergente ->409; mismo UUID y cuerpo ->replay; key con otro cuerpo/actor ->409; carreras de key y de relación sin duplicados.
6. Intentos de gestionar ADM_RBAC_*, perfil bootstrap, perfil propio, permiso legacy no ADM_, campos de actor/alias inyectados y recursos de otro destino ->denegados sin cambio.
7. Miembros compartidos y permisos por múltiples perfiles: conteo de miembros afectado correcto; retirar permiso de un perfil no garantiza retirar capacidad que otro perfil también concede. Nuevo login refleja unión real, sin prometer invalidación de JWT previos para las demás APIs.
8. Fallo de auditoría ->rollback; falla principal de escritura con fallo de rollback ->causa principal conservada y secundaria diferenciada; tabla/esquema faltante ->503 y cero DDL automático.
9. Causa conocida/desconocida y QueryResult fallido sin excepción; señuelos sensibles y truncado; correlación de HTTP/logs; diagnóstico seguro en Production. Probar explícitamente las denegaciones de autorización de esta frontera.
10. Dos bases con códigos iguales e IDs distintos; alias resuelto en servidor, sin cruce entre bases y sin asumir separación empresarial dentro de una DB compartida.
11. Validación y compatibilidad latin1/longitudes reales, motivos vacíos y sobrelímite; cancelación/concurrencia antes de commit; decisión de reintento tras respuesta perdida mediante la misma key.

No declarar pruebas pendientes como PASS. Si un motor no se probó, registrar ese límite. El SQL adjunto se valida por separado; probarlo no demuestra implementación de la API.

## DOCUMENTACION TECNICA

Carpeta técnica propia `Docs/Architecture/Administracion/Core/SCRUM-<real>-api-permisos-perfil/` cuando se asigne SCRUM, conservando referencias desde esta carpeta pendiente. Enlazar BE-01..03 y el manual actual como antecedentes; no acumular evidencia nueva dentro de documentación SCRUM-453.

Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Funciones.md, 05-Pruebas.md, 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md. Inventario con repositorio, tipo, ruta, clase/interfaz, nombre exacto, parámetros/tipos, retorno, descripción y dependencias. Contrato técnico independiente por endpoint: request, response, estados, autorización declarada y viva, idempotencia, validaciones y ejemplos sanitizados.

Diagramas: casos de uso, clases, estados y **secuencia técnica de cada endpoint** (asignar y revocar) con transacción/auditoría/errores/replay; documentar DI/autenticación global y límites del JWT. Aplicar DOC-01..08 al cierre de la implementación adoptante, con inventario/firmas/diagramas/casos contrastados contra código real y evidencia local vigente; no certificar correspondencia a símbolos aún no implementados ni añadir tareas a CI.

Archivos mínimos: Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md. La secuencia incluye ambas operaciones con secciones separadas, o documentos adicionales por endpoint. Ubicar documentación existente y actualizar documentación existente de índices/antecedentes mediante enlaces; los cambios propios y evidencias permanecen en la nueva carpeta, sin mezclar distintos SCRUM.

## RESTRICCIONES CRITICAS

Aplicar las plantillas de rutas del estándar local: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` y `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`. Son plantillas, no rutas literales ni una incidencia SCRUM-000 real. Sus destinos concretos son los indicados arriba; la carpeta documental solicitada es Docs/Architecture/Administracion/Core/SCRUM-<real>-api-permisos-perfil/.

No SQL, no acceso directo a repositorios desde controller; delegar a service/use case. Usar extension method modular para DI; Program.cs debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`, resuelto aquí a AddAdministracion, sin registros individuales allí.

Antes de diseñar pruebas E2E, ejecutar inventario local E2E o exploración E2E de Tools/e2e-agent y registrar evidencia de la decisión de reutilización. Ejecutar build, unit tests, pruebas focales, contract, repository, DI y E2E real según el alcance.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

## CRITERIOS DE ACEPTACION

Dos endpoints autorizados y documentados, bootstrap selectivo y esquema de auditoría provisionados manualmente, cambios e idempotencia atómicos, prohibición de autodelegación y capacidades reservadas, aislamiento y contrato de errores probados. Evidencias reales de ambas APIs, de login y de cada requisito ERR/LEG/DOC vigente; sin pendientes marcados como PASS.

## ENTREGABLE FINAL

Informe final: archivos/commits por repositorio, SQL realmente provisionado o pendiente, rutas finales, pruebas ejecutadas y resultados, revisión ERR/LEG/DOC, límites de revocación de tokens y procedimiento de bootstrap/reversión. No publicar, mergear ni cambiar visibilidad de repos como efecto de ejecutar este prompt sin una instrucción de entrega correspondiente.
