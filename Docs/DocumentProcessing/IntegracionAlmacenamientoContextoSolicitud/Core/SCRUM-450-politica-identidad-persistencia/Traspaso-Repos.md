# SCRUM-450 — Traspaso a repos hermanos

Commits implementados y hashes exactos: Evidencias/implementation-validation.json. Models contiene modelos e invariantes puras; Repository persistencia Dapper/QueryOptions; Services resolución de contexto/política; Api composición scoped. No hay cambios en DTOs públicos ni controllers.

Norma obligatoria: [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). AGENTS del coordinador no se hereda en los repos hermanos: este traspaso incorpora sus obligaciones de conservar causa, sanitizar antes de truncar, correlacionar y probar respuestas HTTP serializadas en Production cuando se creen o modifiquen esas fronteras/productores. Inspeccionar consumidores y compatibilidad; no migrar APIs ajenas.

Esta implementación es interna; apiErrorReview declara not_applicable con motivo verificable. No acredita ERR-01..08 para las APIs futuras de administración/consulta. Fases posteriores deben aportar evidencia por requisito (código, prueba, resultado, comando y SHA256) en carpeta propia del SCRUM.

Consumir los commits revisados y cumplir los gates remotos antes de mergear. No activar OCR productivo al fusionar esta fase. DocuArchi.Api.csproj.user es modificación local ajena excluida de los commits.
