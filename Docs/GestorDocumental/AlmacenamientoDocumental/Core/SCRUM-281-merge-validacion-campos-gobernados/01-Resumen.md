# SCRUM-281 - Merge y validacion de campos gobernados

## SCRUM

SCRUM-281

## Modulo

GestorDocumental / AlmacenamientoDocumental / CabinetIndexProviders

## Objetivo

Endurecer el merge de campos efectivos de indexacion para RADICACION, protegiendo los campos de tipo documental que pertenecen al frontend y permitiendo que el provider complete campos TRD heredables cuando tenga fuente.

## Repos impactados

| Repo | Impacto |
|---|---|
| MiApp.Services | Ajuste del merge/validacion de campos efectivos. |
| DocuArchi.Api | Configuracion de ownership RADICACION en `appsettings.json`. |
| DocuArchiCore | Tests, OpenSpec y documentacion. |

## Fuera de alcance

- No se crean controllers.
- No se crean endpoints.
- No se cambia Swagger.
- No se toca persistencia.
- No se crean repositories.
- No se cambia contrato JSON publico.

## Resultado esperado

`StorageContext.StorageEffectiveCamposIndexacion` queda como fuente final de campos, con merge deterministico, errores controlados para entradas invalidas y warnings funcionales ante conflictos no bloqueantes.
