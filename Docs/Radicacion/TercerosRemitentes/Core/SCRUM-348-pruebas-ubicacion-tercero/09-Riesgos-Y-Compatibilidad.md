# Riesgos Y Compatibilidad

## Riesgos Cubiertos

- Reintroduccion de controles WebForms o nombres `drowlist` en codigo moderno.
- Exposicion de DTOs legacy hacia frontend.
- Perdida de compatibilidad con `Departemento` como nombre de campo dinamico historico.
- Invencion de IDs cuando un valor historico de pais/departamento/municipio ya no existe en catalogo.
- Registros DI individuales en `Program.cs` fuera del extension method modular.

## Compatibilidad

- El contrato HTTP no cambia.
- `Departemento` se conserva solo como dato legacy mediante `nombreCampoLegacy`.
- La etiqueta publica de UI sigue siendo `Departamento`.
- Frontend puede continuar consumiendo los endpoints documentados en SCRUM-347.

## Riesgos Residuales

- Las pruebas de SCRUM-348 son focales y de contrato; no sustituyen la E2E real de SCRUM-347.
- Los warnings de nulabilidad existentes en satelites permanecen fuera del alcance de este ticket.

## Rollback

Rollback de SCRUM-348 consiste en revertir los tests y documentacion del repo coordinador. No hay migracion de datos ni cambios productivos que revertir en satelites.
