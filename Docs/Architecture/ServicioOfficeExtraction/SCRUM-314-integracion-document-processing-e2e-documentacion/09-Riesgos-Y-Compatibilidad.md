# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia DTO publico.
- No crea endpoint nuevo.
- No cambia migraciones.
- Conserva `NotConfiguredStoredDocumentResolver` como fallback de pruebas o entornos sin wiring.

## Riesgos Residuales

- E2E real con JWT/DB/documentos reales ejecutado y positivo para `physical-path`, `stored-document`, `temporary-upload` y rechazo controlado de ruta insegura.
- `physical-path` usa `%TEMP%` como raiz segura por defecto para pruebas internas; integraciones productivas deben enviar `allowedPhysicalPathRoot` o resolver desde `stored-document`.
- La autorizacion granular de documento almacenado depende de los servicios/repositorios de almacenamiento existentes y del `usuarioId` real.
