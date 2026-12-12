## Context

- Jira issue key: SCRUM-506
- Jira summary: RBAC-BE-04 — Asignar y revocar permisos de perfiles (2 APIs)
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-506

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-8649c7faa130adee4652c1ba4b340b6f Fuente: .tmp/rbac-jira-publicacion/03-permisos-perfil.md <!-- opsxj: {"id":"rbac-admin-03-permisos-perfil","group":"backend","summary":"RBAC-BE-04 — Asignar y revocar permisos de perfiles (2 APIs)","dependsOn":["rbac-admin-01-base-consultas","rbac-admin-02-perfiles-usuarios"]} -->

Publicación Jira del prompt: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md
SHA256 original: 2b2165060786426a3525ed80dcd88e47d2dc1d5c4c7477bc3b3194d73f7206f9
Las reglas comunes completas están anexas a RBAC-01, predecesor de este lote. Aplicarlas junto con este prompt; no reconstruir la base en las entregas siguientes. Resolver enlaces locales desde el archivo original indicado.

# PROMPT BE-04 — Asignar y revocar permisos de un perfil administrativo

Estado: instrucciones de implementación, no API implementada. SCRUM pendiente de asignación. No reutilizar SCRUM-453 ni SCRUM-488 para esta implementación.

Exploración previa vigente: [fuentes, contratos, reutilización y ampliación RBAC](EXPLORACION-EXHAUSTIVA-RBAC.md). BE-04 conserva las dos operaciones permiso–perfil de este documento; la asignación de perfiles a usuarios y las demás familias tienen [prompts complementarios](PLAN-DE-PROMPTS.md). Consultar esa exploración antes de implementar y revalidar únicamente cambios de fuentes/requisitos; las propuestas ampliadas de auditoría/delegación deben formalizarse antes de sustituir un contrato de este prompt. La revisión textual histórica corresponde a su versión original conservada en la evidencia de la exploración.

## Identificación en el plan de implementación

Este es el tercer y último archivo del [plan consolidado](PLAN-DE-PROMPTS.md). Conserva su identificador histórico **BE-04** y abarca únicamente **R10/R11: asignar/reactivar y revocar permisos de un perfil**.

Consumir los contratos, seguridad y auditoría del [prompt 01](PROMPT-01-BASE-Y-CONSULTAS-RBAC.md). La gestión de perfiles y sus asignaciones a personas corresponde al [prompt 02](PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md). Reconciliar las adendas aceptadas de auditoría/delegación antes de escribir; no sustituir silenciosamente este contrato. Pruebas, documentación y aceptación integrada forman parte de esta entrega.

## ROL ESPERADO

Actúa como arquitecto senior .NET, especialista en RBAC, MySQL legacy, transacciones y diagnóstico HTTP. Implementa con contratos explícitos y evidencia real; una compilación o aprobación textual no certifica seguridad ni funcionamiento.

## OBJETIVO

Construir dos APIs para asignar/reactivar y revocar **una relación permiso-perfil** de las tablas administrativas existentes. La asignación de un perfil a una persona es otra operación, sobre otra tabla, y queda fuera de estas APIs. No crear una API SQL genérica ni modificar menús como efecto de una concesión.

Crear y modificar funciones C# de producción en Controllers, DTOs, Models, Services y Repository del alcance indicado, aplicando LEG-01..08; no se trata solo de actualizar documentación.

Permisos requeridos: `ADM_RBAC_ASIGNAR` y `ADM_RBAC_REVOCAR`. Consumir su provisión y políticas aceptadas en el prompt 01; el SQL histórico es antecedente y no una tarea de instalación que deba repetirse aquí. Este prompt no crea capacidades, ejecuta bootstrap ni registra de nuevo la base de autorización. Agrega únicamente los casos de uso R10/R11 y sus dependencias específicas.

## CONTEXTO OBLIGATORIO Y TABLAS

Leer el [análisis de fuentes y bootstrap anteriores](../SCRUM-PENDIENTE-api-permisos-perfil/README.md), los prompts BE-01..03 y el [SQL base](../../Sql/01-admin-rbac-menu-base.sql). Contrastar con el checkout al empezar: no asumir que los archivos de una conversación anterior conservan su contenido. Fuentes de repos hermanos se resuelven desde la raíz del coordinador:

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

adm_perfil_permiso **no tiene** revocado_por, revocado_en ni motivo. No agregar esos nombres a un UPDATE sobre el esquema actual ni sobrescribir asignado_por con el revocador. Consumir el contrato y servicio de auditoría/idempotencia aceptados en el prompt 01, conservando motivo, actor, estados y correlación. El [SQL/02 histórico](../SCRUM-PENDIENTE-api-permisos-perfil/Sql/02-auditoria-permisos-perfil.sql) documenta la propuesta inicial permiso–perfil; no crear otra tabla/servicio ni aplicarlo de nuevo como tarea de BE-04.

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

1. Consumir y verificar las políticas ADM_RBAC_ASIGNAR/REVOCAR registradas en el prompt 01, basadas en `perm`. Si no están disponibles, la dependencia está incompleta; no duplicar aquí su registro/infraestructura ni sustituirlas por nombre de perfil, menú o gd.manager.configuracion.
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

## Reglas y alcance de esta entrega

Tipo: API nueva. Alcance exclusivo: R10/R11, asignación/reactivación y revocación permiso–perfil. Consumir seguridad, transacción y auditoría/idempotencia del prompt 01. Mantener los contratos HTTP de este archivo; no implementar aquí usuario–perfil o ciclo de perfil.

