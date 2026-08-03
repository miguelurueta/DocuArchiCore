# Exploracion - Configuracion base del modulo Administrador

## Estado

Documento de exploracion arquitectonica. Define la base extensible del modulo
`Administrador`; no constituye por si solo una implementacion desplegada.

## Problema

El sistema actual representa muchos permisos mediante columnas en perfiles
funcionales y aplica parte del filtrado del menu mediante condiciones en codigo.
Ese enfoque no escala bien para un modulo administrativo que recibira nuevas
opciones como Contexto Historico, Homonimia de terceros y futuras herramientas
operativas.

La configuracion administrativa debe crecer agregando datos y componentes de
dominio, sin agregar una columna a una tabla legacy ni una condicion especial en
el servicio de menu por cada nueva opcion.

## Decision propuesta

Adoptar un RBAC normalizado exclusivo para capacidades administrativas y conservar
temporalmente los permisos legacy de los modulos existentes.

La fuente DDL base es:

```text
Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql
```

El menu conserva `ra_menu_principal` y el contrato de
`POST /api/Menu/inicioMenu`. La tabla `adm_menu_permiso` agrega la relacion
declarativa entre cada nodo protegido y el permiso requerido.

## Modelo base

```text
remit_dest_interno
        |
        v
adm_usuario_perfil
        |
        v
adm_perfil ---- adm_perfil_permiso ---- adm_permiso
                                             |
                                             v
                                    adm_menu_permiso
                                             |
                                             v
                                    ra_menu_principal
```

| Componente | Responsabilidad | Regla de crecimiento |
|---|---|---|
| `adm_perfil` | Catalogar roles administrativos | Agregar perfiles por responsabilidad, no por pantalla |
| `adm_permiso` | Catalogar capacidades atomicas | Agregar filas con codigo estable `ADM_*` |
| `adm_usuario_perfil` | Asignar perfiles a usuarios existentes | No duplicar identidad ni credenciales |
| `adm_perfil_permiso` | Componer capacidades por perfil | Evitar permisos directos por usuario en la primera fase |
| `adm_menu_permiso` | Proteger nodos del menu declarativamente | Cada opcion navegable debe declarar su permiso de consulta |
| `ra_menu_principal` | Mantener jerarquia y contrato del menu | Agregar nodos sin cambiar el DTO existente |

## Flujo esperado

| Etapa | Comportamiento requerido |
|---|---|
| Login | Combinar permisos legacy con permisos efectivos de perfiles `adm_*` |
| JWT | Emitir cada permiso administrativo como claim canonico `perm` |
| Menu | Cargar `ra_menu_principal` y aplicar `adm_menu_permiso` |
| Jerarquia | Conservar ancestros de hijos autorizados y eliminar contenedores vacios |
| Ruta React | Verificar el permiso de entrada; el menu oculto no reemplaza esta validacion |
| API | Validar nuevamente el claim; nunca confiar en permisos enviados por el cliente |
| Cambio de perfil | En la primera fase, exigir un nuevo login para regenerar el JWT |

## Configuracion inicial

| Ambito | Permiso | Cobertura |
|---|---|---|
| Modulo | `ADM_MENU_VER` | Acceso al contenedor Administrador |
| Contexto Historico | `ADM_CTX_HIST_CONSULTA` | Entrada y consultas generales |
| Contexto Historico | `ADM_CTX_HIST_CONFIG` | Configuracion controlada |
| Contexto Historico | `ADM_CTX_HIST_AUDITORIA` | Auditoria, snapshots y drift |
| Contexto Historico | `ADM_CTX_HIST_OPERAR` | Operaciones mutables controladas |
| Homonimia | `ADM_TERCEROS_HOMONIMIA_CONSULTA` | Estado, diagnostico y progreso |
| Homonimia | `ADM_TERCEROS_HOMONIMIA_OPERAR` | Iniciar o reanudar procesos |

Los permisos y nodos iniciales de Homonimia forman parte de
`01-admin-rbac-menu-base.sql`. Cualquier ampliacion posterior debe incorporarse mediante un
script SQL incremental independiente, sin reescribir una version base ya aplicada por ambiente.

## Como agregar una nueva opcion

