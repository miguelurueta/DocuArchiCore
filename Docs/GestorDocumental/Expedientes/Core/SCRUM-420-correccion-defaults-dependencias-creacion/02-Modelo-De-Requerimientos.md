# Modelo de requerimientos

## Objetivo

Reducir la selección manual sin producir defaults o combinaciones que el POST de creación deba rechazar.

## Actores

- Usuario autenticado con permiso de creación, con alcance global o restringido.
- Cliente frontend del formulario de expediente.
- Backend de gestión documental y base MySQL por tenant.

## Precondiciones

- JWT válido, tenant y usuario resueltos desde claims.
- Permiso de creación vigente.
- Catálogos y relaciones archivísticas existentes en la base del tenant.

## Postcondiciones

- Las consultas exponen únicamente opciones autorizadas y compatibles.
- Un POST exitoso crea expediente, consecutivo, log e índice XML de forma coherente.
- Un rechazo no consume consecutivo ni deja persistencia parcial.

## Reglas

| ID | Requisito verificable |
|---|---|
| RQ-02/03 | Alcance autorizado separado del área principal; principal válida es default sin reemplazo arbitrario |
| RQ-04 | Nueve defaults pertenecen a sus colecciones y son compatibles; sin `idResponsable` |
| RQ-05 | Instrumentos contextualizados sin romper el modo global |
| RQ-06 | Series por instrumento+área autorizada |
| RQ-07 | Subseries por instrumento+serie+alcance; 404 contextual |
| RQ-08 | Ciclos derivados del tipo real TRD/TVD |
| RQ-09/10 | POST como barrera final; creador JWT separado de responsable textual opcional |
| RQ-11 | Autocomplete cerrado a cuatro campos, por prefijo, tenant y alcance |
| RQ-12/13 | E2E real por API, trazabilidad y documentación propietaria/consolidada |

## Flujo

`create-model → áreas → instrumentos → ciclos/series → subseries → POST`; autocomplete es una rama opcional y nunca reemplaza el texto ingresado.

## Criterios de aceptación

Cada opción seleccionada debe pertenecer al alcance efectivo y a la tupla padre; los nueve defaults deben ser `null` o miembros compatibles de sus colecciones; los errores deben conservar `RequestId`.

## Fuera de alcance

No se modifica el esquema, no se corrigen históricos, no se crea una relación de responsable y no se implementa frontend en este cambio backend.
