# Diseño SCRUM-504: base segura y consultas RBAC

## Context
Fuente: PROMPT-01 y REGLAS-COMUNES en `Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/`. Reutilizar EXPLORACION-EXHAUSTIVA-RBAC.md y sus fuentes; revalidar deltas. Contexto regenerado obligatorio: `openspec/context/multi-repo-context.md`; baseline: `openspec/context/OPSXJ_BACKEND_RULES.md`.
Esquema: spec-driven. La validación estructural inicial no constituye aprobación de implementación. Rutas funcionales ya fijadas por el prompt, no requieren nueva confirmación. SQL base y esquema histórico versionados son referencia, no evidencia de un destino real.

## Decisions
| ID | Decisión vinculante |
|---|---|
| D-01 | Reutilizar `IRbacPermissionService`, emisor ADM y menú existentes sin alterar su contrato. Construir proyecciones administrativas propias en DTOs/Models. |
| D-02 | Resolver actor positivo desde `usuarioid` y `uid` coherentes, empresa `emp`, módulo numérico `mod` y nombre `modName`. Catálogo explícito de ámbitos de Gestión aislados en configuración del servidor, alias existente en IDbConnectionFactory y coincidencia exacta con claims. Sin configuración acreditada, fallar cerrado 503; claims incompatibles, 403. Ningún alias/actor/tenant del request. |
| D-03 | Registrar las nueve políticas ADM_RBAC_* mediante AddAdministracion. R01..R07 exigen ADM_RBAC_CONSULTAR y R16 ADM_RBAC_AUDITORIA_CONSULTAR. Exigir token autenticado/capacidad y reautorizar contra usuario, perfil, enlace y permiso activos actuales. Fuente caída 503, autoridad ausente 403, sin revelar recursos antes de autorizar. |
| D-04 | Fijar delegación futura: ADM_ de negocio delegable sin exigir acceso documental personal al actor; ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC reservados exclusivamente a bootstrap/DBA. Denegar modificar perfiles propios/reservados y autoasignación/reactivación; revisar todos los permisos/miembros al asignar o activar. No implementar comandos fuera de SCRUM-504. |
| D-05 | Paginación page>=1, pageSize 1..100 (defecto 25), offset comprobado, total real del filtro, orden estable por código/ID y snapshot consistente. Búsqueda acotada max120; filtros activos y de enlace independientes. IDs HTTP uint positivos; códigos canónicos `[A-Z][A-Z0-9_]{0,79}`. R03 módulo max80. Campos identidad mínimos: ID/login/estado, sin email/nombre personal completo. |
| D-06 | Una conexión aprobada y transacción InnoDB para cada unidad; QueryOptions/engine y parámetros construidos en Repository. Sesión prestada no confirma/cierra recursos. Mantener causa primaria/secundaria con DatabaseOperationDiagnostics; commit incierto distinguible. Escrituras futuras bloquean primero autoridad/perfil padre en orden estable; fixture debe probar serialización de ausencia y revocación simultánea. |
| D-07 | Tabla aditiva `adm_rbac_gestion_evento` para las tres familias con permiso/destinatario opcionales según familia, antes/después mínimos, actor, motivo privado, correlación y resultado. Key UUID ASCII binaria única global por base de comandos API, huella SHA256 incluye familia/actor/recurso/motivo/expectativa. Conservar `adm_rbac_evento` histórico; R16 identidad compuesta origen/id, sin duplicación o permiso ficticio. |
| D-08 | Contratos de comandos futuros: motivo 1..250 representable en latin1, expectativa explícita, Idempotency-Key UUID. Clave conocida se reautoriza; misma huella reproduce resultado persistido (creación 201 con mismo ID), distinta 409. No-op conserva auditoría y no renueva asignación. No borrar relaciones ni auditoría. Error de commit => resultado incierto conciliable por misma key. |
| D-09 | SQL aditivo manual separado en prevalidación/DDL/bootstrap/reversión; DBA revisa motor, columnas, índices, charset y ventana concurrente. DDL implica commit: no prometer rollback de CREATE. Ensayo DML termina ROLLBACK; aplicación requiere copia revisada explícita. Cero startup/migración/API que provisione. |
| D-10 | AppResponses conserva success/message/data/meta/errors y PascalCase interno observado con PropertyNamingPolicy=null. Usar catálogo/descriptor/fábrica RBAC coherentes con patrones existentes; errores públicos cerrados con Stage/Operation/TechnicalCode/TechnicalDetail controlados y RequestId. Conservar causa interna incluso QueryResult.Success=false, nunca mensajes crudos. Logs sin body/motivo/SQL/secretos/PII, correlacionados. |
| D-11 | R07 calcula unión ADM activa con orígenes por permiso mediante consultas acotadas al destinatario. No emite JWT. Fuente indisponible nunca se transforma en 200 vacío. R16 filtros fechados/tipo/perfil/actor/destinatario y procedencia, acceso específico; no exponer motivo privado por defecto ni confundir correlación histórica con request actual. |
| D-12 | Aceptación local: ocho rutas HTTP serializadas en Production, política/DI, seguridad, paginación, fallos/causa/sanitización/logs, fixture externo y concurrencia/shared support, login real Gestión y menú/claims. Identificar motor/proveedor realmente probados; MySQL 5.7 no certifica 5.1. Pendientes no son PASS. ERR/LEG/DOC y evidencia actual antes de publish. |

