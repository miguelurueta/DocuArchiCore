# Estados de respuesta

Convención: `[CODE]` identifica una respuesta producida por código; `[EXTERNAL]` corresponde al middleware/cliente; `[CONCEPT]` representa una decisión.

Solicitud -> autenticación -> autorización -> alcance -> consulta -> composición -> 200.

Transiciones terminales: autenticación rechazada 401; permiso/alcance rechazado 403; entrada inválida 400; error de catálogo o infraestructura 500. Catálogo sin filas permanece en 200 con lista vacía.

[EXTERNAL] Solicitud
  -> [CONCEPT] JWT válido?
     NO -> [CODE] 401 Unauthorized
     SÍ -> [CONCEPT] entrada válida?
       NO -> [CODE] 400 Bad Request
       SÍ -> [CONCEPT] permiso y alcance autorizados?
         NO -> [CODE] 403 Forbidden
         SÍ -> [CONCEPT] repositorios completaron?
           NO -> [CODE] 500 Internal Server Error
           SÍ -> [CODE] 200 OK + AppResponses<T>
