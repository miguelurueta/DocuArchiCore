## Context

Ver proposal.md. Catálogo fuente: Tools/administracion-local/catalogo/administracion-ocr.json, con perfiles y ordenExistente vacíos. El SQL base 01 conserva su historia; no se reescribe. El script 03 y manual presuponen un perfil creado por 02 y deben adaptarse conjuntamente.

## Goals / Non-Goals

Instalación manual equivalente al catálogo, sin reservas ni permisos implícitos de otros módulos. Fuera de alcance: APIs de asignar/revocar pendientes de ticket, UI/generador del asistente, C#, migraciones automáticas y aplicación a destinos reales. LEG-01..08 y ERR-01..08 no aplican a SQL manual sin C# ni API nueva/modificada.

## Decisions

- D-01: mantener 02 como paso DML y agregar 00 prevalidación y 04 verificación con nombres descriptivos, evitando colisión con el 03 histórico de asignación. En el asistente los nombres de paquete siguen siendo 00/02/03; son archivos distintos. 00 abre transacción y habilita una marca de versión/base/operador, 02 exige esa marca y la consume, con ROLLBACK por defecto. No es una firma de seguridad: el DBA controla SQL y debe ejecutar sin escrituras administrativas concurrentes y detenerse al primer error.
- D-02: AUTO_INCREMENT para nuevos menús; resolver padre y vínculos por códigos únicos después de cada inserción. Validar índice único, motor, autoincremento, raíz/permiso base y equivalencia funcional completa de registros existentes. Bloquear revocaciones, ruta ocupada y vínculos adicionales incompatibles. Las validaciones extensas se quedan en 00. No exigir Histórico/Homonimia, perfiles o sus tablas al crear OCR.
- D-03: 03 no crea perfiles ni permisos; exige un perfil existente elegido por código, activo y con ADM_MENU_VER y permiso OCR. Permisos adicionales requieren confirmación explícita de revisión; incluye listado antes de asignar. Se mantiene ensayo, auditoría y reactivación explícita. Para preparar perfil se usa el asistente actual, con definición y permisos explícitos; no agregar otro generador manual de perfiles.
- D-04: adaptar la prueba SQL existente conservando launcher/ruta histórica; ejecutar casos nuevos con AUTO_INCREMENT e índices reales en Docker MySQL local, sin puertos/red/volúmenes y guardar evidencia solo en carpeta propia. Mantener evidencia histórica sin sobrescribirla y marcarla como histórica en README.
- D-05: reemplazar las instrucciones obsoletas del manual detallado por flujo actual explicativo, conservando su ruta y enlaces válidos. Documentar inventario SQL, cuatro vistas y casos de uso en carpeta SCRUM-PENDIENTE propia, sin certificar Roslyn para SQL.

## Risks / Trade-offs

- Copias antiguas de 02 siguen creando perfil/reordenando → documentar incompatibilidad y ejecutar únicamente pareja 00/02 actual.
- Prevalidación estática no es fingerprint de todo un destino → operaciones DBA sin cambios concurrentes; para planes vinculados al snapshot se recomienda el asistente.
- AUTO_INCREMENT consume números incluso con ROLLBACK → no prometer continuidad de IDs, sí reversión de filas transaccionales.
- MySQL 5.1 es objetivo de sintaxis, no versión local ejecutada → declarar MySQL 5.7 como motor comprobado.

## Migration Plan

Distribuir juntos 00,02,04 y documentación; 03 solo para asignación individual opcional y revisada. SQL desplegado antes se considera estado existente: conservar equivalente y bloquear diferencias, sin retirar perfiles/permisos previos. No hay limpieza automática ni ejecución en DB real durante este cambio.
