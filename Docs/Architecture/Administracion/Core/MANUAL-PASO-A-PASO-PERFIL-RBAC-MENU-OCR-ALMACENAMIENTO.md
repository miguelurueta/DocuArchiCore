# Manual paso a paso: configurar un perfil y mostrar OCR de almacenamiento

Fecha de revisión: **30 de noviembre de 2026**.

Este manual explica cómo utilizar el RBAC administrativo existente para que un
usuario vea **Administrador → Procesamiento documental → OCR de almacenamiento**.
Está dirigido a una persona que no conoce las tablas ni el procedimiento.

Se utiliza el perfil `ADMIN_MENU_CONSULTA`, preparado en el script 02. También
permite ver Contexto Histórico y Homonimia. El procedimiento incluye el permiso,
el perfil, las relaciones entre tablas, la asignación al usuario y la comprobación
en el navegador. Las escrituras las realiza un DBA u operador autorizado desde
su herramienta SQL; la aplicación no instala ni repara tablas.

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

Después de aplicar los scripts, asignar el perfil e iniciar una sesión nueva,
el usuario debe recibir esta estructura, además de las demás opciones que ya
tenga autorizadas:

```text
Administrador
├── Procesamiento documental
│   └── OCR de almacenamiento
├── Contexto Histórico
└── Terceros
    └── Índice de homonimia
```

Hay tres resultados diferentes que conviene comprobar por separado:

| Resultado | Qué lo permite | Estado de referencia al revisar este manual |
|---|---|---|
| Mostrar la opción OCR en el menú | Registros SQL, asignación activa y permisos emitidos al iniciar sesión | Se prepara con los scripts 02 y 03. Su aplicación en cada ambiente debe verificarse. |
| Abrir una pantalla al pulsar OCR | Ruta, guard y pantalla implementados y desplegados en React | FE-01 y las rutas administrativas siguen pendientes en el checkout React revisado. |
| Consultar o modificar datos reales de OCR | Autorización y contratos de las APIs de almacenamiento | Las nueve operaciones administrativas actuales comprueban `gd.manager.configuracion`; el permiso nuevo de menú no las concede. |

Este manual completa la configuración para la **visibilidad del menú**. No
declara instalada la pantalla ni cambia los permisos del backend OCR.
Tampoco oculta automáticamente otros módulos del usuario.

## 2. Conceptos básicos

| Concepto | Explicación sencilla |
|---|---|
| Usuario | La persona que ya existe en Gestión Documental y puede autenticarse. |
| Perfil | Un conjunto de permisos. Al asignarlo a una persona, esta recibe sus permisos activos. |
| Permiso | Un código que representa una capacidad reconocida por el sistema. Por ejemplo, mostrar la opción OCR. |
| Menú | Una opción visible de navegación. Puede ser un contenedor o una opción que abre una ruta. |
| ID | Número que identifica un registro. Los IDs de usuario, perfil, permiso y menú son distintos. |
| Relación | Registro que une dos entidades, por ejemplo un usuario con un perfil. |
| `activo = 1` | La fila participa en la concesión, si las demás relaciones necesarias también están activas. |
| `activo = 0` | La fila no concede ese acceso. No es necesario borrarla. |
| `VisibleNode = 1` | El nodo de menú puede participar en la presentación, sujeto al filtrado del backend. |
| `ValueNode` | Identificador estable del nodo, por ejemplo `ADM-PDOC-OCR-01`. Permite encontrarlo aunque su ID numérico cambie entre ambientes. |
| JWT | Token de la sesión autenticada. Contiene los permisos resueltos por el servidor al iniciar sesión. |
| Alias | Contexto que el servidor utiliza para resolver la conexión a la base de datos. No es un permiso ni un parámetro que React deba elegir libremente. |
| Ensayo | Ejecución de cambios dentro de una transacción que termina deshaciéndolos. |
| `COMMIT` | Guarda los cambios de una transacción. |
| `ROLLBACK` | Deshace los cambios pendientes de una transacción. |
| Idempotente | Se puede repetir el procedimiento previsto sin duplicar sus registros. No significa que deba saltarse una revocación previa. |

El perfil `ADMIN_MENU_CONSULTA` es diferente del perfil `ADMINISTRADOR` del SQL
base. No es necesario asignar `ADMINISTRADOR` para seguir este manual: ese perfil
incluye más capacidades administrativas. La palabra «consulta» del perfil usado
aquí describe sus permisos de menú; no limita los permisos que la persona ya
tenga por otras vías ni crea un modo de solo lectura en las APIs OCR actuales.

## 3. Tablas y relaciones

Los siguientes números son **ficticios** para explicar la relación. Los IDs
reales se consultan en la base; no se deben insertar los números de ejemplo.

| Tabla | Qué guarda | Ejemplo explicativo |
|---|---|---|
| `remit_dest_interno` | Usuarios de Gestión Documental ya existentes. | Usuario `100`, login `USUARIO.DEMO`. |
| `adm_perfil` | Catálogo de perfiles administrativos. | Perfil `10`, código `ADMIN_MENU_CONSULTA`, activo. |
| `adm_permiso` | Catálogo de permisos administrativos. | Permiso `20`, código `ADM_OCR_ALMACENAMIENTO_CONSULTA`, activo. |
| `adm_usuario_perfil` | Qué perfiles tiene cada usuario. | Usuario `100` relacionado con perfil `10`, asignación activa. |
| `adm_perfil_permiso` | Qué permisos contiene cada perfil. | Perfil `10` relacionado con permiso `20`, relación activa. |
| `ra_menu_principal` | Nodos, nombres, rutas, padres, orden, iconos y visibilidad. | Nodo `900005`, `ADM-PDOC-OCR-01`, hijo de Procesamiento documental. |
| `adm_menu_permiso` | Qué permisos permiten mostrar cada nodo. | Nodo `900005` relacionado con permiso `20`, asociación activa. |

