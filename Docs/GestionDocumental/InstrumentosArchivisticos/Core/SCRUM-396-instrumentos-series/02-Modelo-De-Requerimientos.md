# Modelo de requerimientos

## Objetivo

Listar las series reales de un instrumento sin permitir que el cliente defina el alcance organizacional.

## Actores

- Manager autenticado con `GA_MANAGER_GESTION`.
- Usuario restringido autenticado.
- API, servicio de aplicación, policy y repository.

## Precondiciones

Token válido, `idInstrumento` positivo, alias resuelto por backend y base documental disponible. Para restringido debe existir organigrama activo y al menos un área autorizada.

## Postcondiciones

La operación no modifica datos. Retorna todas las series al manager o únicamente las áreas autorizadas al restringido.

## Reglas

- No se recibe `areaId`.
- Área principal más áreas adicionales, intersectadas con el organigrama activo.
- Sin permisos individuales por serie.
- Misma política para TRD y TVD.
- Instrumento invisible responde 404 para evitar enumeración.

## Flujo

Autenticar → validar ID → resolver alcance → validar instrumento → consultar series parametrizadas → mapear contrato → registrar resultado sanitizado.

## Criterios de aceptación

Manager multiárea; restringido sin filtración; TRD/TVD; 400, 401, 403, 404, 200 vacío y 200 con datos; correspondencia exacta API/base.

## Fuera de alcance

CRUD, permisos nuevos, subseries, retención, migraciones de datos productivos, UI y cambios al organigrama.
