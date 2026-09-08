# Observabilidad

Toda respuesta incluye `requestId`. No se registran JWT, passwords, connection strings, contenido documental ni SQL. Las excepciones de persistencia se traducen a códigos estables y mensajes sanitizados. La evidencia E2E guarda estado, fecha, conteos y respuestas resumidas sin credenciales.

Cada log estructurado identifica fase (`api`, `service`, `repository`), duración y error funcional. Los logs nunca incluyen secretos ni excepciones crudas en la respuesta.