La idea se puede leer así:

```text
USUARIO.DEMO
    │ adm_usuario_perfil: asignación activa
    ▼
ADMIN_MENU_CONSULTA
    │ adm_perfil_permiso: relación activa
    ▼
ADM_OCR_ALMACENAMIENTO_CONSULTA
    │ adm_menu_permiso: asociación activa
    ▼
Procesamiento documental → OCR de almacenamiento
```

Registrar un permiso en `adm_permiso` no lo asigna automáticamente. Para llegar
al usuario debe existir la relación perfil–permiso y la relación usuario–perfil.
Para proteger la opción debe existir también la asociación menú–permiso.

Un usuario puede tener varios perfiles. Sus permisos efectivos se reúnen a
partir de todas las relaciones activas. Cuando un nodo tiene varios permisos
asociados, el filtro actual aplica **OR**: basta con poseer uno. Añadir un segundo
permiso al mismo nodo no hace obligatorio poseer ambos.

`IdPadre` organiza la jerarquía de `ra_menu_principal`. Los scripts resuelven los
padres por su `ValueNode`; no suponen que el ID del Administrador siempre sea
`900000`.

## 4. Archivos que se utilizarán

| Archivo | Función | Cuándo utilizarlo |
|---|---|---|
| [01-admin-rbac-menu-base.sql](../Sql/01-admin-rbac-menu-base.sql) | Crea las cinco tablas RBAC y los datos iniciales de Administrador, Histórico y Homonimia. | Solo durante el provisionamiento revisado del ambiente, si corresponde. No es el archivo que se modifica para agregar OCR. |
| [02-admin-menu-procesamiento-documental-ocr.sql](../Sql/02-admin-menu-procesamiento-documental-ocr.sql) | Agrega los dos nodos OCR, el permiso y el perfil `ADMIN_MENU_CONSULTA` con cuatro permisos. | Una vez preparada y comprobada la base administrativa. Puede repetirse respetando sus precondiciones. |
| [03-admin-menu-asignacion-usuario.sql](../Sql/03-admin-menu-asignacion-usuario.sql) | Asigna el perfil anterior a una persona concreta. | Una vez aplicado 02 con `COMMIT`. Se prepara por cada usuario autorizado. |

Los archivos están en:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\
Docs\Architecture\Administracion\Sql\
```

Prepare copias de ejecución identificadas por ambiente y cambio. Conserve los
archivos originales del repositorio como referencia. No reescriba el SQL base
para incorporar nuevas opciones.

**Preparación de la herramienta SQL:** use una sola conexión por ejecución de
cada archivo y configure la herramienta para detenerse ante el primer error.
Si aparece un error, ejecute `ROLLBACK` en esa conexión y revise el motivo.
No continúe hasta un `COMMIT` después de un error.

## 5. Identificar la base correcta

El DBA debe confirmar cuál es la base que corresponde al alias de la sesión
objetivo. El nombre visible de una empresa y el nombre físico de la base pueden
ser diferentes.

Conéctese al servidor y seleccione esa base en su herramienta SQL. Compruebe:

```sql
SELECT DATABASE() AS base_seleccionada,
       VERSION() AS version_mysql;
```

Si `base_seleccionada` devuelve `NULL`, todavía no hay una base seleccionada.
Si devuelve un nombre diferente al confirmado para el ambiente, corríjalo antes
de continuar. Puede seleccionarla en la herramienta o con `USE`, utilizando el
nombre real confirmado por el DBA.

Los parámetros `@menu_bd_esperada` de los scripts son una comprobación: **no
cambian de base ni ejecutan `USE` por usted**.

Las variables que empiezan por `@` pertenecen a la conexión SQL. Si abre otra
conexión, vuelva a declararlas. Los scripts 02 y 03 incluyen sus propios `SET`:
edite esos valores dentro de la copia que ejecutará. Establecerlos antes y luego
ejecutar un archivo con los valores originales los sobrescribe.

## 6. Comprobar las tablas y el menú base

### 6.1 Verificar las siete tablas

Esta consulta solo lee información:

```sql
SELECT TABLE_NAME, ENGINE
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME IN (
      'remit_dest_interno', 'ra_menu_principal',
      'adm_perfil', 'adm_permiso', 'adm_usuario_perfil',
      'adm_perfil_permiso', 'adm_menu_permiso'
  )
ORDER BY TABLE_NAME;
```

Se esperan siete filas y motor `InnoDB` para los ensayos transaccionales de estos
scripts. Si falta alguna o el motor es otro, detenga el procedimiento y solicite
la revisión del DBA. El DBA también debe revisar tipos, signedness, claves e
índices contra el DDL: ver siete nombres no demuestra compatibilidad completa.

**Si las tablas no existen:** el DBA debe preparar y revisar el provisionamiento
con el archivo 01. Ese archivo contiene DDL; no se debe suponer que un `ROLLBACK`
revierte sus `CREATE TABLE`. Las garantías de ensayo de los archivos 02 y 03 se
refieren a sus cambios de datos sobre tablas transaccionales ya existentes.

### 6.2 Verificar las cuatro opciones iniciales

```sql
SELECT IdMenuPrincipal, NombreModulo, ValueNode,
       IdPadre, Orden, VisibleNode, TIpoModulo, UrlNode
