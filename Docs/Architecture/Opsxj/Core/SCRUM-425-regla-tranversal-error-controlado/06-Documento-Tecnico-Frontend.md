# Consumidores frontend
Este SCRUM no modifica React ni sus contratos runtime. Los futuros cambios de errores deben inspeccionar consumidores, serializadores y resolución de status para preservar el significado de message.
El diagnóstico seguro de una respuesta puede observarse en Network sin cambios de interfaz; escribir en Console depende del frontend. No se promete console.error ni se cambia un interceptor global.
El contrato alternativo de almacenamiento debe evaluarse con evidencia de equivalencia; no se exige migrarlo ni duplicar el diagnóstico por convención.
