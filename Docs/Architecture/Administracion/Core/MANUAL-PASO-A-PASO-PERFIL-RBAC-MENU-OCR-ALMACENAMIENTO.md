# Manual paso a paso: configurar un perfil y mostrar OCR de almacenamiento

Fecha de revisión: **4 de diciembre de 2026**.

Esta guía explica cómo preparar **Administrador → Procesamiento documental → OCR de almacenamiento**, y cómo habilitar después un perfil y una persona para una prueba local. Crear el menú, crear un perfil y asignar una persona son decisiones separadas. **El script 02 ya no crea perfiles, no asigna usuarios y no cambia el orden de otras opciones.**

El cambio actual tiene [documentación y evidencia propias](../../../Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente/README.md). La versión anterior del procedimiento se conserva en el historial Git y las evidencias históricas de SCRUM-453. No ejecute una copia antigua junto con los archivos nuevos.

## Índice

1. [Resultado esperado y alcance](#1-resultado-esperado-y-alcance).
2. [Conceptos básicos](#2-conceptos-básicos).
3. [Tablas y relaciones](#3-tablas-y-relaciones).
4. [Archivos que se utilizarán](#4-archivos-que-se-utilizarán).
5. [Identificar la base correcta](#5-identificar-la-base-correcta).
6. [Comprobar las tablas y el menú base](#6-comprobar-las-tablas-y-el-menú-base).
7. [Identificar usuario y operador](#7-identificar-usuario-y-operador).
8. [Guardar el estado anterior](#8-guardar-el-estado-anterior).
9. [Crear el perfil, el permiso OCR y la jerarquía](#9-crear-el-perfil-el-permiso-ocr-y-la-jerarquía).
10. [Verificar las relaciones creadas](#10-verificar-las-relaciones-creadas).
11. [Asignar el perfil al usuario](#11-asignar-el-perfil-al-usuario).
12. [Comprobar los permisos efectivos](#12-comprobar-los-permisos-efectivos).
13. [Mostrar el menú en React](#13-mostrar-el-menú-en-react).
14. [Resolver problemas](#14-resolver-problemas).
15. [Revocar el acceso o revertir](#15-revocar-el-acceso-o-revertir).
16. [Lista de comprobación final](#16-lista-de-comprobación-final).
17. [Fuentes, evidencia y mantenimiento](#17-fuentes-evidencia-y-mantenimiento).

## 1. Resultado esperado y alcance

```text
Administrador                         existente
├── Otras opciones existentes          conservan sus datos y su orden
└── Procesamiento documental           nuevo, orden 10
    └── OCR de almacenamiento          nuevo, orden 10
```

La posición real depende de los órdenes que ya tengan los hermanos. Contexto Histórico, Terceros y Homonimia no son requisitos para crear OCR y no se conceden automáticamente. Si un perfil anterior ya concede esas opciones, se conservan sus accesos; este procedimiento no los revoca.

Hay tres comprobaciones diferentes:

| Resultado | Requisito |
|---|---|
| Registrar el menú | Dos nodos, un permiso y dos vínculos menú–permiso aplicados en la base correcta. |
| Mostrarlo a una persona | Perfil y asignación activos, permisos efectivos y sesión nueva en el contexto de Gestión Documental. |
| Abrir y usar la pantalla | Ruta/pantalla React desplegadas y permisos propios de las APIs. El SQL no instala una pantalla ni habilita las APIs OCR. |

## 2. Conceptos básicos

| Concepto | Explicación sencilla |
|---|---|
| Menú contenedor | Grupo que organiza opciones. Procesamiento documental no abre una pantalla y tiene ruta vacía. |
| Pantalla | Opción con una ruta. OCR usa `/dashboard/administrador/procesamiento-documental/ocr-almacenamiento`. |
| `ValueNode` | Código estable del menú. Se usa para encontrarlo en cada destino aunque cambie su número. |
| ID | Número de un registro. MySQL genera el de los menús nuevos mediante AUTO_INCREMENT; no se reserva ni se calcula con MAX+1. |
| Permiso | Código de una capacidad. `ADM_OCR_ALMACENAMIENTO_CONSULTA` permite presentar los nodos OCR protegidos con él. |
| Perfil | Conjunto de permisos. No depende de un menú: se vincula con sus permisos mediante otra tabla. |
| Usuario | Persona ya registrada en Gestión Documental, que puede recibir uno o más perfiles. |
| Operador responsable | Persona existente del destino que queda registrada en la auditoría de la creación. No recibe acceso por ser responsable. |
| Ensayo | Cambios temporales que terminan en ROLLBACK y no dejan filas nuevas persistidas. |
| COMMIT | Confirma los cambios pendientes. Requiere ejecutar de nuevo ambos pasos completos después de un ensayo ya revertido. |
| Sesión nueva | Login que vuelve a resolver los permisos y emitir el token. Cambiar SQL no modifica tokens ya emitidos. |

## 3. Tablas y relaciones

```text
remit_dest_interno (usuario)
    └── adm_usuario_perfil ── adm_perfil
                                 └── adm_perfil_permiso ── adm_permiso
                                                              └── adm_menu_permiso ── ra_menu_principal
                                                                                        └── IdPadre: jerarquía
```

| Tabla | Qué guarda | ¿La crea o modifica este recorrido? |
|---|---|---|
| `ra_menu_principal` | Nombre, código, ruta, padre, orden e icono de cada nodo. | 02 incorpora los dos nodos OCR si faltan. |
| `adm_permiso` | Catálogo de capacidades. | 02 incorpora el permiso OCR si falta. |
| `adm_menu_permiso` | Qué permiso permite ver cada nodo. | 02 incorpora dos vínculos OCR si faltan. |
| `remit_dest_interno` | Personas existentes del destino. | Solo lectura para identidad y auditoría. |
| `adm_perfil` | Catálogo de perfiles. | Opcional: se prepara con el asistente, no con 02 ni 03. |
| `adm_perfil_permiso` | Permisos reunidos por un perfil. | Opcional: se prepara con el asistente. |
| `adm_usuario_perfil` | Qué persona tiene qué perfil. | Solo 03 o la opción de prueba local del asistente, si se solicita expresamente. |

Un usuario reúne los permisos activos de todos sus perfiles activos. Un nodo con varios permisos asociados aplica **OR**: basta uno. El permiso del padre no concede automáticamente el de los hijos; el backend puede conservar los ancestros de un hijo autorizado. Consulte la [guía visual de relaciones y política](../../../../Tools/administracion-local/ayuda-perfiles.html#guia-relaciones).

## 4. Archivos que se utilizarán

Todos los SQL siguientes están en `Docs/Architecture/Administracion/Sql/`.

| Archivo | Función | Uso |
|---|---|---|
| [01-admin-rbac-menu-base.sql](../Sql/01-admin-rbac-menu-base.sql) | Referencia del provisionamiento inicial. | DBA contrasta su DDL con el destino. No volver a instalar indiscriminadamente para agregar OCR; los tipos de claves/FK deben ser compatibles. |
| [00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql](../Sql/00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql) | Comprueba destino, dependencias y equivalencia; abre la transacción. | Primer paso de cada ensayo o aplicación OCR. |
| [02-admin-menu-procesamiento-documental-ocr.sql](../Sql/02-admin-menu-procesamiento-documental-ocr.sql) | Crea únicamente permiso, dos nodos y dos vínculos. | Segundo paso, **en la misma conexión que 00**. Final ROLLBACK por defecto. |
| [04-admin-menu-procesamiento-documental-ocr-verificacion.sql](../Sql/04-admin-menu-procesamiento-documental-ocr-verificacion.sql) | Consulta nodos, permiso y vínculos OCR. | Después de aplicar, preferentemente desde otra conexión. |
| [03-admin-menu-asignacion-usuario.sql](../Sql/03-admin-menu-asignacion-usuario.sql) | Asigna un perfil ya existente elegido por código. | Opcional, por usuario autorizado para prueba local, después de preparar el perfil. También termina en ROLLBACK. |

**Los nombres del paquete generado por el asistente son diferentes:** allí se usan `00-prevalidacion.sql`, `02-ensayo.sql` y `03-verificacion.sql`, acompañados de informe y manifiesto. No mezcle esos archivos con los SQL estáticos de esta carpeta ni combine paquetes de planes diferentes.

## 5. Identificar la base correcta

Pida al responsable técnico confirmar la base que resuelve el alias de la sesión. No basta con reconocer el nombre de una empresa en la pantalla.

```sql
SELECT DATABASE() AS base_actual, VERSION() AS version_motor;
```

Anote servidor/base/motor y referencia del cambio en el registro operativo autorizado. Los ejemplos usan `BASE_CONFIRMADA`; es un marcador, no el nombre que debe copiar literalmente. No copie contraseñas, cadenas de conexión ni tokens a documentación o evidencias versionadas.

## 6. Comprobar las tablas y el menú base

Para crear solo OCR se necesitan `ra_menu_principal`, `adm_permiso`, `adm_menu_permiso` y `remit_dest_interno`, transaccionales InnoDB. Para preparar/asignar perfiles también se necesitan `adm_perfil`, `adm_perfil_permiso` y `adm_usuario_perfil`.

```sql
SHOW CREATE TABLE ra_menu_principal;
SHOW CREATE TABLE adm_permiso;
SHOW CREATE TABLE adm_menu_permiso;
SELECT IdMenuPrincipal,ValueNode,IdPadre,VisibleNode,TIpoModulo,UrlNode
FROM ra_menu_principal WHERE ValueNode='ADM-PR-00';
```

El DBA debe confirmar AUTO_INCREMENT y claves únicas completas para los códigos, claves/FK compatibles, tipos y capacidad de los campos. El menú raíz debe ser un contenedor ADM visible, sin padre, y tener su vínculo activo con `ADM_MENU_VER`. 00 comprueba condiciones concretas, pero no certifica todo el DDL legacy.

Si falta la base administrativa, resolver su provisionamiento antes. El procedimiento no crea ni repara tablas automáticamente. Si un nodo OCR ya existe, debe ser funcionalmente equivalente al catálogo; una diferencia se revisa, no se sobrescribe.

## 7. Identificar usuario y operador

Busque al responsable real en la base de destino. Solo busque destinatario si va a asignar un perfil para una prueba.

```sql
SELECT id_Remit_Dest_Int,Login_Usuario,Estado_Usuario
FROM remit_dest_interno WHERE Login_Usuario='LOGIN_EXACTO_CONFIRMADO';
```

Exija una identidad inequívoca y habilitada según las reglas del ambiente. El ID es de `remit_dest_interno`; no usar un ID de Workflow, Radicación ni documental. El responsable de auditoría puede ser distinto del destinatario y debe resolverse nuevamente en otro destino.

## 8. Guardar el estado anterior

Antes de aplicar, conserve una exportación operativa de los nodos raíz/OCR existentes, permiso OCR y vínculos correspondientes. Si preparará perfil/asignación, respalde también sus filas y relaciones. Registre fecha, destino, responsable, referencia y hashes de los archivos.

No se necesita reservar números de menú. Si los códigos OCR ya existen, se conservan sus IDs y auditoría cuando son equivalentes. Un ROLLBACK puede consumir números de AUTO_INCREMENT: los saltos de numeración no significan que se hayan guardado filas.

## 9. Crear el perfil, el permiso OCR y la jerarquía

### 9.1 Preparar la pareja 00 y 02

Abra copias actuales de ambos archivos. **Solo en 00**, complete:

```sql
SET @menu_bd_esperada := 'BASE_CONFIRMADA';
SET @menu_id_operador_gestion := 200; -- ejemplo; reemplazar por ID real del destino
```

02 no pide IDs nuevos ni perfil. Configure el cliente para detenerse al primer error y use una conexión DBA dedicada, sin otra transacción pendiente ni cambios administrativos concurrentes. No cierre ni cambie la conexión entre 00 y 02.

### 9.2 Ejecutar el ensayo

1. Ejecute 00 completo. Debe indicar `precondiciones_ok = 1`. Aún no crea registros y deja la transacción abierta.
2. Si indica cero o hay error, ejecute `ROLLBACK` y deténgase. Revise esquema, identidad, raíz, conflictos o concesiones revocadas.
3. En la misma conexión, ejecute 02 completo sin cambiar su final. Debe indicar `precondiciones_ok = 1` y finalizar sin errores. El ROLLBACK revierte las filas propuestas.
4. Para inspeccionar las filas durante el ensayo, el DBA puede ejecutar 02 por bloques hasta antes de su ROLLBACK final, ejecutar las consultas de 04 y terminar expresamente con ROLLBACK. No dejar esa transacción abierta.

No interprete filas antiguas como prueba de que el ensayo fue habilitado. La marca de prevalidación es un control de recorrido, no un mecanismo de autenticación ni un bloqueo contra otros administradores.

### 9.3 Aplicar después de revisar

En una copia revisada de 02, cambie **solamente el ROLLBACK final** por `COMMIT;`. Repita 00 completo y después esa copia completa de 02, en la misma conexión. Tras COMMIT, consulte 04 desde otra conexión al mismo destino.

Un COMMIT suelto después del ensayo no sirve: el ensayo ya terminó en ROLLBACK. Ejecutar 02 aislado o repetirlo sin repetir 00 no habilita nuevas escrituras.

### 9.4 Preparar un perfil, solo si lo necesita

El menú puede registrarse sin perfiles. Para habilitar a una persona en la prueba:

1. Abra el asistente local, área **Plantillas de menús reutilizables**.
2. Elija **OCR de almacenamiento**. Revise sus dos nodos; la plantilla no declara perfiles inicialmente.
3. En **Definición del perfil**, seleccione **Crear o conservar equivalente**, o **Reutilizar perfil existente** si corresponde.
4. Ejemplo de perfil nuevo: código `ADMIN_OCR_CONSULTA`, nombre `Consulta de OCR de almacenamiento`. El código es una decisión de configuración, no una obligación de los scripts.
5. Pulse **Incluir perfil**. La plantilla OCR reúne `ADM_MENU_VER` y `ADM_OCR_ALMACENAMIENTO_CONSULTA`; no añade Histórico/Homonimia.
6. Prepare el destino, revise impacto y genere el paquete. El DBA aplica la pareja generada según su informe. Los menús ya equivalentes se conservan; el perfil y sus vínculos se incorporan solo si se declararon.

Para preparar únicamente menú, mantenga **No incluir perfil**. Si un perfil existente concede permisos adicionales, revise a quiénes afecta y qué accesos conserva; no se eliminan automáticamente. Las APIs productivas para administrar permisos de perfiles siguen en su [ticket/propuesta independiente](SCRUM-PENDIENTE-api-permisos-perfil/README.md).

## 10. Verificar las relaciones creadas

Ejecute 04 después del COMMIT. Debe encontrar:

| Registro | Resultado esperado |
|---|---|
| `ADM-PDOC-01` | Contenedor ADM visible, hijo del ID real de `ADM-PR-00`, orden 10, ruta vacía. |
| `ADM-PDOC-OCR-01` | Pantalla ADM visible, hija del ID real de `ADM-PDOC-01`, orden 10, ruta OCR indicada. |
| `ADM_OCR_ALMACENAMIENTO_CONSULTA` | Permiso activo, módulo `PROCESAMIENTO_DOCUMENTAL`. |
| Dos filas en `adm_menu_permiso` | Cada nodo OCR está relacionado activamente con ese permiso. |

No se esperan perfiles nuevos por ejecutar 00/02. Si preparó uno por separado, compruébelo por su código elegido:

```sql
SET @perfil_elegido := 'ADMIN_OCR_CONSULTA'; -- ejemplo, sustituir por el elegido
SELECT f.codigo,p.codigo AS permiso,pp.activo,p.activo AS permiso_activo
FROM adm_perfil f
JOIN adm_perfil_permiso pp ON pp.id_perfil=f.id_perfil
JOIN adm_permiso p ON p.id_permiso=pp.id_permiso
WHERE BINARY f.codigo=BINARY @perfil_elegido ORDER BY p.codigo;
```

## 11. Asignar el perfil al usuario

Este paso es opcional y por persona. 03 **no crea el perfil ni agrega permisos**. Para una prueba local también puede usar la asignación opcional del asistente cuando la conexión esté habilitada para pruebas.

En una copia de 03, complete:

```sql
SET @menu_bd_esperada := 'BASE_CONFIRMADA';
SET @menu_id_usuario_gestion := 100;   -- destinatario real de este destino
SET @menu_id_operador_gestion := 200;  -- responsable real de este destino
SET @menu_codigo_perfil := 'ADMIN_OCR_CONSULTA'; -- perfil existente elegido
SET @menu_confirmar_permisos_adicionales := 0;
SET @menu_reactivar_asignacion := 0;
SET @menu_motivo := 'Prueba local OCR - referencia del cambio';
```

Los números anteriores son ejemplos. Antes de ejecutar, revise la consulta del perfil y todos sus permisos. El script exige activos `ADM_MENU_VER` y `ADM_OCR_ALMACENAMIENTO_CONSULTA`. Si tiene otros permisos activos, se bloquea salvo que el operador los haya revisado y cambie expresamente `@menu_confirmar_permisos_adicionales` a 1. Eso acepta el alcance existente: no retira permisos ni crea otros.

| Estado previo | Resultado |
|---|---|
| No hay relación | Puede proponer una nueva asignación si cumple las precondiciones. |
| Relación activa | Se conserva, incluidas fechas y auditoría. |
| Relación revocada | Sigue revocada salvo que se apruebe expresamente reactivar con valor 1. |

Ensaye con ROLLBACK. Exija `asignacion_ok = 1` y revise también `activo` de la relación. Para persistir, revise una copia con COMMIT final y ejecute de nuevo 03 completo. Este procedimiento DBA no implementa las APIs productivas pendientes ni habilita asignaciones automáticas en producción.

## 12. Comprobar los permisos efectivos

Después de aplicar la asignación, consulte por el ID de destinatario confirmado:

```sql
SET @usuario_elegido := 100; -- sustituir por ID real
SELECT DISTINCT p.codigo
FROM adm_usuario_perfil up
JOIN adm_perfil f ON f.id_perfil=up.id_perfil AND f.activo=1
JOIN adm_perfil_permiso pp ON pp.id_perfil=f.id_perfil AND pp.activo=1
JOIN adm_permiso p ON p.id_permiso=pp.id_permiso AND p.activo=1
WHERE up.id_Remit_Dest_Int=@usuario_elegido AND up.activo=1
ORDER BY p.codigo;
```

Debe incluir los dos permisos mínimos del ejemplo. También pueden aparecer accesos de otros perfiles: esta asignación no convierte toda la cuenta en una cuenta de solo lectura ni retira permisos anteriores. Nunca comparta el token completo para demostrarlo.

## 13. Mostrar el menú en React

1. Cierre sesión e inicie una nueva en Gestión Documental para volver a resolver los permisos.
2. Recargue el menú y compruebe la respuesta de `POST /api/Menu/inicioMenu` en el contexto correcto.
3. Verifique los códigos OCR, sus IDs reales, padres, visibilidad y órdenes. El frontend construye el árbol con esos datos.
4. Compruebe por separado que la ruta y pantalla OCR estén implementadas y desplegadas. El SQL no crea rutas React.
5. Compruebe las autorizaciones reales de las APIs antes de probar acciones. El permiso de navegación OCR no sustituye los permisos de almacenamiento/gabinete/documento.

## 14. Resolver problemas

| Síntoma | Qué revisar |
|---|---|
| 00 devuelve cero | Base/operador, InnoDB, AUTO_INCREMENT, índices únicos, raíz y equivalencia OCR. Revisar diferencias; no poner todo en activo. |
| 02 devuelve cero | Falta 00 correcto en la misma conexión, marca consumida, copia de otra versión o cambio de base/operador. |
| No se creó un perfil | Es el resultado esperado de 00/02. Prepararlo expresamente con el asistente si se necesita. |
| 03 devuelve cero | Código de perfil omitido/inactivo, permisos mínimos faltantes/inactivos, extras sin revisar, identidad o base equivocada. |
| Asignación sigue revocada | Reactivación no aprobada. `asignacion_ok` no sustituye revisar `activo`. |
| Hay salto en IDs después del ensayo | AUTO_INCREMENT puede consumir números aunque se reviertan filas. No corregirlo con MAX+1. |
| SQL correcto, menú no visible | Sesión/token nuevo, contexto de Gestión Documental, alias/base, relaciones activas y respuesta del backend. |
| Menú visible, pantalla no abre | Ruta/pantalla/guard React y despliegue; se verifica independientemente. |
| Pantalla responde 403 al consultar OCR | Autorización de APIs independiente de la navegación. |

## 15. Revocar el acceso o revertir

El ensayo revierte filas con ROLLBACK. Después de un COMMIT, prepare una reversión revisada contra el respaldo: no borre o desactive registros compartidos indiscriminadamente.

Para retirar un perfil a una persona, la operación autorizada debe actuar solo sobre esa relación, registrar responsable/fecha/motivo y conservar auditoría. No desactivar globalmente el perfil o permiso para retirar acceso a una sola persona. La API productiva correspondiente pertenece a su ticket independiente.

Al retirar navegación, revisar también descendientes y el comportamiento del filtro de menú: ocultar un padre por sí solo no certifica revocación del acceso de un hijo o su API. Conservar o restaurar registros existentes según respaldo. Este cambio no modifica órdenes ajenos, por lo que no hay órdenes de Histórico/Terceros que revertir por 00/02.

## 16. Lista de comprobación final

- Base, responsable y versiones de archivos confirmados.
- Pareja 00/02 actual, misma conexión, sin errores y precondiciones correctas.
- Dos nodos, un permiso y dos vínculos verificados después de COMMIT desde otra conexión.
- Sin reservas manuales, perfiles obligatorios ni cambios de orden ajenos.
- Perfil y asignación solo si se solicitaron; alcance y auditoría revisados.
- Prueba de sesión nueva y presentación del menú separada de pantalla/API.
- Evidencia operativa sin secretos ni datos personales versionados.

## 17. Fuentes, evidencia y mantenimiento

La definición funcional de referencia es el [catálogo OCR](../../../../Tools/administracion-local/catalogo/administracion-ocr.json). Sus campos se contrastan con las filas creadas en la aceptación SQL. Para paquetes vinculados a la revisión concreta de un destino, se recomienda el asistente y su informe/manifiesto.

La [documentación de este ajuste](../../../Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ocr-alineado-asistente/README.md) contiene alcance, inventario, diagramas y evidencia actual. El [procedimiento histórico de SCRUM-453 actualizado](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/README.md) conserva los enlaces y distingue las evidencias anteriores.

La aceptación usa MySQL Docker sintético y la función existente que construye el árbol React; no aplica SQL a bases reales, no demuestra login/API/pantallas E2E y no acredita ejecución en MySQL 5.1. No hay cambios C# ni contratos/manejo de errores HTTP. No añade tareas a CI.
