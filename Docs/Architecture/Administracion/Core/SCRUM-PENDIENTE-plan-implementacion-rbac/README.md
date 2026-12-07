# Plan de prompts para completar la administración RBAC

Estado: propuesta de implementación basada en inspección local del 5 de diciembre de 2026. No implementa APIs, no ejecuta SQL, no modifica repos hermanos ni acredita despliegue. SCRUM pendiente; asignar identificadores reales por entrega antes de ejecutarla. Antecedente: [BE-04 y bootstrap](../SCRUM-PENDIENTE-api-permisos-perfil/README.md). Se conserva su contrato original de dos operaciones y su evidencia histórica.

Exploración inicial realizada: [EXPLORACION-EXHAUSTIVA-RBAC.md](EXPLORACION-EXHAUSTIVA-RBAC.md), con fuentes y controladores inspeccionados y contexto vigente. Su cierre de contratos se integra al primer prompt, sin otra entrega de investigación. La planificación anterior se conserva como evidencia histórica.

El [prompt BE-04](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md) está ubicado en esta misma carpeta. Sus SQL y evidencias originales permanecen en la carpeta de antecedentes. [Trazabilidad del traslado y comprobación de enlaces](evidencias/traslado-be04.json).

## Dictamen arquitectónico

Completar la administración mediante un plan maestro y prompts acotados. Las 16 rutas discutidas ya se contrastaron con los controladores locales: son fronteras nuevas propuestas que reutilizan componentes internos. Formalizar sus contratos y decisiones técnicas antes de implementar por entregas verificables. La búsqueda de usuarios para una futura pantalla se trata como contrato adicional explícito; no se añade silenciosamente al inventario.

Lo existente no equivale a lo propuesto:

| Componente inspeccionado | Estado y decisión |
|---|---|
| `POST /api/accout/ValidaUserAplicacion` y flujo de inicio de Gestión | Autenticación existente. Conservar ruta/contrato y comprobar emisión de claims mediante login real; no crear otro login RBAC. |
| `POST /api/Menu/inicioMenu` | Menú existente. Consumidor del RBAC; conservar contrato y filtrado, no crear otro menú. |
| `RbacPermissionRepository` / `RbacPermissionService` | Métodos internos de permisos efectivos y requisitos de menú. Reutilizar semántica y acceso a datos; no contarlos como endpoints administrativos públicos. |
| `AdministracionClaimsProvider` / `PermissionClaimsOrchestrator.BuildAsync` | Ya convierten permisos efectivos `ADM_*` en claims `perm` en el flujo de Gestión inspeccionado. No programar un emisor por cada código nuevo ni suponer cobertura idéntica de todos los flujos de login. |
| `PermissionCatalogRegistry` / `AuthorizationExtensions` | Registran GD/WF/WFD/RA; incorporar explícitamente políticas administrativas en la extensión modular y verificar su resolución. Insertar un permiso en DB no registra la política. |
| `POST /api/seguridad/TestUserClaim` | Diagnóstico existente con mecanismo de validación propio. No usarlo como API administrativa de producción ni como sustituto de login/JWT y autorización viva. |
| `PermisosVisorPdfController` | Permisos de implementación del visor PDF; no equivalen al catálogo administrativo ni a sus asignaciones. |
| Asistente `Tools/administracion-local` | Consulta y planificación local, exportación SQL y verificación. Reutilizar reglas/fixtures como antecedentes, no copiar su sesión local, selección de conexiones o ejecución DBA a la API productiva. |

No se encontraron controladores públicos de las 16 rutas RBAC candidatas en `DocuArchi.Api/Controllers` y `DocuArchiCore/Controllers` inspeccionados. Esto es una observación del checkout local, no certificación de un servidor desplegado. [Fuentes, commits y límites](evidencias/revision-plan.json).

## Brechas que cambian el plan

1. **Auditoría incompleta para el nuevo alcance.** `Sql/02-auditoria-permisos-perfil.sql` exige `id_permiso` y `permiso_codigo` no nulos: no sirve directamente para crear/editar perfiles ni para usuario–perfil. Diseñar una ampliación aditiva o tablas complementarias y la idempotencia entre familias antes de habilitar escrituras. No inventar un permiso ficticio ni alterar las evidencias/filas existentes.
2. **Capacidades insuficientes.** El bootstrap actual registra solamente `ADM_RBAC_ASIGNAR` y `ADM_RBAC_REVOCAR`, para permiso–perfil. Definir capacidades distintas para consultas, ciclo del perfil, usuario–perfil y auditoría; provisionarlas manualmente. No interpretar esas dos capacidades como autorización universal.
3. **Delegación indirecta.** Asignar/reactivar un perfil concede su unión activa de permisos; activarlo puede afectar a todos sus miembros. La política de delegación debe revisar las capacidades contenidas y sus cambios concurrentes, no solo el nombre del perfil.
4. **Revocación y múltiples perfiles.** La relación usuario–perfil es múltiple y su PK es compuesta. Revocar una relación no elimina otra vía de concesión. Un JWT anterior no se modifica por un UPDATE: distinguir permisos efectivos actuales de claims emitidos.
5. **Ciclo del perfil.** Crear, editar y activar/desactivar son responsabilidades diferentes. Crear vacío; código inmutable; conservar relaciones e historia. Antes de reactivar, revisar qué relaciones activas volverían a producir permisos. No diseñar borrado físico.
6. **Selección de personas.** Las 16 rutas no incluyen búsqueda de usuarios. el primer prompt debe identificar un endpoint autorizado reutilizable; si no existe, justificar una consulta acotada adicional sin crear otro directorio de identidad ni exponer datos innecesarios.
7. **Pérdida de causa.** La lectura RBAC actual puede devolver `SourceAvailable=false` sin detalle de causa. La API nueva debe preservar el diagnóstico disponible sin romper consumidores existentes; fuente indisponible produce 503, no una lista vacía presentada como lectura correcta.
8. **Contexto global histórico.** `openspec/context/multi-repo-context.md` describe un estado anterior y se conserva. El [contexto acotado actualizado](CONTEXTO-MULTIREPO-RBAC.md) registra los HEAD reales de esta exploración y dos checkouts React distintos. Transportar este baseline y verificar deltas antes de crear el cambio multi-repo; no repetir un escaneo general ni usar ramas históricas como estado actual.

