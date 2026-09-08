# Modelo de requerimientos

## Objetivo funcional

Entregar al consumidor las reglas preventivas de tipología configuradas por trámite, sin trasladar lógica legacy al frontend.

Actores: frontend de carga documental, consumidor legado, API autenticada y administrador de configuracion.

Precondiciones: JWT valido con `defaulalias`; contexto e identificadores validos. Postcondicion: respuesta trazable por `requestId`, sin IDs internos.

## Postcondiciones

- V1 conserva exactamente su forma histórica.
- V2 devuelve política, procedencia y lista consolidada.
- Una falla no filtra información técnica.

## Flujo principal

Controller valida identidad; service valida y resuelve contexto; repository consulta reglas parametrizadas; service agrupa y construye AppResponses; controller asigna HTTP.

Reglas:

1. `OBLIGA_LISTA_CHEQUEO=1` exige alguna tipologia por archivo; ausencia/0 significa false.
2. `OBLIGATORIO` exige esa tipologia para el tramite; `UNICO` impide repeticion. Son reglas independientes.
3. RADICACION y WORKFLOW resuelven tramite y direccion. PRODUCCION/TRD/MIGRACION no inventan reglas.
4. Duplicados se agrupan por `Id_Tipo_Doc_Series`; las banderas se consolidan con OR.
5. V1 permanece por defecto y V2 requiere `versionContrato=2`.

Criterios: contrato camelCase, lista ordenada, 200 para lista vacia, 400 por entrada invalida, 500 sanitizado por infraestructura y E2E real positivo.

Fuera de alcance: POST almacenamiento, pipeline/validadores transaccionales y completitud al terminar Workflow.
