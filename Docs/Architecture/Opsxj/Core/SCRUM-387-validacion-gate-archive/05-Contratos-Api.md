# Contratos API

## Alcance de API

No aplica: SCRUM-387 no modifica API ni expone endpoint, **Request**, **Response** o **Codigos HTTP**.

## Autenticación y autorización

No hay **Autenticación** de aplicación ni **Claims** nuevos. El workflow usa los permisos mínimos `actions: read` y `contents: read` de GitHub Actions.

## Códigos funcionales

Los **Codigos Funcionales** son operativos (`OPSXJ_GATE_*` y `OPSXJ_PLAN_*`) y se entregan en el resumen del workflow, no como respuesta HTTP.

## Compatibilidad y sanitización

La **Compatibilidad** se conserva rechazando schema 1 como evidencia reutilizable. La **Sanitizacion** evita incluir secretos, rutas locales o tokens en el plan y la atestación.
