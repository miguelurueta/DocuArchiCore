# Observabilidad

Los eventos registran requestId, usuarioId, alias, fuente, etapa, duración, estado y código de error. Los valores del radicado se reducen o hashean en la evidencia automática.

Cada log identifica la fase (`validation`, `resolution`, `repository` o `response`) y el errorCode cuando aplica.

Está prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible. Los errores públicos usan códigos estables y UserMessage; no exponen `ex.Message`.

Señales operativas: aumento de 404 indica contexto inexistente; 409 indica ambigüedad o mismatch; configuración inválida requiere revisar gabinete/campo; lista 200 vacía es funcionalmente válida para la API existente, pero no satisface la fixture de aprobación E2E de SCRUM-392.
