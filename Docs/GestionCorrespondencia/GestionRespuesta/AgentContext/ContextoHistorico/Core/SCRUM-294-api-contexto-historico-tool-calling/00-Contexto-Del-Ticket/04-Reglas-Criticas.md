# Reglas Criticas

## Seguridad

- No exponer tokens, passwords, connection strings ni SQL sensible.
- No exponer paths fisicos, bytes ni texto documental completo.
- No devolver URLs temporales por defecto.

## Arquitectura

- No crear controller paralelo.
- No crear service paralelo.
- No crear DTOs paralelos si existe equivalente.
- No acceder a repository desde controller.
- No poner SQL en controller.
- No introducir Entity Framework.
- Usar `DapperCrudEngine` y `QueryOptions`.

## Tool Calling

- Respuesta deterministica.
- Estructura estable.
- Fuentes auditables.
- Limites explicitos.
- Advertencias claras.

