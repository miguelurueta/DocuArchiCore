# Riesgos y compatibilidad

## Seguridad y autorización

- `[Authorize]` permanece en ambos controllers.
- `defaulalias` sólo selecciona la empresa/base; nunca representa al usuario.
- `usuarioid` es el actor estable para auditoría.
- El body no puede sobrescribir creador ni actualizador.
- Conocer un `documentId` no autoriza modificarlo: debe coincidir con el contexto activo.
- No se registran HTML, imágenes, tokens resueltos, JWT, headers, SQL ni conexiones.
- Los errores inesperados se convierten a mensajes seguros; no se expone `Exception.Message`.
- La consulta y las escrituras reutilizadas permanecen parametrizadas y el full-save conserva una única transacción.

## Compatibilidad

- No cambian las rutas públicas ni el casing JSON.
- `createdBy` y `updatedBy` permanecen temporalmente en el request para compatibilidad binaria, están marcados como obsoletos y se ignoran.
- `templateDefinitionId`, `templateVersion` y `templateCode` son anulables cuando el documento no usa plantilla.
- En actualización, omitir ambos campos de plantilla conserva la pareja almacenada; enviar sólo uno se rechaza.

## Riesgos residuales

- La E2E live sigue pendiente por falta de configuración y credenciales de un ambiente autorizado; véase `07-Pruebas.md`.
- Los campos obsoletos del request deben retirarse sólo mediante una migración de contrato posterior.
- La política actual prohíbe cambiar plantilla en update; una futura capacidad requerirá autorización y contrato explícitos.
- La prueba automática de diagramas demuestra existencia y correspondencia estructural con símbolos compilados; no demuestra por sí sola fidelidad conductual completa ni cobertura exhaustiva de casos de uso.