FROM ra_menu_principal
WHERE ValueNode IN (
    'ADM-PR-00', 'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01'
)
ORDER BY IdPadre, Orden;
```

Debe existir exactamente un registro para cada `ValueNode`, con estas relaciones:

| Nodo | Padre esperado |
|---|---|
| `ADM-PR-00` | `IdPadre = 0`. |
| `ADM-CTX-HIST-01` | ID real de `ADM-PR-00`. |
| `ADM-TER-01` | ID real de `ADM-PR-00`. |
| `ADM-TER-HOM-01` | ID real de `ADM-TER-01`. |

Los cuatro deben tener `VisibleNode = 1` y `TIpoModulo = 'ADM'` para las
precondiciones del script 02. Si no coincide, investigue el estado del ambiente;
no fuerce estos valores sin revisar por qué se deshabilitaron o reorganizaron.

También se requieren los permisos base activos `ADM_MENU_VER`,
`ADM_CTX_HIST_CONSULTA` y `ADM_TERCEROS_HOMONIMIA_CONSULTA`, con sus asociaciones
originales al menú. El script 02 comprueba esa base y bloquea sus escrituras
si está incompleta.

## 7. Identificar usuario y operador

Se necesitan dos identidades de aplicación:

| Identidad | Para qué se utiliza |
|---|---|
| Usuario objetivo | Persona a la que se mostrará Administración y OCR. |
| Operador responsable | Persona que autoriza/realiza el cambio y queda identificada en la auditoría de las filas nuevas. |

El operador de aplicación no es necesariamente el usuario técnico de conexión a
MySQL. Para estos campos se utiliza un ID real de `remit_dest_interno`.

Busque al usuario mediante su login, reemplazando el texto de ejemplo:

```sql
SET @manual_login_objetivo := 'REEMPLAZAR_LOGIN_USUARIO';

SELECT id_Remit_Dest_Int, Login_Usuario, Estado_Usuario
FROM remit_dest_interno
WHERE Login_Usuario = @manual_login_objetivo;
```

Busque al operador del mismo modo:

```sql
SET @manual_login_operador := 'REEMPLAZAR_LOGIN_OPERADOR';

SELECT id_Remit_Dest_Int, Login_Usuario, Estado_Usuario
FROM remit_dest_interno
WHERE Login_Usuario = @manual_login_operador;
```

Cada búsqueda debe identificar una sola persona. Si no hay filas, revise login y
base. Si hay varias, resuelva la ambigüedad antes de elegir un ID. Confirme que
la cuenta objetivo puede iniciar sesión según las reglas del ambiente; no cambie
`Estado_Usuario` únicamente para hacer pasar este procedimiento.

No consulte contraseñas, hashes ni firmas. No utilice el ID de Workflow,
Radicación o del usuario documental como sustituto del ID de Gestión.

**Ejemplo que se usará para explicar los parámetros:** supongamos que la consulta
devuelve usuario objetivo `100` y operador `200`. Son números ficticios. Use los
que realmente obtenga de su consulta.

## 8. Guardar el estado anterior

Antes de guardar cambios, el operador debe exportar localmente:

- Los nodos administrativos implicados y sus valores actuales de `IdPadre`,
  `Orden`, `VisibleNode` y ruta.
- Sus asociaciones en `adm_menu_permiso`.
- El perfil `ADMIN_MENU_CONSULTA` y sus relaciones, si ya existen.
- La relación del usuario objetivo con ese perfil, si ya existe, incluidos
  fechas, responsables y motivo de una revocación anterior.

Utilice las consultas de los apartados 6 y 10 para localizar los registros. Para
comprobar la asignación anterior, declare primero el ID real obtenido:

```sql
SET @manual_usuario_id := 100; -- EJEMPLO: sustituir por el ID real.

SELECT up.id_Remit_Dest_Int, p.codigo AS perfil, up.activo,
       up.asignado_en, up.asignado_por,
       up.revocado_en, up.revocado_por, up.motivo
FROM adm_usuario_perfil up
JOIN adm_perfil p ON p.id_perfil = up.id_perfil
WHERE up.id_Remit_Dest_Int = @manual_usuario_id
  AND p.codigo = 'ADMIN_MENU_CONSULTA';
```

Que no haya filas es normal si el usuario todavía no tiene ese perfil.

Conserve el respaldo y el registro de ambiente, fecha, responsable, referencia
del cambio y versión/hash de los scripts en la ubicación operativa autorizada.
Los resultados con información personal no se deben versionar en el repositorio.

## 9. Crear el perfil, el permiso OCR y la jerarquía

### 9.1 Abrir la copia del script 02

Abra [02-admin-menu-procesamiento-documental-ocr.sql](../Sql/02-admin-menu-procesamiento-documental-ocr.sql)
en la herramienta SQL. Cambie los parámetros al comienzo de esa copia.

Ejemplo ilustrativo:

```sql
SET @menu_bd_esperada := 'BASE_REAL_CONFIRMADA';
SET @menu_id_operador_gestion := 200; -- Sustituir por el operador real.
SET @menu_nuevo_id_proceso := 900004;
SET @menu_nuevo_id_ocr := 900005;
```

El nombre `BASE_REAL_CONFIRMADA` también es un marcador: escriba el nombre que
comprobó con `SELECT DATABASE()`.

### 9.2 Comprobar los IDs propuestos

```sql
SELECT IdMenuPrincipal, ValueNode, NombreModulo, IdPadre
FROM ra_menu_principal
WHERE IdMenuPrincipal IN (900004, 900005)
   OR ValueNode IN ('ADM-PDOC-01', 'ADM-PDOC-OCR-01');
