# Modelo De Requerimientos

## Objetivo

El backend debe validar campos obligatorios efectivos usando visibilidad de metadata. Un campo con `Visible_Campo != 1` no debe bloquear creacion ni actualizacion aunque `Obligatorio_Campo == 1`.

## Actores

- Usuario autenticado que registra terceros.
- Usuario autenticado que actualiza terceros.
- Frontend moderno de terceros/remitentes.
- Backend `DocuArchi.Api`.
- Servicio `TercerosPlantillaValidacionService`.

## Precondiciones

- El usuario tiene JWT valido.
- El controller aplica los claims existentes de adicionar o editar tercero.
- Existe `idScript` activo con plantilla de validacion.
- La metadata contiene `Visible_Campo_pqr` y `Obligatorio_Campo`.

## Postcondiciones

- Si falta un campo visible obligatorio, la operacion retorna error funcional.
- Si falta un campo obligatorio oculto, la operacion puede continuar.
- La metadata temporal de E2E queda restaurada.
- No se agregan campos ocultos omitidos al payload persistido.

## Reglas

- Obligatorio efectivo: `Visible_Campo == 1 && Obligatorio_Campo == 1 && !primaryKey`.
- Campo fuera de metadata sigue bloqueado por whitelist.
- Primary key no se exige ni se modifica.
- No se relajan permisos JWT ni claims.

## Flujo

1. Frontend envia `idScript` y `campos`.
2. Controller valida autorizacion y delega al service.
3. Service carga metadata de plantilla.
4. Service evalua obligatorios efectivos.
5. Service retorna error funcional o invoca repository.
6. Repository persiste usando tabla dinamica validada.

## Escenarios

| Id | Escenario | Resultado esperado |
|---|---|---|
| RQ-349-01 | Crear tercero sin enviar campo obligatorio no visible | No retorna `TERCEROS_CREAR_REQUIRED_FIELD` |
| RQ-349-02 | Actualizar tercero sin enviar campo obligatorio no visible | No retorna `TERCEROS_EDITAR_REQUIRED_FIELD` |
| RQ-349-03 | Crear tercero sin enviar campo visible obligatorio | Retorna `TERCEROS_CREAR_REQUIRED_FIELD` y no persiste |
| RQ-349-04 | Actualizar tercero sin enviar campo visible obligatorio | Retorna `TERCEROS_EDITAR_REQUIRED_FIELD` y no persiste |
| RQ-349-05 | Campo no visible ausente | No se agrega artificialmente al payload persistido |
| RQ-349-06 | Campo fuera de metadata | Sigue bloqueado por whitelist existente |
| RQ-349-07 | Primary key | No se exige como obligatoria ni se acepta como modificable |

## Criterios

- Crear sin campo obligatorio oculto retorna 200 cuando los demas datos son validos.
- Actualizar sin campo obligatorio oculto retorna 200 cuando los demas datos son validos.
- Crear sin campo visible obligatorio retorna 400.
- Actualizar sin campo visible obligatorio retorna 400.
- E2E real valida ambos estados de metadata y restaura cambios.

## Fuera De Alcance

- No se agregan endpoints.
- No se cambian DTOs.
- No se cambia Swagger/OpenAPI.
- No se cambia autorizacion JWT/claims.
- No se cambia query de metadata.
- No se cambia frontend.
