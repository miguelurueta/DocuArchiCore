# Modelo De Requerimientos

## Objetivo Funcional

Consultar el total de radicados pendientes del usuario autenticado sin cargar la tabla de pendientes.

## Actores

- Usuario autenticado de gestion.
- Frontend `src/modules/radicacion`.
- API Radicacion.
- Base de datos de radicacion.

## Precondiciones

- JWT valido.
- Claims `defaulalias` y `usuarioid` disponibles.
- Usuario de gestion relacionado con usuario radicador.
- Plantilla default de radicacion resoluble.

## Postcondiciones

- Se retorna un total entero no negativo.
- No se modifica ningun estado de radicado.
- No se crean workflows.
- No se cargan filas completas.

## Reglas De Negocio

- `estado = 1` cuenta como pendiente.
- `estado = 0` es activo/asignado y no cuenta como pendiente.
- Total cero es respuesta exitosa.
- Frontend debe usar este endpoint solo para badge/indicador, no para activar Documentos.

## Casos De Uso

| Caso | Resultado |
|---|---|
| Usuario con pendientes | `success=true`, `TotalPendientes > 0` |
| Usuario sin pendientes | `success=true`, `TotalPendientes = 0` |
| Claim faltante/invalido | `BadRequest` controlado |
| Usuario sin radicador relacionado | Error funcional controlado |
| Plantilla default inexistente | Error funcional controlado |
| Error repository | Error sanitizado con `requestId` |

## Restricciones

- No consumir ASMX.
- No usar Session legacy.
- No aceptar ids por query/body.
- No usar SQL concatenado con datos dinamicos.
- No exponer SQL, tokens, passwords, connection strings ni stack traces.

## Criterios De Aceptacion

- Existe `GET /api/radicacion/pendientes/contador`.
- Retorna `AppResponses<RadicacionPendientesContadorDto>`.
- Cuenta solo `estado = 1`.
- Usa conteo directo en BD.
- Tests focales y E2E real pasan.
