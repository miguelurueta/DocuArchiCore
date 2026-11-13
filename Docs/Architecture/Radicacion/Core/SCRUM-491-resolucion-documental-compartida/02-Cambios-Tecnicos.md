# Cambios técnicos

- Models: tabla/identidad/resultado tipado y motivos internos; recursos y causa no forman parte del transporte.
- Repository: configuración por ID, metadata del esquema actual y referencia general limitada a dos coincidencias. Tabla configurada e índice deben coincidir exactamente; documentos compartidos se filtran por plantilla y documento.
- Services: tres operaciones independientes, proyección controlada y eventos correlacionados. Selección y revalidación se delegan a SCRUM-496; no se duplica su política.
- API: dos registros Scoped en AddConsultaPreviaRadicado. Program, controllers y DTOs públicos conservados.

La conexión aportada debe acreditar servidor/base/puerto del alias configurado; la transacción debe pertenecer a ella. Nunca se ejecuta commit/rollback/dispose sobre recursos ajenos. Sin conexión aportada se adquiere/libera una propia. Bloqueo requiere transacción. Los valores son parámetros y los identificadores proceden de configuración validada, no del cliente.

Se reutiliza GetAllBeginTransAsync/QueryOptions para configuración transaccional. Metadata e identidad usan Dapper CommandDefinition; la lectura explícita sin transacción también usa Dapper para conservar conexión y token, ya que GetAllAsync no admite esos recursos. Los métodos heredados sin token sólo permiten comprobación antes/después; no garantizan interrumpir SQL enviado.

Sólo MySQL local está ejecutado. Las variantes sintácticas PostgreSQL/SQL Server no se certifican mediante compilación. Comparación estricta de ubicación puede rechazar cadenas equivalentes que usen sinónimos no contemplados; ampliar con evidencia del proveedor antes de adoptar ese caso.

La regresión Q04 reutiliza el fixture previo con opción explícita habilitarSelectorEntrante: agrega configuración válida de SCRUM-496 únicamente en su esquema temporal. Los fallos iniciales se preservan como evidencia; no se relajó la política productiva para aprobarlos.
