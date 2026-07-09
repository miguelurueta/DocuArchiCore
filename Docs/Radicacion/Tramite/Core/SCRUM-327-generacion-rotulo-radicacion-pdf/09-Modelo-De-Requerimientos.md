# Modelo de requerimientos

## Requisitos funcionales

| Id | Requisito | Estado |
| --- | --- | --- |
| RF-01 | Exponer `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf`. | Implementado |
| RF-02 | Proteger el endpoint con autenticacion Bearer. | Implementado |
| RF-03 | Validar claims `defaulalias` y `usuarioid`. | Implementado |
| RF-04 | Resolver usuario radicador desde el usuario autenticado. | Implementado |
| RF-05 | Consultar radicado real por `idEstadoRadicado` y usuario radicador. | Implementado |
| RF-06 | Resolver tabla dinamica desde `system_plantilla_radicado`. | Implementado |
| RF-07 | Consultar campos configurados en `plantilla_impresion_radicacion`. | Implementado |
| RF-08 | Generar PDF en memoria y retornarlo como archivo. | Implementado |
| RF-09 | Permitir consumo frontend como `Blob` para Print.js. | Implementado |

## Requisitos no funcionales

| Id | Requisito | Estado |
| --- | --- | --- |
| RNF-01 | Controller delgado, sin logica de negocio. | Implementado |
| RNF-02 | Servicio de aplicacion para orquestacion. | Implementado |
| RNF-03 | Repositorio Dapper con parametros y validacion de identificadores dinamicos. | Implementado |
| RNF-04 | No usar `Session`. | Implementado |
| RNF-05 | No retornar SQL ni detalles internos en errores funcionales. | Implementado |
| RNF-06 | Prueba E2E real con credenciales y DB del contexto existente. | Implementado |
| RNF-07 | Prueba de concurrencia real read-only. | Implementado |

## Reglas tecnicas aplicadas

Este cambio sigue las reglas de `openspec/context/OPSXJ_BACKEND_RULES.md`: separacion por repositorio, controller delgado, DI en extension method, DTOs en `MiApp.DTOs`, modelos en `MiApp.Models`, servicios en `MiApp.Services` y repositorios en `MiApp.Repository`.

