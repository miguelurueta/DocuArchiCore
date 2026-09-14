# Cambios técnicos

- API: `InstrumentosArchivisticosController.GetRetention(...)`.
- Aplicación: `IInstrumentoArchivisticoRetencionService.CalculateAsync(...)`, consumible tanto desde HTTP como desde otros casos de uso.
- Dominio: `InstrumentoArchivisticoRetencionRules`, compatible con `DateTime.AddYears` del legacy.
- Datos: `IInstrumentoArchivisticoRetencionRepository`, exclusivamente con `IDapperCrudEngine` y `QueryOptions`.
- Observabilidad: `IRequestCorrelationContext`; acepta un `X-Correlation-ID` seguro o genera uno y lo replica en header y `meta.RequestId`.
- Seguridad: JWT en el adaptador HTTP; alias/usuario desde claims. No se consulta `HasPermission(GA_MANAGER_GESTION)`.

Detalle completo: [flujo técnico](03-Flujo-Tecnico-Detallado.md).

Inventario verificado: [04-Funciones.md](04-Funciones.md). Diagramas: [casos de uso](Diagramas/01-Casos-De-Uso.md), [secuencia](Diagramas/02-Secuencia.md), [estados](Diagramas/03-Estados.md) y [clases](Diagramas/04-Clases.md).
