# Riesgos y compatibilidad

- El cambio documental 503→409/422 es observable. Se preservan los restantes códigos/HTTP y se prueba el lector compartido del consumidor; no se afirma compatibilidad de una UI POST no localizada.
- No se implementan lectores documentales productivos. Requisito no evaluable sigue bloqueando; no se simula satisfacción para aprobar E2E.
- Primer error y significado de message se conservan. Textos con caracteres deteriorados se restauraron a español legible, con Code/HTTP estables y sin comparadores de message localizados para este endpoint.
- UoW preserva excepción principal y cancelación incluso si fallan rollback o liberación de recursos. No se promete reversión exitosa cuando falla rollback.
- SQL Server real no ejecutado; se comprueban sus sesiones controladas. El entorno funcional y E2E de este corte es MySQL.
- Los fixtures SQL se crean sólo en un contenedor etiquetado propio; no constituyen migración ni cambios manuales pendientes en la base de negocio.
- No se modifican DapperCrudEngine base, DTOs públicos, Abstractions, React, preview ni cierre directo de Radicación.
- Publicación requiere revisión ERR-01..08, reconstrucción y SHAs definitivos. No se considera listo para cerrar sólo por compilar o pasar prompt-review.

La ampliación RQ-12 también corrige el fallo técnico de la segunda consulta de conectores: deja de mostrarse como ConnectorUnavailable/409 y se conserva como error técnico 500. El adaptador sólo se usa por este comando en los consumidores runtime encontrados; el preview conserva su resultado tipado.
