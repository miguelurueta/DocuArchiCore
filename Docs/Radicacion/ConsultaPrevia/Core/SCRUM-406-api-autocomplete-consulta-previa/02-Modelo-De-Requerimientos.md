# Modelo De Requerimientos

## Objetivo

Sugerir valores históricos compatibles con los filtros de Query.

## Actores

Cliente autenticado, API de Radicación y base MySQL del tenant.

## Precondiciones

JWT válido, claims `defaulalias` y `usuarioid`, plantilla existente y campo autorizado.

## Postcondiciones

Se retorna `{value,label}` sin modificar datos.

## Reglas De Negocio

El backend resuelve fuente y columna. Límite predeterminado 20 y máximo 50. `contexto` debe ser vacío. Fecha conserva control date.

## Flujo Principal

Cliente → Controller → fachada → servicio autocomplete → catálogo/resolvedor → provider → repository → respuesta.

## Flujos Alternos

Sin resultados retorna 200 vacío. Request/campo/provider inválido retorna 400. Error de datos retorna 500 sanitizado.

## Criterios De Aceptación

Los nueve campos textuales fijos recorren estructura, autocomplete y Query. Remitente usa `r.Remitente_Cor`; destinatario usa `r.Destinatario_Cor`.

## Dependencias

`IDapperCrudEngine`, `QueryOptions`, catálogo v1 y metadata de plantilla.

## Fuera De Alcance

Autocomplete para `fechaRadicacion`, cambios al endpoint legacy y envío de identificadores físicos desde frontend.
