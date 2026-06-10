# PROMPT-02 - Repositorios y fuentes RADICACION

## Rol

Actua como ingeniero senior .NET. Implementa puertos/repositorios pequeños y testeables para obtener datos de radicacion, expediente y documento origen.

## Contexto

El provider RADICACION necesita completar indices de gabinete sin acoplarse a SQL dinamico dentro del provider. En legacy, el flujo usa:

- relacion expediente -> gabinete;
- relacion plantilla -> gabinete;
- lectura de campos TRD desde la tabla dinamica del gabinete del documento origen.

## Tarea

Crear interfaces y adaptadores concretos, siguiendo patrones existentes del repositorio, para:

1. Resolver expediente relacionado de una radicacion/documento.
2. Obtener TRD heredable desde expediente:
   - `IdArea`
   - `IdSerie`
   - `IdSubSerie`
   - `NombreArea`
   - `NombreSerie`
   - `NombreSubSerie`
3. Obtener TRD heredable desde documento/radicado origen cuando no exista expediente:
   - consultar por gabinete origen e id documento/id imagen.
   - no retornar como autoridad final `IdTipoDocumento` ni `TipoDocumento`; esos campos pueden leerse para auditoria, pero no deben prevalecer.
4. Resolver gabinete/plantilla si el contexto de radicacion lo requiere.
5. Obtener estructura del gabinete con el provider existente de metadata, evitando duplicar lectura de `DETALLE_GABIENETE`.

## Nombres sugeridos

Usa nombres equivalentes si el repositorio ya tiene convenciones mejores:

- `IRadicacionCabinetIndexSourceRepository`
- `IRadicacionExpedienteIndexRepository`
- `IRadicacionDocumentoOrigenIndexRepository`
- `RadicacionTrdSource`
- `RadicacionCabinetIndexSourceResult`

## Reglas de prioridad que deben quedar modeladas

```text
Fuente 1: expediente relacionado.
Fuente 2: documento/radicado origen, solo si no hay expediente.
Fuente 3: seed frontend, solo para completar faltantes permitidos.
Tipo documental: siempre frontend.
```

## Restricciones

- No implementar logica de merge final en repositorios.
- No insertar ni actualizar gabinete.
- No usar SQL string concatenado si existe infraestructura parametrizada en el repo.
- Si una tabla dinamica exige nombre de gabinete, validar el nombre usando metadata/configuracion existente antes de componer consulta.

## Criterios de aceptacion

- El provider puede pedir datos sin conocer SQL ni tablas legacy.
- Existen resultados diferenciando `Found`, `NotFound`, `Warnings` y errores tecnicos.
- Los repositorios no pisan tipo documental del frontend.

