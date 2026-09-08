# Riesgos y compatibilidad

- Riesgo contractual mitigado: V1 sigue por defecto; V2 es opt-in en la misma ruta.
- Consumidores externos no inventariables no cambian hasta adoptar el parámetro.
- MySQL 5.1 y 8: consultas sin CTE, JSON ni funciones modernas; DapperCrud + QueryOptions.
- SQL Server no forma parte de este ticket ni se promete compatibilidad de estas tablas legacy.
- `OBLIGATORIO` describe completitud del trámite, pero este cambio no implementa la validación al terminar Workflow.
- La API de almacenamiento y sus validadores permanecen sin modificaciones.

## Rollback

Revertir en orden API, Services, Repository y DTOs. Como V2 es opt-in, el rollback funcional inmediato para frontend consiste en retirar `versionContrato=2`, recuperando V1 sin despliegue coordinado. No hay migraciones de datos ni esquema que deshacer.