Leer y transportar [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) con el prompt; contiene las reglas transversales y la propiedad del soporte compartido. Aplicar explícitamente [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Exigir evidencia HTTP serializada, causa/sanitización/correlación/Production, XML y revisión semántica de métodos afectados, y documentación contrastada con fuentes vigentes. Un PASS textual o build no acredita comportamiento.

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

## CRITERIOS DE ACEPTACION

Dos endpoints autorizados y documentados sobre la base aceptada del prompt 01, cambios/eventos atómicos, prohibición de autodelegación y capacidades reservadas, aislamiento y contrato de errores probados. El estado de provisión de capacidades y auditoría se recibe como dependencia; no se repite el bootstrap o DDL. Evidencias reales de ambas APIs, de login y de cada requisito ERR/LEG/DOC vigente; sin pendientes marcados como PASS.

## ENTREGABLE FINAL

Informe final: archivos/commits por repositorio, SQL realmente provisionado o pendiente, rutas finales, pruebas ejecutadas y resultados, revisión ERR/LEG/DOC, límites de revocación de tokens y procedimiento de bootstrap/reversión. No publicar, mergear ni cambiar visibilidad de repos como efecto de ejecutar este prompt sin una instrucción de entrega correspondiente.

## Cierre integrado del plan consolidado

Además de las pruebas propias exigidas arriba, verificar con las otras entregas el recorrido login real ->consultar ->asignar perfil a una persona ->asignar o revocar un permiso del perfil ->consultar auditoría/permisos efectivos ->nuevo login. Probar múltiples perfiles y ausencia de cambios parciales, autorización vigente, error seguro en Production y compatibilidad de menú/legacy. Conservar evidencias por entrega/SCRUM y no acreditar APIs pendientes por un build o prompt-review.

La entrega autorizada aplica el procedimiento del proyecto ante límites de Actions: ventana pública explícita, validación, merge tras comprobar resultado y retorno a PRIVATE en finally aun si falla. Verificar privacidad final; este prompt no autoriza publicación, cambio de visibilidad o SQL real por sí mismo. OPSXJ-MANAGED-END:opsxj-prompt-8649c7faa130adee4652c1ba4b340b6f

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-506-rbac-be-04-asignar-y-revocar-permisos-de.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | validación y revisión vigente |
| 2 | MiApp.DTOs | implementation | repo_build | none | validación y revisión vigente |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | dependencias publicadas y validación |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | dependencias publicadas y validación |
| 5 | DocuArchi.Api | consumer | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | dependencias publicadas, pruebas HTTP/MySQL y revisión |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | integración final y revisión vigente |
## Decisiones de implementacion SCRUM-506

- Contexto regenerado: openspec/context/multi-repo-context.md; cinco repos satelite con diff funcional y Core coordinador.
- Rutas homólogas confirmadas en el ticket y los checkouts: Controllers/DTOs/Models/Repositorio/Service bajo Administracion/Seguridad/Rbac. No se crean tablas ni políticas ni se modifican menús, login o Program.cs.
- Contrato POST R10/R11 con Idempotency-Key UUID D; cuerpo cerrado motivo/estadoEsperado, motivo Trim 1..250 latin1. Respuesta con siete campos PascalCase conforme al serializador inspeccionado, AppResponses y correlación actual. No se añade huella de impacto del contrato distinto de SCRUM-505.
- Base aceptada de SCRUM-504: IRbacRegistroComandoRepository admite perfil_permiso y guarda los comandos nuevos en adm_rbac_gestion_evento. Esta decisión vigente concilia la mención inicial de adm_rbac_evento del prompt BE-04: esa tabla conserva únicamente historia anterior y la vista consulta ambos orígenes. No se duplica auditoría ni DDL.
- La sesión existente amplía únicamente su lista cerrada de inserción para adm_perfil_permiso. El repositorio específico usa QueryOptions y la misma conexión/transacción prestada. Revocar solo cambia activo; no-op conserva asignado_en/por. La exclusión serializa autoridad, recurso, key y evento bajo el cerrojo común.
- Delegabilidad se decide sobre el estado leído dentro de la unidad: perfiles propios/reservados y permisos no ADM_/ADM_RBAC_ quedan excluidos. La autoridad actual se valida antes de replay; mismo actor/key/cuerpo normalizado conserva resultado, otra huella da 409. No hay versión ABA ni invalidación general de JWT.
- ERR-01..08 se aplica como new_api con fábrica existente; tests observan HTTP Production, causa, sanitización y logs. LEG-01..08 se aplica a métodos afectados y XML; DOC-01..08 al cierre local, sin cambios CI. Handoff: TRASPASO-REPOS.md de la carpeta propia.
- Documentación propia: Docs/Architecture/Administracion/Core/SCRUM-506-api-permisos-perfil, con enlaces a SCRUM-504/505 y evidencia propia. Las modificaciones privadas API y lockfile ajeno se preservan por hash.
- Validación primaria: suite administrativa completa sobre MySQL 5.1.37 físicamente aislado en 14351, dos bases sintéticas, HTTP Production y E2E con login real y host temporal separado. Los JWT del contrato unitario no sustituyen el E2E. El recorrido no incluye React ni certifica despliegue productivo.
- Antes de pruebas administradas se registra entrega local development del orquestador, con commits por repo y configuración ajena preservada. No se publica/mergea ni cambia visibilidad automáticamente.
