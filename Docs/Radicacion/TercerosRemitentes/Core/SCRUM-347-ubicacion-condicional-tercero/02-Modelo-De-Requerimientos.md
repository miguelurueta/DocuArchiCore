# Modelo De Requerimientos

## Objetivo

Soportar ubicacion condicional en formularios de terceros/remitentes cuando `Habilita_Ubicacion = 1`.

## Actores

- Usuario autenticado con permisos de terceros.
- Frontend de radicacion.
- Backend `PlantillaRadicado/terceros`.
- Base de datos legacy de plantillas y catalogos.

## Precondiciones

- JWT valido.
- Claim `defaulalias`.
- `idScript > 0`.
- Plantilla de validacion activa.

## Postcondiciones

- Si ubicacion esta deshabilitada, no se entregan opciones.
- Si ubicacion esta habilitada, se entregan campos canonicos y opciones disponibles.

## Reglas

- Backend decide el gate con `Habilita_Ubicacion`.
- Frontend no hardcodea nombres legacy.
- Persistencia conserva `nombreCampoLegacy`.
- No se introducen controles WebForms ni contratos `drowlist`.

## Flujo

1. Frontend solicita formulario.
2. Backend resuelve metadata de plantilla.
3. Backend consulta gate de ubicacion.
4. Backend retorna metadata deshabilitada o campos/opciones iniciales.
5. Frontend consulta cascadas segun seleccion.

## Criterios

- `ubicacion.habilitada=false` cuando no aplica.
- `pais`, `departamento`, `municipio` disponibles como canonicos cuando aplica.
- Catalogos responden con `AppResponses<List<TerceroCampoOpcionDto>>`.
- Pruebas focales pasan.

## Fuera De Alcance

- Migrar datos legacy de texto a ID.
- Cambiar schema de base de datos.
- Implementar frontend.
- Ejecutar E2E sin entorno real.