## Inventario candidato y asignación de prompts

Base propuesta: `/api/administracion/seguridad/rbac`. La exploración reconcilia su ausencia como fronteras públicas y su reutilización interna. el primer prompt formaliza los contratos ampliados; asignar/revocar permiso–perfil ya tiene contrato propuesto en BE-04.

| ID | Método y ruta relativa | Objetivo | Prompt |
|---|---|---|---|
| R01 | GET `/perfiles` | Listar/buscar perfiles con filtros y paginación. | 01 |
| R02 | GET `/perfiles/{perfilCodigo}` | Consultar detalle del perfil. | 01 |
| R03 | GET `/permisos` | Consultar permisos administrativos existentes. | 01 |
| R04 | GET `/perfiles/{perfilCodigo}/permisos` | Consultar relaciones y estado independiente de perfil/permiso/enlace. | 01 |
| R05 | GET `/perfiles/{perfilCodigo}/usuarios` | Consultar miembros e impacto, con paginación. | 01 |
| R06 | GET `/usuarios/{usuarioId}/perfiles` | Consultar asignaciones múltiples y estado de cada relación/perfil. | 01 |
| R07 | GET `/usuarios/{usuarioId}/permisos-efectivos` | Consultar unión administrativa actual y perfiles de origen; no emitir un token. | 01 |
| R08 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/asignar` | Asignar o reactivar explícitamente una relación, conservando las demás. | 02 |
| R09 | POST `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar` | Desactivar la relación concreta y conservar su auditoría. | 02 |
| R10 | POST `/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/asignar` | Asignar o reactivar un permiso delegable. | BE-04 |
| R11 | POST `/perfiles/{perfilCodigo}/permisos/{permisoCodigo}/revocar` | Desactivar una relación permiso–perfil, sin DELETE. | BE-04 |
| R12 | POST `/perfiles` | Crear perfil vacío, con código único y auditoría. | 02 |
| R13 | PATCH `/perfiles/{perfilCodigo}` | Editar nombre/descripción; no cambiar código, miembros o permisos. | 02 |
| R14 | POST `/perfiles/{perfilCodigo}/activar` | Activar con revisión de impacto y de toda concesión que se recuperaría. | 02 |
| R15 | POST `/perfiles/{perfilCodigo}/desactivar` | Desactivar globalmente preservando relaciones/historia. | 02 |
| R16 | GET `/auditoria` | Consultar eventos con filtros, paginación y permiso específico. | 01 |

## Orden de ejecución y dependencias

El plan vigente tiene **tres archivos de ejecución**. La exploración ya está realizada y las pruebas/cierre se integran en cada entrega. [Índice](PLAN-DE-PROMPTS.md).

| Orden | Archivo que se ejecuta | Alcance | APIs propuestas |
|---:|---|---|---:|
| 1 | [PROMPT-01-BASE-Y-CONSULTAS-RBAC.md](PROMPT-01-BASE-Y-CONSULTAS-RBAC.md) | Base segura, ocho consultas y auditoría | 8 |
| 2 | [PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md](PROMPT-02-GESTION-PERFILES-Y-USUARIOS-RBAC.md) | Crear/editar/activar/desactivar perfiles y asignar/revocar usuarios | 6 |
| 3 | [PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md) | Asignar/reactivar y revocar permisos del perfil | 2 |

La segunda entrega consume la base de la primera; BE-04 consume esa misma base y completa la integración con la gestión de perfiles/usuarios. Las versiones anteriores se conservan en el [respaldo histórico único](evidencias/HISTORICO-RBAC.zip), sin copias de prompts Markdown en los subdirectorios.

## Alcance y límites de esta planificación

- ERR-01..08 aplica a los futuros contratos/API; exigir evidencia HTTP serializada, sanitización, causa, correlación, compatibilidad y Production. Esta revisión documental no la produce.
- LEG-01..08 aplica a métodos C# futuros nuevos/modificados, interfaces y constructores. Aquí no se modificó C#.
- DOC-01..08 se exige al cierre de cada implementación adoptante. El plan identifica fuentes y límites; no inventa firmas, diagramas o casos ya implementados ni acredita Roslyn.
- Cada implementación tendrá su carpeta `SCRUM-<real>-...` y sus evidencias; no acumularlas en SCRUM-453, SCRUM-488, este plan ni la carpeta histórica BE-04.
- No crear usuarios, permisos nuevos de negocio o menús mediante estas APIs; no ejecutar SQL genérico, DDL/seeds de startup ni publicar automáticamente por ejecutar los prompts.
- Las evidencias de SQL/claim/menu anteriores se conservan como antecedentes. Reutilizar un PASS requiere hashes idénticos y mismo alcance; no acredita los endpoints nuevos.

## Reglas únicas y depuración

[REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) centraliza los requisitos transversales; no es otro prompt. Las 16 rutas pertenecen a una sola entrega cada una. Se retiraron copias antiguas y tareas repetidas de provisión/infraestructura de BE-04. El [registro de depuración](evidencias/depuracion-solapamientos.json) permite localizar cada versión dentro del respaldo único por ruta y SHA256.
