# SCRUM-330 - Paridad legacy NUMPAG_CARP en delete

## Bug

El delete StorageEngine moderno bloqueaba eliminaciones con `DELETE_DB_INCONSISTENT_STATE` cuando `disco_detalle.NUMPAG_CARP - paginasLiberadas` quedaba negativo. El caso reportado ocurre con `NUMPAG_CARP = 0` y `Paginas = 861`, lo que producia un 409 aunque legacy permitia eliminar.

## Diferencia legacy vs moderno

- Legacy usa `NUMPAG_CARP` para decidir la carpeta fisica activa durante almacenamiento.
- Legacy no decrementa `NUMPAG_CARP` durante eliminacion.
- Legacy lee `NUMERO_IMAGENES` y solo resta paginas si `NUMERO_IMAGENES > paginasDocumento`.
- El moderno restaba ambos contadores de forma estricta y bloqueaba por negativos.

## Decision

`NUMPAG_CARP` no participa como contador bloqueante de delete. El coordinador de eliminacion no calcula un nuevo valor, no invoca `UpdateDiskFolderPagesAsync` y no falla por `NUMPAG_CARP` insuficiente. En esos casos registra warning operativo estructurado.

## Alcance

- Ajuste interno de `StorageDeleteTransactionCoordinator`.
- Pruebas unitarias de coordinador para el 409 reportado y la regla legacy de `NUMERO_IMAGENES`.
- Documentacion de flujo y diagramas.

## Fuera de alcance

- Cambiar almacenamiento o el calculo de carpeta activa.
- Cambiar endpoints, DTOs o contratos publicos.
- Resolver deudas legacy de delete por `DBT`, modulos no reconocidos o recalculo de indices posteriores.

