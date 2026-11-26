# SCRUM-503 — Propuesta de permisos documentales sobre RBAC existente

Estado vigente: DIFERIDA A UNA SEGUNDA VERSIÓN por decisión del usuario, que considera que la normalización complicaría la administración en esta entrega. Esta propuesta completa se conserva como exploración histórica; sus cambios de integración, alternativas de SQL y verificaciones no son requisitos de implementación de SCRUM-503. No se implementó ni migró autorización ni se registraron permisos, perfiles o asignaciones en la base. Decisión: [013](Evidencias/013-decision-normalizacion-segunda-version.json).

SCRUM-503 conserva los perfiles y administración actuales: siguen aprobadas las tres columnas de firma y Q-05 aprueba posteriormente los seis flags de consulta y sus scripts SQL ([014](Evidencias/014-decision-historial-sql.json)). Q-01/Q-02/Q-03 se conservan; Q-04 descarta adoptar la nueva ubicación RBAC en esta entrega. El contenido siguiente documenta la alternativa estudiada para esa segunda versión, sin reemplazar esas decisiones vigentes.

Antecedentes: [SCRUM-361 persistencia RBAC](../../../../Administracion/Seguridad/Core/SCRUM-361-rbac-administrador/01-Resumen.md), [SCRUM-362 emisión administrativa](../../../../Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/01-Resumen.md), [historial/versiones](09-Historial-Versiones-Permisos.md) y [refinamiento](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/refinement.md). Evidencia: [011 esquema actual](Evidencias/011-esquema-rbac-normalizacion.json), [012 fuentes](Evidencias/012-fuentes-propuesta-rbac-documental.json).

## Base ya existente y verificada

Se ejecutaron cuatro consultas de metadatos DA: tablas/motores, 37 columnas, índices y claves. No se leyeron filas de usuarios/concesiones ni se ejecutaron login, API, E2E, DDL o DML. Las cinco tablas consultadas, incluida `adm_menu_permiso`, están en InnoDB.

| Tabla | Responsabilidad y claves verificadas |
|---|---|
| `adm_permiso` | Catálogo: `codigo` único, `nombre`, `descripcion`, `modulo`, `activo` y campos de creación/actualización. Representar acciones específicas mediante códigos conocidos del catálogo del servidor. |
| `adm_perfil` | Perfil/rol: código único, nombre, descripción y estado. Un perfil puede agrupar permisos de uno o varios módulos sin convertirlos en permisos universales. |
| `adm_perfil_permiso` | Asociación activa perfil–permiso, PK compuesta y datos de asignación. |
| `adm_usuario_perfil` | Asigna perfiles al `id_Remit_Dest_Int` de Gestión, PK compuesta, estado y metadatos de asignación/revocación. No identificar al actor por un ID recibido del cliente. |
| `adm_menu_permiso` | Requisitos de navegación existentes; no sustituye autorización de cada acción documental ni obliga a mapear un menú para conceder una operación API. |

No hace falta crear otro conjunto de tablas de seguridad ni añadir una columna booleana por cada acción nueva. El módulo existe como metadato del catálogo; la acción corresponde al código declarado en servidor, sin necesitar inventar otra columna física `accion` o interpretar libremente SourceModule.

El prefijo físico `adm_` no obliga al motor de resolución a devolver solo permisos administrativos: [RbacPermissionRepository](../../../../../../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs) obtiene permisos efectivos por usuario/alias, perfiles/asignaciones/catálogo activos. La limitación `ADM_*` está en el proveedor de emisión y forma parte del contrato administrativo actual.

## Cambios de integración que sí hacen falta

Esta sección enumera diseño pendiente, no instrucciones de implementación inmediata. Por instrucción del usuario se continúa exclusivamente en exploración, sin cambios de código de producción, nuevas migraciones o ejecución de concesiones.

