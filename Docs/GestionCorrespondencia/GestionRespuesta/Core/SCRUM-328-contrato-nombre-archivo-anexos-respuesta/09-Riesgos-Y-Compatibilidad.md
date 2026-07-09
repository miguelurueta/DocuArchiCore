# Riesgos y compatibilidad

## Riesgos

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Datos legacy sin `nombre_archivo` | UI muestra fallback | `COALESCE` a cadena vacia y regla frontend. |
| Frontend espera camelCase | Campo no renderizado | Documentar PascalCase y validar serializacion. |
| Se intenta reconstruir nombre desde storage | Nombres inconsistentes | Regla explicita: usar `NombreArchivo`. |
| Cambio de contrato no probado | Regresion silenciosa | Tests de repository, service y controller. |

## Compatibilidad

- Ruta legacy sin cambios.
- `AppResponses<List<T>>` sin cambios.
- Propiedad nueva/confirmada no rompe clientes existentes.
- No hay migracion de base de datos.
- No hay cambios de DI.

## Deuda tecnica

- La documentacion historica SCRUM-162 tenia ejemplos incompletos del contrato.
- La validacion con base real queda pendiente de un ambiente con credenciales y datos disponibles.

