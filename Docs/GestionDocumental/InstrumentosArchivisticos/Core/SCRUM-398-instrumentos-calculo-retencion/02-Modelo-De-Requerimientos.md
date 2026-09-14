# Modelo de requerimientos

## Objetivo y actores

Calcular fechas de retención archivística usando instrumento, serie/subserie, fecha base y configuración persistida. Actores: cliente HTTP autenticado y consumidor backend potencial.

## Precondiciones y postcondiciones

- JWT válido para HTTP; alias y usuario resueltos desde claims.
- IDs positivos y fecha exacta `yyyy-MM-dd`.
- El instrumento y la serie deben estar relacionados; si hay subserie, debe pertenecer a la serie.
- La operación no modifica datos.
- El resultado conserva `requestId` y no inventa fechas sin tiempo obligatorio.

## Reglas y casos de uso

- TRD: gestión = fecha base + años de gestión; central = gestión + años de central cuando son positivos.
- TVD: central = fecha base + años centrales; gestión permanece nula.
- Configuración obligatoria cero: 200 warning y fechas nulas.
- Casos implementados: consulta HTTP y capacidad de invocación directa del servicio. No hay llamador de creación de expediente verificado.

## Validaciones, restricciones y aceptación

No se acepta alias, usuario, tipo ni tiempos desde frontend; no se exige `GA_MANAGER_GESTION`; no hay SQL concatenado. Se aceptan 200, 400, 401, 403, 404, 422 y 500 conforme al catálogo. La aceptación se demuestra con pruebas focales, contrato documental y E2E real TRD/TVD.

Dependencias: `ICurrentUserService`, `IRequestCorrelationContext`, `IDapperCrudEngine`, tablas de instrumentos/series/subseries. Fuera de alcance: creación de expediente, persistencia del cálculo y cambios en Models.

Véanse [casos de uso](Diagramas/01-Casos-De-Uso.md) y [flujo detallado](03-Flujo-Tecnico-Detallado.md).
