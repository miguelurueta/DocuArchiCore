# Consumo y límites

Esta fase entrega backend. No implementa pantallas ni activa funcionalidades React. Las URLs de la API, proxy local, JWT y archivos de publicación no cambian.

Para administrar, cargar la revisión actual y enviarla explícitamente al cambiar política o pausa. Ante409 releer el recurso antes de proponer otro cambio. Repetir un comando con la misma clave y payload conserva la operación; cambiar el significado exige otra clave. Una respuesta202 acredita aceptación durable y permite consultar statusUrl; no acredita que OCR haya terminado.

El permiso administrativo no sustituye `IdUsuarioDa` ni el permiso persistido para leer documentos. Texto invisible devuelve404. `availability` describe extracción y vigencia; `fragments:[]` no prueba que se haya procesado un texto vacío. Revisar también `diagnostics`, especialmente cuando una búsqueda devuelve total0 y hay una extracción fallida o parcial.

Los mensajes funcionales están en `errors[].UserMessage` para rechazos HTTP y en `data.diagnostics[].userMessage` para fallos de extracción observados durante una consulta válida. El requestId permite correlación con soporte; Production conserva diagnóstico seguro visible en Network. No se promete salida automática en Console.

Abrir el original mediante la visualización autorizada existente. Las referencias de archivo/fragmento no son URLs físicas ni conceden acceso a contextos WF/RA/Solicitud.
