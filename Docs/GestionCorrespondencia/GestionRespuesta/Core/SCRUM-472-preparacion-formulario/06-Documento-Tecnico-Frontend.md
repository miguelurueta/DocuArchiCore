# Integración frontend — corte posterior 11A

Consumir la ruta y DTO de [05-Contratos-Api.md](05-Contratos-Api.md) al abrir el formulario con respuesta/tarea reales. Cancelar o descartar consultas antiguas al cambiar de contexto. No reconstruir el DTO desde modelos C# ni sustituir el servicio legacy de estructura sin su regresión correspondiente.

Mostrar datos, carga, error recuperable y bloqueos funcionales de forma diferenciada. Representar cada casilla exactamente según política; sin defaults locales que concedan permiso. Principal visible y solo lectura; copias separadas no lo reemplazan. Corrección solo mediante gestión externa ya existente y autorizada, seguida de recarga. No inventar un enlace si no existe la pantalla autorizada.

Mostrar aprobación aunque no haya operationId. `requerida:null` y `versionDocumentoVerificada:false` no habilitan aprobación/confirmación. Conservar referencia para integración futura, sin usarla como autoridad. Confirmar permanece deshabilitado aun con datos completos; no POST, PDF/firma/expediente/envío ni polling de operaciones inexistentes.

No duplicar adjuntos/cantidad en el modal. Selección de firmante solo de candidatos recibidos; null requiere elección y no autoriza escoger actor/primer elemento/certificado default. Errores funcionales desde UserMessage; diagnóstico técnico no se muestra como mensaje del usuario ni se registran payloads con correo/nombres.

Esta implementación backend no modifica React ni acredita su interacción visual. Reutilizar cliente HTTP/TanStack Query/AppModal/AppCheckbox y pruebas existentes en 11A.
