# Riesgos y compatibilidad

- El campo interno añadido es compatible de forma aditiva.
- Un doble de prueba que devuelva éxito sin `TemplateDefinitionId` ahora produce conflicto, como exige la invariante.
- Datos históricos con parejas parciales siguen bloqueados; este cambio no los repara.
- El contrato HTTP, los nombres camelCase y las rutas no cambian.
- Las advertencias de compilación preexistentes no se corrigen en este ticket.

## Rollback

El cambio es aditivo en DTO y localizado en Services. El rollback de código consiste en revertir conjuntamente DTO y ambos servicios; no requiere rollback de esquema. La transacción de full-save conserva su rollback existente ante fallas.

Pendiente ambiental: la auditoría integral de datos sólo debe ejecutarse sobre una base explícitamente autorizada y nunca contra producción.
