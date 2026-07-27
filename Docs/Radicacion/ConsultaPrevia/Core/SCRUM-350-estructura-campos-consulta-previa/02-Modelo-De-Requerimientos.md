# Modelo De Requerimientos

## Objetivo Funcional

Permitir que frontend renderice filtros dinamicos de Consulta Previa sin hardcodear campos ni consumir WebForms.

## Actores

- Usuario autenticado de radicacion.
- Frontend React de radicacion.
- API DocuArchi.

## Precondiciones

- JWT valido.
- Claim `defaulalias` disponible para acceso a datos.
- Claim `usuarioid` disponible para trazabilidad.
- Plantilla configurada con metadata de campos.

## Postcondiciones

- Frontend recibe metadata suficiente para renderizar filtros dinamicos.
- No se persiste informacion nueva.
- No se altera configuracion de plantilla ni estado de radicados.
- Errores funcionales quedan catalogados con `requestId`.

## Reglas De Negocio

- `tipo` solo permite `entrante` o `saliente`.
- `idPlantilla` debe ser mayor que cero.
- `nombreCampo` conserva el nombre origen cuando sea necesario para consultas posteriores.
- `nombreCanonico` es el nombre moderno que debe usar frontend.
- La respuesta incluye campos fijos de consulta y campos configurados por plantilla.
- Los campos fijos se identifican con `esFijo=true` y `origen=constante`.
- Los campos provenientes de `detalle_plantilla_radicado` se identifican con `esFijo=false` y `origen=plantilla`.
- Campos y opciones se retornan como arrays vacios cuando no hay elementos.

## Flujo Principal

1. Frontend solicita estructura con `idPlantilla` y `tipo`.
2. Controller valida JWT, `defaulalias`, `usuarioid`, route y query params.
3. Service valida reglas funcionales y normaliza `tipo`.
4. Repository consulta metadata de `detalle_plantilla_radicado` con `DapperCrudEngine` y `QueryOptions`.
5. Service agrega los campos fijos, normaliza nombres legacy, tipos de dato y operadores.
6. API responde `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.

## Flujos Alternos

- `idPlantilla <= 0`: error funcional `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO`.
- `tipo` invalido: error funcional `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO`.
- falta claim requerido: error funcional `CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED`.
- sin campos configurados: error funcional `CONSULTA_PREVIA_ESTRUCTURA_NO_CONFIGURADA`.
- fallo repository: error tecnico sanitizado.

## Criterios De Aceptacion

- Endpoint responde contrato tipado `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.
- `campos` y `opciones` no son null.
- No se exponen controles WebForms ni SQL.
- Repository no recibe tabla, columnas ni order by desde frontend.
- DI queda en extension method modular.
- Build y pruebas focales pasan.
- E2E live queda ejecutada o bloqueada con evidencia tecnica.

## Fuera De Alcance

- Migrar WebForms.
- Implementar busqueda de radicados.
- Persistir nuevas tablas.
- Recibir columnas o SQL desde frontend.