## Contratos HTTP
Base `/api/administracion/seguridad/rbac`. GET R01 `/perfiles`, R02 `/perfiles/{perfilCodigo}`, R03 `/permisos`, R04 `/perfiles/{perfilCodigo}/permisos`, R05 `/perfiles/{perfilCodigo}/usuarios`, R06 `/usuarios/{usuarioId}/perfiles`, R07 `/usuarios/{usuarioId}/permisos-efectivos`, R16 `/auditoria`.
200 para consultas válidas (incluye vacío); 400 parámetros inválidos, 401 autenticación ausente/inválida, 403 ámbito/capacidad denegada, 404 perfil/persona inexistente después de autorizar, 503 fuente/provisionamiento/ámbito acreditado indisponibles, 500 fallo inesperado controlado. No devolver 204 ni un usuario centinela para listados vacíos.
R01 perfil: ID/código/nombre/descripción/activo/auditoría de metadatos. R03 permiso: ID/código/nombre/descripción/módulo/activo. R04: estados perfil/permiso/enlace separados. R05/R06: estado persona/perfil/asignación y autoría independiente. R07: código y perfiles de origen activos, deduplicados. R16: origen/id/familia/operación/perfil/destinatario o permiso/actor/fecha/estados/cambio/correlación histórica; motivo privado omitido salvo contrato posterior aprobado.
Filtros cerrados, parametrizados y documentados; no QueryOptions/orden/SQL del cliente. Búsqueda literal sin comodines inadvertidos. Resolver conteo y filas bajo la misma vista de lectura.

## Responsabilidades y rutas
DocuArchi.Api: Controllers/Administracion/Seguridad/Rbac y Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs. Controller delgado `[ApiController]`/`[Authorize]`, sin SQL/repository.
MiApp.DTOs: DTOs/Administracion/Seguridad/Rbac. MiApp.Models: Models/Administracion/Seguridad/Rbac. MiApp.Services: Service/Administracion/Seguridad/Rbac (interfaces junto a implementación, autorización/casos/mapping/diagnóstico). MiApp.Repository: Repositorio/Administracion/Seguridad/Rbac (interfaces junto a implementación, SQL parametrizado, unidad/sesión).
AutoMapper para proyecciones cuando corresponda; nunca decide identidad/autoridad. DI modular en AddAdministracion, sin registros nuevos individuales en Program.cs. Core coordina pruebas, SQL manual, documentación y OpenSpec. Abstractions y UI solo contexto. Prohibido introducir EF/infraestructura paralela.

## Compatibilidad, entrega y reversión
No modificar DTOs internos incompletos para simular contratos nuevos; nuevas proyecciones. No renombrar lectores históricos ajenos. No nuevas rutas de login/directorio/menú. Reversión runtime retira registro/pantalla RBAC; auditoría permanece para conservar historia. Reversión SQL se revisa por DBA y solo revierte concesiones trazables de esta instalación, sin DROP de eventos productivos.
Soporte compartido aceptado aquí se consume en SCRUM-505 y SCRUM-506; sus pruebas integradas repiten login/efectivos/auditoría al incorporar escrituras.

## Normas y traspaso
Normas obligatorias: `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` ERR-01..08, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` LEG-01..08 y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` DOC-01..08. Aplicarlas al diseño, código y pruebas; conservar causa, diagnóstico público controlado en Production, correlación y compatibilidad. Registrar evidencia real por requisito en architecture-review.json.apiErrorReview y revisión semántica por miembro/hash en codeReadabilityReview. Nombres C# nuevos/modificados en español y XML útil con parámetros/retornos reales; excepciones de compatibilidad justificadas. Sin renombrado histórico general. Documentación propia por SCRUM contrastada con código, símbolos, firmas, cuatro diagramas y casos. Los repos hermanos deben recibir estos enlaces explícitos, porque AGENTS del coordinador no se hereda. Un PASS de prompt-review, inventario o build no acredita comportamiento.


