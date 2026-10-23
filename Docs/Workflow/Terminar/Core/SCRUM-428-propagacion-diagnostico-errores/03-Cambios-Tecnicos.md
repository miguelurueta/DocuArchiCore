# Cambios técnicos

| Repo | Cambio |
|---|---|
| MiApp.Models | RequestId opcional del comando; diagnóstico y operación/causa tipados; contexto aditivo de selección. |
| MiApp.Repository | Adaptadores conservan Cause del resultado; excepciones controladas por operación; UoW guarda señales seguras de rollback/disposición sobre la excepción principal. |
| MiApp.Services | Evaluador diferencia razones; preparación/servicio las propagan; fábrica filtra detalles y agrega Metadata; correlación/logs; resolución secundaria de conectores no disfraza fallo de consulta como lista vacía. |
| DocuArchi.Api | Reutiliza contexto de correlación, mapping server-only y DI modular. Éxito con alarma también puede incluir diagnóstico aditivo. |
| DocuArchiCore | Pruebas y runners reutilizables, token protegido sólo para fixtures propios, docs y exclusión de ese helper del compilado de la aplicación Core. |

Sin cambio en DapperCrudEngine base, interfaces de lectura/escritura del motor, DTOs públicos, Abstractions o React. No hay SQL/DDL productivo nuevo ni otro mecanismo transaccional. El índice y schema de pruebas se reutilizan de WorkflowTerminationMySqlIntegrationTests; tablas auxiliares sólo viven en el contenedor E2E propio.

Restauración de caracteres deteriorados del catálogo conserva significado/Code/HTTP; el consumidor POST no se localizó y el helper compartido no compara message para clasificar errores. No se afirma compatibilidad de una UI que no existe en este checkout.

La prueba MySQL de concurrencia tenía una incoherencia previa: esperaba WorkflowTransitionConcurrencyException, pero su helper lanzaba InvalidOperationException al perder el estado activo. Se alineó el helper con la semántica de concurrencia del servicio; se conservaron las aserciones sobre una sola transición confirmada.
