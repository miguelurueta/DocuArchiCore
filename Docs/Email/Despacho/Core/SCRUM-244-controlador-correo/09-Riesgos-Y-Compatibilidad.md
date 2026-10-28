# Riesgos, límites y pendientes

| Hallazgo verificado | Implicación |
|---|---|
| Documento anterior omitía claim emp | El flujo exige empresa entera positiva; ahora se documenta |
| Reglas genéricas de HTTP 400 no coincidían con MapStatus | PROCESS_NOT_FOUND y SENDER_SELECTION_REQUIRED terminan en 500 |
| xRequestId no es argumento de servicio ni header de salida | Solo metadata en resultado del servicio |
| Success tras publicar no demuestra entrega | UI y diagramas distinguen despacho y entrega |
| Error dentro del tramo de publicación puede ocurrir después de SendMessageAsync | Persistencia y publicación pueden quedar en resultado incierto |
| Constructor y DTO required no equivalen a todas las validaciones de negocio | Se documentan las diferencias de capa |
| Controlador registra Exception con LogError | Sanitización de sinks no verificada |
| MessageBus local conserva objetos en memoria y consumidor NoOp | No equivale a broker durable ni entrega real |
| DI usa TryAddScoped<IEmailProvider,...> dos veces | La presencia de ambos registros en el archivo no demuestra dos proveedores efectivos; revisión de resolución pendiente en sus tickets |
| Código productivo y documentación provienen de checkouts con cambios locales anteriores | La prueba valida ese conjunto local, no certifica main ni PRs |

Pendientes de validación: host HTTP y sus formatos de errores automáticos; pruebas reales MySQL y Azure; coherencia de main y PR #239; reconstrucción multi-repo remota; Worker, recuperación de outbox, proveedores, Webhooks y DLQ; configuración de DI en ejecución y sinks; integración de adjuntos. Las firmas del repositorio ajenas al despacho se inventarían sin atribuirles revisión completa de comportamiento.

La prueba automática comprueba existencia, sintaxis y correspondencia estructural; no demuestra por sí sola fidelidad completa del comportamiento ni cobertura de todos los casos de uso. El flujo de almacenamiento de adjuntos continúa fuera del contrato actual.
