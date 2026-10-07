# Modelo de requerimientos

## Objetivo y actores

El objetivo es permitir que un actor frontend autenticado descubra subseries válidas sin inferir relaciones ni autoridad.

## Precondiciones y postcondiciones

Precondiciones: JWT válido, IDs positivos y contexto tenant resoluble. Postcondiciones: no se modifican datos y la respuesta contiene solo filas de una relación visible.

## Reglas y flujo

- RQ-01/RQ-02: exponer y validar GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries.
- RQ-03/RQ-07: resolver alias, usuario, organigrama y áreas autorizadas en backend.
- RQ-04: devolver seis campos estables, con seleccionable derivado del estado interno y público.
- RQ-05: conservar el responsable de edición por identificación activa y única.
- RQ-06: proteger ciclos y retención con visibilidad de instrumento.
- RQ-08: mantener responsables como búsqueda tenant-wide bajo demanda.
- RQ-09/RQ-10: documentar, probar y no confundir IDs semánticamente distintos.

Flujo: selección de instrumento, consulta de series, selección de serie y consulta de subseries.

## Criterios de aceptación

Contrato exacto, filtros parametrizados, alcance de área, errores sanitizados, build y pruebas focales exitosas.

## Fuera de alcance

Crear tablas, migrar datos, modificar MiApp.Models o entregar una UI.