```

- Si no hay filas, esos números no están ocupados en la consulta; el DBA debe
  confirmar además que pertenecen al rango reservado para este cambio.
- Si los `ValueNode` OCR ya existen, 02 conserva sus IDs reales.
- Si uno de los números pertenece a otra opción, el DBA debe reservar otros
  IDs y actualizar los parámetros de la copia de ejecución. No sobrescriba
  el registro que ocupa ese número y no calcule el siguiente ID con `MAX(id)+1`.

Ejecute sin modificaciones administrativas concurrentes sobre esos registros.

### 9.3 Entender lo que crea el script

| Registro | Tabla | Función |
|---|---|---|
| `ADM_OCR_ALMACENAMIENTO_CONSULTA` | `adm_permiso` | Permiso nuevo para mostrar el menú OCR. |
| `ADMIN_MENU_CONSULTA` | `adm_perfil` | Perfil que reúne los cuatro permisos de menú de este ejemplo. |
| `ADM-PDOC-01` | `ra_menu_principal` | Contenedor Procesamiento documental, hijo de Administrador, orden 10. |
| `ADM-PDOC-OCR-01` | `ra_menu_principal` | Opción OCR, hija de Procesamiento documental, orden 10. |
| Dos asociaciones OCR | `adm_menu_permiso` | Relacionan el permiso OCR con el contenedor y la opción OCR. |
| Cuatro relaciones perfil–permiso | `adm_perfil_permiso` | Conceden al perfil los permisos del apartado 10.2. |

El script también deja Histórico con orden 20 y Terceros con orden 30. Conserva
sus rutas y los IDs existentes. No modifica el perfil `ADMINISTRADOR` ni asigna
este perfil nuevo a personas automáticamente.

Si encuentra concesiones desactivadas, nodos incompatibles, un perfil del mismo
código con permisos adicionales o IDs en colisión, bloquea sus escrituras. Eso
requiere revisión; no se resuelve poniendo indiscriminadamente todo en activo.

### 9.4 Ejecutar el ensayo

Mantenga el `ROLLBACK;` que está al final del archivo y ejecute el script completo
en una sola conexión. Revise todos los paneles de resultados de la herramienta.

Se espera:

1. `precondiciones_ok = 1`.
2. Seis nodos administrativos de este ejemplo en la consulta final del menú.
3. Dos asociaciones OCR en la consulta de `adm_menu_permiso`.
4. Cuatro permisos en `ADMIN_MENU_CONSULTA`.
5. Ningún error SQL.

Los `SELECT` finales se ejecutan antes del `ROLLBACK`: muestran el resultado del
ensayo. Cuando termina el archivo, esos cambios se deshacen.

Si `precondiciones_ok = 0`, el script omite sus escrituras. Que los `SELECT`
muestren registros antiguos no significa que se haya aplicado correctamente.

### 9.5 Guardar de forma definitiva

Tras revisar el ensayo, cambie **solamente la instrucción `ROLLBACK;` final** de
la copia de ejecución por:

```sql
COMMIT;
```

Ejecute nuevamente **todo el script 02** y verifique los mismos resultados.

**No sirve ejecutar un `COMMIT` suelto después de un ensayo ya terminado:** el
`ROLLBACK` anterior ya deshizo los cambios. Se debe repetir el archivo completo
con la terminación elegida.

Compruebe luego desde otra conexión las consultas del apartado 10. La lectura
desde otra conexión permite verificar que los datos quedaron guardados.

## 10. Verificar las relaciones creadas

Las consultas de este apartado son de lectura y se pueden ejecutar después del
`COMMIT` de 02.

### 10.1 Comprobar perfil y permiso OCR

```sql
SELECT id_perfil, codigo, nombre, activo, creado_en, creado_por
FROM adm_perfil
WHERE codigo = 'ADMIN_MENU_CONSULTA';

SELECT id_permiso, codigo, nombre, modulo, activo, creado_en, creado_por
FROM adm_permiso
WHERE codigo = 'ADM_OCR_ALMACENAMIENTO_CONSULTA';
```

Se espera una fila por consulta, ambas activas. Anote los IDs reales únicamente
para interpretar las relaciones; no es necesario sustituirlos a mano en las
consultas siguientes, que resuelven por código.

### 10.2 Comprobar los permisos del perfil

```sql
SELECT perfil.codigo AS perfil, perfil.activo AS perfil_activo,
       permiso.codigo AS permiso, permiso.activo AS permiso_activo,
       pp.activo AS relacion_activa
FROM adm_perfil_permiso pp
JOIN adm_perfil perfil ON perfil.id_perfil = pp.id_perfil
JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
WHERE perfil.codigo = 'ADMIN_MENU_CONSULTA'
ORDER BY permiso.codigo;
```

Se esperan exactamente estos cuatro códigos y todos los indicadores activos:

| Código | Qué permite mostrar |
|---|---|
| `ADM_MENU_VER` | Contenedor Administrador. |
| `ADM_CTX_HIST_CONSULTA` | Contexto Histórico. |
| `ADM_TERCEROS_HOMONIMIA_CONSULTA` | Terceros e Índice de homonimia. |
| `ADM_OCR_ALMACENAMIENTO_CONSULTA` | Procesamiento documental y OCR de almacenamiento. |

Si el catálogo tiene el permiso pero esta consulta no lo devuelve, falta la
relación en `adm_perfil_permiso`. Si alguna fila está inactiva, no concede ese
permiso. Un cambio del perfil afecta a todas las personas que lo tengan.

### 10.3 Comprobar padres, orden y ruta

```sql
SELECT m.IdMenuPrincipal, m.NombreModulo, m.ValueNode,
       m.IdPadre, padre.ValueNode AS nodo_padre,
       m.Orden, m.VisibleNode, m.TIpoModulo, m.UrlNode
