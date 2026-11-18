# Contratos API — SCRUM-493

Base existente: `/api/radicacion/consulta-previa`. Se conservan verbos/rutas y serialización PascalCase de DTOs dentro de AppResponses; el envelope sigue success/message/data/errors/meta. No se modifica la política JSON global.

| POST | Entrada existente | Salida existente |
|---|---|---|
| `/anexar-expediente` | ConsultaPreviaRadicadoAnexarExpedienteRequestDto | ConsultaPreviaRadicadoAnexarExpedienteResponseDto |
| `/relacionar` | ConsultaPreviaRadicadoRelacionRequestDto | ConsultaPreviaRadicadoRelacionResponseDto |

RadicadoOrigen conserva límite 60; destino real se valida hasta 120, capacidad del resolvedor. Confirmar=false prepara sin escribir; true solicita persistir. Se mantienen agrega/remplaza, rechazo temporal no soportado y los cuatro tipos de relación. El alias y actor proceden de claims, nunca de nombres físicos enviados por el cliente. Las identidades preparadas adicionales sólo existen en modelos internos.

Anexo conserva Aplicado, RequiereConfirmacion y TotalExpedientesRelacionados. Relación conserva Aplicado, DuplicadoEvitado y TotalRelaciones. Un duplicado de agrega devuelve éxito con Aplicado=false. Remplaza deja un padre del hijo solicitado, preservando otros hijos y familias.

La autorización exige JWT y el permiso específico de acción o edición compatible existente. Se mantienen estados/códigos de validación, autenticación, permisos, ausencia y conflicto; fallos técnicos usan el catálogo previo de relación y 500. Las respuestas automáticas de autenticación/binding anteriores a la acción conservan su contrato propio; no se les atribuye el envelope del controller.

El diagnóstico se añade en meta.Metadata: Stage, Operation, TechnicalCode y TechnicalDetail. Code/UserMessage siguen siendo el catálogo funcional; message conserva su formato técnico compatible. RequestId se normaliza y correlaciona con logs estructurados; no se publican SQL, rutas, tokens, datos documentales ni Exception.Message. Cause y secundarios no se serializan. Un commit incierto se distingue por etapa y detalle; verificar persistencia antes de reintentar.

[Baseline y comparación compatible](Evidencias/comparacion-preview-antes-despues.json), [matriz HTTP Production controlada](Evidencias/pruebas-http-production-final.json) y [API completa real](Evidencias/e2e-real-propiedad-aprobada.json). Los siete endpoints del archivo están vinculados a DTOs/casos en [02-Modelo-De-Requerimientos.md](02-Modelo-De-Requerimientos.md); las lecturas y copiar-datos permanecen frontera previa.
