## Context

DDL del usuario: IdMenuPrincipal int unsigned PK AUTO_INCREMENT, ValueNode varchar(70) UNIQUE, IdPadre int, InnoDB latin1. La infraestructura Crear-ReferenciaRbac ya resuelve FK por código. Obtener-RegistrosPlan copiaba IdMenuPrincipal null/reservado al INSERT; Crear-CondicionesSnapshotSql comparaba ese ID y bloqueaba generación. El fixture Docker anterior omitía AUTO_INCREMENT y clave única de ValueNode.

## Decisions

### D-01 Identidades

Nodos nuevos mantienen IdMenuPrincipal null en la proyección de plan, indicando que se genera al aplicar, pero no hacen el plan no aplicable. Obtener-RegistrosPlan omite esa columna en campos de insertar menú. IdPadre y adm_menu_permiso resuelven por ValueNode; ordenar padres antes de hijos tanto en portable como recorrido previo. Reutilización equivalente conserva ID físico real. No incorporar contador AUTO_INCREMENT al fingerprint/guards: ROLLBACK puede consumir números y no debe invalidar el plan por huecos.

### D-02 Esquema y guards

Leer EXTRA y exigir AUTO_INCREMENT en PK del menú, además de índice único de una sola columna ValueNode, usando mecanismos existentes. Guards SQL repiten las propiedades y metadatos sin fijar contador. Conservar snapshot exacto, charset, versión/base, unicidad por código, equivalencia de filas y auditoría. No UPDATE/REPLACE de filas incompatibles ni desactivar claves.

### D-03 Contratos y UI

POST /local/despliegues/planes ya no requiere reservas; ausente o [] válido, no vacío rechazado 400 mediante diagnóstico seguro existente. Lo mismo en OCR previo. Nodo nuevo no admite idReservado/referenciaReserva. UI elimina controles, ayudas y bloqueos de reserva en ambos modos. Mantiene confirmaciones y explica IDs automáticos. Instancias previas deben reiniciarse: módulos PS se cargan en memoria. Tokens/secretos no se registran.

### D-04 Pruebas y documentación

Actualizar fixtures y casos vigentes a AUTO_INCREMENT/ValueNode UNIQUE. Ejecutar MySQL 5.7 Docker con DDL real, aplicación manual solo en fixture, rollback/replay, dos contadores distintos, padre/hijo (incluido orden lógico inverso), permisos, verificación posterior y rechazo de esquema incompatible/concurrencia/suministro manual de IDs. Navegador real sin campos de reservas. HTTP Production observa causas/compatibilidad/sanitización/correlación mediante pruebas existentes. Carpeta documental propia, inventario y diagramas manuales PS/JS, evidencia por ERR con hashes; LEG C# no aplica.

## Risks

Los IDs pueden tener huecos por ensayos revertidos; nunca se prometen números ni se predicen. SQL sigue siendo aplicación manual DBA en ventana controlada, deteniéndose ante errores; no añadir APIs para escrituras. Referencias IdPadre siguen limitadas por tipo real del destino. No migrar esquemas que carezcan de AUTO_INCREMENT/UNIQUE: rechazar con diagnóstico existente.