FROM ra_menu_principal m
LEFT JOIN ra_menu_principal padre ON padre.IdMenuPrincipal = m.IdPadre
WHERE m.ValueNode IN (
    'ADM-PR-00', 'ADM-PDOC-01', 'ADM-PDOC-OCR-01',
    'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01'
)
ORDER BY m.IdPadre, m.Orden;
```

La consulta devuelve una tabla plana; el navegador la convierte en árbol.
Compruebe especialmente:

| Nodo | Padre | Orden |
|---|---|---:|
| `ADM-PDOC-01` | `ADM-PR-00` | 10 |
| `ADM-CTX-HIST-01` | `ADM-PR-00` | 20 |
| `ADM-TER-01` | `ADM-PR-00` | 30 |
| `ADM-PDOC-OCR-01` | `ADM-PDOC-01` | 10 |
| `ADM-TER-HOM-01` | `ADM-TER-01` | Se conserva el del ambiente; el SQL base propone 1. |

Todos estos nodos administrativos deben tener `TIpoModulo = 'ADM'`. La hoja OCR
debe tener exactamente esta ruta:

```text
/dashboard/administrador/procesamiento-documental/ocr-almacenamiento
```

El contenedor Procesamiento documental tiene ruta vacía: su función es agrupar
opciones. No cambie el tipo a `WF` o `DA` para intentar mostrarlo desde otra sesión.

### 10.4 Comprobar la relación menú–permiso

```sql
SELECT m.ValueNode, m.NombreModulo,
       permiso.codigo AS permiso,
       mp.activo AS asociacion_activa,
       permiso.activo AS permiso_activo
FROM adm_menu_permiso mp
JOIN ra_menu_principal m ON m.IdMenuPrincipal = mp.id_menu_principal
JOIN adm_permiso permiso ON permiso.id_permiso = mp.id_permiso
WHERE m.ValueNode IN (
    'ADM-PR-00', 'ADM-PDOC-01', 'ADM-PDOC-OCR-01',
    'ADM-CTX-HIST-01', 'ADM-TER-01', 'ADM-TER-HOM-01'
)
ORDER BY m.ValueNode, permiso.codigo;
```

La configuración base más el script 02 produce estas seis asociaciones:

| `ValueNode` | Permiso asociado |
|---|---|
| `ADM-PR-00` | `ADM_MENU_VER` |
| `ADM-PDOC-01` | `ADM_OCR_ALMACENAMIENTO_CONSULTA` |
| `ADM-PDOC-OCR-01` | `ADM_OCR_ALMACENAMIENTO_CONSULTA` |
| `ADM-CTX-HIST-01` | `ADM_CTX_HIST_CONSULTA` |
| `ADM-TER-01` | `ADM_TERCEROS_HOMONIMIA_CONSULTA` |
| `ADM-TER-HOM-01` | `ADM_TERCEROS_HOMONIMIA_CONSULTA` |

Si el ambiente tiene asociaciones adicionales, deben revisarse como concesiones
adicionales bajo la semántica OR. No las elimine para hacer coincidir una captura
con este ejemplo sin conocer su propósito.

## 11. Asignar el perfil al usuario

### 11.1 Preparar el script 03

Abra [03-admin-menu-asignacion-usuario.sql](../Sql/03-admin-menu-asignacion-usuario.sql).
El archivo 02 debe estar aplicado con `COMMIT` antes de continuar.

Edite los parámetros dentro de la copia de 03. Ejemplo ficticio:

```sql
SET @menu_bd_esperada := 'BASE_REAL_CONFIRMADA';
SET @menu_id_usuario_gestion := 100;  -- ID real de la persona objetivo.
SET @menu_id_operador_gestion := 200; -- ID real de quien realiza el cambio.
SET @menu_reactivar_asignacion := 0;
SET @menu_motivo := 'Habilitacion de menu administrativo - referencia del cambio';
```

El motivo debe describir el cambio y su referencia operativa. No incluya claves
ni información documental. El archivo asigna específicamente
`ADMIN_MENU_CONSULTA`; no es un asignador genérico de cualquier perfil.

### 11.2 Comprender los tres estados posibles

| Estado anterior | Resultado de 03 |
|---|---|
| No existe la relación usuario–perfil | Inserta una asignación activa con fecha, responsable y motivo. |
| La relación ya está activa | Conserva la asignación y su auditoría; no crea un duplicado. |
| La relación está revocada, `activo = 0` | La conserva revocada por defecto. Para reactivarla se requiere revisar la revocación y aprobar explícitamente `@menu_reactivar_asignacion = 1`. |

La tabla permite un registro por combinación usuario/perfil. Antes de reactivar,
exporte el registro anterior: las columnas de auditoría no constituyen un
historial completo de todos sus ciclos de asignación y revocación.

### 11.3 Ensayar y aplicar

Primero ejecute el archivo completo con su `ROLLBACK;` final. Se espera:

1. `asignacion_ok = 1`.
2. Una fila del usuario con perfil `ADMIN_MENU_CONSULTA` y `activo = 1`.
3. Los cuatro permisos de menú en la consulta de permisos efectivos.
4. Ningún error SQL.

`asignacion_ok = 1` significa que las precondiciones son válidas. **No garantiza
que una relación revocada se haya reactivado**: compruebe también `activo`.

Tras revisar, sustituya solamente el `ROLLBACK;` final por `COMMIT;` y vuelva a
ejecutar todo 03. Verifique la asignación guardada desde otra conexión.

## 12. Comprobar los permisos efectivos

Declare el ID real en la conexión de verificación. Los `SET` de una conexión
anterior no se trasladan automáticamente a otra.

### 12.1 Revisar cada enlace de la asignación

```sql
SET @manual_usuario_id := 100; -- EJEMPLO: sustituir por el ID real.

