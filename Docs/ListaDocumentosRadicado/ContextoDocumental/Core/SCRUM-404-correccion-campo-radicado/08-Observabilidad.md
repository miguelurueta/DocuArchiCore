# Observabilidad

Cada log estructurado identifica la fase (`resolve`, `metadata-validation`, `list`), el resultado y el código de error funcional. Un error inesperado se registra internamente con `requestId`, pero la respuesta pública permanece sanitizada.

Los eventos estructurados conservan `requestId`, usuario, resolver, hash corto del radicado, etapa, duración, estado y cantidad de candidatos. El campo canónico puede registrarse como `ENLASE` por no ser dato sensible.

Eventos relevantes:

- inicio y final de resolución;
- rechazo de validación;
- configuración inválida;
- inicio/final del listado;
- rechazo por contexto manipulado;
- fallo inesperado sanitizado.

No deben registrarse el JWT, contraseña, cadena de conexión, SQL completo ni el radicado completo cuando aplique minimización.
