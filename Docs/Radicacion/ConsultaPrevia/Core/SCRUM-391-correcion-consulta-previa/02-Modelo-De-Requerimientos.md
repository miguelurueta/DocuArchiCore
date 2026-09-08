# Modelo de requerimientos

## Objetivo

Completar el preview con referencias especiales válidas y compatibles.

## Actores

Usuario autenticado de Consulta Previa y cliente frontend que prepara el
borrador destino.

## Precondiciones

Token válido, `defaulalias` autorizado, radicado origen existente y plantilla
destino compatible.

## Postcondiciones

Se devuelve un preview; no se modifica el origen ni se crea el destino.

## Reglas

Lista blanca, validación de existencia/estado y omisión segura de `referencia`.

## Flujo

El servicio carga el preview base, obtiene IDs técnicos internos, valida la
referencia y agrega el objeto opcional al campo compatible.

## Criterios

Contrato aditivo, respuestas HTTP existentes, no persistencia y E2E live
aprobado.

## Fuera De Alcance

Nuevos endpoints, parámetros técnicos, pares no listados y escritura de datos.