SELECT up.id_Remit_Dest_Int,
       perfil.codigo AS perfil,
       up.activo AS usuario_perfil_activo,
       perfil.activo AS perfil_activo,
       permiso.codigo AS permiso,
       pp.activo AS perfil_permiso_activo,
       permiso.activo AS permiso_activo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
JOIN adm_perfil_permiso pp ON pp.id_perfil = perfil.id_perfil
JOIN adm_permiso permiso ON permiso.id_permiso = pp.id_permiso
WHERE up.id_Remit_Dest_Int = @manual_usuario_id
  AND perfil.codigo = 'ADMIN_MENU_CONSULTA'
ORDER BY permiso.codigo;
```

Se esperan cuatro filas, todas con sus cuatro indicadores de actividad en 1.
Esta consulta muestra también estados inactivos para facilitar el diagnóstico.

### 12.2 Consultar solo los permisos concedidos

```sql
SELECT DISTINCT permiso.codigo AS permiso_efectivo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil
  ON perfil.id_perfil = up.id_perfil AND perfil.activo = 1
JOIN adm_perfil_permiso pp
  ON pp.id_perfil = perfil.id_perfil AND pp.activo = 1
JOIN adm_permiso permiso
  ON permiso.id_permiso = pp.id_permiso AND permiso.activo = 1
WHERE up.id_Remit_Dest_Int = @manual_usuario_id
  AND up.activo = 1
ORDER BY permiso.codigo;
```

Aquí deben aparecer los cuatro códigos indicados en el apartado 10.2. También
pueden aparecer permisos de otros perfiles activos del usuario. No se borran ni
se revocan esos perfiles al ejecutar 03. El proveedor de claims administrativos
emite los códigos `ADM_*` que resuelve desde el servidor.

### 12.3 Demostrar la conexión entre ese usuario y el nodo OCR

```sql
SELECT DISTINCT up.id_Remit_Dest_Int,
       perfil.codigo AS perfil,
       permiso.codigo AS permiso,
       m.ValueNode, m.NombreModulo, m.UrlNode
FROM adm_usuario_perfil up
JOIN adm_perfil perfil
  ON perfil.id_perfil = up.id_perfil AND perfil.activo = 1
JOIN adm_perfil_permiso pp
  ON pp.id_perfil = perfil.id_perfil AND pp.activo = 1
JOIN adm_permiso permiso
  ON permiso.id_permiso = pp.id_permiso AND permiso.activo = 1
JOIN adm_menu_permiso mp
  ON mp.id_permiso = permiso.id_permiso AND mp.activo = 1
JOIN ra_menu_principal m
  ON m.IdMenuPrincipal = mp.id_menu_principal AND m.VisibleNode = 1
WHERE up.id_Remit_Dest_Int = @manual_usuario_id
  AND up.activo = 1
  AND m.ValueNode = 'ADM-PDOC-OCR-01'
