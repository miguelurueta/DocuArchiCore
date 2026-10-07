# SCRUM-412: API de subseries

## Objetivo

Se incorpora el catálogo jerárquico de subseries para creación y edición de expedientes. La fuente canónica es un endpoint autenticado dependiente de instrumento y serie; create-model y edit-model no transportan esta colección.

Además, la edición recupera idResponsable únicamente cuando la identificación persistida corresponde de forma unívoca a un responsable activo. Ciclos y retención aplican la misma visibilidad del instrumento que series.

## Repos y endpoint

Repos impactados: DocuArchi.Api, MiApp.DTOs, MiApp.Repository, MiApp.Services y DocuArchiCore. Endpoint nuevo: GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries.
