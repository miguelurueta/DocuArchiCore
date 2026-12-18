# SCRUM-431: base contractual de contexto documental

Implementado un único POST /api/GestionCorrespondencia/solicitudes/contexto-documental para la tool prevista get_solicitud_document_context. Resuelve Radicación, Workflow o Gestión de respuestas; idRespuestaRadicado es opcional y no reemplaza los otros orígenes.

Autoriza contexto, gabinete y cada documento antes de emitir metadata y conteos. Reutiliza listado legacy, identidad storage-identity-v1 y AgentContextEnvelope. Devuelve partial por preparación aún no integrada o empty tras inventario completo sin autorizados; nunca ready. No lee OCR/originales ni modifica documentos/estados.

132 pruebas aprobadas y E2E real de 11 intercambios sobre datos existentes. [Resultados actuales](Evidencias/Continuacion-Final/resultado.json). Publicación y cierre del flujo aún pendientes.