1. Reutilizar el servicio/repositorio RBAC y registrar un proveedor documental específico con catálogo explícito de códigos admitidos por módulo y acción. No ampliar indiscriminadamente el filtro de `AdministracionClaimsProvider` ni convertir todos los códigos de la base en claims documentales.
2. Integrar el proveedor con la composición de permisos de los inicios realmente usados. Gestor llama a `BuildAsync`; el inicio directo WF utiliza `Build` y no consulta el proveedor administrativo actual. Resolver actor Gestión y alias documental desde relaciones confiables de servidor antes de consultar RBAC.
3. Conservar el claim `perm`, códigos históricos y la frontera administrativa `ADM_*`. Probar perfiles ausentes/inactivos, asignaciones inactivas, fuente no disponible, códigos no admitidos, múltiple perfil, aislamiento por alias y JWT firmado/validado.
4. Resolver fuente no disponible de manera segura y diagnosticable. El RBAC existente distingue `SourceAvailable=false` de lista vacía disponible, pero captura fallos sin conservar causa en su contrato actual; la integración documental debe satisfacer ERR sin romper el consumidor administrativo ni inventar una denegación funcional como sustituto de un fallo técnico.
5. El permiso funcional sigue acompañado de acceso al contexto/documento, propiedad y restricciones. No trasladar permisos DA por gabinete a un grant global: el catálogo actual no contiene alcance de gabinete en sus asociaciones. Mantener esa validación específica o diseñar explícitamente una extensión de ámbito antes de sustituirla.

Registrar un permiso activo en `adm_permiso` no lo concede a ningún usuario por sí solo. La denegación inicial se expresa por ausencia de una asignación activa, no por copiar valores WF/GD a perfiles. No agregar automáticamente nuevos permisos a perfiles administrativos existentes.

## Incorporación gradual propuesta dentro de SCRUM-503

| Familia | Fuente nueva propuesta / compatibilidad |
|---|---|
| Firma propia RA/MIG/COR | Registrar `ra.firma.digital`, `mig.firma.digital`, `gcor.firma.digital` en RBAC; concesión explícita, sin tres columnas nuevas en perfiles legados. Mantener restricciones de documento. |
| Consulta de historial WF/RA/COR/PR/DA/MIG | Registrar los seis códigos candidatos de consulta en RBAC; no añadir los seis flags propuestos en documento 09. CONSULTA usa el ámbito de origen acreditado y conserva solo lectura. |
| Versiones granulares de módulos aún sin ejecutor moderno | El catálogo normalizado puede ser su fuente nueva. Antes de activar cada código, definir autoridad única y plan de transición desde el flag histórico equivalente, incluyendo propuesta de asignaciones revisable. No hacer OR automático entre RBAC y flags. |
| WF/RA ya implementados, firma WF/GD y ámbitos DA existentes | Conservar contratos/autorización actuales y usar adaptadores de compatibilidad donde proceda. No retirar flags ni alterar el PATCH de tipología como parte de una migración implícita. |
| Maestros generales existentes | Mantener por ahora la procedencia aprobada de sus flags y su semántica independiente mediante adaptación explícita. Migrarlos al catálogo requiere decidir y acreditar equivalencias/asignaciones; no convertir un maestro de reemplazo en restauración/eliminación. |

Una única fuente autoritativa por permiso/recorrido es condición de aceptación: la convivencia temporal sirve para compatibilidad, no para permitir que un flag legado vuelva a conceder una capacidad retirada en RBAC. La tabla final de fuente por código debe quedar cerrada antes de implementar. Los tokens ya emitidos conservan su vigencia actual hasta expiración/renovación; no afirmar revocación inmediata por cambiar una fila de perfil.

Precisiones adicionales de la exploración:

