# SCRUM-491 — Instrucciones de implementación en repos hermanos

Aplicar explícitamente a MiApp.Models, MiApp.Repository, MiApp.Services y DocuArchi.Api las instrucciones del [AGENTS del coordinador](../../../../../AGENTS.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). No se heredan automáticamente en esos repositorios.

Destinos aprobados por el diseño: Models/Models/Radicacion/ResolucionDocumental, Repository/Repositorio/Radicador/ResolucionDocumental, Services/Service/Radicacion/ResolucionDocumental y la extensión modular ConsultaPreviaRadicadoServiceCollectionExtensions de API. Son contratos y lecturas internos, sin endpoint ni DTO público nuevo. API usa el worktree registrado en implementation-checkouts.json para preservar configuración local.

Métodos nuevos/modificados, privados/públicos, interfaces y constructores: nombre descriptivo en español, conservar Async, XML útil de propósito, cada parámetro y retorno real. Excepciones de nombre solo por miembro/contrato justificado; no renombrado general histórico. Se requiere inventario y revisión semántica con sourceHash vigente antes de publicación.

Reutilizar selector de SCRUM-496, Dapper/QueryOptions y DatabaseOperationDiagnostics. Respetar conexión/transacción y bloqueos existentes; no abrir, cerrar, confirmar o revertir recursos ajenos. Registrar limitación de cancelación de las lecturas heredadas sin token. No modificar Q01/Q04 incidentalmente ni reparar datos históricos.

Al tocar proyección de errores: inspeccionar consumidores/serialización/status, conservar contrato público, separar código/mensaje y diagnóstico controlado, sanitizar antes de limitar y correlacionar logs. Conservar causa primaria/secundaria, también en resultados fallidos sin excepción. Prohibir secretos, contenido documental, SQL, rutas y excepciones crudas en respuesta/logs. Exigir pruebas HTTP serializadas en Production y evidencia por ERR-01..08 aplicable en architecture-review.json.apiErrorReview; un build o prompt-review no certifica cumplimiento.

Mantener documentación y evidencias propias de SCRUM-491, enlazadas a antecedentes. Ejecutar DOC local contra símbolos/firmas/inventario/casos reales antes de publicar; no añadir jobs CI. La implementación y los commits aún pendientes no se presentan como revisados o aceptados por este traspaso.
