# Traspaso a SCRUM-492..495

Revisar [firmas reales](04-Funciones.md), [casos](02-Modelo-De-Requerimientos.md), [contratos](05-Contratos-Api.md) y snapshots vigentes del cambio antes de adoptar. Fuentes nuevas: Models/Models/Radicacion/ResolucionDocumental, Repository/Repositorio/Radicador/ResolucionDocumental, Services/Service/Radicacion/ResolucionDocumental. No depender del repositorio concreto del alta.

Usar ResolverTablaPlantillaRadicacionAsync para tabla explícita/sugerencias; ResolverIdentidadDocumentoRadicacionAsync para documentos existentes; ResolverPlantillaOperativaRadicacionAsync para selección/revalidación por dirección conocida internamente. Conservar plantilla histórica inactiva y rechazar referencias contradictorias; no sustituir por la predeterminada ni reparar datos. Las sugerencias no requieren resolver el índice por cada fila.

Obtener alias/actor del contexto autenticado. Aportar la misma conexión/transacción cuando el caso la posea, con ID esperado en revalidación operativa. El servicio no confirma ni revierte recursos del llamador. Bloqueo sólo bajo transacción; cancellationToken no interrumpe dependencias heredadas sin soporte. MySQL es el proveedor ejecutado; no asumir evidencia sobre otros.

Normas explícitas para cada traspaso a DocuArchi.Api, MiApp.Models, MiApp.Repository, MiApp.Services o MiApp.DTOs: [AGENTS](../../../../../AGENTS.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No se heredan automáticamente en repos hermanos. Métodos nuevos/modificados requieren nombre español descriptivo, Async, XML real y revisión semántica por miembro/hash, con excepciones de compatibilidad justificadas; no renombrado histórico general.

Antes de cambiar APIs, identificar contrato, consumidores y pérdida de causa. Conservar Code/UserMessage/message/HTTP existentes, separar diagnóstico seguro y correlación. Inspeccionar código y ejecutar HTTP serializado, propagación de causa, sanitización, correlación y Production; registrar evidencia por ERR en architecture-review.json.apiErrorReview. prompt-review/build no certifican comportamiento. Adjuntar rutas de evidencia y SHA exactos del snapshot revisado. El host controlado de SCRUM-491 no reemplaza estas pruebas del consumidor.

Cada adopción conserva carpeta propia por SCRUM, enlaza ésta y SCRUM-496, y valida DOC local con símbolos/diagramas/casos/firmas vigentes antes de publicar; sin añadir jobs documentales a CI.