- El actor RBAC es `id_Remit_Dest_Int`, con FK real hacia Gestión. Los IDs de Workflow y DocuArchi no se insertan como si fueran ese mismo usuario; se acredita su relación al resolver el contexto.
- El servicio actual combina concesiones de todos los perfiles activos. No hay una denegación individual con precedencia global en el esquema/algoritmo revisado. Retirar un perfil no elimina un permiso que siga llegando de otro; no prometer esa semántica.
- `adm_permiso.modulo` describe el catálogo. La autorización documental debe asociar códigos exactos con acciones y contexto acreditado; no utilizar libremente el módulo o la operación enviados por el cliente.
- Los registros actuales de catálogo/metadata de permisos modernos son estáticos y enumeran GD/WF/WFD/RA. Poblar una fila RBAC no incorpora automáticamente el código a esos registros ni habilita una acción UI o API.
- `TokenService` serializa los permisos que recibe; no consulta RBAC por sí mismo. La resolución pertenece al flujo de autenticación/composición. No mover concesiones al frontend ni dar por completa la integración con un INSERT.
- En las fuentes de Services/Controllers revisadas, `RefreshTokenService` contiene una interfaz y una implementación comentada; no se localizó allí un endpoint operativo de refresh. La renovación de permisos deberá probarse mediante el inicio de sesión real disponible, sin prometer un mecanismo de refresh no acreditado.

Modelo conceptual de la alternativa, todavía no implementada para permisos documentales:

```mermaid
flowchart LR
    U[Usuario de Gestión acreditado] --> UP[adm_usuario_perfil]
    UP --> P[adm_perfil activo]
    P --> PP[adm_perfil_permiso activo]
    PP --> C[adm_permiso: código y módulo]
    C --> E[Resolución y emisión documental propuesta]
    E --> V[Contexto, documento y restricciones]
    V --> A[Capacidades por acción]
```

El diagrama expresa responsabilidades propuestas; no certifica clases nuevas ni una autorización existente para acciones documentales. Las asociaciones del esquema se verificaron por metadatos y las reglas adicionales son parte del diseño pendiente.

Esta incorporación permite mejorar la arquitectura ahora sin exigir migrar todos los permisos históricos ni construir los módulos completos. La migración de concesiones debe generar primero una comparación de origen/destino revisable y evitar ampliar privilegios; aquí no se leyeron ni copiaron concesiones reales.

## Efecto sobre el SQL previamente entregado

- El script `Sql/01-agregar-permisos-firma-mysql51.sql` conserva la propuesta previa de tres columnas aprobada antes de esta revisión; no se borra ni se presenta como ejecutado.
- Si se adopta RBAC para las nuevas firmas, ese script se sustituye por registro en catálogo, no por más ALTER. Si ya se hubiera aplicado, la nueva solución no exige eliminar columnas automáticamente.
- La propuesta de seis flags de consulta del documento 09 queda como alternativa previa bajo revisión, sin SQL generado/aplicado.
- El SQL definitivo para RBAC debe registrar catálogo sin asignar usuarios o perfiles por defecto, prever claves/códigos existentes y verificar resultados. Las asignaciones requieren un conjunto explícito de perfiles/usuarios acordados; no se generan al azar ni se aplican desde la API.
- La base actual de SCRUM-361 no incluye un CRUD administrativo público de estos perfiles: documentar la provisión SQL/manual prevista y el traspaso necesario; no prometer una interfaz administrativa ya implementada.

## Verificación que añade esta dirección

- Registro en catálogo sin asociación no concede permisos; perfiles/asignaciones/códigos inactivos no emiten claims.
- Separación `ADM_*` frente a documentales, lista explícita por acción y módulo, múltiples perfiles y ausencia de denegación explícita global: retirar un perfil no revoca una concesión que sigue llegando de otro activo.
- Login real Gestor/WF/RA aplicable, actor/alias confiables, JWT firmado/validado y renovación, sin persistir tokens.
- Restricciones de gabinete, propietarios y versiones permanecen independientes de RBAC; ninguna fuente genérica permite una operación sobre otro documento.
- Pruebas de precedencia para cada permiso migrado: no sumar fuentes automáticamente ni confiar en agregados históricos para permisos específicos nuevos.
- Reutilizar pruebas del RBAC existente y el inventario SCRUM-503; distinguir integración aislada y E2E operacional supervisada. No se ejecutaron estas pruebas en esta revisión.

Decisión vigente Q-04: mantener los perfiles actuales en SCRUM-503 y reservar esta normalización para una segunda versión. La recomendación estudiada de usar RBAC para permisos documentales queda como antecedente; no generar SQL de catálogo, ampliar proveedores o migrar concesiones dentro de esta entrega por esta propuesta.