ORDER BY perfil.codigo, permiso.codigo;
```

Debe devolver al menos una fila que una el usuario con el nodo OCR mediante un
perfil y permiso activos. Esta es una comprobación de datos; el resultado final
también depende del contexto de sesión, el JWT y el filtro del servicio de menú.

## 13. Mostrar el menú en React

### 13.1 Crear una sesión nueva en el módulo correcto

Pida al usuario que cierre sesión e ingrese de nuevo en **Gestor Documental**.
El backend emite los permisos administrativos durante el inicio de sesión.
Guardar SQL no modifica un token ya emitido; recargar solamente la página no
sustituye ese nuevo inicio de sesión.

En el código revisado:

| Contexto de sesión | Consulta de menú | Consecuencia para los nodos `ADM` |
|---|---|---|
| Gestor Documental | Sin filtro de tipo de módulo en el repositorio. | Los nodos ADM pueden llegar al filtro RBAC. |
| Workflow Documental | Filtra `WF`. | Los nodos ADM quedan fuera de esa consulta. |
| DocuArchi Contenedor | Filtra `DA`. | Los nodos ADM quedan fuera de esa consulta. |

Esta restricción requiere un cambio de código si se necesita Administración en
los otros dos contextos. Asignar más perfiles o cambiar el tipo de los nodos no
es la solución de este procedimiento.

### 13.2 Recargar el menú

Después del nuevo login, recargue la página. React mantiene la consulta
`dashboard-menu` con un tiempo de frescura de cinco minutos; una recarga completa
evita seguir mostrando el árbol anterior de esa instancia de la aplicación.

El Sidebar existente soporta la jerarquía y ordena las opciones por `Orden`.
No es necesario agregar una condición especial por OCR dentro del Sidebar.

### 13.3 Verificar qué devuelve el backend

Si necesita revisar el resultado:

1. Abra las herramientas de desarrollador del navegador, normalmente con F12.
2. Abra la pestaña **Red / Network**.
3. Recargue la página y busque la solicitud **`POST /api/Menu/inicioMenu`**.
4. Abra **Respuesta / Response** y revise `success` y `data`.
5. Busque los nodos `ADM-PR-00`, `ADM-PDOC-01` y `ADM-PDOC-OCR-01`, con sus
   padres y `VisibleNode = 1`. Para el perfil de este manual también se esperan
   los nodos de Histórico, Terceros y Homonimia.

React envía actualmente `{ userId: 0 }` en esta consulta. Ese valor no es el ID
que debe cambiar para elegir al usuario: el contexto autenticado del servidor
determina la identidad. Tampoco se deben fabricar permisos en el navegador.

Si se revisan los claims del JWT, hágalo con herramientas locales autorizadas,
sin copiar el token a sitios externos ni incluirlo en capturas o evidencias.
En los reportes de errores conserve el `requestId` disponible, no el token.

### 13.4 Diferenciar menú visible y pantalla disponible

La condición de éxito de este manual es ver la opción en el árbol del usuario.
Para abrirla, el frontend desplegado debe implementar exactamente la ruta OCR
del apartado 10.3, con autenticación y guard reutilizable.

Al revisar este manual no se encontraron rutas administrativas en
`D:/imagenesda/React/DocuArchiCore.react/src/app/routes/routes.tsx`.
La maqueta HTML es una demostración autónoma, no una ruta instalada. Por eso,
si el menú aparece pero el clic no abre la pantalla, la configuración SQL puede
estar correcta y la integración frontend continuar pendiente.

Aunque posteriormente se instale la pantalla, no se debe conceder por este
manual `gd.manager.configuracion` para intentar simular una separación de consulta
y operación que las APIs OCR actuales aún no aplican con los permisos nuevos.
Las consultas documentales de texto/búsqueda mantienen además sus permisos de
gabinete/documento, independientes del menú administrativo.

## 14. Resolver problemas

| Síntoma | Qué revisar | Acción concreta |
|---|---|---|
| `DATABASE()` devuelve otra base o NULL | Selección de conexión/esquema. | Seleccionar la base confirmada del alias y volver a verificar. |
| Faltan tablas o no son InnoDB | Provisionamiento y compatibilidad. | Detener y solicitar revisión del DBA; no ejecutar DDL desde la aplicación. |
| 02 devuelve `precondiciones_ok = 0` | Base esperada, operador, nodos iniciales, asociaciones, revocaciones, IDs o perfil incompatible. | Revisar apartados 6, 7, 9 y 10; no cambiar la condición para forzar la escritura. |
| El ensayo muestra datos pero luego desaparecen | El archivo terminó en ROLLBACK. | Tras aprobar el ensayo, repetir todo el archivo con COMMIT final. |
| 03 devuelve `asignacion_ok = 0` | Parámetros, usuario/operador inexistente, 02 sin guardar o perfil/permisos incompletos. | Corregir el dato y volver a ensayar. |
| 03 devuelve 1 pero la asignación sigue inactiva | Existía una revocación. | Revisar su motivo y autorizar expresamente una reactivación si corresponde. |
| El usuario tiene perfil pero no permiso OCR | Relación perfil–permiso o permiso inactivos. | Consultar 10.2 y 12.1; revisar la concesión sin reactivar todo indiscriminadamente. |
| SQL correcto pero el token no contiene ADM_* | Sesión anterior, identidad/base incorrecta o fuente RBAC no disponible. | Nuevo login Gestor Documental y diagnóstico sanitizado del backend. |
| No hay Administrador desde Workflow o Contenedor | Filtro por tipo de módulo. | Probar en Gestor Documental; registrar la ampliación de contextos como cambio de código. |
| La API devuelve el árbol pero React muestra el anterior | Caché o build desplegado. | Recarga completa y revisión de la respuesta de Network. |
| Se ve Administrador pero no OCR | Permiso de hoja, asociación o visibilidad. | Tener ADM_MENU_VER no basta: revisar la cadena del apartado 12.3 y la respuesta del menú. |
| OCR aparece, pero su clic falla | Ruta/pantalla React pendiente o ruta distinta. | Implementar y desplegar FE-01 y la pantalla con la ruta acordada. |
| La pantalla llama storage y recibe 403 | Autorización de APIs independiente del menú. | Revisar el contrato vigente; ADM_OCR_ALMACENAMIENTO_CONSULTA no sustituye gd.manager.configuracion. |
| El usuario sigue viendo otros módulos | Permisos previos y reglas legacy del menú. | Este perfil agrega visibilidad administrativa; no elimina otros accesos. |
| Tras revocar todavía conserva acceso | Otro perfil concede el permiso o el JWT anterior sigue vigente. | Consultar permisos efectivos y probar con una sesión nueva. |

Si el esquema RBAC no está disponible, el código falla cerrado para la parte
administrativa: no crea tablas ni concede permisos administrativos para ocultar
el problema. Un Administrador con permiso propio puede permanecer visible sin
hijos; el código no elimina incondicionalmente todos los contenedores vacíos.

## 15. Revocar el acceso o revertir

### 15.1 Retirar este perfil a una sola persona

Primero confirme la base, los IDs y la asignación. Conserve el registro anterior.
Este bloque es un ejemplo de revocación individual con ensayo; sus valores
`NULL` y el nombre pendiente de base impiden una modificación accidental sin
prepararlo. Complételo con los IDs ya verificados y un motivo real.

```sql
SET @manual_base_esperada := 'REEMPLAZAR_BASE';
SET @manual_usuario_id := NULL;
SET @manual_operador_id := NULL;
SET @manual_motivo := 'Revocacion del perfil de menu - referencia del cambio';

START TRANSACTION;

UPDATE adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
SET up.activo = 0,
    up.revocado_en = NOW(),
    up.revocado_por = @manual_operador_id,
    up.motivo = @manual_motivo
