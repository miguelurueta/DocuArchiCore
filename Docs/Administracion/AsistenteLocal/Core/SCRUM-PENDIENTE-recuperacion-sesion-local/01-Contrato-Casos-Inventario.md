# Contrato, casos e inventario afectados

## POST /local/session

Consumidor: inicialización inline de `Tools/administracion-local/asistente.html`; `plantillas.js` espera su promesa antes de validar. Transporte: HttpListener en loopback; Host y Origin deben coincidir exactamente con `Estado.authority` y `Estado.origin`. Toda petición POST exige Origin, incluso recuperación. JSON UTF-8 máximo 64 KiB y claves únicas; no se aceptan campos desconocidos.

| Modalidad | Cuerpo exacto | Autorización | Resultado |
|---|---|---|---|
| Inicio | `{ "secretoInicio": "secreto del iniciador" }` | Secreto de un uso, máximo 120 segundos | Crea sesión y CSRF; invalida secreto |
| Recuperación | `{ "reanudar": true }` | Cookie vigente de esa instancia y Host/Origin exactos | Devuelve mismo CSRF; conserva identificador; renueva inactividad 30 minutos |

Ambas devuelven 200 con `success:true`, `message:"Operacion completada."`, `data:{csrfToken,expiresInSeconds:1800}`, `errors:[]` y `meta.RequestId/Metadata`. Cabecera `X-Request-Id` coincide. `Set-Cookie: asistente_local_<puerto>=<opaco>; Path=/; HttpOnly; SameSite=Strict; Max-Age=1800`. Sin persistencia de servidor ni migración desde cookies antiguas. El secreto/cookie/CSRF no se registran en logs.

Recuperación no exige CSRF porque lo obtiene; exige cookie y origen. Las demás operaciones POST conservan `X-CSRF-Token`. No hay CORS habilitado ni acceso remoto. La UI guarda CSRF solo en memoria, elimina el fragmento del historial y espera `inicioSesionLocal` antes de validar. No se guarda autenticación en localStorage/sessionStorage.

| Condición | HTTP | errors[0].Code | Diagnóstico técnico seguro |
|---|---|---|---|
| Cookie ausente, desconocida o vencida; replay del secreto | 401 | ADMIN_ASSISTANT_SESSION_REQUIRED | LOCAL_SESSION_INVALID |
| Origin incorrecto/ausente, Host inválido, CSRF inválido en operación protegida | 403 | ADMIN_ASSISTANT_ACCESS_DENIED | LOCAL_ORIGIN_OR_CSRF_DENIED |
| Mezcla de modalidades; reanudar falso/no booleano; campos extra | 400 | ADMIN_ASSISTANT_INVALID_REQUEST | REQUEST_VALIDATION_FAILED |
| Tipo de contenido distinto | 415 | ADMIN_ASSISTANT_CONTENT_TYPE_REQUIRED | REQUEST_CONTENT_TYPE |
| Cuerpo excesivo | 413 | ADMIN_ASSISTANT_BODY_TOO_LARGE | REQUEST_BODY_LIMIT |

Errores conservan `success:false,data:null,message` funcional y `errors[].Code/UserMessage`; `meta.Metadata` identifica Stage/Operation y causa controlada. Causas desconocidas dejan TechnicalCode/TechnicalDetail nulos. Se reutiliza Diagnostico.ps1; no se publican mensajes crudos de excepción. Estado, códigos y mensajes existentes no se redefinen. La ampliación agrega una modalidad al contrato de sesión y cambia deliberadamente el nombre interno de cookie; los consumidores leen Set-Cookie y no fijan su nombre.

## Casos de uso

| Caso | Actor y precondición | Principal | Alternativa/error | Resultado y símbolos |
|---|---|---|---|---|
| UC-01 Inicio | Operador con proceso activo y enlace nuevo | Abre fragmento; bootstrap; retira fragmento; carga conexiones | Secreto usado/vencido: 401 | Sesión lista mediante `inicioSesionLocal` y `Resolver-PeticionAsistente` |
| UC-02 F5 | Operador con cookie y sesión vigentes | Recarga sin fragmento; POST reanudar; espera; valida/descarga | Inicio pendiente: espera promesa; sin sesión: explica reinicio | Mismo CSRF y cookie mediante `Obtener-SesionAsistente` y `validarEditor` |
| UC-03 Dos instancias | Operador en dos puertos distintos | Inicia ambas; recarga cada ventana | Cookie/CSRF ajenos: 401/403; Origin de otra instancia: 403 | Cookies independientes mediante `Obtener-NombreCookieSesionAsistente` |
| UC-04 Vencimiento | Sesión vencida, cookie borrada o servidor reiniciado | Intento de recuperación rechazado | No crea sesión anónima ni reutiliza secreto consumido | UI solicita iniciar nuevamente; no autoriza validación |

## Inventario incremental

Repo de todas las filas: DocuArchiCore. No hay clases/interfaces, DTOs C# ni cambios de firmas públicas C#. Objetos PS se validan mediante diccionarios y comprobaciones explícitas; no inferir campos obligatorios por tipos.

| Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|
| Función PS nueva | Tools/administracion-local/src/ServidorLocal.ps1 | No aplica | Obtener-NombreCookieSesionAsistente | Estado: sin tipo declarado | string inferido | Deriva nombre desde Uri(Estado.origin).Port |
| Función PS modificada | Tools/administracion-local/src/ServidorLocal.ps1 | No aplica | Obtener-SesionAsistente | Estado, Peticion: sin tipo declarado | diccionario de sesión inferido | Lee cookie por puerto, comprueba pertenencia/vencimiento y renueva; depende del helper y Lanzar-FalloAsistente |
| Función PS modificada | Tools/administracion-local/src/ServidorLocal.ps1 | No aplica | Resolver-PeticionAsistente | Estado, Contexto: sin tipo declarado | Sin valor de éxito; escribe respuesta HTTP | Valida origen/host; inicio o recuperación; serializa y registra; depende de Leer-CuerpoAsistente, Comprobar-ClavesAsistente, Comparar-SecretoAsistente, Obtener-SesionAsistente y Diagnostico |
| Inicializador async JS modificado | Tools/administracion-local/asistente.html | No aplica | inicioSesionLocal (const, IIFE anónima) | Ninguno | Promise resuelta tras éxito o captura del error | Bootstrap o recuperación y carga de conexiones mediante solicitar; asigna csrf/sesionLista/errorSesionLocal |
| Función async JS modificada | Tools/administracion-local/plantillas.js | No aplica | validarEditor | Ninguno | Promise de validación o rechazo Error | Espera inicioSesionLocal, comprueba sesionLista, usa solicitar y mostrarDefinicion |
| Estado JS nuevo | Tools/administracion-local/asistente.html | No aplica | errorSesionLocal | No aplica | string | Mensaje de inicio fallido, compartido con validarEditor; no contiene datos de conexión |

Contexto inspeccionado: Diagnostico.ps1, solicitar/actualizarControles y consumidores de validarEditor; iniciador y pruebas previas. Fuera del alcance: implementación interna de SQL/RBAC no modificada, repos hermanos, C#, CI, validación funcional completa de DB y restauración del formulario. El inventario es revisión incremental manual PS/JS; no certificación Roslyn DOC v1.