## Ampliación backend autorizada: D-13 a D-17

Solicitud de implementación posterior al análisis C01–C09. Contexto actualizado: `openspec/context/multi-repo-context.md`. Se conserva la entrega histórica y se ejecutan las ampliaciones en el mismo cambio SCRUM-504. React, incluidos documentación y pruebas, queda fuera de escritura. API/DTOs/Models/Services/Repository mantienen sus rutas de área y DI existentes; ERR/LEG/DOC se aplican también a la ampliación.

| ID | Decisión vinculante |
|---|---|
| D-13 | Añadir GET `/perfiles/{perfilCodigo}/catalogo-permisos`, capacidad ADM_RBAC_CONSULTAR. Retorna RbacPermisoContextualDto[] sin alterar R03/R04: PerfilCodigo/PerfilActivo, Permiso, EstadoAsignacion (ausente/activo/inactivo), RelacionActiva nullable, AsignadoEn nullable y AsignadoPor nullable. EstadoAsignacion como filtro admite activo/inactivo/ausente/sin_asignar; este último incluye ausente e inactivo. Page/PageSize/Buscar/Modulo/Activo filtran catálogo; Activo refiere al permiso. Rechazar RelacionActiva y filtros ajenos. Autorizar antes de comprobar perfil; LEFT JOIN fijo, parámetros y conteo/página en la unidad RepeatableRead DapperCrud. No conceder permisos. |
| D-14 | Añadir a RbacPerfilDto cuatro contadores long: PermisosVinculados (todos los enlaces), PermisosActivos (enlace+permiso activos), UsuariosVinculados (todas las membresías), UsuariosActivos (membresía+persona activos). Se calculan en R01/R02/R06 sin variar por filtros de página y son configuración independiente de Activo del perfil; no certifican acceso efectivo ni impacto de escritura. R05 añade OtrosPerfilesActivos (otros perfiles activos con membresía activa, excluido el perfil actual, independiente del estado de la persona). Subconsultas agregadas indexadas en una consulta acotada, sin peticiones por fila ni conexiones nuevas. |
| D-15 | Las consultas de autocompletado de radicación/workflow existentes tienen contrato contextual y autoridad distintos; no se acreditan como directorio administrativo. Añadir GET `/usuarios` con ADM_RBAC_CONSULTAR sobre remit_dest_interno del ámbito acreditado. Proyección UsuarioId/Login/UsuarioActivo, Page/PageSize/Buscar literal por ID/login/Activo, orden Login+UsuarioId. Incluye personas sin membresía; no nombres completos/áreas/emails ni restricciones documentales ajenas. No permite elegir base/actor desde request. |
| D-16 | R07 conserva Codigo y PerfilesOrigen:string[], añade Nombre/Descripcion/Modulo y PerfilesOrigenDetalle:[{Codigo,Nombre}]. Orígenes completos de permisos de la página consultados en una sola lectura acotada al destinatario e IDs paginados bajo el mismo snapshot; no pierde otras vías activas ni emite JWT. |
| D-17 | R16 conserva Id numérico y añade IdExacto decimal invariant y ClaveEvento=Origen+':'+IdExacto. Representación calculada desde ulong antes de serializar, sin redondeo. Se conserva motivo privado excluido, búsqueda por perfil, filtros/capacidad independientes, envoltorio y códigos/estados existentes. No convertir GET a POST dinámico ni cambiar naming global. |

Las dos rutas nuevas son decisiones concretas para las brechas acreditadas, no comandos de SCRUM-505/506. Solo se aceptan tras contrato HTTP Production, pruebas unitarias/integración/E2E HTTP con fixture aislado y evidencia ERR/LEG/DOC actual. Ningún resultado certifica UI React. La validación documental se actualiza para diez APIs con cuatro diagramas propios cada una.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/805

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contratos aditivos y build del repositorio correctos |
| 2 | MiApp.Models | implementation | repo_build | none | Modelos internos aditivos y build del repositorio correctos |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | Queries autorizadas, snapshot y fixture MySQL correctos |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Mapping, filtros, errores y compatibilidad correctos |
| 5 | DocuArchi.Api | consumer | repo_build | MiApp.Services, MiApp.DTOs, MiApp.Models, MiApp.Repository | Contrato HTTP Production y políticas correctos |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Cinco PR backend mergeadas, reconstrucción integrada y API acreditadas, ERR/LEG/DOC vigentes |

La secuencia conserva los contratos previos y añade proyecciones/rutas. Repos sin impacto (Abstractions/Web) permanecen sin PR. React no participa. El flujo publica y verifica CI según cada fila; no marcar una validación local como CI remoto ni fusionar con checks pendientes o fallidos.
