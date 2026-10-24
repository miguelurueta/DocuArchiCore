# Requerimientos y evidencia

| RQ | Resultado | Comprobación |
|---|---|---|
| RQ-01 | Módulo de servidor | Consulta real MySQL y casos2/3/0; join único existente. |
| RQ-02 | Reutilización/recuperación2 | Live module2-reuse-over-hint y module2-recover-ignoring-hint; snapshots de tres tablas. |
| RQ-03 | Activación3 | Live null/0/123: estado0, tarea DB preservada, cero creación WF. |
| RQ-04 | Hint no autoritativo | Live hint999 ignorado ante tarea123 y recuperación con ID distinto de999. |
| RQ-05 | Módulo no soportado | Live0/1/-1/4 rechazan400 sin cambio SQL. |
| RQ-06 | Persistencia condicional | Filtros4, omisión de reglas y valores, concurrentes misma fila200/400. |
| RQ-07 | Tarea nullable | HTTP Production y Swagger real nullableTask=true. |
| RQ-08 | HTTP/consumidor | Live pertenencia/plantilla403 y demás400; React16 pruebas aprobadas. |
| RQ-09 | ERR01..08 | HTTP Production conocido/desconocido/resultado fallido/sentinelas/correlación; MySQL real query/update/rollback. |
| RQ-10 | Reutilización pruebas | Suites existentes, fakes transaccionales, login/httpClient/config/fixture MySQL existentes. |
| RQ-11 | Documentación propia | Esta carpeta, catálogo y diagramas; integración final y cierre comprobados en evidencias/closure.json. |
| RQ-12 | Fábrica local | TomarRadicadoPendienteErrors proyecta Code/UserMessage/Metadata; no utiliza factories de otros dominios. |
| RQ-13 | Causas en origen | Siete fronteras de lectura verificadas con QueryResult fallido sin throw; registro primario/secundarios y commit probado. |
| RQ-14 | Causa del update base | Una asignación Cause=ex; trigger real retorna DB_UPDATE_FAILED con pendiente preservado. |
