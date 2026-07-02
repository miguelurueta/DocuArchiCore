# Modelo de requerimientos

1. Representar `ra_office_*` como modelos persistentes.
2. Resolver configuracion Office desde DB con perfil y motor activos.
3. Usar fallback a `RespuestaHistoricalOfficeExtractionOptions`.
4. Persistir jobs Office preparados sin ejecutar extraccion real.
5. Registrar servicios desde extension DI modular.
