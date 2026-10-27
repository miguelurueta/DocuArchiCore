# SCRUM-450 — Corrección de ejecución manual SQL

El archivo de alta simplificado contiene únicamente siete CREATE TABLE directos, compatibles con MySQL 5.1. Conserva las columnas, índices y relaciones originales. El rollback mantiene sus comprobaciones con sentencias de sesión, sin procedimientos almacenados.

## Aplicación

1. Seleccionar explícitamente la base de destino en el cliente SQL e inventariar el resultado de cualquier intento anterior.
2. Ejecutar **completo** `01-up-mysql51.sql` en una sola conexión, en una ventana sin escritores ni cambios de esquema concurrentes.
3. Antes de ejecutar, comprobar que existen jobs/artefactos InnoDB con id BIGINT UNSIGNED y que no existe ninguna de las siete tablas de integración. Revisar errores y detener la ejecución ante el primero. No borrar tablas ni adoptar objetos existentes automáticamente.

El archivo de alta ya no usa variables, PREPARE, EXECUTE ni mensajes BLOCKED. Un CREATE fallido puede dejar una migración parcial porque MySQL 5.1 hace commit implícito del DDL. Detenerse ante errores SQL y revisar el inventario. Si el cliente continúa después de un error, puede ejecutar los CREATE posteriores: configurarlo para detenerse ante errores. Los procedimientos que pudiera haber dejado un intento de v1 no se eliminan automáticamente.

## Rollback

Ejecutar completo `02-down-empty-mysql51.sql` en la misma conexión y con el esquema sin actividad concurrente. Exige las siete tablas InnoDB con marca de propiedad SCRUM-450, vacías y sin referencias externas. `SCRUM450_DOWN_BLOCKED` significa que no se ejecutó ningún DROP. No elimina jobs/artefactos previos, no deshabilita claves foráneas y no borra datos para hacer posible el rollback. Solo este archivo usa variables de sesión: desde MySql.Data/.NET requiere `Allow User Variables=true`.

## Trazabilidad

Antecedentes: [despliegue y rollback](../06-Observabilidad.md), [pruebas originales](../05-Pruebas.md) y [evidencia v1](../Evidencias/implementation-validation.json), conservada sin reescribir. El commit `515d7b5cbdca01f294129af28769c317b0bf2bf4` contiene la versión anterior con procedimientos.

La revisión arquitectónica anterior y sus hashes corresponden a v1; requieren nueva revisión antes de publicar esta corrección. La evidencia v2 se conserva como historia de la alternativa con PREPARE para el alta. Resultados de la simplificación en `../Evidencias/sql-v3-validation.json`. No se modifican APIs ni contratos HTTP; ERR-01 a ERR-08 no aplica al alcance de esta corrección SQL.
