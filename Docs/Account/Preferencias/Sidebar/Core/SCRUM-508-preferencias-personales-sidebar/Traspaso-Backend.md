# Traspaso de implementación — SCRUM-508

Repositorios: MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services y DocuArchi.Api. Worktrees dedicados bajo `.tmp/scrum508-workspace/` en el coordinador; checkouts primarios conservados.

Aplicar explícitamente [LEG-01 a LEG-08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01 a ERR-08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01 a DOC-08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Son instrucciones transportadas para este encargo; AGENTS del coordinador no se hereda implícitamente.

Métodos productivos nuevos/modificados, privados, interfaces y constructores: nombres españoles descriptivos, Async y XML útil con parámetros/retorno reales. Los overrides Read/Write del convertidor mantienen nombres impuestos por System.Text.Json.Serialization.JsonConverter<T>; revisar cada miembro con su hash.

Reutilizar IDbConnectionFactory, IDapperCrudEngine/QueryOptions y operaciones transaccionales exactas existentes. No crear conexiones paralelas ni modificar la infraestructura global para este dominio. Conservar Cause y diagnóstico secundario; no convertir fallos en ausencia ni cero filas en persistencia confirmada.

API nueva: preservar AppResponses y autorización histórica; ejecutar HTTP serializado en Production. Acreditar causa conocida/desconocida, resultado fallido, rollback secundario, sanitización antes de truncar y correlación con logs. Registrar las ocho evidencias ERR y revisión semántica LEG en architecture-review.json del cambio OpenSpec SCRUM-508, con código, prueba, resultado, comando y hashes vigentes de commits satélite revisados. Prompt-review y compilación no sustituyen esa evidencia.

Contrato y decisiones vigentes: cambio OpenSpec SCRUM-508. Evidencias de implementación: esta carpeta. Ninguna prueba autoriza escrituras sobre cuentas operativas. La validación documental es local, sin nuevos trabajos CI.

## Commits revisados

- MiApp.DTOs: `016f8a6716058b293f6e4e4379f1f818f3a4d3ee`.
- MiApp.Models: `cc00ae8b5580b8c8e281e2a51f13b50758519827`.
- MiApp.Repository: `66a44ee498b9eaaafea9172ff0bb450b6e868503`.
- MiApp.Services: `97a38fb3b1c6b6edba12eb582e9041e332ecc30a`.
- DocuArchi.Api: `52d9f508a530a396bedc8e9844a10426a4366f8d`.

La revisión ERR/LEG/DOC se conserva en architecture-review.json y Evidencias de SCRUM-508. Los checkouts de prueba quedan preservados; la orquestación usa checkouts registrados bajo la ruta gestionada de opsxj.
