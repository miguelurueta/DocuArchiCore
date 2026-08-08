# SCRUM-362 - Permisos claim base Administracion

## Objetivo

Emitir permisos administrativos efectivos `ADM_*` durante el login real de Gestion Documental como claims JWT repetibles `perm`, sin eliminar, renombrar ni reinterpretar permisos legacy.

## Alcance

- Reutiliza el RBAC creado por SCRUM-361.
- Resuelve por `remit_dest_interno.id_Remit_Dest_Int` y por el alias obtenido por backend para el modulo autenticado.
- Emite solamente codigos activos que empiezan por `ADM_`.
- Falla cerrado para permisos administrativos si la fuente RBAC no esta disponible; los permisos legacy y el login siguen funcionando.

## Fuera de alcance

- CRUD de perfiles, permisos o asignaciones.
- DDL, migraciones, seeds o reparacion automatica de tablas.
- Nuevos controllers, endpoints o cambios del contrato HTTP de autenticacion.
- Convertir permisos historicos legacy en permisos `ADM_*`.

## Dependencias y compuerta de despliegue

SCRUM-361 verifico las tablas RBAC en desarrollo el 2026-08-06. Antes de desplegar SCRUM-362 en otro ambiente, un DBA/operador debe aportar evidencia de la ejecucion manual y validacion del SQL base. La aplicacion no suplanta esa evidencia ni modifica el esquema.

## Compatibilidad

El claim continua siendo `perm`. Usuarios sin perfil administrativo reciben cero claims `ADM_*` y conservan sus claims anteriores. Altas, revocaciones y cambios de perfil se reflejan al iniciar sesion de nuevo; un JWT ya emitido se mantiene hasta su expiracion normal.
