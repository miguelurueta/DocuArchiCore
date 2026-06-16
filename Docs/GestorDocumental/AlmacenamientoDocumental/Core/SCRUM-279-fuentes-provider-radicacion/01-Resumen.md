# SCRUM-279 - Fuentes provider RADICACION

## Objetivo

SCRUM-279 crea la capa interna de fuentes para el futuro `RadicacionCabinetIndexProvider`.

La responsabilidad de esta capa es resolver TRD heredable sin acoplar el provider a SQL, tablas dinamicas ni codigo legacy.

## Alcance implementado

- Fuente por expediente desde `expediente_archivo`.
- Fuente por documento origen desde gabinete dinamico validado por metadata.
- Servicio de precedencia RADICACION.
- Registro DI modular en `AddStorageEngine`.
- Pruebas focales sin DB real.

## Flujo oficial

```text
CabinetIndexProviderExecutionContext
  -> RadicacionCabinetIndexSourceService
     -> expediente relacionado
        -> RadicacionExpedienteValueRepository
     -> si no hay expediente Found:
        -> documento origen
        -> RadicacionDocumentoOrigenIndexRepository
     -> si no hay fuente:
        -> NotFound con fallback posterior a seed frontend
```

## Regla critica

`ID_TIPODOCUMENTO` y `TIPODOCUMENTO` siguen siendo propiedad del frontend.

Las fuentes RADICACION pueden detectar esos campos en documento origen para diagnostico, pero no los retornan como autoridad ni los usan para sobrescribir el contrato seed.

## Evidencia legacy usada

- `Gestion/ClassGaExpediente.vb`: lee TRD desde `expediente_archivo`.
- Tabla confirmada: `expediente_archivo`.
- Columnas confirmadas para expediente:
  - `ID_EXPEDIENTE`
  - `CODIGO_AREA_TRD`
  - `NOMBRE_AREA_TRD`
  - `CODIGO_SERIE_TRD`
  - `NOMBRE_SERIE_TRD`
  - `CODIGO_SUB_SERIE_TRD`
  - `NOMBRE_SUBSERIE_TRD`

