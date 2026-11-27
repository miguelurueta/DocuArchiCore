# SCRUM-488 — Compatibilidad y riesgos de entrega

Se conservan los códigos/HTTP del catálogo y los remapeos manual/gestionado. Las distinciones de motivo y causa técnica son aditivas. La consulta histórica del repositorio sigue disponible; la entrada española añade captura por llamada. El resolvedor compartido conserva `Status`, `IsReady`, reglas de respuesta/aprobación y emisión del token; `Problem` solo transporta la condición observada.

MVC tiene dos constructores compatibles y selecciona explícitamente el constructor con logger mediante `ActivatorUtilitiesConstructor`. La prueba HTTP detectó la ambigüedad antes de ese ajuste y luego pasó con el host real. `GetPolicy`, `GetAsync` y `ResolveAsync` mantienen las firmas exigidas por consumidores y documentación histórica; la revisión LEG justifica cada excepción. Los nuevos helpers tienen nombres españoles y XML.

Orden de integración: Models → Repository → Services → API → Core. Los workflows satélite reconstruyen dependencias desde main; no adelantar Services/API antes de sus dependencias. El workflow Core necesita un manifiesto propio con los siete SHAs exactos y atestación de la misma unidad. La auditoría detectó fallback a manifiestos ajenos; no reutilizarlos. Tampoco reutilizar evidencia global de SCRUM-503.

La auditoría remota del scaffold no encontró conflicto de merge con main, pero eso no certifica la implementación aún no publicada. Hay un PR API previo que toca controlador/DI; reevaluar contra main antes del merge final. La autorización de visibilidad no autoriza omitir checks: abrir públicos solamente al iniciar el merge final, ejecutar CI de cada HEAD final y restaurar privados después de completar merges/validaciones.

Pasan 143 pruebas .NET y 182 React. El checkpoint development reconstruyó la solución con cero errores y 361 advertencias preexistentes; este cambio no actualiza dependencias. El runner considera que el worker de recuperación recorre todos los aliases: redirige el catálogo completo al contenedor propio y aísla uploads antes de iniciar Production. El login reutiliza el endpoint local existente, sin iniciar otro host conectado a bases documentales reales.

Siguen pendientes los siete grupos live, revisión final de commits, reconstrucción final y publicación. No se atribuye reparación de datos históricos ni del incidente original. Se preservan el prompt del usuario, configuraciones API locales y `packages.lock.json` ajeno.
