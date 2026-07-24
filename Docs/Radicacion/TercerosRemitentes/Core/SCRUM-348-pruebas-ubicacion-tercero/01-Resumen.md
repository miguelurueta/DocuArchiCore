# SCRUM-348 - Pruebas ubicacion tercero

## Objetivo

Blindar con pruebas la ubicacion condicional de terceros/remitentes implementada en SCRUM-347.

## Alcance

- Agregar pruebas de contrato para DTOs y endpoints de ubicacion.
- Agregar guardas de deuda tecnica legacy sobre codigo productivo moderno.
- Ampliar pruebas del service para validaciones, metadata incompleta y modo editar con valores historicos.
- Verificar que DI permanece modular y que `Program.cs` no registra dependencias individuales del modulo.

## Relacion Con SCRUM-347

La arquitectura funcional vigente esta documentada en:

`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-347-ubicacion-condicional-tercero/`

SCRUM-348 no cambia el contrato HTTP ni agrega endpoints. Su entrega fortalece evidencia automatizada sobre lo ya implementado.

## Repos Impactados

| Repo | Impacto | Motivo |
|---|---|---|
| DocuArchiCore | tests/documentacion/OpenSpec | Pruebas focales y evidencia coordinadora |
| DocuArchi.Api | traceability_only | Controller bajo prueba, sin diff funcional |
| MiApp.DTOs | traceability_only | DTOs bajo prueba, sin diff funcional |
| MiApp.Services | traceability_only | Service bajo prueba, sin diff funcional |
| MiApp.Repository | traceability_only | Repository bajo prueba, sin diff funcional |