| Paso | Entregable | Revision para aceptar |
|---|---|---|
| 1 | Definir permisos `ADM_<DOMINIO>_<CAPACIDAD>` | Diferenciar consulta de operacion mutable |
| 2 | Crear migracion incremental idempotente | Incluir seeds, asociaciones y verificacion |
| 3 | Registrar nodo en `ra_menu_principal` | `ValueNode` estable, ruta valida, padre y orden definidos |
| 4 | Asociar nodo en `adm_menu_permiso` | La opcion navegable exige permiso de consulta |
| 5 | Asociar permisos a perfiles | Aplicar minimo privilegio; no asignar usuarios masivamente |
| 6 | Exponer claims en login | Conservar claims legacy y eliminar duplicados |
| 7 | Proteger API y ruta React | Probar acceso directo sin permiso con resultado 403/bloqueo |
| 8 | Probar menu jerarquico | Sin padres vacios ni hijos autorizados eliminados |
| 9 | Documentar rollback y auditoria | No eliminar historia de asignaciones |

## Estructura documental extensible

```text
Docs/Architecture/Administracion/
|-- 01-exploracion-configuracion-base-modulo-administrador.md
|-- Sql/
|   |-- 01-admin-rbac-menu-base.sql
|   `-- NN-<opcion>-permisos-menu.sql
|-- Seguridad/
|-- Menu/
`-- <OpcionAdministrativa>/
```

El archivo `01-admin-rbac-menu-base.sql` crea el esquema y los seeds fundacionales.
Cada opcion posterior debe usar una migracion incremental independiente para que
la evolucion sea auditable y desplegable sin reescribir la base.

## Compatibilidad y transicion

| Area | Estrategia |
|---|---|
| Permisos funcionales existentes | Permanecen temporalmente en sus builders legacy |
| Nuevas pantallas de Administrador | Usan exclusivamente permisos `ADM_*` |
| Claims | El orquestador combina ambas fuentes en claims `perm` |
| Contexto Historico existente | Evitar exigir simultaneamente permiso legacy y administrativo para la misma API administrativa |
| Homonimia administrativa | Adoptar desde el inicio el RBAC administrativo |
| Migracion total de permisos | Queda fuera del alcance inicial y requiere iniciativa separada |

## Brechas antes de implementar

- Crear un repositorio que resuelva permisos administrativos efectivos por usuario.
- Integrarlo al orquestador de claims sin retirar builders existentes.
- Cambiar el filtrado de menu para consumir `adm_menu_permiso` de forma generica.
- Confirmar si el esquema se aisla por `defaultalias`; si comparte organizaciones,
  agregar el alcance de tenant a perfiles y asignaciones antes de desplegar.
- Validar tipos exactos de las claves foraneas, charset y rango reservado de IDs
  contra el esquema real de cada ambiente.
- Definir desactivacion logica y auditoria; evitar borrado fisico de asignaciones.
- Probar renovacion de JWT, revocacion, duplicados y usuarios sin perfil.

## Criterios de aceptacion de la base

- El SQL es idempotente y todas las claves foraneas son validas.
- Ninguna tabla de perfil legacy recibe nuevas columnas administrativas.
- `/api/Menu/inicioMenu` conserva el shape actual.
- Un usuario sin permisos no ve ni accede a opciones administrativas.
- Un usuario autorizado recibe el nodo y todos sus ancestros necesarios.
- Las APIs devuelven `403` aunque se invoquen directamente sin permiso.
- Los permisos administrativos se originan en servidor y llegan como claims `perm`.
- Agregar una nueva opcion requiere una migracion de datos y no una condicion
  codificada especialmente en `MenuL`.
- Existen pruebas de login, menu, API, ruta React y compatibilidad legacy.

## Riesgos abiertos

1. La multitenencia debe resolverse antes del primer despliegue si las tablas son
   compartidas entre organizaciones.
2. Los JWT no reflejaran revocaciones hasta un nuevo login en la primera fase.
3. El perfil `ADMINISTRADOR` no debe convertirse automaticamente en una asignacion
   masiva ni en sustituto del minimo privilegio.
4. Los IDs fijos de menu deben reemplazarse o respaldarse con un rango formalmente
   reservado por ambiente.

## Dictamen

Esta base es apropiada para iniciar el modulo Administrador y permitir su crecimiento.
Su aceptacion queda condicionada a implementar el proveedor de claims, el filtrado
de menu declarativo, la proteccion real de APIs y la decision de multitenencia.
El SQL por si solo no habilita seguridad ni hace visible el modulo.