WHERE DATABASE() = @manual_base_esperada
  AND @manual_base_esperada <> 'REEMPLAZAR_BASE'
  AND @manual_usuario_id > 0
  AND @manual_operador_id > 0
  AND CHAR_LENGTH(TRIM(@manual_motivo)) BETWEEN 1 AND 250
  AND up.id_Remit_Dest_Int = @manual_usuario_id
  AND perfil.codigo = 'ADMIN_MENU_CONSULTA'
  AND up.activo = 1
  AND EXISTS (
      SELECT 1 FROM remit_dest_interno operador
      WHERE operador.id_Remit_Dest_Int = @manual_operador_id
  );

SELECT up.id_Remit_Dest_Int, perfil.codigo, up.activo,
       up.revocado_en, up.revocado_por, up.motivo
FROM adm_usuario_perfil up
JOIN adm_perfil perfil ON perfil.id_perfil = up.id_perfil
WHERE up.id_Remit_Dest_Int = @manual_usuario_id
  AND perfil.codigo = 'ADMIN_MENU_CONSULTA';

ROLLBACK;
```

Para guardar una revocación autorizada y ensayada, vuelva a ejecutar el bloque
completo con `COMMIT` final. No desactive el perfil global ni el permiso OCR
para retirar el acceso de una sola persona: afectaría a los demás usuarios.

La revocación de esta relación no retira un permiso que otra relación activa
también conceda. Verifique de nuevo el apartado 12.2. Un JWT ya emitido conserva
sus permisos hasta expirar bajo el comportamiento actual; el cambio SQL no
invalida instantáneamente ese token.

### 15.2 Revertir la ampliación del menú

Si solo se ensayó, el ROLLBACK ya deshizo sus cambios. Si se aplicó con COMMIT,
la reversión debe partir del respaldo:

- Restaurar exactamente los valores anteriores de `Orden` de los nodos existentes.
- Si los nodos OCR fueron creados por este cambio y se retira la opción,
  deshabilitarlos con `VisibleNode = 0` mediante una operación revisada.
- Si los nodos ya existían, conservar/restaurar su estado previo según el cambio.
- No borrar asignaciones históricas ni revocar relaciones que ya existían y que
  no se concedieron en esta ejecución.

La revisión de antecedentes es necesaria porque ejecutar un script idempotente
no demuestra que todos los registros encontrados hayan sido creados por esa
ejecución.

## 16. Lista de comprobación final

Complete esta lista con resultados del ambiente objetivo; no la marque por el
solo hecho de leer el manual:

- [ ] Base y alias confirmados por el responsable del ambiente.
- [ ] Tablas, motores, tipos y claves revisados.
- [ ] Usuario y operador identificados inequívocamente por sus IDs de Gestión.
- [ ] Respaldo del estado previo y referencia del cambio conservados localmente.
- [ ] 02 ensayado con precondiciones válidas y sin errores.
- [ ] 02 aplicado con COMMIT y verificado desde otra conexión.
- [ ] Perfil activo con sus cuatro relaciones y permisos activos.
- [ ] Nodo OCR con padre, ruta, tipo, orden y visibilidad correctos.
- [ ] Asociaciones menú–permiso verificadas.
- [ ] 03 ensayado, aplicado con COMMIT y asignación activa comprobada.
- [ ] Nuevo login en Gestor Documental y recarga del navegador.
- [ ] Respuesta del menú con los nodos esperados y opción OCR visible.
- [ ] Estado de la ruta/pantalla y acceso a APIs registrado por separado.
- [ ] Ningún token, contraseña ni dato personal publicado en el repositorio.

La casilla de visibilidad puede completarse aunque la pantalla siga pendiente;
en ese caso debe registrarse expresamente ese pendiente. No declarar la
administración OCR funcional de extremo a extremo solo por ver su nombre.

## 17. Fuentes, evidencia y mantenimiento

Esta guía operacional enlaza las implementaciones previas y el incremento SQL;
no traslada ni mezcla sus contratos, pruebas o evidencias históricas:

- [Guía base de Administración](README.md).
- [Exploración arquitectónica](../01-exploracion-configuracion-base-modulo-administrador.md).
- [SCRUM-361: persistencia RBAC](../../../Administracion/Seguridad/Core/SCRUM-361-rbac-administrador/01-Resumen.md).
- [SCRUM-362: permisos y JWT](../../../Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/01-Resumen.md).
- [SCRUM-364: pruebas y matriz integral pendiente](../../../Administracion/Seguridad/Core/SCRUM-364-rbac-administrador/05-Pruebas.md).
- [SCRUM-453: registro del menú y acceso individual](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/README.md).
- [Evidencia SQL aislada: 19 casos](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/Evidencias/verificacion-sql-menu.json).
- [Revisión local de este manual](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/Evidencias/manual-perfil-menu-ocr-review.json).

Fuentes de código contrastadas: `MenuController`, `MenuL`, `MenuR`, `RbacPermissionRepository`,
`AdministracionClaimsProvider`, `InicioModuloGestorL`, los servicios administrativos
storage, y en React `buildMenuTree`, `Sidebar`, `useMenuItems`, `menuService` y
`routes.tsx`. Las rutas y hashes se registran en la revisión local.

Los 19 casos existentes se ejecutaron en **MySQL 5.7.44 aislado en Docker, con
datos sintéticos**. No certifican MySQL 5.1 ejecutado, el DDL real de otro ambiente
ni E2E de autenticación, HTTP o frontend. La revisión de este manual distingue
esa evidencia previa de sus propias comprobaciones documentales. No se aplicó
SQL a una base real ni se asignó un usuario real al redactarlo.

El alta de capacidades y la evolución del esquema siguen en SQL versionado de
despliegue. La administración diaria de perfiles y asignaciones podrá pasar a
APIs cuando esa fase se implemente con autorización, auditoría y pruebas. Este
manual no presupone que esas APIs existan actualmente.
