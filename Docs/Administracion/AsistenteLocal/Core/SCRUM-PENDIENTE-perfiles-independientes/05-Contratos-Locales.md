# Contratos de la extensión integrada

## POST /local/perfiles/consultas

Consumidor: `perfiles.js`, servido por el mismo listener. Body cerrado `{connectionId,perfilCodigo,page,pageSize}`. Código vacío: lista perfiles administrables; código existente: perfil y permisos ADM no reservados con `estado=ausente|activo|inactivo`, nombre/módulo/activo, `items,total,page,pageSize` y `auditoriaDisponible`. Máximo página200; catálogos/snapshot conservan límite20000. No devuelve historial global ni datos personales de los miembros. Perfil seleccionado inexistente →409; bootstrap reservado →403. HTTP200 con envelope existente `success/message/data/errors/meta`.

## POST /local/perfiles/planes

Body cerrado `{connectionId,operacion,perfil,operadorGestionId,motivo,cambios}`. Operación crear|mantener. Crear perfil `{codigo,nombre,descripcion}`; mantener `{codigo}`. Código máximo80 canónico, nombre120, descripción250 opcional vacía, motivo1..250 sin controles. Responsable numérico positivo existente en Gestión del destino. Crear admite cero permisos y no exige raíz/nodos; conserva equivalentes exactos y bloquea diferencias/inactivos.

`cambios` admite0..100 pares únicos `{permisoCodigo,accion,estadoEsperado}`. Permiso ADM existente activo, acción agregar|quitar|reactivar y expectativa ausente|activo|inactivo. Estado distinto →409. Agregar inactivo exige reactivar explícitamente; reactivar ausente →409. Activo+agregar o inactivo/ausente+quitar son conservación sin evento ficticio. Mantiene prohibiciones de ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC. No acepta SQL/DSN/alias/actores externos ni campos desconocidos.

HTTP201 retorna el plan público común: ID/revisión/fingerprint/TTL15min, metadata, perfil/diff, impacto y confirmaciones, `alcance=perfiles`, asignación no-solicitada y árbol vacío. `aplicable=false`/borrador si los cambios reales necesitan auditoría ausente/incompatible; explica el prerrequisito. No se degrada a auditoría solo en logs.

## Frontera y diagnóstico

Ambas rutas: loopback, Host/Origin/sesión/CSRF, límites y errores existentes. Seleccionar responsable no lo autentica; esto no es un portal RBAC productivo. HTTP400 validación,403 protección local/reservados,409 estado/equivalencia/vigencia,503 esquema/dependencia según causa,500/504 errores de proveedor. Códigos públicos conservan prefijo `ADMIN_ASSISTANT_`; `UserMessage` coincide con significado de message, requestId en cuerpo/header/log. Stage/Operation y causas técnicas controladas, sin mensajes crudos de proveedor, SQL, secretos o paths. No se modifica el envelope histórico.

GET `/perfiles.js` sirve únicamente ese recurso fijo y no datos privados. `/local/paquetes` y `/local/verificaciones` reutilizan las solicitudes existentes, seguridad y descargas privadas. La exportación revalida alcance; requiere revisión/impacto/reactivación cuando corresponde y no acepta un plan de otra sesión o vencido.

## Relaciones, eventos y replay

Crear genera `adm_perfil` y solo vínculos elegidos. Quitar modifica `adm_perfil_permiso.activo=0`, conserva asignado_en/por. Reactivar establece activo1 y asignación nueva, preservando historia en eventos. No DELETE ni desactivación global. Cada cambio real incorpora un evento del DDL existente: UUID estable, huella, referencias por códigos del destino, actor/motivo, estados, impacto, fecha UTC y request_id de la petición HTTP que construyó el plan.

Se comprueban tipos/longitudes/nulabilidad, motor, unicidad y FK del esquema de eventos; no se instala. Solo se consultan eventos de UUID conocidos al verificar/exportar, sin leer toda la historia. DML/evento se confirman o revierten juntos. Una clave ausente exige estado original; clave ya registrada exige evento exacto y estado final. Eso permite repetir el mismo paquete sin duplicar evento y bloquea un paquete antiguo después de una reactivación, o un segundo plan que intentaría atribuirse el cambio del primero. No equivale a locking ni a serialización de todos los DBA: se exige ventana operativa sin cambios concurrentes.

Impacto: miembros activos del perfil, muestra máxima200 y retención por otros perfiles activos. Scope incluye membresías y vías alternativas relevantes, no actividad ajena. Verificar devuelve pendiente/coincidente/divergente de filas/eventos y asignación no-solicitada; no comprueba login ni revocación instantánea de JWT.
